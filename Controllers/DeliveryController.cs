using AddisEats.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Delivery")]
[Microsoft.AspNetCore.Authorization.AllowAnonymous]
[Route("api/v1/delivery")]
public class DeliveryController : ControllerBase
{
    private readonly DeliveryOptions _delivery;

    // IOptions<T> gives us the bound settings object.
    public DeliveryController(IOptions<DeliveryOptions> options)
        => _delivery = options.Value;

    // GET /api/v1/delivery -> 200 with both delivery values.
        [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        _delivery.FreeAboveEtb,
        _delivery.DefaultFeeEtb
    });
}
