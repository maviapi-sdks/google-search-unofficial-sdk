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

    // Recent Google News articles for a search query, in Google News' own order (up to
    // 100). Each article has its position, Google News id, headline, source name, source
    // site and domain, the Google News article link, and published_at (UTC, ISO 8601).
    //
    // Each successful request uses 5 credits.
    //
    // Parameters:
    //   q (string): search query, e.g. "renewable energy"
    //   when (string): only articles from the last hour, day, week, month or year: 1h,
    //     1d, 7d, 30d or 1y; leave out for any time
    //   hl (string): interface language of the results, e.g. en, de, fr, pt-BR
    //   gl (string): country to search from, two-letter code, e.g. us, gb, de
    //   limit (integer): Rows in one page, 1 to 200 (default 50)
    //   offset (integer): Rows to skip before the page starts (default 0)
    //   undefined (string)
    //   undefined (string)
    //   undefined (string)
    public Task<JsonElement> NewsAsync(IDictionary<string, object?> parameters, CancellationToken cancellationToken = default) =>
        GetAsync("/news", parameters, cancellationToken);

    // Google web search: the ranked organic results for a query, in Google's order (up to
    // 30 per call). Each result has its rank (position, counting from 1 across pages), a
    // stable id, title, destination url (url_resolved tells whether url is the page itself
    // or Google's result link), displayed_url, domain, source (site name), snippet, and
    // the date Google shows before the snippet (as displayed, else null). next_start is
    // the start value of the following call.
    //
    // Each successful request uses 25 credits.
    //
    // Parameters:
    //   q (string): search query, e.g. "best hiking boots"
    //   num (integer): how many results to return, 1 to 30; Google shows about 10 per
    //     page, so 20 or 30 reads two or three pages
    //   start (integer): Google result offset: 0 is the first page, 10 the second, and
    //     so on (use next_start from the previous call)
    //   hl (string): interface language of the results, e.g. en, de, fr, pt-BR
    //   gl (string): country to search from, two-letter code, e.g. us, gb, de
    //   limit (integer): Rows in one page, 1 to 200 (default 50)
    //   offset (integer): Rows to skip before the page starts (default 0)
    //   undefined (string)
    //   undefined (string)
    //   undefined (string)
    public Task<JsonElement> SearchAsync(IDictionary<string, object?> parameters, CancellationToken cancellationToken = default) =>
        GetAsync("/search", parameters, cancellationToken);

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
