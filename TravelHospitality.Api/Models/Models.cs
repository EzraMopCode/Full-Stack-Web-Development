namespace TravelHospitality.Api.Models;

public class User
{
    public int Id { get; init; }
    public string FullName { get; init; } = "";
    public string Phone { get; init; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; init; } = "Guest"; // Guest|Host|Admin
}

public class Listing
{
    public int Id { get; init; }
    public int HostId { get; init; }
    public string Title { get; set; } = "";
    public string City { get; set; } = "";
    public string Area { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal PricePerNightEtb { get; set; }
    public int MaxGuests { get; set; }
    public string? PhotoStoredName { get; set; }
}

public enum BookingStatus
{ Requested, Confirmed, Completed, Declined, Cancelled }

public class Booking
{
    public int Id { get; init; }
    public int ListingId { get; init; }
    public int GuestId { get; init; }
    public DateOnly CheckIn { get; init; }
    public DateOnly CheckOut { get; init; }
    public int Guests { get; init; }
    public decimal TotalEtb { get; init; }
    public BookingStatus Status { get; set; } =
        BookingStatus.Requested;
}

public class Review
{
    public int Id { get; init; }
    public int ListingId { get; init; }
    public int GuestId { get; init; }
    public int Rating { get; init; }          // 1..5
    public string Text { get; init; } = "";
}

public class Favorite
{
    public int UserId { get; init; }
    public int ListingId { get; init; }
}
