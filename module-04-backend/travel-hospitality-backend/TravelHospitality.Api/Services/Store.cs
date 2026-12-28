using Microsoft.AspNetCore.Identity;
using TravelHospitality.Api.Models;

namespace TravelHospitality.Api.Services;

// In-memory store, locked. Database replaces this later
// without changing controllers.
public class Store
{
    public readonly object Gate = new();
    public List<User> Users = new();
    public List<Listing> Listings = new();
    public List<Booking> Bookings = new();
    public List<Review> Reviews = new();
    public List<Favorite> Favorites = new();

    public Store()
    {
        var hasher = new PasswordHasher<User>();
        User Seed(int id, string name, string phone,
                  string password, string role)
        {
            var u = new User { Id = id, FullName = name,
                               Phone = phone, Role = role };
            u.PasswordHash = hasher.HashPassword(u, password);
            return u;
        }
        // Development seed logins only.
        Users.Add(Seed(1, "Almaz Bekele", "0911234567",
                       "almaz123", "Guest"));
        Users.Add(Seed(2, "Sheraton Host", "0912345678",
                       "host12345", "Host"));
        Listings.AddRange(new[]
        {
            new Listing { Id = 1, HostId = 2,
                Title = "Sheraton Addis", City = "Addis Ababa",
                Area = "Kazanchis", PricePerNightEtb = 8500,
                MaxGuests = 2,
                Description = "Luxury hotel near ECA." },
            new Listing { Id = 2, HostId = 2,
                Title = "Kuriftu Resort", City = "Bishoftu",
                Area = "Lake", PricePerNightEtb = 6200,
                MaxGuests = 4,
                Description = "Lakeside resort rooms." },
            new Listing { Id = 3, HostId = 2,
                Title = "Haile Resort", City = "Hawassa",
                Area = "Lakefront", PricePerNightEtb = 4800,
                MaxGuests = 3,
                Description = "Rooms by Lake Hawassa." },
            new Listing { Id = 4, HostId = 2,
                Title = "Bole Guest House", City = "Addis Ababa",
                Area = "Bole", PricePerNightEtb = 1800,
                MaxGuests = 2,
                Description = "Quiet rooms near the airport." },
        });
    }
}
