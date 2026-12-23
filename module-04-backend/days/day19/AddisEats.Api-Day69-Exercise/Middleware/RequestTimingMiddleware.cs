using System.Diagnostics;

namespace AddisEats.Api.Middleware;

// Convention-based: InvokeAsync and RequestDelegate are matched by
// name, not by an interface. Constructor takes singletons only.
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _log;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> log)
        => (_next, _log) = (next, log);

    public async Task InvokeAsync(HttpContext ctx)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await _next(ctx);
        }
        finally
        {
            sw.Stop();
            var ms = sw.ElapsedMilliseconds;
            // Status too: a slow 500 and a slow 200 differ.
            var level = ms > 1000
                ? LogLevel.Warning : LogLevel.Information;
            _log.Log(level, "{Method} {Path} -> {Status} in {Ms}ms",
                ctx.Request.Method, ctx.Request.Path,
                ctx.Response.StatusCode, ms);
        }
    }
}
