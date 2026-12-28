using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Models;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[Route("api/v1/listings/{listingId:int}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly Store _store;
    public ReviewsController(Store store) => _store = store;

    private int UserId => int.Parse(
        User.FindFirst("sub")?.Value ??
        User.FindFirst(System.Security.Claims.ClaimTypes
            .NameIdentifier)?.Value ?? "0");

    [AllowAnonymous]
    [HttpGet]
    public IActionResult List(int listingId)
    {
        lock (_store.Gate)
            return Ok(_store.Reviews
                .Where(r => r.ListingId == listingId)
                .Select(r => new { r.Id, r.Rating, r.Text })
                .ToList());
    }

    // Only a guest with a completed/confirmed booking reviews.
    [Authorize]
    [HttpPost]
    public IActionResult Create(int listingId,
                                [FromBody] ReviewRequest req)
    {
        lock (_store.Gate)
        {
            if (!_store.Listings.Any(l => l.Id == listingId))
                return Problem(statusCode: 404,
                               title: "Listing not found");
            var stayed = _store.Bookings.Any(b =>
                b.ListingId == listingId &&
                b.GuestId == UserId &&
                (b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.Completed));
            if (!stayed)
                return Problem(statusCode: 403,
                               title: "REVIEW_NEEDS_BOOKING");
            var review = new Review
            {
                Id = _store.Reviews.Count == 0
                    ? 1 : _store.Reviews.Max(r => r.Id) + 1,
                ListingId = listingId,
                GuestId = UserId,
                Rating = req.Rating,
                Text = req.Text
            };
            _store.Reviews.Add(review);
            return Created(
                $"/api/v1/listings/{listingId}/reviews/{review.Id}",
                new { review.Id, review.Rating, review.Text });
        }
    }

    // Guest deletes own review; admin deletes any.
    [Authorize]
    [HttpDelete("{reviewId:int}")]
    public IActionResult Delete(int listingId, int reviewId)
    {
        lock (_store.Gate)
        {
            var review = _store.Reviews.FirstOrDefault(r =>
                r.Id == reviewId && r.ListingId == listingId);
            if (review is null)
                return Problem(statusCode: 404,
                               title: "Review not found");
            if (review.GuestId != UserId &&
                !User.IsInRole("Admin"))
                return Forbid();
            _store.Reviews.Remove(review);
            return NoContent();
        }
    }
}
