using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PaymentsController(IPaymentProvider paymentProvider) : ControllerBase
{
    [HttpGet("provider")]
    public IActionResult GetActiveProvider([FromQuery] decimal amountEtb = 500m)
    {
        return Ok(new
        {
            provider = paymentProvider.ProviderName,
            receipt = paymentProvider.Charge(amountEtb)
        });
    }
}
