using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using KR.JBI.Presentation.Messages;
using KR.JBI.Domain.Entities;
using KR.JBI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using KR.JBI.Presentation.Factories;

namespace KR.JBI.Presentation.ViewModels;

public partial class JbiTreeViewModel : ObservableObject
{
    private readonly JbiDbContext _db;
    private readonly List<MetalSortament> _sortaments;

    // Коллекция верхнего уровня, к которой привязано TreeView в JbiTreeView.xaml
    [ObservableProperty]
    private ObservableCollection<SpecificationNodeViewModel> _jbiTreeReport = new();

    private SpecificationNodeViewModel _selectedNode;

    /// <summary>
    /// Выбранный элемент спецификации. 
    /// При изменении автоматически шлет record-сообщение в Messenger.
    /// </summary>
    public SpecificationNodeViewModel SelectedNode
    {
        get => _selectedNode;
        set
        {
            if (SetProperty(ref _selectedNode, value))
            {
                // Отправляем легковесный record в шину данных для EditFormViewModel
                WeakReferenceMessenger.Default.Send(new SelectedNodeChangedMessage(value));
            }
        }
    }

    public JbiTreeViewModel(JbiDbContext db, List<MetalSortament> sortaments)
    {
        _db = db;
        _sortaments = sortaments;
    }

    /// <summary>
    /// Построение иерархического графа спецификаций ЖБИ из SQLite
    /// </summary>
    [RelayCommand]
    public void LoadTreeData()
    {
        try
        {
            JbiTreeReport.Clear();

            // Извлекаем сырые данные без трекинга изменений
            var allItems = _db.SpecificationItems.AsNoTracking().ToList();
            var relations = _db.AssemblyRelations.AsNoTracking().ToList();

            // Находим корни (ParentItemId == 0), группируем по уникальным маркам ЖБИ
            var rootJbiNames = relations
                .Where(r => r.ParentItemId == 0)
                .Select(r => r.TargetJbiName)
                .Distinct()
                .ToList();

            foreach (var jbiName in rootJbiNames)
            {
                // Создаем заглавную пустую строку для изделия ЖБИ (Level = 0)
                var rootNode = new SpecificationNodeViewModel
                {
                    ItemId = 0,
                    Position = string.Empty, // Оставляем пустой ячейку под стрелочку раскрытия
                    Designation = "ГОСТ 2.106-2019",
                    Name = $"Изделие ЖБИ: {jbiName}",
                    TotalCount = 1,
                    Level = 0,
                    Note = "изделие"
                };

                // Собираем ветку вложенных элементов через разработанную фабрику
                var treeNodes = SpecificationViewModelFactory.BuildTree(allItems, relations, _sortaments, jbiName);
                foreach (var child in treeNodes)
                {
                    rootNode.Items.Add(child);
                }

                JbiTreeReport.Add(rootNode);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при формировании CAD-дерева спецификаций:\n{ex.Message}",
                            "Системный сбой", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
