using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    // Temporary in-memory store until the database module.
    // It is static so every scoped MenuService sees the same menu;
    // the lock keeps parallel requests from corrupting the list.
    private static readonly List<MenuItem> Items = new()
    {
        new(1, "Doro Wat", "Mains", 320m),
        new(2, "Tibs", "Mains", 450m),
        new(3, "Shiro", "Mains", 180m),
        new(4, "Beyaynetu", "Mains", 250m),
        new(5, "Macchiato", "Drinks", 60m),
        new(6, "Avocado Juice", "Drinks", 120m)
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

    public MenuItem? GetById(int id)
    {
        lock (Gate)
        {
            return Items.FirstOrDefault(i => i.Id == id);
        }
    }

    public MenuItem Add(string name, string category, decimal priceEtb)
    {
        lock (Gate)
        {
            var item = new MenuItem(Items.Max(i => i.Id) + 1, name, category, priceEtb);
            Items.Add(item);
            return item;
        }
    }
}
