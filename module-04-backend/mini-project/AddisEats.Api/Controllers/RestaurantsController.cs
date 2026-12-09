using AddisEats.Api.DTOs;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<RestaurantDto>), StatusCodes.Status200OK)]
    public ActionResult<PagedResponse<RestaurantDto>> GetAll([FromQuery] RestaurantQuery query)
    {
        PagedResponse<RestaurantDto> results = restaurantService.Search(query);
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        RestaurantDto? restaurant = restaurantService.GetById(id);
        return restaurant is null
            ? NotFound(new { error = $"Restaurant {id} was not found." })
            : Ok(restaurant);
    }

    [HttpGet("{id:int}/menu")]
    [ProducesResponseType(typeof(IReadOnlyList<Models.MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetMenu(int id)
    {
        IReadOnlyList<Models.MenuItemDto>? menu = restaurantService.GetMenuByRestaurantId(id);

        // 404 means the parent restaurant resource does not exist; 200 [] means the restaurant exists and simply has zero menu items.
        return menu is null
            ? NotFound(new { error = $"Restaurant {id} was not found." })
            : Ok(menu);
    }
}
