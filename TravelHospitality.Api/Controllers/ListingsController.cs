using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Models;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[Route("api/v1/listings")]
public class ListingsController : ControllerBase
{
    private readonly ListingService _listings;
    private readonly Store _store;

    public ListingsController(ListingService listings, Store store)
    {
        _listings = listings;
        _store = store;
    }

    // Public browse: feeds hotel-listing.html.
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Search([FromQuery] string? city,
        [FromQuery] decimal? maxPrice, [FromQuery] int? guests,
        [FromQuery] int page = 1, [FromQuery] int limit = 20,
        [FromQuery] string? sort = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] string? area = null,
        [FromQuery] string? q = null) =>
        Ok(_listings.Search(city, maxPrice, guests, page, limit,
                            minPrice: minPrice, area: area,
                            search: q, sort: sort));

    // Distinct cities for the search dropdown.
    [AllowAnonymous]
    [HttpGet("cities")]
    public IActionResult Cities()
    {
        lock (_store.Gate)
            return Ok(_store.Listings.Select(l => l.City)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c).ToList());
    }

    // Public details: feeds property-details.html.
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var listing = _listings.GetById(id);
        return listing is null
            ? Problem(statusCode: 404, title: "Listing not found")
            : Ok(_listings.ToDto(listing));
    }

    // Price estimate before booking.
    [AllowAnonymous]
    [HttpGet("{id:int}/estimate")]
    public IActionResult Estimate(int id,
        [FromQuery] DateOnly checkIn,
        [FromQuery] DateOnly checkOut)
    {
        var listing = _listings.GetById(id);
        if (listing is null)
            return Problem(statusCode: 404,
                           title: "Listing not found");
        var nights = checkOut.DayNumber - checkIn.DayNumber;
        if (nights <= 0)
            return Problem(statusCode: 422,
                           title: "DATES_INVALID");
        return Ok(new
        {
            listingId = id, nights,
            pricePerNightEtb = listing.PricePerNightEtb,
            totalEtb = nights * listing.PricePerNightEtb
        });
    }

    // Confirmed booked date ranges, for calendar display.
    [AllowAnonymous]
    [HttpGet("{id:int}/availability")]
    public IActionResult Availability(int id)
    {
        lock (_store.Gate)
        {
            if (!_store.Listings.Any(l => l.Id == id))
                return Problem(statusCode: 404,
                               title: "Listing not found");
            return Ok(_store.Bookings
                .Where(b => b.ListingId == id &&
                    b.Status == BookingStatus.Confirmed)
                .Select(b => new { b.CheckIn, b.CheckOut })
                .ToList());
        }
    }

    private int UserId => int.Parse(
        User.FindFirst("sub")?.Value ??
        User.FindFirst(System.Security.Claims.ClaimTypes
            .NameIdentifier)?.Value ?? "0");

    // Host sees only own listings.
    [Authorize(Roles = "Host,Admin")]
    [HttpGet("mine")]
    public IActionResult Mine()
    {
        lock (_store.Gate)
            return Ok(_store.Listings
                .Where(l => l.HostId == UserId ||
                            User.IsInRole("Admin"))
                .Select(_listings.ToDto).ToList());
    }

    // Host creates a listing; HostId comes from the token.
    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    public IActionResult Create([FromBody] ListingRequest req)
    {
        lock (_store.Gate)
        {
            var listing = new Listing
            {
                Id = _store.Listings.Count == 0
                    ? 1 : _store.Listings.Max(l => l.Id) + 1,
                HostId = UserId,
                Title = req.Title, City = req.City,
                Area = req.Area, Description = req.Description,
                PricePerNightEtb = req.PricePerNightEtb,
                MaxGuests = req.MaxGuests
            };
            _store.Listings.Add(listing);
            return Created($"/api/v1/listings/{listing.Id}",
                           _listings.ToDto(listing));
        }
    }

    // Only the owning host may change or remove a listing.
    [Authorize(Roles = "Host,Admin")]
    [HttpPatch("{id:int}")]
    public IActionResult Update(int id,
                                [FromBody] ListingRequest req)
    {
        var listing = _listings.GetById(id);
        if (listing is null)
            return Problem(statusCode: 404,
                           title: "Listing not found");
        if (listing.HostId != UserId &&
            !User.IsInRole("Admin"))
            return Forbid();
        listing.Title = req.Title;
        listing.City = req.City;
        listing.Area = req.Area;
        listing.Description = req.Description;
        listing.PricePerNightEtb = req.PricePerNightEtb;
        listing.MaxGuests = req.MaxGuests;
        return Ok(_listings.ToDto(listing));
    }

    [Authorize(Roles = "Host,Admin")]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (_store.Gate)
        {
            var listing = _store.Listings
                .FirstOrDefault(l => l.Id == id);
            if (listing is null)
                return Problem(statusCode: 404,
                               title: "Listing not found");
            if (listing.HostId != UserId &&
                !User.IsInRole("Admin"))
                return Forbid();
            _store.Listings.Remove(listing);
            return NoContent();
        }
    }
}
