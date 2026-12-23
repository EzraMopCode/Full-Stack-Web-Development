using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

// "Own only" for customers: the handler receives the actual order.
// Silence means failure; Succeed is explicit.
public class OrderOwnerHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx,
        OperationAuthorizationRequirement req,
        Order order)
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (ctx.User.IsInRole("Customer") &&
            (req.Name == OrderOperations.Read.Name ||
             req.Name == OrderOperations.Cancel.Name) &&
            order.CustomerId.ToString() == userId)
            ctx.Succeed(req);
        return Task.CompletedTask;
    }
}
