using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    // The framework gives us the environment; we never use "new" here.
    public HealthController(IWebHostEnvironment environment)
        => _environment = environment;

    // GET /api/v1/health -> 200 with UTC time and environment name.
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        UtcNow = DateTime.UtcNow,
        Environment = _environment.EnvironmentName
    });
}
