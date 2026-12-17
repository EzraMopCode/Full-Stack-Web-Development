using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Menu")]
[Authorize]
[Route("api/v1/menu")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menu;
    private readonly MenuOptions _options;

    public MenuController(IMenuService menu, IOptions<MenuOptions> options)
    {
        _menu = menu;
        _options = options.Value;
    }

    // GET /api/v1/menu?category=Mains -> 200 with the list.
        [ProducesResponseType(typeof(PagedResult<MenuItemDto>), StatusCodes.Status200OK)]
    [AllowAnonymous]   // browse is public
    [HttpGet]
    public ActionResult<PagedResult<MenuItemDto>> GetAll(
        [FromQuery] string? category)
    {
        var all = _menu.GetAll(category);
        var page = all.Take(_options.DefaultPageSize)
                      .Select(m => m.ToDto()).ToList();
        return Ok(new PagedResult<MenuItemDto>(
            page, 1, _options.DefaultPageSize, all.Count));
    }

    // GET /api/v1/menu/1 -> 200, or 404 when there is no such item.
        [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [AllowAnonymous]   // browse is public
    [HttpGet("{id:int}")]
    public ActionResult<MenuItemDto> GetById(int id)
        => _menu.GetById(id) is { } found
            ? Ok(found.ToDto())
            : ProblemResults.Create(404, "MENU_ITEM_NOT_FOUND",
                "Menu item not found",
                $"We could not find menu item {id}.",
                HttpContext.TraceIdentifier);

    // POST /api/v1/menu -> 201 with Location; bad fields are the automatic 400.
        [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = "VerifiedRestaurant")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [HttpPost]
    public ActionResult<MenuItemDto> Create([FromBody] CreateMenuItemRequest request)
    {
        var result = _menu.Add(request.RestaurantId, request.Name,
                               request.Category, request.PriceEtb);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        var created = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
    }
}
