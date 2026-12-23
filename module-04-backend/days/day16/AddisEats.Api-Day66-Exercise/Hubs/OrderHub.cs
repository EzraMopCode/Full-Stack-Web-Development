using AddisEats.Api.Authorization;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

// A hub is a second front door: Days 61/62 apply again, by hand.
// A new instance per message — never store state on a field.
[Authorize]
public class OrderHub : Hub
{
    private readonly IOrderService _orders;
    private readonly IAuthorizationService _auth;
    private readonly ILogger<OrderHub> _log;

    public OrderHub(IOrderService orders,
                    IAuthorizationService auth,
                    ILogger<OrderHub> log)
    {
        _orders = orders;
        _auth = auth;
        _log = log;
    }

    public async Task Watch(int orderId)
    {
        var order = _orders.GetById(orderId);
        if (order is null)
            throw new HubException("Order not found.");
        // The Day 62 handler, unchanged: BOLA over WebSockets
        // is still BOLA. HubException says no without leaking.
        var can = await _auth.AuthorizeAsync(
            Context.User!, order, OrderOperations.Read);
        if (!can.Succeeded)
            throw new HubException("Not permitted.");
        await Groups.AddToGroupAsync(
            Context.ConnectionId, $"order-{orderId}");
    }

    public override async Task OnConnectedAsync()
    {
        _log.LogInformation("Hub connected {ConnectionId}",
                            Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? error)
    {
        _log.LogInformation("Hub disconnected {ConnectionId}",
                            Context.ConnectionId);
        await base.OnDisconnectedAsync(error);
    }
}
