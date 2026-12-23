using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private readonly IRestaurantService _restaurants;

    public MenuService(IRestaurantService restaurants)
        => _restaurants = restaurants;

    // Temporary in-memory store until the database module.
    // It is static so every scoped MenuService sees the same menu;
    // the lock keeps parallel requests from corrupting the list.
    private static readonly List<MenuItem> Items = AddisEats.Api.Data.MenuSeed.Build();

    private static readonly object Gate = new();

    public IReadOnlyList<MenuItem> GetAll(string? category)
    {
        lock (Gate)
        {
            return Items
                .Where(i => category == null ||
                    string.Equals(i.Category, category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public IReadOnlyList<MenuItem> ForRestaurant(int restaurantId, string? category)
    {
        lock (Gate)
        {
            return Items
                .Where(i => i.RestaurantId == restaurantId)
                .Where(i => category == null ||
                    string.Equals(i.Category, category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public MenuItem? GetById(int id)
    {
        lock (Gate)
        {
            return Items.FirstOrDefault(i => i.Id == id);
        }
    }

    public Common.Result<MenuItem> Add(int restaurantId, string name,
                                        string category, decimal priceEtb)
    {
        if (_restaurants.GetById(restaurantId) is null)
            return Common.Result<MenuItem>.Fail("RESTAURANT_NOT_FOUND",
                "We could not find that restaurant.", 404);
        lock (Gate)
        {
            var item = new MenuItem(Items.Max(i => i.Id) + 1, restaurantId, name, category, priceEtb);
            Items.Add(item);
            return Common.Result<MenuItem>.Ok(item);
        }
    }

    public IEnumerable<string> PhotoNames()
    {
        lock (Gate)
            return Items.Where(i => i.PhotoStoredName is not null)
                        .Select(i => i.PhotoStoredName!).ToList();
    }
}
