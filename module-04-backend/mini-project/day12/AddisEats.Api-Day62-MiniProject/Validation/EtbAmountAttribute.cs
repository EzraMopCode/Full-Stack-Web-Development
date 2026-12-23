using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation;

// Money is decimal at every layer: above zero, at most two
// decimal places. 480.505 ETB cannot be paid, so reject it here
// instead of silently rounding it later.
public class EtbAmountAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value, ValidationContext context)
    {
        if (value is not decimal d || d <= 0m)
            return new ValidationResult("Must be above zero.");
        if (decimal.Round(d, 2) != d)
            return new ValidationResult("At most two decimals.");
        return ValidationResult.Success;
    }
}
