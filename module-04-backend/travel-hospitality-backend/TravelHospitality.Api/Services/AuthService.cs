using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using TravelHospitality.Api.Models;

namespace TravelHospitality.Api.Services;

public class AuthService
{
    private readonly Store _store;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(Store store, IConfiguration config)
    {
        _store = store;
        _config = config;
    }

    public (User? user, string? error) Register(
        RegisterRequest req)
    {
        lock (_store.Gate)
        {
            if (_store.Users.Any(u => u.Phone == req.Phone))
                return (null, "PHONE_TAKEN");
            var user = new User
            {
                Id = _store.Users.Max(u => u.Id) + 1,
                FullName = req.FullName,
                Phone = req.Phone,
                Role = "Guest"
            };
            user.PasswordHash =
                _hasher.HashPassword(user, req.Password);
            _store.Users.Add(user);
            return (user, null);
        }
    }

    public bool ChangePassword(int userId, string current,
                               string next)
    {
        lock (_store.Gate)
        {
            var user = _store.Users.FirstOrDefault(
                u => u.Id == userId);
            if (user is null || _hasher.VerifyHashedPassword(
                    user, user.PasswordHash, current)
                == PasswordVerificationResult.Failed)
                return false;
            user.PasswordHash = _hasher.HashPassword(user, next);
            return true;
        }
    }

    public string? Login(LoginRequest req)
    {
        User? user;
        lock (_store.Gate)
            user = _store.Users.FirstOrDefault(
                u => u.Phone == req.Phone);
        // Generic failure: never reveal if the phone exists.
        if (user is null || _hasher.VerifyHashedPassword(
                user, user.PasswordHash, req.Password)
            == PasswordVerificationResult.Failed)
            return null;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                      user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8
            .GetBytes(_config["Jwt:SigningKey"]!));
        var token = new JwtSecurityToken(
            _config["Jwt:Issuer"], _config["Jwt:Audience"],
            claims, expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
