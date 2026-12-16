using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

// The controller depends on this interface, not on the store.
public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(RestaurantQuery q);
    Restaurant? GetById(int id);
    Restaurant? GetBySlug(string slug);
    int CountAll(RestaurantQuery q);
}
