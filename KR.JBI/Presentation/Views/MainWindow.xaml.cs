using KR.JBI.Application.DTOs;
using KR.JBI.Presentation.ViewModels;
using System.Windows;

namespace KR.JBI.Presentation.Views;
/// <summary>
/// Логика взаимодействия для MainWindow.xaml
/// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void JbiTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            // Работаем строго со скомпилированной MainViewModel и новой SpecificationNodeViewModel
            if (this.DataContext is MainViewModel viewModel)
            {
                if (e.NewValue is SpecificationNodeViewModel selectedNode)
                {
                    // Передаем узел во ViewModel для Master-Detail обновления полей формы
                    viewModel.OnTreeSelectionChanged(selectedNode);
                }
            }
        }
    }
