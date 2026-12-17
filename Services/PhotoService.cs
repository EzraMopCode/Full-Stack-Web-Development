using AddisEats.Api.Common;
using AddisEats.Api.Storage;

namespace AddisEats.Api.Services;

// Validation and naming for uploads. The client controls the
// filename, extension, declared type and contents; the server
// knows the byte count and can read the magic bytes.
public class PhotoService
{
    private readonly IFileStorage _storage;
    public PhotoService(IFileStorage storage) => _storage = storage;

    public async Task<Result<string>> SavePhotoAsync(
        IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return Result<string>.Fail("FILE_EMPTY",
                "The file is empty.", 400);
        await using var stream = file.OpenReadStream();
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var stored = $"{Guid.NewGuid():N}{ext}";
        await _storage.SaveAsync(stream, stored, ct);
        return Result<string>.Ok(stored);
    }
}
