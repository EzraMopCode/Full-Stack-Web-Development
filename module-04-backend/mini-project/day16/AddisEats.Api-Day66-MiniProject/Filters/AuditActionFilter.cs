using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

// Filters live inside MVC, so this knows the action name and the
// bound, validated arguments — things middleware cannot see.
public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _log;

    public AuditActionFilter(ILogger<AuditActionFilter> log)
        => _log = log;

    public void OnActionExecuting(ActionExecutingContext ctx)
    {
        // Argument NAMES only. Values can carry a phone number or
        // a whole request body; logs outlive the request.
        var args = string.Join(", ", ctx.ActionArguments.Keys);
        _log.LogInformation("Action {Action} args [{Args}]",
            ctx.ActionDescriptor.DisplayName, args);
    }

    public void OnActionExecuted(ActionExecutedContext ctx)
    {
        var status = (ctx.Result as ObjectResult)?.StatusCode;
        _log.LogInformation("Action {Action} -> {Status}",
            ctx.ActionDescriptor.DisplayName, status);
    }
}
