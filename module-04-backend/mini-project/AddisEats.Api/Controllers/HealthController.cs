using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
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

    [Authorize]
    [HttpGet("secure")]
    public IActionResult GetSecure() => Ok(new { status = "authorized" });
}
