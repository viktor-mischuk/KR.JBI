using System.Windows;
using System.Windows.Controls;
using KR.JBI.Presentation.ViewModels; // Чистый путь

namespace KR.JBI.Presentation.Views // Чистый путь
{
    public partial class JbiTreeView : UserControl
    {
        public JbiTreeView()
        {
            InitializeComponent();
        }

        // Этот метод должен строго называться так, как указано в SelectedItemChanged="JbiTree_SelectedItemChanged" в XAML
        private void JbiTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DataContext is JbiTreeViewModel viewModel && e.NewValue is SpecificationNodeViewModel selectedNode)
            {
                viewModel.SelectedNode = selectedNode;
            }
        }
    }
}
