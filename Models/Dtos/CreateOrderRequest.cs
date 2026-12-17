using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

// What the client sends on POST. No totalEtb: money is computed
// on the server from menu prices, never accepted from a client.
public class CreateOrderRequest : IValidatableObject
{
    /// <summary>The restaurant to order from.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    /// <summary>Delivery area in Addis Ababa.</summary>
    /// <example>Bole</example>
    [Required(ErrorMessage = "A delivery area is required.")]
    [StringLength(60, MinimumLength = 2,
        ErrorMessage = "The delivery area is too short.")]
    [RegularExpression("^(Bole|Kazanchis|Piassa|Megenagna)$",
        ErrorMessage = "We do not deliver to that area yet.")]
    public string Area { get; set; } = "";

    /// <summary>Ethiopian mobile number for the courier.</summary>
    /// <example>0911234567</example>
    [Required(ErrorMessage = "A phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    /// <summary>The items being ordered.</summary>
    [Required(ErrorMessage = "An order needs at least one item.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    [MaxLength(50, ErrorMessage = "At most 50 items per order.")]
    public List<OrderLineRequest> Items { get; set; } = new();

    /// <summary>True when the order is for a later time.</summary>
    /// <example>false</example>
    public bool IsScheduled { get; set; }

    /// <summary>When a scheduled order should arrive.</summary>
    /// <example>2026-12-16T19:30:00</example>
    public DateTime? ScheduledFor { get; set; }

    // Runs only after every attribute above has passed.
    public IEnumerable<ValidationResult> Validate(
        ValidationContext context)
    {
        if (IsScheduled && ScheduledFor is null)
            yield return new ValidationResult(
                "A time is required for a scheduled order.",
                new[] { nameof(ScheduledFor) });
        if (!IsScheduled && ScheduledFor is not null)
            yield return new ValidationResult(
                "Set isScheduled when you send a time.",
                new[] { nameof(IsScheduled) });
    }
}

public class OrderLineRequest
{
    /// <summary>The menu item being ordered.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Unknown menu item.")]
    public int MenuItemId { get; set; }

    /// <summary>How many of this item, 1 to 50.</summary>
    /// <example>2</example>
    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Qty { get; set; }
}
