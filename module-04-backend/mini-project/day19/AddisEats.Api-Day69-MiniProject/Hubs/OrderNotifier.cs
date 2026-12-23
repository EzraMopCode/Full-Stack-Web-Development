using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

// Shared names: a typo in a method string fails silently.
public static class HubMethods
{
    public const string OrderStatusChanged = "OrderStatusChanged";
}

// Push a DTO carrying the change, never the entity: no token,
// no phone, no money. Detail is fetched over HTTP, authorized.
public record OrderStatusDto(int OrderId, string Status);

public class OrderNotifier
{
    private readonly IHubContext<OrderHub> _hub;
    public OrderNotifier(IHubContext<OrderHub> hub) => _hub = hub;

    public Task StatusChanged(int orderId, string status) =>
        _hub.Clients.Group($"order-{orderId}")
            .SendAsync(HubMethods.OrderStatusChanged,
                       new OrderStatusDto(orderId, status));
}
