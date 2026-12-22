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
        [FromQuery] int page = 1, [FromQuery] int limit = 20) =>
        Ok(_listings.Search(city, maxPrice, guests, page, limit));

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
}
