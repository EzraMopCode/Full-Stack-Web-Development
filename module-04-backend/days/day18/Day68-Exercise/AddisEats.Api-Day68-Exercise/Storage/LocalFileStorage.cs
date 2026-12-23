namespace AddisEats.Api.Storage;

// Outside the project and outside wwwroot: nothing here is
// served automatically, so authorization always runs.
public class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(IConfiguration config,
                            IWebHostEnvironment env)
    {
        _root = config["Storage:Root"] ?? Path.GetFullPath(
            Path.Combine(env.ContentRootPath, "..", "uploads"));
        Directory.CreateDirectory(_root);
    }

    // Defence in depth: even a generated name is verified to
    // resolve inside the root before any disk access.
    private string Resolve(string storedName)
    {
        var full = Path.GetFullPath(Path.Combine(_root, storedName));
        if (!full.StartsWith(Path.GetFullPath(_root) +
                Path.DirectorySeparatorChar))
            throw new InvalidOperationException("Invalid file reference.");
        return full;
    }

    public async Task<string> SaveAsync(Stream content,
        string storedName, CancellationToken ct)
    {
        var path = Resolve(storedName);
        await using var fs = File.Create(path);
        await content.CopyToAsync(fs, ct);
        return storedName;
    }

    public Task<Stream?> OpenAsync(string storedName,
                                   CancellationToken ct)
    {
        var path = Resolve(storedName);
        Stream? stream = File.Exists(path) ? File.OpenRead(path) : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken ct)
    {
        var path = Resolve(storedName);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }
}
