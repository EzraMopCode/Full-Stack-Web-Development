using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

// The controller depends on this interface, not on the store.
public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(string? area, int page, int limit);
    Restaurant? GetById(int id);
    int CountAll(string? area);
}
