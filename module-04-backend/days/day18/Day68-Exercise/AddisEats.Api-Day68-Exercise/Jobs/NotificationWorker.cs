namespace AddisEats.Api.Jobs;

// BackgroundService is a singleton: scoped services are
// resolved per job with IServiceScopeFactory, never injected
// into this constructor (captive dependency).
public class NotificationWorker : BackgroundService
{
    private readonly JobQueue _queue;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<NotificationWorker> _log;

    public NotificationWorker(JobQueue queue,
        IServiceScopeFactory scopes,
        ILogger<NotificationWorker> log)
    {
        _queue = queue;
        _scopes = scopes;
        _log = log;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                await job.Run(scope.ServiceProvider, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // One bad job must not kill the worker.
                _log.LogWarning(ex, "Job {Kind} failed", job.Kind);
            }
        }
    }
}
