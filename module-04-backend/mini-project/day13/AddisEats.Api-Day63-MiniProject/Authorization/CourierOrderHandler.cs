using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

// "Assigned only": a courier may read and update the status of
// orders assigned to them, and nothing else.
public class CourierOrderHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx,
        OperationAuthorizationRequirement req,
        Order order)
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (ctx.User.IsInRole("Courier") &&
            (req.Name == OrderOperations.Read.Name ||
             req.Name == OrderOperations.UpdateStatus.Name) &&
            order.CourierId?.ToString() == userId)
            ctx.Succeed(req);
        return Task.CompletedTask;
    }
}
