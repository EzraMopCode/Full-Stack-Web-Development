using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController(IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            utcTime = DateTime.UtcNow,
            environment = environment.EnvironmentName
        });
    }
}
