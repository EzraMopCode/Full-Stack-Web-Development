using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

/// <summary>Register with an Ethiopian mobile number.</summary>
public class RegisterRequest
{
    /// <summary>Your full name.</summary>
    /// <example>Almaz Bekele</example>
    [Required(ErrorMessage = "A name is required.")]
    [StringLength(80, MinimumLength = 2,
        ErrorMessage = "The name is too short.")]
    public string FullName { get; set; } = "";

    /// <summary>Ethiopian mobile number, used to log in.</summary>
    /// <example>0911234567</example>
    [Required(ErrorMessage = "A phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    /// <summary>At least 8 characters. Never stored or returned.</summary>
    /// <example>almaz123</example>
    [Required(ErrorMessage = "A password is required.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = "";
}

/// <summary>Log in with phone and password.</summary>
public class LoginRequest
{
    /// <example>0911234567</example>
    [Required(ErrorMessage = "A phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    /// <example>almaz123</example>
    [Required(ErrorMessage = "A password is required.")]
    public string Password { get; set; } = "";
}

/// <summary>Exchange a refresh token for a new pair.</summary>
public class RefreshRequest
{
    [Required(ErrorMessage = "A refresh token is required.")]
    public string RefreshToken { get; set; } = "";
}

/// <summary>What clients see of a user: no password, no hash.</summary>
public record UserDto(int Id, string FullName, string Phone, string Role);

/// <summary>Access token (15 minutes) and refresh token (14 days).</summary>
public record TokenResponse(string AccessToken, string RefreshToken,
                            int ExpiresInSeconds);
