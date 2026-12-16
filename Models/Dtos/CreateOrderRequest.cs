using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

// What the client sends on POST. No totalEtb: money is computed
// on the server from menu prices, never accepted from a client.
public class CreateOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "A delivery area is required.")]
    [StringLength(60, MinimumLength = 2,
        ErrorMessage = "The delivery area is too short.")]
    [RegularExpression("^(Bole|Kazanchis|Piassa|Megenagna)$",
        ErrorMessage = "We do not deliver to that area yet.")]
    public string Area { get; set; } = "";

    [Required(ErrorMessage = "A phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "An order needs at least one item.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<OrderLineRequest> Items { get; set; } = new();
}

public class OrderLineRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Unknown menu item.")]
    public int MenuItemId { get; set; }

    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Qty { get; set; }
}
