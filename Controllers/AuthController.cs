using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

// A verb path, deliberately: login is not a resource (Day 57).
[ApiController]
[Tags("Auth")]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    /// <summary>Registers a customer account.</summary>
    /// <response code="201">Registered. No password or hash is
    /// ever returned.</response>
    /// <response code="409">That phone number is taken.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public ActionResult<UserDto> Register(
        [FromBody] RegisterRequest req)
    {
        var result = _auth.Register(req);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        var u = result.Value!;
        return Created($"/api/v1/auth/users/{u.Id}",
            new UserDto(u.Id, u.FullName, u.Phone, u.Role));
    }
}
