using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

// Development sender: writes .eml files to a gitignored outbox.
// Nothing reaches a real inbox. Production swaps this one
// registration for a transactional provider; credentials live
// in user secrets, never appsettings.
public class FileEmailSender : IEmailSender
{
    private readonly string _outbox;

    public FileEmailSender(IConfiguration config,
                           IWebHostEnvironment env)
    {
        _outbox = config["Notifications:Outbox"] ?? Path.GetFullPath(
            Path.Combine(env.ContentRootPath, "..", "outbox"));
        Directory.CreateDirectory(_outbox);
    }

    public async Task<Result<string>> SendAsync(
        EmailMessage message, CancellationToken ct)
    {
        // A newline in a subject can add headers: strip controls.
        var subject = new string(message.Subject
            .Where(c => !char.IsControl(c)).ToArray());
        var id = Guid.NewGuid().ToString("N");
        var eml = "From: Addis Eats <orders@example.com>\n" +
            $"To: {message.To}\n" +
            $"Subject: {subject}\n" +
            "MIME-Version: 1.0\n" +
            "Content-Type: multipart/alternative; " +
            "boundary=\"addiseats\"\n\n" +
            "--addiseats\n" +
            "Content-Type: text/plain; charset=utf-8\n\n" +
            message.TextBody + "\n--addiseats\n" +
            "Content-Type: text/html; charset=utf-8\n\n" +
            message.HtmlBody + "\n--addiseats--\n";
        await File.WriteAllTextAsync(
            Path.Combine(_outbox, id + ".eml"), eml, ct);
        return Result<string>.Ok(id);
    }
}
