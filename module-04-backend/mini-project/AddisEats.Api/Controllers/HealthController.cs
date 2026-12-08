using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController(IWebHostEnvironment environment, IClock clock) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            utcTime = clock.UtcNow,
            environment = environment.EnvironmentName
        });
    }
}
