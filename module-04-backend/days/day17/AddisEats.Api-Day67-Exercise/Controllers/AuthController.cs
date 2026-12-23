using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

// A verb path, deliberately: login is not a resource (Day 57).
[ApiController]
[Tags("Auth")]
[Microsoft.AspNetCore.Authorization.AllowAnonymous]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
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

    /// <summary>Logs in and returns an access + refresh pair.</summary>
    /// <response code="200">Access token for 15 minutes, refresh
    /// token for 14 days.</response>
    /// <response code="401">Invalid phone or password.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> Login(
        [FromBody] LoginRequest req)
    {
        var result = _auth.Login(req);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        return result.Value!;
    }

    /// <summary>Rotates a refresh token into a new pair.</summary>
    /// <response code="200">New access + refresh; the old refresh
    /// token is now dead.</response>
    /// <response code="401">Unknown, expired or reused refresh
    /// token. Reuse revokes every session for the user.</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> Refresh(
        [FromBody] RefreshRequest req)
    {
        var result = _auth.Refresh(req.RefreshToken);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        return result.Value!;
    }

    /// <summary>Logs out by revoking the refresh token.</summary>
    /// <response code="204">Logged out. The access token stays
    /// valid until it expires, at most 15 minutes.</response>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Logout([FromBody] RefreshRequest req)
    {
        _auth.Logout(req.RefreshToken);
        return NoContent();   // genuinely empty body
    }
}
