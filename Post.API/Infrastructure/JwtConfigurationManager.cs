using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Post.API.Infrastructure;

public sealed class JwtConfigurationManager : IConfigurationManager<OpenIdConnectConfiguration>
{
    private readonly string _discoveryEndpoint;
    private readonly HttpClient _httpClient;
    private OpenIdConnectConfiguration? _config;
    private bool _needsRefresh = true;

    public JwtConfigurationManager(string authorityUrl, HttpClient? httpClient = null)
    {
        var baseUrl = authorityUrl.TrimEnd('/') + "/";
        _discoveryEndpoint = baseUrl + ".well-known/openid-configuration";
        _httpClient = httpClient ?? CreateDefaultHttpClient();
    }

    private static HttpClient CreateDefaultHttpClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };
        return new HttpClient(handler);
    }

    public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(CancellationToken cancel)
    {
        if (_config != null && !_needsRefresh)
            return _config;

        using var response = await _httpClient.GetAsync(_discoveryEndpoint, cancel);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancel);
            throw new InvalidOperationException(
                $"Discovery endpoint returned {(int)response.StatusCode}: {body}");
        }

        var discovery = await response.Content.ReadFromJsonAsync<DiscoveryResult>(cancel)
            ?? throw new InvalidOperationException("Discovery response was null");

        if (string.IsNullOrEmpty(discovery.JwksUri))
            throw new InvalidOperationException("jwks_uri is missing in discovery document");

        var jwksJson = await _httpClient.GetStringAsync(discovery.JwksUri, cancel);
        var keySet = new JsonWebKeySet(jwksJson);

        _config = new OpenIdConnectConfiguration
        {
            Issuer = discovery.Issuer,
            JsonWebKeySet = keySet
        };
        foreach (var key in keySet.GetSigningKeys())
            _config.SigningKeys.Add(key);

        _needsRefresh = false;
        return _config;
    }

    public void RequestRefresh() => _needsRefresh = true;

    private class DiscoveryResult
    {
        [JsonPropertyName("issuer")]
        public string Issuer { get; set; } = string.Empty;

        [JsonPropertyName("jwks_uri")]
        public string JwksUri { get; set; } = string.Empty;
    }
}
