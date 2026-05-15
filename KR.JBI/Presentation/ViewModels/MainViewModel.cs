using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KR.JBI.Domain.Entities;
using KR.JBI.Infrastructure.Persistence;
using KR.JBI.Presentation.Factories;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace KR.JBI.Presentation.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly JbiDbContext _db;
        private readonly List<MetalSortament> _sortaments;

        // Коллекция, к которой привязано TreeView в MainWindow.xaml
        [ObservableProperty]
        private ObservableCollection<SpecificationNodeViewModel> _jbiTreeReport = new();

        // Текущий выбранный элемент в дереве (Master-Detail контекст правой панели)
        [ObservableProperty]
        private SpecificationNodeViewModel _selectedNode;

        public MainViewModel(JbiDbContext db, List<MetalSortament> sortaments)
        {
            _db = db;
            _sortaments = sortaments;

            // Инициализация при старте приложения
            LoadTreeData();
        }

        /// <summary>
        /// Загрузка и рекурсивное построение дерева спецификации
        /// </summary>
        [RelayCommand]
        public void LoadTreeData()
        {
            JbiTreeReport.Clear();

            // Извлекаем сырые данные из инфраструктурного слоя без кэширования
            var allItems = _db.SpecificationItems.AsNoTracking().ToList();
            var relations = _db.AssemblyRelations.AsNoTracking().ToList();

            // Используем разработанную фабрику для рекурсивной сборки иерархии
            var rootJbiNames = relations.Where(r => r.ParentItemId == 0).Select(r => r.TargetJbiName).Distinct().ToList();

            foreach (var jbiName in rootJbiNames)
            {
                var rootNode = new SpecificationNodeViewModel
                {
                    ItemId = 0,
                    Position = "-",
                    Designation = "ГОСТ 2.106-2019",
                    Name = $"Изделие ЖБИ: {jbiName}",
                    TotalCount = 1,
                    Level = 0,
                    Note = "изделие"
                };

                var treeNodes = SpecificationViewModelFactory.BuildTree(allItems, relations, _sortaments, jbiName);
                foreach (var child in treeNodes)
                {
                    rootNode.Items.Add(child);
                }

                JbiTreeReport.Add(rootNode);
            }
        }

        /// <summary>
        /// Обработчик события смены фокуса в TreeView (Вызывается из Code-Behind)
        /// </summary>
        public void OnTreeSelectionChanged(SpecificationNodeViewModel node)
        {
            SelectedNode = node;
        }

        /// <summary>
        /// Команда записи измененных данных из TextBox-ов обратно в SQLite
        /// </summary>
        [RelayCommand]
        public void SaveChanges()
        {
            if (SelectedNode == null || SelectedNode.ItemId == 0)
            {
                MessageBox.Show("Выберите элемент спецификации для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Находим редактируемый элемент в БД
                var dbItem = _db.SpecificationItems.FirstOrDefault(x => x.Id == SelectedNode.ItemId);
                if (dbItem != null)
                {
                    // Обновляем доменные поля на основе данных из UI
                    dbItem.Name = SelectedNode.Name;

                    // Парсинг числовых параметров с защитой от региональных стандартов
                    if (int.TryParse(SelectedNode.TotalCount.ToString(), out int qty))
                    {
                        // Обновляем количество в связях графа AssemblyRelations
                        var relation = _db.AssemblyRelations.FirstOrDefault(r => r.ChildItemId == SelectedNode.ItemId);
                        if (relation != null) relation.Quantity = qty;
                    }

                    // Если в Note передана длина вида L=1200 мм, извлекаем число для сохранения в LengthMm
                    if (SelectedNode.Note.StartsWith("L=") && SelectedNode.Note.Contains(" мм"))
                    {
                        string rawLength = SelectedNode.Note.Replace("L=", "").Replace(" мм", "").Trim();
                        if (double.TryParse(rawLength, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double length))
                        {
                            dbItem.LengthMm = length;
                        }
                    }

                    _db.SaveChanges();

                    // Пересчитываем массы и обновляем дерево интерфейса без перезапуска приложения
                    LoadTreeData();
                    MessageBox.Show("Изменения успешно записаны в базу данных SQLite.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
