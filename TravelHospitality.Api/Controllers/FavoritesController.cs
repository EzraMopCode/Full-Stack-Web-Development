using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Models;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/favorites")]
public class FavoritesController : ControllerBase
{
    private readonly Store _store;
    private readonly ListingService _listings;

    public FavoritesController(Store store,
                               ListingService listings)
    {
        _store = store;
        _listings = listings;
    }

    private int UserId => int.Parse(
        User.FindFirst("sub")?.Value ??
        User.FindFirst(System.Security.Claims.ClaimTypes
            .NameIdentifier)?.Value ?? "0");

    [HttpGet]
    public IActionResult Mine()
    {
        lock (_store.Gate)
        {
            var ids = _store.Favorites
                .Where(f => f.UserId == UserId)
                .Select(f => f.ListingId).ToHashSet();
            return Ok(_store.Listings
                .Where(l => ids.Contains(l.Id))
                .Select(_listings.ToDto).ToList());
        }
    }

    [HttpPost("{listingId:int}")]
    public IActionResult Add(int listingId)
    {
        lock (_store.Gate)
        {
            if (!_store.Listings.Any(l => l.Id == listingId))
                return Problem(statusCode: 404,
                               title: "Listing not found");
            if (!_store.Favorites.Any(f =>
                    f.UserId == UserId &&
                    f.ListingId == listingId))
                _store.Favorites.Add(new Favorite
                {
                    UserId = UserId, ListingId = listingId
                });
            return Ok(new { listingId, favorite = true });
        }
    }

    [HttpDelete("{listingId:int}")]
    public IActionResult Remove(int listingId)
    {
        lock (_store.Gate)
        {
            _store.Favorites.RemoveAll(f =>
                f.UserId == UserId &&
                f.ListingId == listingId);
            return NoContent();
        }
    }
}
