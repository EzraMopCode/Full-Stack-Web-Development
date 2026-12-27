using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelHospitality.Api.Services;

namespace TravelHospitality.Api.Controllers;

[ApiController]
[Route("api/v1/listings/{listingId:int}/photo")]
public class PhotosController : ControllerBase
{
    private readonly Store _store;
    private readonly IWebHostEnvironment _env;

    public PhotosController(Store store,
                            IWebHostEnvironment env)
    {
        _store = store;
        _env = env;
    }

    private int UserId => int.Parse(
        User.FindFirst("sub")?.Value ??
        User.FindFirst(System.Security.Claims.ClaimTypes
            .NameIdentifier)?.Value ?? "0");

    // Host uploads one photo: size, extension and magic
    // bytes checked; stored under a GUID name outside wwwroot.
    [Authorize(Roles = "Host,Admin")]
    [HttpPost]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> Upload(int listingId,
                                            IFormFile file)
    {
        var listing = _store.Listings
            .FirstOrDefault(l => l.Id == listingId);
        if (listing is null)
            return Problem(statusCode: 404,
                           title: "Listing not found");
        if (listing.HostId != UserId && !User.IsInRole("Admin"))
            return Forbid();
        if (file.Length == 0)
            return Problem(statusCode: 400, title: "FILE_EMPTY");
        var ext = Path.GetExtension(file.FileName)
            .ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            return Problem(statusCode: 400,
                           title: "FILE_TYPE_NOT_ALLOWED");
        var header = new byte[8];
        await using (var s = file.OpenReadStream())
            _ = await s.ReadAsync(header);
        var ok = (header[0] == 0xFF && header[1] == 0xD8) ||
                 (header[0] == 0x89 && header[1] == 0x50) ||
                 (header[0] == 0x52 && header[1] == 0x49);
        if (!ok)
            return Problem(statusCode: 400,
                           title: "FILE_SIGNATURE_INVALID");
        var root = Path.GetFullPath(Path.Combine(
            _env.ContentRootPath, "..", "uploads"));
        Directory.CreateDirectory(root);
        var stored = Guid.NewGuid().ToString("N") + ext;
        await using (var s = file.OpenReadStream())
        await using (var fs = System.IO.File.Create(
                         Path.Combine(root, stored)))
            await s.CopyToAsync(fs);
        listing.PhotoStoredName = stored;
        return Created($"/api/v1/listings/{listingId}/photo",
                       new { photo = stored });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get(int listingId)
    {
        var listing = _store.Listings
            .FirstOrDefault(l => l.Id == listingId);
        if (listing?.PhotoStoredName is null)
            return Problem(statusCode: 404,
                           title: "No photo");
        var root = Path.GetFullPath(Path.Combine(
            _env.ContentRootPath, "..", "uploads"));
        var path = Path.Combine(root, listing.PhotoStoredName);
        if (!System.IO.File.Exists(path))
            return Problem(statusCode: 404, title: "No photo");
        var type = listing.PhotoStoredName.EndsWith(".png")
            ? "image/png" : "image/jpeg";
        Response.Headers.CacheControl =
            "public, max-age=604800";
        return PhysicalFile(path, type);
    }
}
