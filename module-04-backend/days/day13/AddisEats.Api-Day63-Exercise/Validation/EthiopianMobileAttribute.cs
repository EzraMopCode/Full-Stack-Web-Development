using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

// Shape only: 09xxxxxxxx, 07xxxxxxxx, +2519xxxxxxxx, +2517xxxxxxxx.
// Whether the number is registered with TeleBirr is a business rule.
public class EthiopianMobileAttribute : ValidationAttribute
{
    private static readonly Regex Pattern =
        new(@"^(?:\+251|0)(?:9|7)\d{8}$", RegexOptions.Compiled);

    protected override ValidationResult? IsValid(
        object? value, ValidationContext context)
    {
        if (value is not string s || !Pattern.IsMatch(s))
            return new ValidationResult(
                "Enter a valid Ethiopian mobile number.");
        return ValidationResult.Success;
    }
}
