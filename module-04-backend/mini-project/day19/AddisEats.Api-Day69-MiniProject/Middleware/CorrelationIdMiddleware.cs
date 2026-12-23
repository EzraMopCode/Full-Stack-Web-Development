namespace AddisEats.Api.Middleware;

// One id follows the request through every log line and back to
// the customer. Accept the caller's id if they sent one, so the
// two systems' logs link together; otherwise generate one.
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _log;

    public CorrelationIdMiddleware(
        RequestDelegate next,
        ILogger<CorrelationIdMiddleware> log)
        => (_next, _log) = (next, log);

    public async Task InvokeAsync(HttpContext ctx)
    {
        var id = ctx.Request.Headers["X-Correlation-Id"].FirstOrDefault()
                 ?? Guid.NewGuid().ToString("N");
        ctx.TraceIdentifier = id;
        // OnStarting: headers cannot change once the body starts.
        ctx.Response.OnStarting(() =>
        {
            ctx.Response.Headers["X-Correlation-Id"] = id;
            return Task.CompletedTask;
        });

        using (_log.BeginScope(new Dictionary<string, object>
               {
                   ["CorrelationId"] = id,
                   ["Path"] = ctx.Request.Path.Value!
               }))
        {
            await _next(ctx);   // every log line inside carries the id
        }
    }
}
