// Unofficial Google Search API client for .NET.
// Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google

using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GoogleSearchSdk;

/// <summary>An error status answered by the API.</summary>
public class ApiError : Exception
{
    public int Status { get; }
    public string Code { get; }

    public ApiError(int status, string code, string message) : base($"{status} {code}: {message}")
    {
        Status = status;
        Code = code;
    }
}

public class GoogleSearchClient
{
    public const string DemoKey = "mvk_test_playground_5f3c1a8d";

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly HttpClient _http;

    /// <summary>
    /// With no apiKey it uses the MAVIAPI_API_KEY environment variable, then the
    /// shared demo key.
    /// </summary>
    public GoogleSearchClient(string? apiKey = null, string? baseUrl = null, HttpClient? http = null)
    {
        _apiKey = First(apiKey, Environment.GetEnvironmentVariable("MAVIAPI_API_KEY"), DemoKey);
        var root = First(baseUrl, Environment.GetEnvironmentVariable("MAVIAPI_BASE_URL"), "https://api.maviapi.com");
        _baseUrl = root.TrimEnd('/') + "/v1/sites/google";
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
    }

    // Google News search: recent articles for a query (headline, source, url,
    // published_at), with a selectable time window. Up to 100 articles per query.
    //
    // Each successful request uses 10 credits.
    //
    // Parameters:
    //   q (string, required): Search query
    //   when (string): Only articles from the last hour, day, week, month or year. Leave
    //     out for any time. One of: 1h, 1d, 7d, 30d, 1y
    //   hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
    //   gl (string): Country to search from (two-letter code), e.g. us, gb, de
    //   refresh (boolean): Bypass and repopulate the cache
    //   limit (integer): Rows per page of this answer (default 50, max 200). Google
    //     returns at most 100 articles per query; narrow it with when
    //   offset (integer): Rows to skip within this answer
    public Task<JsonElement> NewsAsync(IDictionary<string, object?> parameters, CancellationToken cancellationToken = default) =>
        GetAsync("/news", parameters, cancellationToken, "q");

    // Google web search: ranked organic results (title, url, snippet, position) for a
    // query. Up to 30 results per call; use start to page further.
    //
    // Each successful request uses 25 credits.
    //
    // Parameters:
    //   q (string, required): Search query
    //   num (integer): How many results to return (1 to 30). Google shows about 10 per
    //     page, so 20 or 30 reads two or three pages
    //   start (integer): Google result offset: 0 is the first page, 10 the second, and
    //     so on. Use data.next_start for the next call
    //   hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
    //   gl (string): Country to search from (two-letter code), e.g. us, gb, de
    //   refresh (boolean): Bypass and repopulate the cache
    //   limit (integer): Rows per page of this answer (default 50, max 200). One call
    //     returns at most num (max 30) results; page further with start
    //   offset (integer): Rows to skip within this answer
    public Task<JsonElement> SearchAsync(IDictionary<string, object?> parameters, CancellationToken cancellationToken = default) =>
        GetAsync("/search", parameters, cancellationToken, "q");

    private static string First(params string?[] values) => values.First(value => !string.IsNullOrEmpty(value))!;

    private async Task<JsonElement> GetAsync(string path, IDictionary<string, object?> parameters, CancellationToken cancellationToken, params string[] required)
    {
        foreach (var name in required)
        {
            if (!parameters.TryGetValue(name, out var given) || given is null)
            {
                throw new ArgumentException($"Missing required parameter: {name}");
            }
        }
        var query = new List<string>();
        foreach (var (name, value) in parameters)
        {
            if (value is null)
            {
                continue;
            }
            var text = value switch
            {
                bool flag => flag ? "true" : "false",
                IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? "",
            };
            var token = "{" + name + "}";
            if (path.Contains(token))
            {
                path = path.Replace(token, Uri.EscapeDataString(text));
            }
            else
            {
                query.Add(Uri.EscapeDataString(name) + "=" + Uri.EscapeDataString(text));
            }
        }
        var url = _baseUrl + path + (query.Count > 0 ? "?" + string.Join("&", query) : "");
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.UserAgent.ParseAdd("google-search-unofficial-sdk/0.1.0 (csharp)");
        using var response = await _http.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonElement? data = null;
        try
        {
            using var document = JsonDocument.Parse(body);
            data = document.RootElement.Clone();
        }
        catch (JsonException)
        {
        }
        if (response.IsSuccessStatusCode && data is JsonElement result)
        {
            return result;
        }
        string Field(string name, string fallback) =>
            data is { ValueKind: JsonValueKind.Object } detail && detail.TryGetProperty(name, out var field) && field.ValueKind == JsonValueKind.String
                ? field.GetString()!
                : fallback;
        throw new ApiError((int)response.StatusCode, Field("error", "http_error"), Field("message", body.Length > 200 ? body[..200] : body));
    }
}
