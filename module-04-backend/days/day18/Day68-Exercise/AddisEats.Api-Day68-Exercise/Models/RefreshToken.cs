namespace AddisEats.Api.Models;

// Opaque random string, stored so it can be revoked. Rotation:
// each use issues a new one and sets ReplacedBy on the old.
public class RefreshToken
{
    public string Token { get; init; } = "";
    public int UserId { get; init; }
    public DateTime ExpiresUtc { get; init; }
    public DateTime? RevokedUtc { get; set; }
    public string? ReplacedBy { get; set; }
    public bool IsActive =>
        RevokedUtc is null && DateTime.UtcNow < ExpiresUtc;
}
