using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

public record Recipient(int UserId, string Name,
                        string? Email, string? Phone);

public record Notification(
    string Kind,               // OrderPlaced, OrderCancelled...
    Recipient To,
    string Subject,            // generic: no personal data
    string HtmlBody,
    string TextBody,
    string SmsBody,
    string IdempotencyKey);    // one per notification

public interface INotificationChannel
{
    string Name { get; }                       // email, sms
    bool CanHandle(Recipient r);
    Task<Result<string>> SendAsync(Notification n,
                                   CancellationToken ct);
}

public class NotificationPreference
{
    public int UserId { get; init; }
    public string Kind { get; init; } = "";
    public bool Email { get; set; } = true;
    public bool Sms { get; set; } = true;
}
