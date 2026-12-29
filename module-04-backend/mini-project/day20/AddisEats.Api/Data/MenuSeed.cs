using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

// Six menu items for every restaurant: 12 x 6 = 72 items.
// Prices move a little per restaurant so the data is not identical.
public static class MenuSeed
{
    private static readonly (string Name, string Category, decimal PriceEtb)[] Dishes =
    {
        ("Doro Wat", "Mains", 320m),
        ("Tibs", "Mains", 450m),
        ("Shiro", "Mains", 180m),
        ("Beyaynetu", "Mains", 250m),
        ("Macchiato", "Drinks", 60m),
        ("Avocado Juice", "Drinks", 120m)
    };

    public static List<MenuItem> Build()
    {
        var items = new List<MenuItem>();
        var id = 1;
        for (var restaurantId = 1; restaurantId <= 12; restaurantId++)
        {
            foreach (var dish in Dishes)
            {
                var price = dish.PriceEtb + (restaurantId - 1) * 10m;
                items.Add(new MenuItem(id++, restaurantId, dish.Name, dish.Category, price));
            }
        }
        return items;
    }
}
