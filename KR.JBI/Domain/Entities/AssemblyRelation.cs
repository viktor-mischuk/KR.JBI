namespace KR.JBI.Domain.Entities;

public class AssemblyRelation
{
    public int Id { get; set; }
    public int ParentItemId { get; set; } // ID родительской сборки (напр., КП1)
    public int ChildItemId { get; set; }  // ID вложенного элемента (напр., КР1 или стержень)
    public int Quantity { get; set; }     // Количество вхождения child внутри ОДНОГО parent

    // Обязательно добавьте эту строку:
    public string? TargetJbiName { get; set; }
}
