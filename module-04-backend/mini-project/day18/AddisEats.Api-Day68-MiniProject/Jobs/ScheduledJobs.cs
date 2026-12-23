namespace AddisEats.Api.Jobs;

// Hourly orphan sweep + daily digest at 21:00 Addis time.
// The stopping token reaches every delay, so shutdown is
// immediate instead of waiting for a timer.
public class ScheduledJobs : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<ScheduledJobs> _log;
    private DateOnly _lastDigest;

    public ScheduledJobs(IServiceScopeFactory scopes,
                         ILogger<ScheduledJobs> log)
    {
        _scopes = scopes;
        _log = log;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1),
                             stoppingToken);
            var addis = Notifications.Formatting.AddisLocal(
                DateTime.UtcNow);
            if (addis.Minute == 0)
                await SweepAsync(stoppingToken);
            if (addis.Hour == 21 && addis.Minute == 0 &&
                _lastDigest != DateOnly.FromDateTime(addis))
            {
                _lastDigest = DateOnly.FromDateTime(addis);
                _log.LogInformation(
                    "Daily restaurant digest due (21:00 Addis)");
            }
        }
    }

    private async Task SweepAsync(CancellationToken ct)
    {
        using var scope = _scopes.CreateScope();
        var config = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();
        var env = scope.ServiceProvider
            .GetRequiredService<IWebHostEnvironment>();
        var root = config["Storage:Root"] ?? Path.GetFullPath(
            Path.Combine(env.ContentRootPath, "..", "uploads"));
        if (!Directory.Exists(root)) return;
        var menu = scope.ServiceProvider
            .GetRequiredService<Services.IMenuService>();
        var orders = scope.ServiceProvider
            .GetRequiredService<Services.IOrderService>();
        var referenced = menu.PhotoNames()
            .Concat(orders.ConfirmationNames())
            .ToHashSet();
        foreach (var file in Directory.GetFiles(root))
        {
            ct.ThrowIfCancellationRequested();
            if (!referenced.Contains(Path.GetFileName(file)))
            {
                File.Delete(file);
                _log.LogInformation("Swept orphaned file");
            }
        }
        await Task.CompletedTask;
    }
}
