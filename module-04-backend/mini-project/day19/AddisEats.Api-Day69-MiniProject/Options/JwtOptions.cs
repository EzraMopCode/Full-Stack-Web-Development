namespace AddisEats.Api.Options;

// Signing key lives in configuration, never a literal in source.
// The appsettings value is temporary until Day 63 secrets work.
public class JwtOptions
{
    public string Issuer { get; set; } = "addiseats-api";
    public string Audience { get; set; } = "addiseats-clients";
    public string SigningKey { get; set; } = "";
}
