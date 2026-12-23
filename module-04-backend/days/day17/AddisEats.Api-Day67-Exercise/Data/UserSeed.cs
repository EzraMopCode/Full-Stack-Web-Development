using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Data;

// Development seed users. Plain passwords appear here only to be
// hashed at startup; they are documented in the README as dev-only.
public static class UserSeed
{
    public static List<User> Build()
    {
        var hasher = new PasswordHasher<User>();
        User Make(int id, string name, string phone,
                  string role, string password,
                  int? restaurantId = null, bool verified = false, string? email = null)
        {
            var user = new User
            {
                Id = id, FullName = name, Phone = phone, Role = role,
                RestaurantId = restaurantId, IsVerified = verified, Email = email
            };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }

        return new List<User>
        {
            Make(1, "Almaz Bekele", "0911234567", "Customer", "almaz123", email: "almaz@example.com"),
            Make(2, "Yod Abyssinia", "0912345678", "Restaurant", "yod12345", restaurantId: 1, verified: true, email: "yod@example.com"),
            Make(3, "Dawit Tesfaye", "0711234567", "Courier", "dawit123")
        };
    }
}
