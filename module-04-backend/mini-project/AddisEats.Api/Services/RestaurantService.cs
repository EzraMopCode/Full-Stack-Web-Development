using AddisEats.Api.DTOs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private static readonly List<Restaurant> Restaurants = RestaurantSeedData.CreateInitialRestaurants();

    public IReadOnlyList<RestaurantDto> Search(string? area, int page, int limit)
    {
        IEnumerable<Restaurant> query = Restaurants;

        if (!string.IsNullOrWhiteSpace(area))
        {
            query = query.Where(r => r.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        int safePage = Math.Max(1, page);
        int safeLimit = Math.Clamp(limit, 1, 50);

        return query
            .OrderBy(r => r.Id)
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .Select(r => r.ToDto())
            .ToList();
    }

    public RestaurantDto? GetById(int id) =>
        Restaurants
            .FirstOrDefault(r => r.Id == id)
            ?.ToDto();

    public IReadOnlyList<MenuItemDto>? GetMenuByRestaurantId(int id)
    {
        Restaurant? restaurant = Restaurants.FirstOrDefault(r => r.Id == id);
        return restaurant is null ? null : restaurant.MenuItems.AsReadOnly();
    }
}
