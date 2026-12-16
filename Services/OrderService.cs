using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    // Temporary in-memory store until the database module.
    // Static so every scoped OrderService sees the same orders.
    private static readonly List<Order> Orders = new()
    {
        new() { Id = 1, RestaurantId = 1, Area = "Bole", Qty = 2 }
    };

    private static readonly object Gate = new();

    public Order Place(CreateOrderRequest req)
    {
        lock (Gate)
        {
            var order = new Order
            {
                Id = Orders.Max(o => o.Id) + 1,
                RestaurantId = req.RestaurantId,
                Area = req.Area,
                Qty = req.Qty
            };
            Orders.Add(order);
            return order;
        }
    }

    public Order? GetById(int id)
    {
        lock (Gate)
        {
            return Orders.FirstOrDefault(o => o.Id == id);
        }
    }

    // Null means "no such order"; the controller turns it into 404.
    public Order? UpdateStatus(int id, OrderStatus status)
    {
        lock (Gate)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            if (order is null) return null;
            order.Status = status;
            return order;
        }
    }
}
