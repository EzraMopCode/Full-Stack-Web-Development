using AddisEats.Api.Models;
using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MenuController(IMenuService menuService, IOptions<MenuOptions> menuOptions) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MenuItemDto>), StatusCodes.Status200OK)]
    public IActionResult GetAll([FromQuery] string? category, [FromQuery] int page = 1, [FromQuery] int? pageSize = null)
    {
        int effectivePageSize = pageSize ?? menuOptions.Value.DefaultPageSize;
        IReadOnlyList<MenuItemDto> items = menuService.GetAll(category, page, effectivePageSize);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        MenuItemDto? item = menuService.GetById(id);
        return item is null ? NotFound(new { error = $"Menu item {id} was not found." }) : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] CreateMenuItemRequest request)
    {
        try
        {
            MenuItemDto created = menuService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
