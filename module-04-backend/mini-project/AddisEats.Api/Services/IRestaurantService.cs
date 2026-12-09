using AddisEats.Api.DTOs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    PagedResponse<RestaurantDto> Search(RestaurantQuery query);
    RestaurantDto? GetById(int id);
    IReadOnlyList<MenuItemDto>? GetMenuByRestaurantId(int id);
}
