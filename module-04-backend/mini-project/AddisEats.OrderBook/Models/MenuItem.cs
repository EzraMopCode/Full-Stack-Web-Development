namespace AddisEats.OrderBook;

public record MenuItem
{
    public int Id { get; init; }
    public string Name { get; init; }
    public string Category { get; init; }
    public decimal Price { get; init; }

    public MenuItem(int id, string name, string category, decimal price)
    {
        if (price <= 0m)
        {
            throw new ArgumentException("Menu item price must be greater than 0 ETB.", nameof(price));
        }

        Id = id;
        Name = name;
        Category = category;
        Price = price;
    }
}
