using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;

    // Injected by the framework; we never use "new" here.
    public RestaurantsController(IRestaurantService service)
        => _service = service;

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
}
