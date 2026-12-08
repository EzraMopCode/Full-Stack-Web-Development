using AddisEats.Api.Models;

namespace AddisEats.Api.Models;

public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public decimal DeliveryFeeEtb { get; set; }
    public string OwnerPhone { get; set; } = string.Empty;
    public decimal CommissionRate { get; set; }
    public List<MenuItemDto> MenuItems { get; set; } = [];
}
