using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private static readonly List<MenuItemDto> Items =
    [
        new(1, "Doro Wat", "Traditional", 480.00m),
        new(2, "Kitfo", "Traditional", 550.00m),
        new(3, "Shiro Tegamino", "Vegan", 260.00m),
        new(4, "Special Tibs", "Grill", 520.00m),
        new(5, "Macchiato", "Beverage", 65.00m)
    ];

    private static int _nextId = 6;
    private static readonly object SyncLock = new();

    public IReadOnlyList<MenuItemDto> GetAll(string? category, int page, int pageSize)
    {
        lock (SyncLock)
        {
            IEnumerable<MenuItemDto> query = Items;

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(item =>
                    item.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            int safePage = Math.Max(1, page);
            int safePageSize = Math.Max(1, pageSize);

            return query
                .OrderBy(item => item.Id)
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToList();
        }
    }

    public MenuItemDto? GetById(int id)
    {
        lock (SyncLock)
        {
            return Items.FirstOrDefault(item => item.Id == id);
        }
    }

    public MenuItemDto Create(CreateMenuItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Menu item name is required.", nameof(request.Name));
        }

        if (string.IsNullOrWhiteSpace(request.Category))
        {
            throw new ArgumentException("Menu item category is required.", nameof(request.Category));
        }

        if (request.PriceEtb <= 0m)
        {
            throw new ArgumentException("Price in ETB must be greater than 0.", nameof(request.PriceEtb));
        }

        lock (SyncLock)
        {
            var created = new MenuItemDto(
                _nextId++,
                request.Name.Trim(),
                request.Category.Trim(),
                request.PriceEtb);

            Items.Add(created);
            return created;
        }
    }
}
