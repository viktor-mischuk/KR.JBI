// Presentation/Factories/SpecificationViewModelFactory.cs
using KR.JBI.Presentation.ViewModels;
using KR.JBI.Domain.Entities;
using KRJBI.Domain.Entities;
using KRJBI.Domain.Services;

namespace KR.JBI.Presentation.Factories;
public class SpecificationViewModelFactory
{
    public static List<SpecificationNodeViewModel> BuildTree(
        List<SpecificationItem> allItems,
        List<AssemblyRelation> relations,
        List<MetalSortament> sortaments,
        string targetJbiName)
    {
        var rootNodes = new List<SpecificationNodeViewModel>();

        // Находим корневые связи (ParentItemId == 0) для выбранного ЖБИ
        var rootRelations = relations.Where(r => r.ParentItemId == 0 && r.TargetJbiName == targetJbiName).ToList();

        int positionCounter = 1;
        foreach (var rel in rootRelations)
        {
            var item = allItems.FirstOrDefault(x => x.Id == rel.ChildItemId);
            if (item == null) continue;

            // Корневой уровень имеет глубину вложенности Level = 0
            var node = CreateNodeRecursive(item, rel.Quantity, ref positionCounter, allItems, relations, sortaments, 0);
            rootNodes.Add(node);
        }

        return rootNodes;
    }

    private static SpecificationNodeViewModel CreateNodeRecursive(
        SpecificationItem item,
        int currentQty,
        ref int positionCounter,
        List<SpecificationItem> allItems,
        List<AssemblyRelation> relations,
        List<MetalSortament> sortaments,
        int currentLevel = 0)
    {
        var viewModel = new SpecificationNodeViewModel
        {
            ItemId = item.Id,
            Position = positionCounter++.ToString(),
            Name = item.Name ?? "Без наименования",
            TotalCount = currentQty,
            Level = currentLevel
        };

        // Полная логика обработки типов элементов и извлечения childRelations
        switch (item.Section)
        {
            case SpecificationSection.Detail:
                // Вычисляем диаметр арматуры для поиска в rebars.json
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

                // Рассчитываем массу узла через калькулятор
                var calc = new SpecificationCalculator(allItems, relations, sortaments);
                viewModel.WeightPerUnit = calc.CalculateSingleUnitWeight(item);

                // Извлечение связей для вложенных элементов текущего узла
                var childRelations = relations.Where(r => r.ParentItemId == item.Id).ToList();

                foreach (var rel in childRelations)
                {
                    var childItem = allItems.FirstOrDefault(x => x.Id == rel.ChildItemId);
                    if (childItem != null)
                    {
                        // Рекурсивный вызов с увеличением уровня (currentLevel + 1) для сдвига текста в UI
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

