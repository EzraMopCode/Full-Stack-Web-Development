using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

// "Own restaurant": the token carries which restaurant this user
// runs; the order must belong to it. Any handler succeeding
// grants access, so this never interferes with the owner rule.
public class RestaurantOrderHandler
    : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx,
        OperationAuthorizationRequirement req,
        Order order)
    {
        var restaurantId = ctx.User.FindFirstValue("restaurantId");
        if (ctx.User.IsInRole("Restaurant") &&
            order.RestaurantId.ToString() == restaurantId)
            ctx.Succeed(req);
        return Task.CompletedTask;
    }
}
