using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

// Development-only: proves the exception middleware answers a
// deliberate throw with a 500, a trace id and no stack trace.
[ApiController]
[Tags("Diagnostics")]
[Route("api/v1/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public DiagnosticsController(IWebHostEnvironment env) => _env = env;

        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [HttpGet("throw")]
    public IActionResult Throw()
    {
        if (!_env.IsDevelopment()) return NotFound();
        throw new InvalidOperationException(
            "Deliberate throw for Day 58 exercise 7.");
    }
}
