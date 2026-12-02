using System.ComponentModel.DataAnnotations;

namespace Domain.Filters;

public class ProductFilter : PaginationParameters, IValidatableObject
{
    public string? Name { get; set; }
    public int? CategoryId { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? MaxPrice { get; set; }

    public bool? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
        {
            yield return new ValidationResult(
                "MinPrice must be less than or equal to MaxPrice.",
                [nameof(MinPrice), nameof(MaxPrice)]);
        }

        if (CategoryId.HasValue && CategoryId <= 0)
        {
            yield return new ValidationResult(
                "CategoryId must be greater than zero.",
                [nameof(CategoryId)]);
        }
    }
}
