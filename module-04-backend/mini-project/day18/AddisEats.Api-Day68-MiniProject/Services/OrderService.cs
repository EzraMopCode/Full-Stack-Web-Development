using AddisEats.Api.Common;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Options;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    // Temporary in-memory store until the database module.
    // Static so every scoped OrderService sees the same orders.
    private static readonly List<Order> Orders = new()
    {
        new()
        {
            Id = 1, RestaurantId = 1, CustomerId = 1, CourierId = 3, Area = "Bole",
            Phone = "0911234567",
            Items = new() { new OrderLine(1, 2, 320m) },
            SubtotalEtb = 640m, DeliveryFeeEtb = 80m, TotalEtb = 720m
        }
    };

    private static readonly object Gate = new();

    private readonly ILogger<OrderService> _log;
    private readonly IRestaurantService _restaurants;
    private readonly IMenuService _menu;
    private readonly IClock _clock;
    private readonly DeliveryOptions _delivery;
    private readonly Notifications.IOrderEventRaiser _events;

    public OrderService(ILogger<OrderService> log,
                        IRestaurantService restaurants,
                        IMenuService menu, IClock clock,
                        IOptions<DeliveryOptions> delivery,
                        Notifications.IOrderEventRaiser events)
    {
        _log = log;
        _restaurants = restaurants;
        _menu = menu;
        _clock = clock;
        _delivery = delivery.Value;
        _events = events;
    }

    public Result<Order> Place(CreateOrderRequest req, int customerId)
    {
        // Template, not interpolation: names become queryable fields.
        // No phone number, no request body — see logging policy.
        _log.LogInformation(
            "Placing order for restaurant {RestaurantId} in {Area}",
            req.RestaurantId, req.Area);
        // Business rules: first failure stops, each with its code.
        var restaurant = _restaurants.GetById(req.RestaurantId);
        if (restaurant is null)
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND",
                "We could not find that restaurant.", 404);

        // Ethiopia is UTC+3 all year; compare in local time.
        var now = TimeOnly.FromDateTime(_clock.UtcNow.AddHours(3));
        if (!req.IsScheduled &&
            (now < restaurant.OpensAt || now >= restaurant.ClosesAt))
            return Result<Order>.Fail("RESTAURANT_CLOSED",
                "This restaurant is closed right now.", 409);

        var lines = new List<OrderLine>();
        foreach (var line in req.Items)
        {
            var item = _menu.GetById(line.MenuItemId);
            if (item is null)
                return Result<Order>.Fail("MENU_ITEM_NOT_FOUND",
                    "We could not find that menu item.", 404);
            if (item.RestaurantId != req.RestaurantId)
                return Result<Order>.Fail(
                    "MENU_ITEM_NOT_IN_RESTAURANT",
                    "That item is not on this restaurant's menu.", 422);
            lines.Add(new OrderLine(item.Id, line.Qty, item.PriceEtb));
        }

        lock (Gate)
        {
            var order = new Order
            {
                Id = Orders.Max(o => o.Id) + 1,
                RestaurantId = req.RestaurantId,
                CustomerId = customerId,
                Area = req.Area,
                Phone = req.Phone,
                Items = lines,
                ScheduledFor = req.IsScheduled ? req.ScheduledFor : null,
                // Money is computed here, from our menu prices.
                SubtotalEtb = lines.Sum(l => l.UnitPriceEtb * l.Qty)
            };
            order.DeliveryFeeEtb =
                order.SubtotalEtb >= _delivery.FreeAboveEtb
                    ? 0m : restaurant.DeliveryFeeEtb;
            order.TotalEtb = order.SubtotalEtb + order.DeliveryFeeEtb;
            Orders.Add(order);
            _log.LogInformation(
                "Order {OrderId} placed for {TotalEtb} ETB in {Area}",
                order.Id, order.TotalEtb, order.Area);
            _events.Raise(new Notifications.OrderPlaced(order));
            return Result<Order>.Ok(order);
        }
    }

    public Order? GetById(int id)
    {
        lock (Gate)
        {
            return Orders.FirstOrDefault(o => o.Id == id);
        }
    }

    public Result<Order> UpdateStatus(int id, OrderStatus status)
    {
        lock (Gate)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return Result<Order>.Fail("ORDER_NOT_FOUND",
                    $"We could not find order {id}.", 404);
            if (order.Status == OrderStatus.Delivered &&
                status != OrderStatus.Delivered)
                return Result<Order>.Fail("ORDER_ALREADY_DELIVERED",
                    "This order was already delivered.", 409);
            if (order.Status == OrderStatus.Cancelled &&
                status != OrderStatus.Cancelled)
                return Result<Order>.Fail("ORDER_ALREADY_CANCELLED",
                    "This order was already cancelled.", 409);
            order.Status = status;
            _events.Raise(new Notifications.OrderStatusChanged(order));
            return Result<Order>.Ok(order);
        }
    }

    public IEnumerable<string> ConfirmationNames()
    {
        lock (Gate)
            return Orders
                .Where(o => o.ConfirmationPhoto is not null)
                .Select(o => o.ConfirmationPhoto!).ToList();
    }
}
