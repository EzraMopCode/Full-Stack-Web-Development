namespace AddisEats.Api.Models;

// One line of an order: which item, how many, price at order time.
public record OrderLine(int MenuItemId, int Qty, decimal UnitPriceEtb);

// The entity: what we store. Totals are computed on the server.
public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; set; }
    public int CustomerId { get; set; }
    public int? CourierId { get; set; }   // assigned courier
    public string Area { get; set; } = "";
    public string Phone { get; set; } = "";
    public List<OrderLine> Items { get; set; } = new();
    public decimal SubtotalEtb { get; set; }
    public decimal DeliveryFeeEtb { get; set; }
    public decimal TotalEtb { get; set; }
    public DateTime? ScheduledFor { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public DateTime PlacedOnUtc { get; set; } = DateTime.UtcNow;
    public string? ConfirmationPhoto { get; set; }
    public string? ConfirmationOriginalName { get; set; }
}
