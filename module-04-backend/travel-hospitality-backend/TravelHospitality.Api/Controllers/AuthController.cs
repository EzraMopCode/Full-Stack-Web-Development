using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Models;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;

    [AllowAnonymous]
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        var (user, error) = _auth.Register(req);
        if (error is not null)
            return Problem(statusCode: 409, title: error);
        return Created($"/api/v1/users/{user!.Id}",
            new { user.Id, user.FullName, user.Role });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        var token = _auth.Login(req);
        return token is null
            ? Problem(statusCode: 401,
                      title: "Invalid phone or password")
            : Ok(new TokenResponse(token, 900));
    }

    [Authorize]
    [HttpPost("change-password")]
    public IActionResult ChangePassword(
        [FromBody] ChangePasswordRequest req)
    {
        var id = int.Parse(User.FindFirst("sub")?.Value ??
            User.FindFirst(System.Security.Claims.ClaimTypes
                .NameIdentifier)?.Value ?? "0");
        return _auth.ChangePassword(id, req.CurrentPassword,
                                    req.NewPassword)
            ? Ok(new { changed = true })
            : Problem(statusCode: 401,
                      title: "Current password is wrong");
    }

    // Current user from the JWT claims.
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirst("sub")?.Value ??
             User.FindFirst(System.Security.Claims.ClaimTypes
                 .NameIdentifier)?.Value,
        name = User.Identity?.Name,
        role = User.FindFirst(System.Security.Claims.ClaimTypes
            .Role)?.Value
    });
}
