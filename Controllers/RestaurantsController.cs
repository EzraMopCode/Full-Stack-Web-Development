using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Restaurants")]
[Authorize]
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

    // GET /api/v1/restaurants?area=Bole&maxFeeEtb=80&page=1&limit=5
    // The controller binds the query object and passes it unchanged.
        [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [AllowAnonymous]   // browse is public
    [HttpGet]
    public ActionResult<PagedResult<RestaurantDto>> GetAll(
        [FromQuery] RestaurantQuery q)
    {
        var results = _service.Search(q)
                              .Select(r => r.ToDto()).ToList();
        return Ok(new PagedResult<RestaurantDto>(
            results, q.Page, q.Limit, _service.CountAll(q)));
    }

    // GET /api/v1/restaurants/{id} -> 200, or 404 when it does not exist.
        [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [AllowAnonymous]   // browse is public
    [HttpGet("{id:int}")]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var found = _service.GetById(id);
        if (found is null) return RestaurantNotFound(id, HttpContext.TraceIdentifier);
        return found.ToDto();                   // implicit 200, DTO only
    }

    // GET /api/v1/restaurants/by-slug/yod-abyssinia
    // A distinct literal path, so it can never collide with {id:int}.
        [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [AllowAnonymous]   // browse is public
    [HttpGet("by-slug/{slug}")]
    public ActionResult<RestaurantDto> GetBySlug(string slug)
    {
        var found = _service.GetBySlug(slug);
        if (found is null) return RestaurantNotFound(slug, HttpContext.TraceIdentifier);
        return Ok(found.ToDto());
    }

    // GET /api/v1/restaurants/{id}/menu?category=Mains
    // No such restaurant -> 404. Restaurant with no items -> 200 [].
        [ProducesResponseType(typeof(PagedResult<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [AllowAnonymous]   // browse is public
    [HttpGet("{id:int}/menu")]
    public ActionResult<PagedResult<MenuItemDto>> GetMenu(
        int id, [FromQuery] string? category)
    {
        if (_service.GetById(id) is null) return RestaurantNotFound(id, HttpContext.TraceIdentifier);
        var items = _menu.ForRestaurant(id, category)
                         .Select(m => m.ToDto()).ToList();
        return Ok(new PagedResult<MenuItemDto>(items, 1, items.Count, items.Count));
    }

    private static ObjectResult RestaurantNotFound(object id, string traceId)
        => ProblemResults.Create(404, "RESTAURANT_NOT_FOUND",
            "Restaurant not found",
            $"We could not find restaurant {id}.", traceId);
}
