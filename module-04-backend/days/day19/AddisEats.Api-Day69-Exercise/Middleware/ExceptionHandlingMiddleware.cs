using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

// Catches everything nobody else handled. Registered FIRST, or
// middleware after it cannot be wrapped by it. Log everything,
// leak nothing: the client gets a generic title and the trace id.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _log;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (Exception ex)
        {
            _log.LogError(ex, "Unhandled on {Method} {Path}",
                          ctx.Request.Method, ctx.Request.Path);
            await WriteProblem(ctx, ex);
        }
    }

    private static async Task WriteProblem(HttpContext ctx, Exception ex)
    {
        var (status, code, title) = ex switch
        {
            ArgumentException => (400, "BAD_ARGUMENT", ex.Message),
            UnauthorizedAccessException =>
                (403, "FORBIDDEN", "Not permitted."),
            _ => (500, "INTERNAL_ERROR",
                  "An unexpected error occurred.")
        };

        var problem = new ProblemDetails
        {
            Type = "https://addiseats.et/errors/" +
                   code.ToLowerInvariant().Replace('_', '-'),
            Title = title,
            Status = status,
            Extensions =
            {
                ["code"] = code,
                ["traceId"] = ctx.TraceIdentifier
            }
        };

        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsync(JsonSerializer.Serialize(problem,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }
}
