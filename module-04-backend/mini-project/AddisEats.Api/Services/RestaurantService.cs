using AddisEats.Api.DTOs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private static readonly List<Restaurant> Restaurants = RestaurantSeedData.CreateInitialRestaurants();

    public PagedResponse<RestaurantDto> Search(RestaurantQuery query)
    {
        IEnumerable<Restaurant> filtered = Restaurants;

        if (!string.IsNullOrWhiteSpace(query.Area))
        {
            string targetArea = query.Area.Trim();
            filtered = filtered.Where(r => r.Area.Equals(targetArea, StringComparison.OrdinalIgnoreCase));
        }

        if (query.MaxFeeEtb.HasValue)
        {
            filtered = filtered.Where(r => r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);
        }

        List<Restaurant> matched = filtered.OrderBy(r => r.Id).ToList();
        int safePage = Math.Max(1, query.Page);
        int safeLimit = Math.Clamp(query.Limit, 1, 50);

        List<RestaurantDto> pageItems = matched
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .Select(r => r.ToDto())
            .ToList();

        return new PagedResponse<RestaurantDto>(pageItems, safePage, safeLimit, matched.Count);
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
