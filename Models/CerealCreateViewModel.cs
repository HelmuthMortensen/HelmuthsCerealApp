using System.ComponentModel.DataAnnotations;

namespace HelmuthsCerealApp.Models;

public sealed class CerealCreateViewModel : IValidatableObject
{
    [Range(typeof(long), "1", "9223372036854775807")]
    public long? Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[AGKNPQR]$", ErrorMessage = "Choose a listed cereal manufacturer.")]
    public string? Mfr { get; set; }

    [Required]
    [RegularExpression("^[CH]$", ErrorMessage = "Choose Cold or Hot.")]
    public string? Type { get; set; }

    [Required, Range(typeof(long), "0", "9223372036854775807")]
    public long? Calories { get; set; }

    [Required, Range(typeof(long), "0", "9223372036854775807")]
    public long? Protein { get; set; }

    [Required, Range(typeof(long), "0", "9223372036854775807")]
    public long? Fat { get; set; }

    [Required, Range(typeof(long), "0", "9223372036854775807")]
    public long? Sodium { get; set; }

    [Required, Range(typeof(double), "0", "1.7976931348623157E+308")]
    public double? Fiber { get; set; }

    [Required, Range(typeof(double), "0", "1.7976931348623157E+308")]
    public double? Carbo { get; set; }

    [Required, Range(typeof(long), "0", "9223372036854775807")]
    public long? Sugars { get; set; }

    [Required, Range(typeof(long), "0", "9223372036854775807")]
    public long? Potass { get; set; }

    [Required, Range(typeof(long), "0", "100")]
    public long? Vitamins { get; set; }

    [Required, Range(typeof(long), "1", "3")]
    public long? Shelf { get; set; }

    [Required, Range(typeof(double), "0", "1.7976931348623157E+308")]
    public double? Weight { get; set; }

    [Required, Range(typeof(double), "0", "1.7976931348623157E+308")]
    public double? Cups { get; set; }

    [Required, Range(typeof(double), "0", "100")]
    public double? Rating { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Vitamins.HasValue && Vitamins is not (0 or 25 or 100))
        {
            yield return new ValidationResult(
                "Vitamins must be 0, 25, or 100.",
                [nameof(Vitamins)]);
        }

        if (Shelf.HasValue && Shelf is not (1 or 2 or 3))
        {
            yield return new ValidationResult(
                "Shelf must be 1, 2, or 3.",
                [nameof(Shelf)]);
        }

        if (Weight.HasValue && Weight <= 0)
        {
            yield return new ValidationResult(
                "Serving weight must be greater than zero.",
                [nameof(Weight)]);
        }

        if (Cups.HasValue && Cups <= 0)
        {
            yield return new ValidationResult(
                "Cups per serving must be greater than zero.",
                [nameof(Cups)]);
        }
    }
}