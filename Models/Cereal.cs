namespace HelmuthsCerealApp.Models;

public sealed class Cereal
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Mfr { get; set; }
    public string? Type { get; set; }
    public long? Calories { get; set; }
    public long? Protein { get; set; }
    public long? Fat { get; set; }
    public long? Sodium { get; set; }
    public double? Fiber { get; set; }
    public double? Carbo { get; set; }
    public long? Sugars { get; set; }
    public long? Potass { get; set; }
    public long? Vitamins { get; set; }
    public long? Shelf { get; set; }
    public double? Weight { get; set; }
    public double? Cups { get; set; }
    public double? Rating { get; set; }
}
