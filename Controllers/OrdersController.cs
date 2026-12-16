using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly IRestaurantService _restaurants;

    public OrdersController(IOrderService orders,
                            IRestaurantService restaurants)
    {
        _orders = orders;
        _restaurants = restaurants;
    }

    // GET /api/v1/orders/{id} -> 200, or 404 when it does not exist.
    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var found = _orders.GetById(id);
        if (found is null) return OrderNotFound(id);
        return found.ToDto();
    }

    // POST /api/v1/orders -> 201 with a Location header for the new order.
    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        // Bad input is a 4xx naming the problem, never a 500.
        if (_restaurants.GetById(req.RestaurantId) is null)
            return ProblemResults.Create(404, "RESTAURANT_NOT_FOUND",
                "Restaurant not found",
                $"We could not find restaurant {req.RestaurantId}.");
        if (req.Qty < 1)
            return ProblemResults.Create(422, "VALIDATION_FAILED",
                "Validation failed",
                "Qty must be 1 or greater.");

        var order = _orders.Place(req);
        return CreatedAtAction(nameof(GetOne),
                               new { id = order.Id },
                               order.ToDto());
    }

    // PATCH /api/v1/orders/{id}/status -> 200 with the updated order, or 404.
    [HttpPatch("{id:int}/status")]
    public ActionResult<OrderDto> UpdateStatus(
        int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var existing = _orders.GetById(id);
        if (existing is null) return OrderNotFound(id);
        if (existing.Status == OrderStatus.Delivered &&
            req.Status != OrderStatus.Delivered)
            return ProblemResults.Create(409, "ORDER_ALREADY_DELIVERED",
                "Order already delivered",
                "This order was already delivered.");
        if (existing.Status == OrderStatus.Cancelled &&
            req.Status != OrderStatus.Cancelled)
            return ProblemResults.Create(409, "ORDER_ALREADY_CANCELLED",
                "Order already cancelled",
                "This order was already cancelled.");

        var updated = _orders.UpdateStatus(id, req.Status)!;
        return updated.ToDto();
    }

    private static ObjectResult OrderNotFound(int id)
        => ProblemResults.Create(404, "ORDER_NOT_FOUND",
            "Order not found",
            $"We could not find order {id}.");
}
