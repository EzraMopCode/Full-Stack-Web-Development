using AddisEats.Api.Models;
using Microsoft.Extensions.Caching.Memory;

namespace AddisEats.Api.Ai;

// Runs after the response. Any failure leaves the complaint
// in Other — the general queue — and the customer sees nothing.
public class ComplaintClassifier
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<ComplaintClassifier> _log;

    public ComplaintClassifier(IServiceScopeFactory scopes,
        ILogger<ComplaintClassifier> log)
    {
        _scopes = scopes;
        _log = log;
    }

    public async Task ClassifyAsync(Complaint complaint)
    {
        try
        {
            using var scope = _scopes.CreateScope();
            var sp = scope.ServiceProvider;
            var config = sp.GetRequiredService<IConfiguration>();
            var ai = config.GetValue<bool>("Ai:Enabled")
                ? sp.GetRequiredService<IAiClient>()
                : new FakeAiClient();
            var clean = PersonalData.Strip(complaint.Text);
            _log.LogInformation(
                "Complaint {ComplaintId} text length {Before} " +
                "to {After} after stripping",
                complaint.Id, complaint.Text.Length, clean.Length);
            var cache = sp.GetRequiredService<
                Microsoft.Extensions.Caching.Memory.IMemoryCache>();
            var key = "ai:complaint:" + Hash(clean);
            if (!cache.TryGetValue(key, out Classification? hit)
                || hit is null)
            {
                var result = await ai.ClassifyComplaintAsync(
                    clean, CancellationToken.None);
                if (!result.IsSuccess) return; // stays Other
                hit = result.Value!;
                cache.Set(key, hit, TimeSpan.FromHours(24));
            }
            complaint.Category = hit.Category.ToString();
            complaint.Confidence = hit.Confidence;
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex,
                "Classification failed for complaint {ComplaintId}",
                complaint.Id);
        }
    }

    private static string Hash(string text) =>
        Convert.ToHexString(System.Security.Cryptography
            .SHA256.HashData(System.Text.Encoding.UTF8
                .GetBytes(text)));
}
