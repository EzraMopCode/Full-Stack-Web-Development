using System.Security.Cryptography;
using AddisEats.Api.Common;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services;

public class AuthService : IAuthService
{
    // Temporary in-memory stores until the database module.
    private static readonly List<User> Users =
        AddisEats.Api.Data.UserSeed.Build();
    private static readonly List<RefreshToken> RefreshTokens = new();
    private static readonly object Gate = new();

    private readonly PasswordHasher<User> _hasher = new();
    private readonly TokenService _tokens;
    private readonly ILogger<AuthService> _log;

    public AuthService(TokenService tokens, ILogger<AuthService> log)
    {
        _tokens = tokens;
        _log = log;
    }

    public Result<User> Register(RegisterRequest req)
    {
        lock (Gate)
        {
            if (Users.Any(u => u.Phone == req.Phone))
                return Result<User>.Fail("PHONE_TAKEN",
                    "That phone number is already registered.", 409);
            var user = new User
            {
                Id = Users.Max(u => u.Id) + 1,
                FullName = req.FullName,
                Phone = req.Phone,
                Role = "Customer"
            };
            user.PasswordHash =
                _hasher.HashPassword(user, req.Password);
            Users.Add(user);
            _log.LogInformation("User {UserId} registered", user.Id);
            return Result<User>.Ok(user);
        }
    }

    public Result<TokenResponse> Login(LoginRequest req)
    {
        lock (Gate)
        {
            var user = Users.FirstOrDefault(u => u.Phone == req.Phone);
            // Say nothing useful: never reveal whether the phone
            // exists, only that the pair did not match.
            if (user is null ||
                _hasher.VerifyHashedPassword(
                    user, user.PasswordHash, req.Password)
                    == PasswordVerificationResult.Failed)
                return Result<TokenResponse>.Fail("UNAUTHORIZED",
                    "Invalid phone or password.", 401);
            _log.LogInformation("User {UserId} logged in", user.Id);
            return Result<TokenResponse>.Ok(IssuePair(user));
        }
    }

    // Caller must hold Gate. Access 15 minutes, refresh 14 days.
    private TokenResponse IssuePair(User user)
    {
        var refresh = new RefreshToken
        {
            Token = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),
            UserId = user.Id,
            ExpiresUtc = DateTime.UtcNow.AddDays(14)
        };
        RefreshTokens.Add(refresh);
        return new TokenResponse(
            _tokens.IssueAccessToken(user), refresh.Token, 900);
    }

    public Result<TokenResponse> Refresh(string refreshToken)
        => Result<TokenResponse>.Fail("UNAUTHORIZED",
            "Invalid phone or password.", 401);

    public void Logout(string refreshToken) { }
}
