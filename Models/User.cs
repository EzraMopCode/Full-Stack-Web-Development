namespace AddisEats.Api.Models;

// PasswordHash only — a plain password is never stored anywhere.
public class User
{
    public int Id { get; init; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";   // Ethiopian mobile
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
    public int? RestaurantId { get; set; }   // for Restaurant users
    public bool IsVerified { get; set; }
}
