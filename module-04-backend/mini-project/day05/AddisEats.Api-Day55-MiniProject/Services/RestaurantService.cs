using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IReadOnlyList<Restaurant> _all = RestaurantSeed.Restaurants;

    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        return _all
            .Where(r => r.IsActive)
            .Where(r => area == null || r.Area == area)
            .OrderBy(r => r.Name)              // ALWAYS order before paging
            .Skip((page - 1) * limit)          // page 1 skips nothing
            .Take(limit)
            .ToList();
    }

    // Null means "no such restaurant"; the controller turns it into 404.
    public Restaurant? GetById(int id)
        => _all.FirstOrDefault(r => r.Id == id);

    public int CountAll(string? area)
        => _all.Count(r => r.IsActive && (area == null || r.Area == area));
}
