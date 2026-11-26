// Unofficial Google Search API client for Java 11+.
// Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google

package com.maviapi.googlesearch;

import java.io.IOException;
import java.io.UncheckedIOException;
import java.net.URI;
import java.net.URLEncoder;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.charset.StandardCharsets;
import java.time.Duration;
import java.util.Map;

/** Google Search API client. Every method returns the response body: a JSON document. */
public class GoogleSearchClient {
    public static final String DEMO_KEY = "mvk_test_playground_5f3c1a8d";

    /** An error status answered by the API. Its body is a JSON object with "error" and "message". */
    public static class ApiError extends RuntimeException {
        private final int status;
        private final String body;

        public ApiError(int status, String body) {
            super(status + ": " + body);
            this.status = status;
            this.body = body;
        }

        public int getStatus() {
            return status;
        }

        public String getBody() {
            return body;
        }
    }

    private final String apiKey;
    private final String baseUrl;
    private final HttpClient http = HttpClient.newHttpClient();

    /** Uses the MAVIAPI_API_KEY environment variable, then the shared demo key. */
    public GoogleSearchClient() {
        this(null, null);
    }

    public GoogleSearchClient(String apiKey) {
        this(apiKey, null);
    }

    public GoogleSearchClient(String apiKey, String baseUrl) {
        this.apiKey = first(apiKey, System.getenv("MAVIAPI_API_KEY"), DEMO_KEY);
        String root = first(baseUrl, System.getenv("MAVIAPI_BASE_URL"), "https://api.maviapi.com");
        while (root.endsWith("/")) {
            root = root.substring(0, root.length() - 1);
        }
        this.baseUrl = root + "/v1/sites/google";
    }

    /**
     * Google News search: recent articles for a query (headline, source, url,
     * published_at), with a selectable time window. Up to 100 articles per query.
     *
     * Each successful request uses 10 credits.
     *
     * Parameters:
     *   q (string, required): Search query
     *   when (string): Only articles from the last hour, day, week, month or year. Leave
     *     out for any time. One of: 1h, 1d, 7d, 30d, 1y
     *   hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
     *   gl (string): Country to search from (two-letter code), e.g. us, gb, de
     *   refresh (boolean): Bypass and repopulate the cache
     *   limit (integer): Rows per page of this answer (default 50, max 200). Google
     *     returns at most 100 articles per query; narrow it with when
     *   offset (integer): Rows to skip within this answer
     */
    public String news(Map<String, Object> params) {
        return get("/news", params, "q");
    }

    /**
     * Google web search: ranked organic results (title, url, snippet, position) for a
     * query. Up to 30 results per call; use start to page further.
     *
     * Each successful request uses 25 credits.
     *
     * Parameters:
     *   q (string, required): Search query
     *   num (integer): How many results to return (1 to 30). Google shows about 10 per
     *     page, so 20 or 30 reads two or three pages
     *   start (integer): Google result offset: 0 is the first page, 10 the second, and
     *     so on. Use data.next_start for the next call
     *   hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
     *   gl (string): Country to search from (two-letter code), e.g. us, gb, de
     *   refresh (boolean): Bypass and repopulate the cache
     *   limit (integer): Rows per page of this answer (default 50, max 200). One call
     *     returns at most num (max 30) results; page further with start
     *   offset (integer): Rows to skip within this answer
     */
    public String search(Map<String, Object> params) {
        return get("/search", params, "q");
    }

    private static String first(String... values) {
        for (String value : values) {
            if (value != null && !value.isEmpty()) {
                return value;
            }
        }
        return "";
    }

    private String get(String path, Map<String, Object> params, String... required) {
        for (String name : required) {
            if (params.get(name) == null) {
                throw new IllegalArgumentException("Missing required parameter: " + name);
            }
        }
        StringBuilder query = new StringBuilder();
        for (Map.Entry<String, Object> entry : params.entrySet()) {
            if (entry.getValue() == null) {
                continue;
            }
            String token = "{" + entry.getKey() + "}";
            String text = URLEncoder.encode(String.valueOf(entry.getValue()), StandardCharsets.UTF_8);
            if (path.contains(token)) {
                path = path.replace(token, text.replace("+", "%20"));
            } else {
                query.append(query.length() == 0 ? "?" : "&")
                    .append(URLEncoder.encode(entry.getKey(), StandardCharsets.UTF_8))
                    .append("=")
                    .append(text);
            }
        }
        HttpRequest request = HttpRequest.newBuilder(URI.create(baseUrl + path + query))
            .timeout(Duration.ofSeconds(120))
            .header("Authorization", "Bearer " + apiKey)
            .header("Accept", "application/json")
            .header("User-Agent", "google-search-unofficial-sdk/0.1.0 (java)")
            .GET()
            .build();
        try {
            HttpResponse<String> response = http.send(request, HttpResponse.BodyHandlers.ofString());
            if (response.statusCode() >= 400) {
                throw new ApiError(response.statusCode(), response.body());
            }
            return response.body();
        } catch (IOException e) {
            throw new UncheckedIOException(e);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            throw new IllegalStateException(e);
        }
    }
}
