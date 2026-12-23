using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

// Both bodies required by the type: forgetting the plain-text
// part is made impossible rather than discouraged.
public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody);

public interface IEmailSender
{
    Task<Result<string>> SendAsync(EmailMessage message,
                                   CancellationToken ct);
}
