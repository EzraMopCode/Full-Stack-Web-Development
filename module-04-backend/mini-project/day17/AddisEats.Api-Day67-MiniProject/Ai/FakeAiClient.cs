using AddisEats.Api.Common;

namespace AddisEats.Api.Ai;

// Feature-flag-off and test double: keyword rules, no network,
// no bill. Complaints still route to a queue.
public class FakeAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(
        string text, CancellationToken ct)
    {
        var t = text.ToLowerInvariant();
        var category =
            t.Contains("late") || t.Contains("hour") ||
            t.Contains("wait") ? ComplaintCategory.Late :
            t.Contains("missing") || t.Contains("forgot")
                ? ComplaintCategory.MissingItem :
            t.Contains("cold") || t.Contains("taste") ||
            t.Contains("quality") ? ComplaintCategory.FoodQuality :
            t.Contains("pay") || t.Contains("charged") ||
            t.Contains("telebirr") ? ComplaintCategory.Payment :
            t.Contains("courier") || t.Contains("driver")
                ? ComplaintCategory.Courier :
            ComplaintCategory.Other;
        return Task.FromResult(Result<Classification>.Ok(
            new Classification(category, 0.5)));
    }
}
