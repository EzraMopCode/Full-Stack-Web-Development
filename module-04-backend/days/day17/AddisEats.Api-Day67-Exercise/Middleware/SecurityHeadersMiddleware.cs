namespace AddisEats.Api.Middleware;

// Set before next: once the response starts, headers are sent.
// A JSON API executes nothing, so the strict CSP is free.
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        var h = ctx.Response.Headers;
        h["X-Content-Type-Options"] = "nosniff";
        h["X-Frame-Options"] = "DENY";
        h["Referrer-Policy"] = "no-referrer";
        h["Content-Security-Policy"] = "default-src 'none'";
        h.Remove("Server");
        await _next(ctx);
    }
}
