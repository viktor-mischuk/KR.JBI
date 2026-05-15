using System.Collections.ObjectModel;

namespace KR.JBI.Application.DTOs;

public class SpecificationTreeNode
{
    public int Id { get; set; }
    public string? Name { get; set; }               // Отображаемый текст узла
    public string? SectionName { get; set; }        // Раздел ГОСТ (для группировки на верхнем уровне)
    public int TotalCount { get; set; }            // Кол-во штук на текущем уровне
    public string? CalculatedParam { get; set; }    // Физический объем (м, м², м³)
    public double TotalWeight { get; set; }         // Общая масса ветки, кг
    public string? Icon { get; set; }               // Визуальный маркер типа элемента

    // Дочерние элементы (вложенные каркасы или детали)
    public ObservableCollection<SpecificationTreeNode> Items { get; set; } = [];
}
