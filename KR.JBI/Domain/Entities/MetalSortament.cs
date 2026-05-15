namespace KR.JBI.Domain.Entities;

public class MetalSortament
{
    public Guid Id { get; set; }              // Автоматически распарсит строку "8f995f20..."
    public string ProfileType { get; set; }   // "Rebar"
    public double Diameter { get; set; }      // 4.0, 4.5
    public double Weight { get; set; }        // Вес 1 м.п. (числовой double)
    public string Standard { get; set; }      // "ГОСТ 31028-2016"
}
