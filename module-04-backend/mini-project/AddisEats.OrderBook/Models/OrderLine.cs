namespace AddisEats.OrderBook;

public record OrderLine
{
    public MenuItem Item { get; init; }
    public int Quantity { get; init; }
    public decimal LineTotal => Item.Price * Quantity;

    public OrderLine(MenuItem item, int quantity)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (quantity <= 0)
        {
            throw new ArgumentException("Order line quantity must be greater than 0.", nameof(quantity));
        }

        Item = item;
        Quantity = quantity;
    }
}
