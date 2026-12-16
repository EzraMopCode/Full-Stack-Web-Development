using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models;

// What the client sends on POST. The server makes the Id.
public class CreateMenuItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "A name is required.")]
    [StringLength(80, MinimumLength = 2,
        ErrorMessage = "The name is too short.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "A category is required.")]
    [StringLength(40, MinimumLength = 2,
        ErrorMessage = "The category is too short.")]
    public string Category { get; set; } = "";

    [EtbAmount]
    public decimal PriceEtb { get; set; }
}
