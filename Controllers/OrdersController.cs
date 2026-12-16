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
        if (found is null) return NotFound();
        return found.ToDto();
    }

    // POST /api/v1/orders -> 201 with a Location header for the new order.
    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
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
        var updated = _orders.UpdateStatus(id, req.Status);
        if (updated is null) return NotFound();
        return updated.ToDto();
    }
}
