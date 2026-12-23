using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

// One error shape everywhere: RFC 7807 ProblemDetails plus a
// machine-readable "code" from the README error catalogue.
public static class ProblemResults
{
    public static ObjectResult Create(int status, string code,
                                      string title, string detail,
                                      string? traceId = null)
    {
        var problem = new ProblemDetails
        {
            Type = "https://addiseats.et/errors/" +
                   code.ToLowerInvariant().Replace('_', '-'),
            Title = title,
            Status = status,
            Detail = detail,
            Extensions =
            {
                ["code"] = code,
                ["traceId"] = traceId
            }
        };
        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}

public static class ErrorProblemExtensions
{
    // Result error -> the one ProblemDetails shape, with trace id.
    public static ObjectResult ToProblem(
        this AddisEats.Api.Common.Error error, ControllerBase controller)
        => ProblemResults.Create(error.Status, error.Code,
            error.Message, error.Message,
            controller.HttpContext.TraceIdentifier);
}
