using System.Text.Json;
using AddisEats.Api.Common;

namespace AddisEats.Api.Ai;

// The output is untrusted input from a stranger. Four checks:
// fence, JSON, enum, confidence. Prefer fallback to failure.
public static class AiOutput
{
    private record Parsed(string? Category, double Confidence);

    public static Result<Classification> Parse(string raw)
    {
        var json = ExtractJsonBlock(raw);
        Parsed? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<Parsed>(json,
                new JsonSerializerOptions
                { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException)
        {
            return Result<Classification>.Fail("AI_UNPARSEABLE",
                "Could not read the response.", 502);
        }
        if (parsed is null)
            return Result<Classification>.Fail("AI_UNPARSEABLE",
                "Could not read the response.", 502);
        if (!Enum.TryParse<ComplaintCategory>(
                parsed.Category, true, out var category))
            category = ComplaintCategory.Other;
        var confidence = Math.Clamp(parsed.Confidence, 0d, 1d);
        return Result<Classification>.Ok(
            new Classification(category, confidence));
    }

    private static string ExtractJsonBlock(string raw)
    {
        var start = raw.IndexOf('{');
        var end = raw.LastIndexOf('}');
        return start >= 0 && end > start
            ? raw[start..(end + 1)] : raw;
    }
}
