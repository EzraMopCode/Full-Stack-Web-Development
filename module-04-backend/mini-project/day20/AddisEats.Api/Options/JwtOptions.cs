using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Options;

// Signing key from user secrets / environment, never source.
public class JwtOptions
{
    [Required] public string Issuer { get; set; } = "addiseats-api";
    [Required] public string Audience { get; set; } = "addiseats-clients";
    [Required, MinLength(32)]
    public string SigningKey { get; set; } = "";
}
