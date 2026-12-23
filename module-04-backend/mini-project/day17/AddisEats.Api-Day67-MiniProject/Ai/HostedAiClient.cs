using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AddisEats.Api.Common;

namespace AddisEats.Api.Ai;

public class HostedAiClient : IAiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<HostedAiClient> _log;
    private readonly IConfiguration _config;

    public HostedAiClient(HttpClient http,
                          ILogger<HostedAiClient> log,
                          IConfiguration config)
    {
        _http = http;
        _log = log;
        _config = config;
    }

    public async Task<Result<Classification>>
        ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        var request = new
        {
            model = _config["Ai:Model"] ?? "small-fast-model",
            temperature = 0,          // deterministic as possible
            max_tokens = 60,          // a budget, not a guess
            messages = new object[]
            {
                new { role = "system",
                      content = AiPrompts.ClassifySystem },
                // User content delimited, never mixed with
                // instructions, never containing a secret.
                new { role = "user",
                      content = "<complaint>" + text +
                                "</complaint>" }
            }
        };
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                using var res = await _http.PostAsJsonAsync(
                    "/v1/chat", request, ct);
                if (res.StatusCode is
                        System.Net.HttpStatusCode.Unauthorized or
                        System.Net.HttpStatusCode.BadRequest)
                    return Result<Classification>.Fail(
                        "AI_UNAVAILABLE",
                        "Classification is unavailable.", 502);
                if (!res.IsSuccessStatusCode)
                {
                    if (attempt < 3)
                        await Task.Delay(
                            TimeSpan.FromSeconds(attempt), ct);
                    continue;
                }
                var raw = await res.Content
                    .ReadAsStringAsync(ct);
                LogTokenCounts(raw);
                return AiOutput.Parse(ExtractContent(raw));
            }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested)
            {
                // A timeout may still have billed us: retry once.
                if (attempt >= 2) break;
            }
            catch (HttpRequestException)
            {
                if (attempt < 3)
                    await Task.Delay(
                        TimeSpan.FromSeconds(attempt), ct);
            }
        }
        return Result<Classification>.Fail("AI_UNAVAILABLE",
            "Classification is unavailable.", 502);
    }

    private void LogTokenCounts(string raw)
    {
        // Token counts logged; the prompt never is.
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("usage", out var u))
                _log.LogInformation(
                    "AI usage prompt {PromptTokens} " +
                    "completion {CompletionTokens}",
                    u.TryGetProperty("prompt_tokens", out var p)
                        ? p.GetInt32() : 0,
                    u.TryGetProperty("completion_tokens", out var c)
                        ? c.GetInt32() : 0);
        }
        catch (JsonException) { /* counts are best effort */ }
    }

    private static string ExtractContent(string raw)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content").GetString() ?? raw;
        }
        catch (Exception) { return raw; }
    }
}
