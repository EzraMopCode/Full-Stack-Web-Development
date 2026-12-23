using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models;

// What the client sends on POST. The server makes the Id.
public class CreateMenuItemRequest
{
    /// <summary>The restaurant selling this item.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    /// <summary>Dish name.</summary>
    /// <example>Kitfo</example>
    [Required(ErrorMessage = "A name is required.")]
    [StringLength(80, MinimumLength = 2,
        ErrorMessage = "The name is too short.")]
    public string Name { get; set; } = "";

    /// <summary>Menu category.</summary>
    /// <example>Mains</example>
    [Required(ErrorMessage = "A category is required.")]
    [StringLength(40, MinimumLength = 2,
        ErrorMessage = "The category is too short.")]
    public string Category { get; set; } = "";

    /// <summary>Price in ETB, above zero, two decimals max.</summary>
    /// <example>480.50</example>
    [EtbAmount]
    public decimal PriceEtb { get; set; }
}
