namespace HelmuthsCerealApp.Models;

public sealed class CerealListViewModel
{
    public string? Name { get; set; }
    public string? Mfr { get; set; }
    public string? Type { get; set; }

    public long? Calories { get; set; }
    public string CaloriesOperator { get; set; } = "=";

    public long? Protein { get; set; }
    public string ProteinOperator { get; set; } = "=";

    public long? Fat { get; set; }
    public string FatOperator { get; set; } = "=";

    public long? Sodium { get; set; }
    public string SodiumOperator { get; set; } = "=";

    public double? Fiber { get; set; }
    public string FiberOperator { get; set; } = "=";

    public double? Carbo { get; set; }
    public string CarboOperator { get; set; } = "=";

    public long? Sugars { get; set; }
    public string SugarsOperator { get; set; } = "=";

    public long? Potass { get; set; }
    public string PotassOperator { get; set; } = "=";

    public long? Vitamins { get; set; }
    public string VitaminsOperator { get; set; } = "=";

    public long? Shelf { get; set; }
    public string ShelfOperator { get; set; } = "=";

    public double? Weight { get; set; }
    public string WeightOperator { get; set; } = "=";

    public double? Cups { get; set; }
    public string CupsOperator { get; set; } = "=";

    public double? Rating { get; set; }
    public string RatingOperator { get; set; } = "=";

    public List<Cereal> Cereals { get; set; } = [];
}