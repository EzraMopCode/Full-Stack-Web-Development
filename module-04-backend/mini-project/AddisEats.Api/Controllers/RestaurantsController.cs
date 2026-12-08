using AddisEats.Api.DTOs;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RestaurantDto>), StatusCodes.Status200OK)]
    public IActionResult GetAll(
        [FromQuery] string? area = null,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10)
    {
        IReadOnlyList<RestaurantDto> results = restaurantService.Search(area, page, limit);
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
}
