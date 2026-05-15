using KR.JBI.Domain.Entities;
using KR.JBI.Infrastructure.Persistence;
using KR.JBI.Presentation.ViewModels;
using KRJBI.Domain.Entities;
using KRJBI.Domain.Services;
using Microsoft.EntityFrameworkCore; // ДОБАВЬТЕ ЭТУ СТРОКУ
using System.Collections.ObjectModel;

namespace KR.JBI.Application.Queries;

public class GetSpecificationTreeQuery
{
    private readonly JbiDbContext _db; // или ваш репозиторий из контекста
    private readonly List<MetalSortament> _sortaments;

    public GetSpecificationTreeQuery(JbiDbContext db, List<MetalSortament> sortaments)
    {
        _db = db;
        _sortaments = sortaments;
    }

    public ObservableCollection<SpecificationNodeViewModel> Execute()
    {
        var treeReport = new ObservableCollection<SpecificationNodeViewModel>();

        // 1. Извлекаем сырые данные из SQLite без трекинга (как в вашем репозитории)
        var allItems = _db.SpecificationItems.AsNoTracking().ToList();
        var relations = _db.AssemblyRelations.AsNoTracking().ToList();

        // 2. Находим все уникальные имена ЖБИ (корни проекта, у которых ParentItemId == 0)
        var rootJbiNames = relations
            .Where(r => r.ParentItemId == 0)
            .Select(r => r.TargetJbiName)
            .Distinct()
            .ToList();

        int positionCounter = 1;

        // 3. Собираем иерархическую структуру SpecificationNodeViewModel
        foreach (var jbiName in rootJbiNames)
        {
            // Создаем корневой элемент (Изделие ПС1, ПС2 и т.д.)
            var rootNode = new SpecificationNodeViewModel
            {
                ItemId = 0,
                Position = "-",
                Designation = "ГОСТ 2.106-2019",
                Name = $"Изделие ЖБИ: {jbiName}",
                TotalCount = 1,
                Level = 0, // Уровень 0 — прижмет текст к левому краю, уберет сдвиг ячейки
                Note = "изделие"
            };

            // Находим все дочерние связи первого уровня, принадлежащие этому ЖБИ
            var childRelations = relations.Where(r => r.ParentItemId == 0 && r.TargetJbiName == jbiName).ToList();

            foreach (var rel in childRelations)
            {
                var item = allItems.FirstOrDefault(x => x.Id == rel.ChildItemId);
                if (item != null)
                {
                    // Запускаем рекурсивную сборку детей, передавая уровень вложенности = 1
                    var childNode = CreateNodeRecursive(item, rel.Quantity, ref positionCounter, allItems, relations, _sortaments, 1);
                    rootNode.Items.Add(childNode);
                }
            }

            treeReport.Add(rootNode);
        }

        return treeReport;
    }

    private SpecificationNodeViewModel CreateNodeRecursive(
        SpecificationItem item,
        int currentQty,
        ref int positionCounter,
        List<SpecificationItem> allItems,
        List<AssemblyRelation> relations,
        List<MetalSortament> sortaments,
        int currentLevel)
    {
        var viewModel = new SpecificationNodeViewModel
        {
            ItemId = item.Id,
            Position = positionCounter++.ToString(),
            Name = item.Name ?? "Без наименования",
            TotalCount = currentQty,
            Level = currentLevel // Передаем уровень (1, 2 и т.д.) для отступа ТЕКСТА в XAML
        };

        switch (item.Section)
        {
            case SpecificationSection.Detail:
                double.TryParse(item.Name?.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double diameter);
                var sortament = sortaments.FirstOrDefault(s => string.Equals(s.ProfileType, "Rebar", StringComparison.OrdinalIgnoreCase) && Math.Abs(s.Diameter - diameter) < 0.001);

                viewModel.Designation = sortament?.Standard ?? "ГОСТ 34028-2016";
                double meterWeight = sortament?.Weight ?? 0.0;
                viewModel.WeightPerUnit = (item.LengthMm / 1000.0) * meterWeight;
                viewModel.Note = $"L={item.LengthMm} мм";
                break;

            case SpecificationSection.AssemblyUnit:
                viewModel.Designation = "Сборочная единица";
                viewModel.Note = "составной узел";

                // Используем ваш SpecificationCalculator из контекста
                var calc = new SpecificationCalculator(allItems, relations, sortaments);
                viewModel.WeightPerUnit = calc.CalculateSingleUnitWeight(item);

                var childRelations = relations.Where(r => r.ParentItemId == item.Id).ToList();
                foreach (var rel in childRelations)
                {
                    var childItem = allItems.FirstOrDefault(x => x.Id == rel.ChildItemId);
                    if (childItem != null)
                    {
                        // Рекурсия увеличивает уровень на 1 для внутренних стержней/сеток каркаса
                        var childNode = CreateNodeRecursive(childItem, rel.Quantity, ref positionCounter, allItems, relations, sortaments, currentLevel + 1);
                        viewModel.Items.Add(childNode);
                    }
                }
                break;

            case SpecificationSection.StandardProduct:
                viewModel.Designation = "ГОСТ / Стандарт";
                viewModel.WeightPerUnit = item.WeightCustom;
                viewModel.Note = "изделие";
                break;
        }

        return viewModel;
    }
}
