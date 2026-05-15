// Presentation/ViewModels/SpecificationNodeViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace KR.JBI.Presentation.ViewModels;

public partial class SpecificationNodeViewModel : ObservableObject
{
    // Ссылка на доменную модель (опционально, для быстрого доступа при редактировании)
    public int ItemId { get; set; }

    [ObservableProperty]
    private string _position = string.Empty;

    [ObservableProperty]
    private string _designation = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private double _weightPerUnit;

    [ObservableProperty]
    private string _note = string.Empty;

    [ObservableProperty]
    private int _level; // 0 = Корень (ЖБИ), 1 = Первый уровень вложенности, и т.д.


    /// <summary>
    /// Вложенные элементы спецификации (дочерние узлы графа ЖБИ)
    /// </summary>
    public ObservableCollection<SpecificationNodeViewModel> Items { get; set; } = new();

    /// <summary>
    /// Флаг для управления состоянием развертывания узла в UI
    /// </summary>
    [ObservableProperty]
    private bool _isExpanded;

    /// <summary>
    /// Флаг выделения текущего узла
    /// </summary>
    [ObservableProperty]
    private bool _isSelected;
}

