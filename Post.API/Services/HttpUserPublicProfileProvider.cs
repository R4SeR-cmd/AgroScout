using System.Net.Http.Json;
using Post.BLL.Services.Interfaces;

namespace Post.API.Services;

public sealed class HttpUserPublicProfileProvider : IUserPublicProfileProvider
{
    private readonly IHttpClientFactory _http;
    private readonly ILogger<HttpUserPublicProfileProvider> _log;

    public HttpUserPublicProfileProvider(IHttpClientFactory http, ILogger<HttpUserPublicProfileProvider> log)
    {
        _http = http;
        _log = log;
    }

    public async Task<IReadOnlyDictionary<Guid, CommentAuthorInfo>> GetByUserIdsAsync(
        IReadOnlyCollection<Guid> userIds,
        string? authorizationHeaderValue,
        CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0 || string.IsNullOrWhiteSpace(authorizationHeaderValue))
            return new Dictionary<Guid, CommentAuthorInfo>();

        var client = _http.CreateClient("userapi");
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/profile/public-batch");
        req.Headers.TryAddWithoutValidation(
            "Authorization",
            authorizationHeaderValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authorizationHeaderValue
                : $"Bearer {authorizationHeaderValue}");

        req.Content = JsonContent.Create(new { userIds = userIds.ToArray() });

        HttpResponseMessage res;
        try
        {
            res = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "User profile public-batch request failed.");
            return new Dictionary<Guid, CommentAuthorInfo>();
        }

        if (!res.IsSuccessStatusCode)
        {
            _log.LogWarning("User profile public-batch returned {Status}", (int)res.StatusCode);
            return new Dictionary<Guid, CommentAuthorInfo>();
        }

        var items = await res.Content.ReadFromJsonAsync<List<PublicProfileItemDto>>(cancellationToken: cancellationToken);
        if (items is null || items.Count == 0)
            return new Dictionary<Guid, CommentAuthorInfo>();

        return items.ToDictionary(
            x => x.UserId,
            x => new CommentAuthorInfo(x.FirstName ?? "", x.LastName ?? "", x.Role ?? ""));
    }

    private sealed class PublicProfileItemDto
    {
        public Guid UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Role { get; set; }
    }
}
