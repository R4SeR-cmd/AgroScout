using System.Text.Json;
using System.Text.Json.Serialization;
using Post.BLL.Services;

namespace Post.API.Services;

/// <summary>
/// Тягне коментар у AI.API (/api/ai/diagnose). За будь-якої помилки
/// повертається до статичного фолбеку, щоб не блокувати створення поста.
/// </summary>
public sealed class HttpAiFirstCommentTextProvider : IAiFirstCommentTextProvider
{
    private readonly HttpClient _http;
    private readonly ILogger<HttpAiFirstCommentTextProvider> _log;
    private readonly IAiFirstCommentTextProvider _fallback;

    public HttpAiFirstCommentTextProvider(
        HttpClient http,
        ILogger<HttpAiFirstCommentTextProvider> log,
        IAiFirstCommentTextProvider fallback)
    {
        _http = http;
        _log = log;
        _fallback = fallback;
    }

    public async Task<string> GetFirstCommentTextAsync(string postDescription, CancellationToken ct = default)
    {
        try
        {
            using var response = await _http.PostAsJsonAsync(
                "/api/ai/diagnose",
                new { description = postDescription },
                ct);

            response.EnsureSuccessStatusCode();
            var payload = await response.Content.ReadFromJsonAsync<DiagnoseResponse>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                ct);

            if (payload is null || string.IsNullOrWhiteSpace(payload.Comment))
                return await _fallback.GetFirstCommentTextAsync(postDescription, ct);

            return payload.Comment;
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "AI microservice call failed. Falling back to static provider.");
            return await _fallback.GetFirstCommentTextAsync(postDescription, ct);
        }
    }

    private sealed class DiagnoseResponse
    {
        [JsonPropertyName("comment")] public string Comment { get; set; } = string.Empty;
        [JsonPropertyName("label")] public string Label { get; set; } = string.Empty;
        [JsonPropertyName("confidence")] public double Confidence { get; set; }
        [JsonPropertyName("severity")] public string Severity { get; set; } = string.Empty;
    }
}
