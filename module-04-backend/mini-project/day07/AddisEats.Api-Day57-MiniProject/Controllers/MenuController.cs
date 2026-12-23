using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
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
    [HttpGet("{id:int}")]
    public ActionResult<MenuItemDto> GetById(int id)
        => _menu.GetById(id) is { } found
            ? Ok(found.ToDto())
            : ProblemResults.Create(404, "MENU_ITEM_NOT_FOUND",
                "Menu item not found",
                $"We could not find menu item {id}.");

    // POST /api/v1/menu -> 201 with Location, or 400 for a bad price.
    [HttpPost]
    public ActionResult<MenuItemDto> Create([FromBody] CreateMenuItemRequest request)
    {
        if (request.PriceEtb <= 0m)
            return ProblemResults.Create(422, "AMOUNT_INVALID",
                "Amount invalid",
                "The amount must be greater than zero.");

        var created = _menu.Add(request.RestaurantId, request.Name, request.Category, request.PriceEtb);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
    }
}
