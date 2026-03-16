using System.Text.Json;

namespace User.API.Services;

public class TokenService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public TokenService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<TokenResponse?> RequestPasswordTokenAsync(string username, string password, CancellationToken ct = default)
    {
        var authority = _configuration["IdentityServer:Authority"] ?? "http://localhost:5190";
        var clientId = _configuration["IdentityServer:ClientId"] ?? "agroscout.client";
        var clientSecret = _configuration["IdentityServer:ClientSecret"] ?? "agroscout-secret";

        var client = _httpClientFactory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, $"{authority.TrimEnd('/')}/connect/token");
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["username"] = username,
            ["password"] = password,
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["scope"] = "openid profile role agroscout.api IdentityServerApi"
        });

        var response = await client.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            return null;

        return JsonSerializer.Deserialize<TokenResponse>(json);
    }
}

public record TokenResponse(
    string access_token,
    int expires_in,
    string token_type,
    string? scope
);
