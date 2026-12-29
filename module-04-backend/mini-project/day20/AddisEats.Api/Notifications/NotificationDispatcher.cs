using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

// Every registered channel arrives via IEnumerable<T>. Adding
// push later changes Program.cs and nothing that raises events.
public class NotificationDispatcher
{
    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly ILogger<NotificationDispatcher> _log;

    // One idempotency key per notification: a retry of a send
    // that actually succeeded must not produce a second message.
    private static readonly HashSet<string> Sent = new();
    private static readonly List<Notification> DeadLetters = new();
    private static readonly object Gate = new();

    // Transactional messages are not optional.
    private static readonly string[] AlwaysSend =
        { "OrderPlaced", "OrderCancelled", "PaymentFailed" };

    public NotificationDispatcher(
        IEnumerable<INotificationChannel> channels,
        ILogger<NotificationDispatcher> log)
    {
        _channels = channels;
        _log = log;
    }

    public async Task DispatchAsync(Notification n,
        NotificationPreference? pref, CancellationToken ct)
    {
        foreach (var channel in _channels)
        {
            if (!channel.CanHandle(n.To)) continue;
            if (!AlwaysSend.Contains(n.Kind) && pref is not null &&
                ((channel.Name == "email" && !pref.Email) ||
                 (channel.Name == "sms" && !pref.Sms)))
                continue;
            await SendWithRetryAsync(channel, n, ct);
        }
    }

    private async Task SendWithRetryAsync(
        INotificationChannel channel, Notification n,
        CancellationToken ct)
    {
        var key = n.IdempotencyKey + ":" + channel.Name;
        lock (Gate) { if (Sent.Contains(key)) return; }

        for (var attempt = 1; attempt <= 5; attempt++)
        {
            var result = await channel.SendAsync(n, ct);
            if (result.IsSuccess)
            {
                lock (Gate) Sent.Add(key);
                _log.LogInformation(
                    "Notification {Kind} sent via {Channel} " +
                    "message {MessageId}",
                    n.Kind, channel.Name, result.Value);
                return;
            }
            // 400/401 will fail identically forever: do not retry.
            if (result.Error!.Status is 400 or 401) break;
            if (attempt < 5)
                await Task.Delay(
                    TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)),
                    ct);   // 1s, 2s, 4s, 8s
        }
        lock (Gate) DeadLetters.Add(n);
        _log.LogWarning(
            "Notification {Kind} via {Channel} dead-lettered",
            n.Kind, channel.Name);
    }
}
