using System.Security.Claims;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]
[Tags("Menu")]
[Authorize]
public class MenuItemPhotosController : ControllerBase
{
    private readonly IMenuService _menu;
    private readonly PhotoService _photos;
    private readonly Storage.IFileStorage _storage;

    public MenuItemPhotosController(IMenuService menu,
        PhotoService photos, Storage.IFileStorage storage)
    {
        _menu = menu;
        _photos = photos;
        _storage = storage;
    }

    /// <summary>Uploads a photograph for a menu item.</summary>
    [Authorize(Policy = "VerifiedRestaurant")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [HttpPost("{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Upload(int id, IFormFile file,
        CancellationToken ct)
    {
        var item = _menu.GetById(id);
        if (item is null) return NotFound();
        // Owning restaurant only: the claim, not the body.
        if (User.FindFirstValue("restaurantId") !=
                item.RestaurantId.ToString())
            return Forbid();
        var result = await _photos.SavePhotoAsync(file, ct);
        if (!result.IsSuccess) return ProblemResult(result.Error!);
        var old = item.PhotoStoredName;
        item.PhotoStoredName = result.Value;
        item.PhotoOriginalName = Path.GetFileName(file.FileName);
        if (old is not null) await _storage.DeleteAsync(old, ct);
        return Created($"/api/v1/menu-items/{id}/photo",
            new { photo = $"/api/v1/menu-items/{id}/photo" });
    }

    /// <summary>Reads a menu photograph. Public and cacheable.</summary>
    [AllowAnonymous]
    [HttpGet("{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Read(int id, CancellationToken ct)
    {
        var item = _menu.GetById(id);
        if (item?.PhotoStoredName is null) return NotFound();
        var stream = await _storage.OpenAsync(item.PhotoStoredName, ct);
        if (stream is null) return NotFound();
        Response.Headers.CacheControl = "public, max-age=604800";
        return File(stream, ContentTypeFor(item.PhotoStoredName));
    }

    internal static string ContentTypeFor(string stored) =>
        Path.GetExtension(stored).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

    private IActionResult ProblemResult(Common.Error error)
    {
        var pd = new ProblemDetails
        {
            Status = error.Status, Title = error.Message
        };
        pd.Extensions["code"] = error.Code;
        pd.Extensions["traceId"] = HttpContext.TraceIdentifier;
        return StatusCode(error.Status, pd);
    }
}
