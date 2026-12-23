namespace AddisEats.Api.Storage;

// PhotoService knows names and streams; only the implementation
// knows folders. Module 7 swaps this one registration for S3.
public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string storedName,
                           CancellationToken ct);
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct);
    Task DeleteAsync(string storedName, CancellationToken ct);
}
