namespace KRJBI.Domain.Entities;

public enum SpecificationSection
{
    AssemblyUnit = 1,
    Detail = 2,
    StandardProduct = 3,
    Material = 4
}

public class SpecificationItem
{
    public int Id { get; set; }
    public string? RootElementName { get; set; }
    public int RootElementCount { get; set; }
    public SpecificationSection Section { get; set; }
    public string? Name { get; set; }
    public string? SteelMark { get; set; }
    public string? ProfileType { get; set; }
    public double LengthMm { get; set; }
    public double WidthMm { get; set; }
    public double WeightCustom { get; set; }
    public double VolumeM3 { get; set; }

    // ОБЯЗАТЕЛЬНО ДОБАВЬТЕ ЭТУ СТРОКУ:
    public int CountPerParent { get; set; } // Количество штук в родительском узле
}

