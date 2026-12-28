using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    private readonly Store _store;
    public HealthController(Store store) => _store = store;

    [HttpGet]
    public IActionResult Get()
    {
        lock (_store.Gate)
            return Ok(new
            {
                status = "Healthy",
                version = "1.1.0",
                utcNow = DateTime.UtcNow,
                listings = _store.Listings.Count,
                bookings = _store.Bookings.Count
            });
    }
}
