using System.Net.Http.Json;
using System.Text.Json;

namespace McpServerManager.Director;

/// <summary>Fetches the default API key from the selected QBrain server.</summary>
/// <remarks>2026-11-26, FR-DIRECTOR-002, TR-DIRECTOR-AUTH-001, AC-DIRECTOR-REGISTRATION-BOOTSTRAP.</remarks>
internal static class QBrainDefaultKey
{
    internal const string DefaultServerUrl = "http://localhost:7147";

    /// <summary>Creates a client confined to the selected origin by disabling redirects.</summary>
    internal static HttpClient CreateClient(string server)
    {
        if (!Uri.TryCreate(server, UriKind.Absolute, out var origin)
            || (origin.Scheme != Uri.UriSchemeHttp && origin.Scheme != Uri.UriSchemeHttps)
            || !string.IsNullOrEmpty(origin.UserInfo))
        {
            throw new ArgumentException("Supply an HTTP or HTTPS QBrain server URL without credentials.", nameof(server));
        }

        return new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
        {
            BaseAddress = origin,
            Timeout = TimeSpan.FromSeconds(30),
        };
    }

    /// <summary>Acquires and validates a key without retaining or displaying the response body.</summary>
    /// <exception cref="HttpRequestException">The endpoint is unavailable or returns an invalid key.</exception>
    internal static async Task<string> FetchAsync(HttpClient client, CancellationToken ct = default)
    {
        using var response = await client.GetAsync(new Uri("/api-key", UriKind.Relative), ct).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"QBrain /api-key returned HTTP {(int)response.StatusCode}.", null, response.StatusCode);
        }

        DefaultKeyResponse? payload;
        try
        {
            payload = await response.Content.ReadFromJsonAsync<DefaultKeyResponse>(cancellationToken: ct).ConfigureAwait(false);
        }
        catch (JsonException)
        {
            throw new HttpRequestException("QBrain /api-key returned invalid JSON.");
        }

        var key = payload?.ApiKey;
        if (string.IsNullOrWhiteSpace(key) || key.Any(character => char.IsWhiteSpace(character) || char.IsControl(character)))
            throw new HttpRequestException("QBrain /api-key returned an invalid key.");

        return key;
    }

    private sealed record DefaultKeyResponse(string? ApiKey);
}
