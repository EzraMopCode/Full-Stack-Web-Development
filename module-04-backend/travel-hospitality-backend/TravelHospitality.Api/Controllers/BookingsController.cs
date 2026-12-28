using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Models;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookings;
    private readonly Store _store;

    public BookingsController(BookingService bookings, Store store)
    {
        _bookings = bookings;
        _store = store;
    }

    private int UserId => int.Parse(
        User.FindFirst("sub")?.Value ??
        User.FindFirst(System.Security.Claims.ClaimTypes
            .NameIdentifier)?.Value ?? "0");

    [HttpPost("listings/{listingId:int}/bookings")]
    public IActionResult Create(int listingId,
                                [FromBody] BookingRequest req)
    {
        var (booking, error, status) =
            _bookings.Create(listingId, UserId, req);
        if (error is not null)
            return Problem(statusCode: status, title: error);
        return Created($"/api/v1/bookings/{booking!.Id}",
                       _bookings.ToDto(booking));
    }

    [HttpGet("bookings/mine")]
    public IActionResult Mine()
    {
        lock (_store.Gate)
            return Ok(_store.Bookings
                .Where(b => b.GuestId == UserId)
                .Select(_bookings.ToDto).ToList());
    }

    // Host sees bookings for own listings.
    [Authorize(Roles = "Host,Admin")]
    [HttpGet("bookings/host")]
    public IActionResult HostBookings()
    {
        lock (_store.Gate)
        {
            var own = _store.Listings
                .Where(l => l.HostId == UserId)
                .Select(l => l.Id).ToHashSet();
            return Ok(_store.Bookings
                .Where(b => own.Contains(b.ListingId) ||
                            User.IsInRole("Admin"))
                .Select(_bookings.ToDto).ToList());
        }
    }

    // Admin sees every booking.
    [Authorize(Roles = "Admin")]
    [HttpGet("bookings")]
    public IActionResult All()
    {
        lock (_store.Gate)
            return Ok(_store.Bookings
                .Select(_bookings.ToDto).ToList());
    }

    // One booking: guest, owning host, or admin only.
    [HttpGet("bookings/{id:int}")]
    public IActionResult Get(int id)
    {
        lock (_store.Gate)
        {
            var booking = _store.Bookings
                .FirstOrDefault(b => b.Id == id);
            if (booking is null)
                return Problem(statusCode: 404,
                               title: "Booking not found");
            var listing = _store.Listings.FirstOrDefault(
                l => l.Id == booking.ListingId);
            if (booking.GuestId != UserId &&
                listing?.HostId != UserId &&
                !User.IsInRole("Admin"))
                return Forbid();
            return Ok(_bookings.ToDto(booking));
        }
    }

    // Guest cancels own; host confirms/declines own listing's.
    [HttpPatch("bookings/{id:int}/status")]
    public IActionResult SetStatus(int id,
        [FromBody] StatusRequest req)
    {
        lock (_store.Gate)
        {
            var booking = _store.Bookings
                .FirstOrDefault(b => b.Id == id);
            if (booking is null)
                return Problem(statusCode: 404,
                               title: "Booking not found");
            var listing = _store.Listings
                .FirstOrDefault(l => l.Id == booking.ListingId);
            var isGuest = booking.GuestId == UserId;
            var isHost = listing?.HostId == UserId;
            if (!isGuest && !isHost && !User.IsInRole("Admin"))
                return Forbid();
            if (!Enum.TryParse<BookingStatus>(req.Status, true,
                    out var next))
                return Problem(statusCode: 422,
                               title: "STATUS_INVALID");
            if (next == BookingStatus.Confirmed && !isHost &&
                !User.IsInRole("Admin"))
                return Forbid();
            if (next == BookingStatus.Confirmed &&
                _store.Bookings.Any(b => b.Id != id &&
                    b.ListingId == booking.ListingId &&
                    b.Status == BookingStatus.Confirmed &&
                    booking.CheckIn < b.CheckOut &&
                    b.CheckIn < booking.CheckOut))
                return Problem(statusCode: 409,
                               title: "BOOKING_TIME_TAKEN");
            booking.Status = next;
            return Ok(_bookings.ToDto(booking));
        }
    }

    public record StatusRequest(string Status);
}
