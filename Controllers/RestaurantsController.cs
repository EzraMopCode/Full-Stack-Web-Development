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
}
