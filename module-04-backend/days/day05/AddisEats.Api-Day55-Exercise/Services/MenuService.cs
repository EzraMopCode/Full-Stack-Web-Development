using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    // Temporary in-memory store until the database module.
    // It is static so every scoped MenuService sees the same menu;
    // the lock keeps parallel requests from corrupting the list.
    private static readonly List<MenuItem> Items = new()
    {
        new(1, 1, "Doro Wat", "Mains", 320m),
        new(2, 1, "Tibs", "Mains", 450m),
        new(3, 1, "Shiro", "Mains", 180m),
        new(4, 1, "Beyaynetu", "Mains", 250m),
        new(5, 1, "Macchiato", "Drinks", 60m),
        new(6, 1, "Avocado Juice", "Drinks", 120m)
    };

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

    public MenuItem Add(int restaurantId, string name, string category, decimal priceEtb)
    {
        lock (Gate)
        {
            var item = new MenuItem(Items.Max(i => i.Id) + 1, restaurantId, name, category, priceEtb);
            Items.Add(item);
            return item;
        }
    }
}
