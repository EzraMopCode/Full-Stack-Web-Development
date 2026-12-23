using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

public class EmailChannel : INotificationChannel
{
    private readonly IEmailSender _sender;
    public EmailChannel(IEmailSender sender) => _sender = sender;
    public string Name => "email";
    public bool CanHandle(Recipient r) => r.Email is not null;
    public Task<Result<string>> SendAsync(Notification n,
        CancellationToken ct) => _sender.SendAsync(
            new EmailMessage(n.To.Email!, n.Subject,
                             n.HtmlBody, n.TextBody), ct);
}

// Development SMS: writes to the same gitignored outbox.
// Never send a token by SMS; a lock screen is not private.
public class SmsChannel : INotificationChannel
{
    private readonly string _outbox;
    public SmsChannel(IConfiguration config, IWebHostEnvironment env)
    {
        _outbox = config["Notifications:Outbox"] ?? Path.GetFullPath(
            Path.Combine(env.ContentRootPath, "..", "outbox"));
        Directory.CreateDirectory(_outbox);
    }
    public string Name => "sms";
    public bool CanHandle(Recipient r) => r.Phone is not null;
    public async Task<Result<string>> SendAsync(Notification n,
        CancellationToken ct)
    {
        var id = Guid.NewGuid().ToString("N");
        var body = $"To: {Formatting.NormalisePhone(n.To.Phone!)}\n" +
                   n.SmsBody;
        await File.WriteAllTextAsync(
            Path.Combine(_outbox, id + ".sms.txt"), body, ct);
        return Result<string>.Ok(id);
    }
}
