namespace AddisEats.Api.Models;

// The life of an order, in order.
public enum OrderStatus
{
    Placed,
    Preparing,
    OnTheWay,
    Delivered,
    Cancelled
}
