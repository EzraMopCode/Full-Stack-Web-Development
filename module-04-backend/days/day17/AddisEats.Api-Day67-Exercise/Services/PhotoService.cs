using AddisEats.Api.Common;
using AddisEats.Api.Storage;

namespace AddisEats.Api.Services;

// Validation and naming for uploads. The client controls the
// filename, extension, declared type and contents; the server
// knows the byte count and can read the magic bytes.
public class PhotoService
{
    private static readonly string[] Allowed =
        { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly string[] AllowedContentTypes =
        { "image/jpeg", "image/png", "image/webp" };
    private readonly IFileStorage _storage;
    public PhotoService(IFileStorage storage) => _storage = storage;

    public async Task<Result<string>> SavePhotoAsync(
        IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return Result<string>.Fail("FILE_EMPTY",
                "The file is empty.", 400);
        if (file.Length > 5 * 1024 * 1024)
            return Result<string>.Fail("FILE_TOO_LARGE",
                "Maximum size is 5 MB.", 400);
        // Allow-list, never deny-list; case-insensitive.
        var extCheck = Path.GetExtension(file.FileName)
            .ToLowerInvariant();
        if (!Allowed.Contains(extCheck))
            return Result<string>.Fail("FILE_TYPE_NOT_ALLOWED",
                "Only JPEG, PNG and WebP images are accepted.", 400);
        // Declared type: worth checking, never relying on.
        if (!AllowedContentTypes.Contains(file.ContentType))
            return Result<string>.Fail("FILE_TYPE_NOT_ALLOWED",
                "Only JPEG, PNG and WebP images are accepted.", 400);
        await using var stream = file.OpenReadStream();
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var header = new byte[8];
        await stream.ReadAsync(header.AsMemory(0, 8), ct);
        stream.Position = 0;   // rewind before storing
        if (!Validation.FileSignature.Matches(ext, header))
            return Result<string>.Fail("FILE_SIGNATURE_INVALID",
                "The file content is not a valid image.", 400);
        var stored = $"{Guid.NewGuid():N}{ext}";
        await _storage.SaveAsync(stream, stored, ct);
        return Result<string>.Ok(stored);
    }
}
