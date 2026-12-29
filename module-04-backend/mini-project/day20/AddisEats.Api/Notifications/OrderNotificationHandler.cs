using AddisEats.Api.Models;
using AddisEats.Api.Services;

namespace AddisEats.Api.Notifications;

// Handles events outside OrderService. Sends run in the
// background: the 201 returns before any message is sent,
// because the order succeeded whatever the provider does.
// Day 68 replaces Task.Run with a real background job.
public class OrderNotificationHandler : IOrderEventRaiser
{
    private readonly IServiceScopeFactory _scopes;
    private readonly Jobs.JobQueue _queue;
    public OrderNotificationHandler(IServiceScopeFactory scopes,
                                    Jobs.JobQueue queue)
    {
        _scopes = scopes;
        _queue = queue;
    }

    // Enqueue and return: the request never waits for email,
    // SMS or the hub. No request token travels with the job.
    public void Raise(OrderPlaced e) =>
        _ = _queue.EnqueueAsync(new Jobs.Job("OrderPlaced",
            (sp, ct) => HandlePlacedAsync(e.Order)));
    public void Raise(OrderStatusChanged e) =>
        _ = _queue.EnqueueAsync(new Jobs.Job("OrderStatusChanged",
            (sp, ct) => HandleStatusAsync(e.Order)));

    private async Task HandlePlacedAsync(Order order)
    {
        using var scope = _scopes.CreateScope();
        var sp = scope.ServiceProvider;
        var templates = sp.GetRequiredService<TemplateRenderer>();
        var dispatcher = sp.GetRequiredService<
            NotificationDispatcher>();
        var auth = sp.GetRequiredService<IAuthService>();
        var customer = auth.GetById(order.CustomerId);
        if (customer is null) return;
        var values = new Dictionary<string, string>
        {
            ["CustomerName"] = customer.FullName,
            ["OrderRef"] = Formatting.OrderRef(
                order.Id, order.PlacedOnUtc),
            ["TotalEtb"] = Formatting.Etb(order.TotalEtb),
            ["PlacedAt"] = Formatting.PlacedAt(order.PlacedOnUtc),
            ["Area"] = order.Area
        };
        var (html, text) = templates.Render(
            "order-confirmed", "en", values);
        var sms = $"Addis Eats: order {values["OrderRef"]} " +
                  $"confirmed. {values["TotalEtb"]}. " +
                  $"Arriving in {order.Area}.";
        await dispatcher.DispatchAsync(new Notification(
            "OrderPlaced",
            new Recipient(customer.Id, customer.FullName,
                          customer.Email, customer.Phone),
            "Your Addis Eats order is confirmed",
            html, text, sms,
            $"order-{order.Id}-placed"), null,
            CancellationToken.None);
    }

    private async Task HandleStatusAsync(Order order)
    {
        using var scope = _scopes.CreateScope();
        var sp = scope.ServiceProvider;
        var dispatcher = sp.GetRequiredService<
            NotificationDispatcher>();
        var auth = sp.GetRequiredService<IAuthService>();
        // Same event, second destination: SMS guarantees,
        // the socket makes it pleasant.
        await sp.GetRequiredService<Hubs.OrderNotifier>()
            .StatusChanged(order.Id, order.Status.ToString());
        var customer = auth.GetById(order.CustomerId);
        if (customer is null) return;
        var kind = order.Status == OrderStatus.Cancelled
            ? "OrderCancelled" : "OrderStatus";
        var reference = Formatting.OrderRef(
            order.Id, order.PlacedOnUtc);
        var body = $"Your order {reference} is now " +
                   $"{order.Status}.";
        await dispatcher.DispatchAsync(new Notification(
            kind,
            new Recipient(customer.Id, customer.FullName,
                          customer.Email, customer.Phone),
            "Update on your Addis Eats order",
            $"<p>{System.Net.WebUtility.HtmlEncode(body)}</p>",
            body,
            $"Addis Eats: order {reference} {order.Status}.",
            $"order-{order.Id}-{order.Status}"), null,
            CancellationToken.None);
    }
}
