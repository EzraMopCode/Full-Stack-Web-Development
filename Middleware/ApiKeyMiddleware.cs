using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

// Short-circuiting: without the header, next is never called and
// no controller runs. Applied only to the /admin branch.
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _expectedKey;

    public ApiKeyMiddleware(RequestDelegate next,
                            IConfiguration configuration)
    {
        _next = next;
        _expectedKey = configuration["Admin:ApiKey"]
                       ?? "addis-admin-dev-key";
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var sent = ctx.Request.Headers["X-Api-Key"].FirstOrDefault();
        if (sent != _expectedKey)
        {
            var problem = new ProblemDetails
            {
                Type = "https://addiseats.et/errors/unauthorized",
                Title = "Please log in again.",
                Status = 401,
                Extensions =
                {
                    ["code"] = "UNAUTHORIZED",
                    ["traceId"] = ctx.TraceIdentifier
                }
            };
            ctx.Response.StatusCode = 401;
            ctx.Response.ContentType = "application/problem+json";
            await ctx.Response.WriteAsync(
                JsonSerializer.Serialize(problem,
                    new JsonSerializerOptions
                    {
                        PropertyNamingPolicy =
                            JsonNamingPolicy.CamelCase
                    }));
            return;   // short-circuit: downstream never runs
        }
        await _next(ctx);
    }
}
