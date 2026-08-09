namespace HtmlQueryEngine;

public sealed class HtmlService
{
    private static readonly HttpClient SharedClient = new();
    private readonly HttpClient _client;

    public HtmlService(HttpClient? client = null)
    {
        _client = client ?? SharedClient;
    }

    public async Task<string> LoadAsync(string url, CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("A valid HTTP or HTTPS URL is required.", nameof(url));
        }

        using var response = await _client.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
