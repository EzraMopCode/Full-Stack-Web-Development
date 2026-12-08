namespace AddisEats.OrderBook;

public class OrderBook
{
    private readonly List<Order> _orders = [];

    public IReadOnlyList<Order> Orders => _orders.AsReadOnly();

    public void AddOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        _orders.Add(order);
    }

    public IReadOnlyList<Order> GetOrdersByArea(string area) =>
        _orders
            .Where(o => o.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(o => o.Total)
            .ToList();

    public decimal GetTotalRevenue() =>
        _orders.Sum(o => o.Total);

    public string? GetBusiestCategory() =>
        _orders
            .SelectMany(o => o.Lines)
            .GroupBy(line => line.Item.Category, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(group => group.Sum(line => line.Quantity))
            .Select(group => group.Key)
            .FirstOrDefault();

    public IReadOnlyList<Order> GetPage(int pageNumber, int pageSize = 5)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException("Page number must be at least 1.", nameof(pageNumber));
        }

        if (pageSize < 1)
        {
            throw new ArgumentException("Page size must be at least 1.", nameof(pageSize));
        }

        return _orders
            .OrderBy(o => o.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }
}
