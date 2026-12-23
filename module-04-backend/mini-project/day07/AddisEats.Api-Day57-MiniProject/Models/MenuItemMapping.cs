using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Models;

public static class MenuItemMapping
{
    public static MenuItemDto ToDto(this MenuItem m)
        => new MenuItemDto(m.Id, m.RestaurantId, m.Name, m.Category, m.PriceEtb);
}
