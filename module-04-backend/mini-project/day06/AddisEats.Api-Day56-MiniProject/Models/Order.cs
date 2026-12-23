namespace AddisEats.Api.Models;

// The entity: what we store.
public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; set; }
    public string Area { get; set; } = "";
    public int Qty { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
}
