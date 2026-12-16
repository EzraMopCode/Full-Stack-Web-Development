using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;
    private readonly IMenuService _menu;

    // Injected by the framework; we never use "new" here.
    public RestaurantsController(IRestaurantService service, IMenuService menu)
    {
        _service = service;
        _menu = menu;
    }

    // GET /api/v1/restaurants?area=Bole&page=1&limit=5
    // The controller binds, delegates, maps to DTOs and returns.
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? area,
        [FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        var results = _service.Search(area, page, limit)
                              .Select(r => r.ToDto()).ToList();
        return Ok(new { data = results, page, pageSize = limit });
    }

    // GET /api/v1/restaurants/{id} -> 200, or 404 when it does not exist.
    [HttpGet("{id:int}")]
    public IActionResult GetOne(int id)
    {
        var found = _service.GetById(id);
        if (found is null) return NotFound();   // 404
        return Ok(found.ToDto());               // 200, DTO only
    }

    // GET /api/v1/restaurants/{id}/menu?category=Mains
    // No such restaurant -> 404. Restaurant with no items -> 200 [].
    [HttpGet("{id:int}/menu")]
    public IActionResult GetMenu(int id, [FromQuery] string? category)
    {
        if (_service.GetById(id) is null) return NotFound();
        var items = _menu.ForRestaurant(id, category)
                         .Select(m => m.ToDto()).ToList();
        return Ok(items);
    }
}
