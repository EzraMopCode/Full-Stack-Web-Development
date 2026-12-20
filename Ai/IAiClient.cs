using AddisEats.Api.Common;

namespace AddisEats.Api.Ai;

public enum ComplaintCategory
{ Late, MissingItem, FoodQuality, Payment, Courier, Other }

public record Classification(ComplaintCategory Category,
                             double Confidence);

// A domain method, never a chat method: the prompt is an
// implementation detail behind this boundary.
public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(
        string text, CancellationToken ct);
}
