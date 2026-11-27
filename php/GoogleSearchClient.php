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
     * Recent Google News articles for a search query, in Google News' own order (up to
     * 100). Each article has its position, Google News id, headline, source name, source
     * site and domain, the Google News article link, and published_at (UTC, ISO 8601).
     *
     * Each successful request uses 5 credits.
     *
     * Parameters:
     *   $q (string): search query, e.g. "renewable energy"
     *   $when (string): only articles from the last hour, day, week, month or year: 1h,
     *     1d, 7d, 30d or 1y; leave out for any time
     *   $hl (string): interface language of the results, e.g. en, de, fr, pt-BR
     *   $gl (string): country to search from, two-letter code, e.g. us, gb, de
     *   $limit (integer): Rows in one page, 1 to 200 (default 50)
     *   $offset (integer): Rows to skip before the page starts (default 0)
     *   $undefined (string)
     *   $undefined (string)
     *   $undefined (string)
     *
     * @return array<string, mixed>
     */
    public function news(?string $q = null, ?string $when = null, ?string $hl = null, ?string $gl = null, ?int $limit = null, ?int $offset = null, ?string $undefined = null, ?string $undefined = null, ?string $undefined = null): array
    {
        return $this->get('/news', ['q' => $q, 'when' => $when, 'hl' => $hl, 'gl' => $gl, 'limit' => $limit, 'offset' => $offset, undefined => $undefined, undefined => $undefined, undefined => $undefined]);
    }

    /**
     * Google web search: the ranked organic results for a query, in Google's order (up to
     * 30 per call). Each result has its rank (position, counting from 1 across pages), a
     * stable id, title, destination url (url_resolved tells whether url is the page itself
     * or Google's result link), displayed_url, domain, source (site name), snippet, and
     * the date Google shows before the snippet (as displayed, else null). next_start is
     * the start value of the following call.
     *
     * Each successful request uses 25 credits.
     *
     * Parameters:
     *   $q (string): search query, e.g. "best hiking boots"
     *   $num (integer): how many results to return, 1 to 30; Google shows about 10 per
     *     page, so 20 or 30 reads two or three pages
     *   $start (integer): Google result offset: 0 is the first page, 10 the second, and
     *     so on (use next_start from the previous call)
     *   $hl (string): interface language of the results, e.g. en, de, fr, pt-BR
     *   $gl (string): country to search from, two-letter code, e.g. us, gb, de
     *   $limit (integer): Rows in one page, 1 to 200 (default 50)
     *   $offset (integer): Rows to skip before the page starts (default 0)
     *   $undefined (string)
     *   $undefined (string)
     *   $undefined (string)
     *
     * @return array<string, mixed>
     */
    public function search(?string $q = null, ?int $num = null, ?int $start = null, ?string $hl = null, ?string $gl = null, ?int $limit = null, ?int $offset = null, ?string $undefined = null, ?string $undefined = null, ?string $undefined = null): array
    {
        return $this->get('/search', ['q' => $q, 'num' => $num, 'start' => $start, 'hl' => $hl, 'gl' => $gl, 'limit' => $limit, 'offset' => $offset, undefined => $undefined, undefined => $undefined, undefined => $undefined]);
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
