namespace AddisEats.OrderBook;

public class Order(int id, string customer, string area, IEnumerable<OrderLine> lines, DateTime? createdAt = null)
{
    public int Id { get; } = id;
    public string Customer { get; } = customer;
    public string Area { get; } = area;
    public IReadOnlyList<OrderLine> Lines { get; } = lines.ToList().AsReadOnly();
    public DateTime CreatedAt { get; } = createdAt ?? DateTime.UtcNow;

    public decimal Total => Lines.Sum(line => line.LineTotal);
}
