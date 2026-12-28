using System.ComponentModel.DataAnnotations;

namespace TravelHospitality.Api.Models;

public record ListingDto(int Id, string Title, string City,
    string Area, string Description, decimal PricePerNightEtb,
    int MaxGuests, double? AverageRating, int ReviewCount);

public class ListingRequest
{
    [Required, StringLength(120)]
    public string Title { get; set; } = "";
    [Required, StringLength(60)]
    public string City { get; set; } = "";
    [StringLength(60)]
    public string Area { get; set; } = "";
    [StringLength(1000)]
    public string Description { get; set; } = "";
    [Range(1, 1000000)]
    public decimal PricePerNightEtb { get; set; }
    [Range(1, 50)]
    public int MaxGuests { get; set; } = 2;
}

public class RegisterRequest
{
    [Required, StringLength(80)]
    public string FullName { get; set; } = "";
    [Required]
    [RegularExpression(@"^(?:\+251|0)(?:9|7)\d{8}$",
        ErrorMessage = "Enter an Ethiopian mobile number.")]
    public string Phone { get; set; } = "";
    [Required, MinLength(8)]
    public string Password { get; set; } = "";
    // Role is never taken from the body: registering as Host
    // is a separate, approved step later.
}

public class LoginRequest
{
    [Required]
    [RegularExpression(@"^(?:\+251|0)(?:9|7)\d{8}$",
        ErrorMessage = "Enter an Ethiopian mobile number.")]
    public string Phone { get; set; } = "";
    [Required, StringLength(100)]
    public string Password { get; set; } = "";
}

public record TokenResponse(string AccessToken,
                            int ExpiresInSeconds);

public class BookingRequest
{
    [Required] public DateOnly CheckIn { get; set; }
    [Required] public DateOnly CheckOut { get; set; }
    [Range(1, 50)] public int Guests { get; set; } = 1;
}

public record BookingDto(int Id, int ListingId, DateOnly CheckIn,
    DateOnly CheckOut, int Guests, decimal TotalEtb, string Status);

public class ReviewRequest
{
    [Range(1, 5)] public int Rating { get; set; }
    [Required, StringLength(500)]
    public string Text { get; set; } = "";
}

public class ChangePasswordRequest
{
    [Required] public string CurrentPassword { get; set; } = "";
    [Required, MinLength(8), StringLength(100)]
    public string NewPassword { get; set; } = "";
}
