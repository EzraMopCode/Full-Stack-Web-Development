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

    public OrdersController(IOrderService orders) => _orders = orders;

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
        // The service decides; the controller only translates.
        var result = _orders.Place(req);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        var order = result.Value!;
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
