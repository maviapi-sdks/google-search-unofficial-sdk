<?php

// Unofficial Google Search API client for PHP.
// Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google

declare(strict_types=1);

namespace GoogleSearchSdk;

/** An error status answered by the API. */
class ApiError extends \RuntimeException
{
    public function __construct(
        public readonly int $status,
        public readonly string $errorCode,
        string $message,
    ) {
        parent::__construct("$status $errorCode: $message", $status);
    }
}

class GoogleSearchClient
{
    public const DEMO_KEY = 'mvk_test_playground_5f3c1a8d';

    private string $apiKey;
    private string $baseUrl;

    /**
     * With no $apiKey it uses the MAVIAPI_API_KEY environment variable, then the
     * shared demo key.
     */
    public function __construct(?string $apiKey = null, ?string $baseUrl = null, private int $timeout = 120)
    {
        $this->apiKey = $apiKey ?: (getenv('MAVIAPI_API_KEY') ?: self::DEMO_KEY);
        $root = $baseUrl ?: (getenv('MAVIAPI_BASE_URL') ?: 'https://api.maviapi.com');
        $this->baseUrl = rtrim($root, '/') . '/v1/sites/google';
    }

    /**
     * Google News search: recent articles for a query (headline, source, url,
     * published_at), with a selectable time window. Up to 100 articles per query.
     *
     * Each successful request uses 10 credits.
     *
     * Parameters:
     *   $q (string, required): Search query
     *   $when (string): Only articles from the last hour, day, week, month or year.
     *     Leave out for any time. One of: 1h, 1d, 7d, 30d, 1y
     *   $hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
     *   $gl (string): Country to search from (two-letter code), e.g. us, gb, de
     *   $refresh (boolean): Bypass and repopulate the cache
     *   $limit (integer): Rows per page of this answer (default 50, max 200). Google
     *     returns at most 100 articles per query; narrow it with when
     *   $offset (integer): Rows to skip within this answer
     *
     * @return array<string, mixed>
     */
    public function news(string $q, ?string $when = null, ?string $hl = null, ?string $gl = null, ?bool $refresh = null, ?int $limit = null, ?int $offset = null): array
    {
        return $this->get('/news', ['q' => $q, 'when' => $when, 'hl' => $hl, 'gl' => $gl, 'refresh' => $refresh, 'limit' => $limit, 'offset' => $offset]);
    }

    /**
     * Google web search: ranked organic results (title, url, snippet, position) for a
     * query. Up to 30 results per call; use start to page further.
     *
     * Each successful request uses 25 credits.
     *
     * Parameters:
     *   $q (string, required): Search query
     *   $num (integer): How many results to return (1 to 30). Google shows about 10 per
     *     page, so 20 or 30 reads two or three pages
     *   $start (integer): Google result offset: 0 is the first page, 10 the second, and
     *     so on. Use data.next_start for the next call
     *   $hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
     *   $gl (string): Country to search from (two-letter code), e.g. us, gb, de
     *   $refresh (boolean): Bypass and repopulate the cache
     *   $limit (integer): Rows per page of this answer (default 50, max 200). One call
     *     returns at most num (max 30) results; page further with start
     *   $offset (integer): Rows to skip within this answer
     *
     * @return array<string, mixed>
     */
    public function search(string $q, ?int $num = null, ?int $start = null, ?string $hl = null, ?string $gl = null, ?bool $refresh = null, ?int $limit = null, ?int $offset = null): array
    {
        return $this->get('/search', ['q' => $q, 'num' => $num, 'start' => $start, 'hl' => $hl, 'gl' => $gl, 'refresh' => $refresh, 'limit' => $limit, 'offset' => $offset]);
    }

    /**
     * @param array<string, scalar|null> $params
     * @return array<string, mixed>
     */
    private function get(string $path, array $params): array
    {
        $query = [];
        foreach ($params as $name => $value) {
            if ($value === null) {
                continue;
            }
            $text = is_bool($value) ? ($value ? 'true' : 'false') : (string) $value;
            $token = '{' . $name . '}';
            if (str_contains($path, $token)) {
                $path = str_replace($token, rawurlencode($text), $path);
            } else {
                $query[$name] = $text;
            }
        }
        $curl = curl_init($this->baseUrl . $path . ($query ? '?' . http_build_query($query) : ''));
        curl_setopt_array($curl, [
            CURLOPT_RETURNTRANSFER => true,
            CURLOPT_TIMEOUT => $this->timeout,
            CURLOPT_USERAGENT => 'google-search-unofficial-sdk/0.1.0 (php)',
            CURLOPT_HTTPHEADER => ['Authorization: Bearer ' . $this->apiKey, 'Accept: application/json'],
        ]);
        $body = curl_exec($curl);
        if ($body === false) {
            throw new ApiError(0, 'network_error', curl_error($curl));
        }
        $status = curl_getinfo($curl, CURLINFO_RESPONSE_CODE);
        $data = json_decode($body, true);
        if ($status >= 400) {
            $detail = is_array($data) ? $data : [];
            throw new ApiError(
                $status,
                (string) ($detail['error'] ?? 'http_error'),
                (string) ($detail['message'] ?? substr($body, 0, 200)),
            );
        }
        return is_array($data) ? $data : [];
    }
}
