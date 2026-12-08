using AddisEats.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DeliveryController(IOptions<DeliveryOptions> options) : ControllerBase
{
    [HttpGet("options")]
    public IActionResult GetOptions()
    {
        return Ok(new
        {
            freeAboveEtb = options.Value.FreeAboveEtb,
            defaultFeeEtb = options.Value.DefaultFeeEtb
        });
    }
}
