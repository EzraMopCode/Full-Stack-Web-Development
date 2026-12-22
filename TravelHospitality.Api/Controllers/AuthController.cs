using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Models;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        var (user, error) = _auth.Register(req);
        if (error is not null)
            return Problem(statusCode: 409, title: error);
        return Created($"/api/v1/users/{user!.Id}",
            new { user.Id, user.FullName, user.Role });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        var token = _auth.Login(req);
        return token is null
            ? Problem(statusCode: 401,
                      title: "Invalid phone or password")
            : Ok(new TokenResponse(token, 900));
    }
}
