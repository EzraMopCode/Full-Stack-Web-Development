using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IReadOnlyList<Restaurant> _all = RestaurantSeed.Restaurants;

    // The service takes the query object, never HttpContext,
    // so it can be tested without starting a server.
    public IReadOnlyList<Restaurant> Search(RestaurantQuery q)
    {
        return Filter(q)
            .OrderBy(r => r.Name)              // ALWAYS order before paging
            .Skip((q.Page - 1) * q.Limit)      // page 1 skips nothing
            .Take(q.Limit)
            .ToList();
    }

    // Same filters, no paging: the total a pager needs.
    public int CountAll(RestaurantQuery q) => Filter(q).Count();

    private IEnumerable<Restaurant> Filter(RestaurantQuery q)
        => _all
            .Where(r => r.IsActive)
            .Where(r => q.Area == null || r.Area == q.Area)
            .Where(r => q.Areas.Count == 0 || q.Areas.Contains(r.Area))
            .Where(r => q.MaxFeeEtb == null || r.DeliveryFeeEtb <= q.MaxFeeEtb);

    // Null means "no such restaurant"; the controller turns it into 404.
    public Restaurant? GetById(int id)
        => _all.FirstOrDefault(r => r.Id == id);

    // "Yod Abyssinia" is reached as /by-slug/yod-abyssinia.
    public Restaurant? GetBySlug(string slug)
        => _all.FirstOrDefault(r =>
            string.Equals(Slugify(r.Name), slug, StringComparison.OrdinalIgnoreCase));

    private static string Slugify(string name)
        => name.ToLowerInvariant().Replace(' ', '-');
}
