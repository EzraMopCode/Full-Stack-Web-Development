using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Health")]
[Microsoft.AspNetCore.Authorization.AllowAnonymous]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly AddisEats.Api.Services.IClock _clock;

    // The framework gives us the environment; we never use "new" here.
    public HealthController(
        IWebHostEnvironment environment,
        AddisEats.Api.Services.IClock clock)
    {
        _environment = environment;
        _clock = clock;
    }

    // GET /api/v1/health -> 200 with UTC time and environment name.
        [ProducesResponseType(StatusCodes.Status200OK)]
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        UtcNow = _clock.UtcNow,
        Environment = _environment.EnvironmentName
    });
}
