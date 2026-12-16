using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

// One error shape everywhere: RFC 7807 ProblemDetails plus a
// machine-readable "code" from the README error catalogue.
public static class ProblemResults
{
    public static ObjectResult Create(int status, string code,
                                      string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Type = "https://addiseats.et/errors/" +
                   code.ToLowerInvariant().Replace('_', '-'),
            Title = title,
            Status = status,
            Detail = detail,
            Extensions = { ["code"] = code }
        };
        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}
