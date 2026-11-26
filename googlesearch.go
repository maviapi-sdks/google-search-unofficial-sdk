// Package googlesearch is an unofficial Google Search API client.
//
// Google Search as JSON: ranked web results and news search for any query.
//
// Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google
package googlesearch

import (
	"context"
	"encoding/json"
	"fmt"
	"io"
	"net/http"
	"net/url"
	"os"
	"strings"
	"time"
)

const (
	Version = "0.1.0"
	// DemoKey is the shared demo key a client uses when it is given no key.
	DemoKey = "mvk_test_playground_5f3c1a8d"
)

// Params are an endpoint's parameters by name. Those named in the endpoint's
// path go there, the rest in the query string.
type Params map[string]any

// Error is an error status answered by the API.
type Error struct {
	Status  int
	Code    string
	Message string
}

func (e *Error) Error() string { return fmt.Sprintf("%d %s: %s", e.Status, e.Code, e.Message) }

// Client calls the Google Search API. Its fields may be changed after New.
type Client struct {
	APIKey     string
	BaseURL    string
	HTTPClient *http.Client
}

// New returns a client. With an empty apiKey it uses the MAVIAPI_API_KEY
// environment variable, then the shared demo key.
func New(apiKey string) *Client {
	if apiKey == "" {
		apiKey = os.Getenv("MAVIAPI_API_KEY")
	}
	if apiKey == "" {
		apiKey = DemoKey
	}
	root := os.Getenv("MAVIAPI_BASE_URL")
	if root == "" {
		root = "https://api.maviapi.com"
	}
	return &Client{
		APIKey:     apiKey,
		BaseURL:    strings.TrimRight(root, "/") + "/v1/sites/google",
		HTTPClient: &http.Client{Timeout: 120 * time.Second},
	}
}

// News: Google News search: recent articles for a query (headline, source, url,
// published_at), with a selectable time window. Up to 100 articles per query.
//
// Each successful request uses 10 credits.
//
// Parameters:
//
//   - q (string, required): Search query
//   - when (string): Only articles from the last hour, day, week, month or year. Leave
//     out for any time. One of: 1h, 1d, 7d, 30d, 1y
//   - hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
//   - gl (string): Country to search from (two-letter code), e.g. us, gb, de
//   - refresh (boolean): Bypass and repopulate the cache
//   - limit (integer): Rows per page of this answer (default 50, max 200). Google
//     returns at most 100 articles per query; narrow it with when
//   - offset (integer): Rows to skip within this answer
func (c *Client) News(ctx context.Context, params Params) (json.RawMessage, error) {
	return c.get(ctx, "/news", params, "q")
}

// Search: Google web search: ranked organic results (title, url, snippet, position) for a
// query. Up to 30 results per call; use start to page further.
//
// Each successful request uses 25 credits.
//
// Parameters:
//
//   - q (string, required): Search query
//   - num (integer): How many results to return (1 to 30). Google shows about 10 per
//     page, so 20 or 30 reads two or three pages
//   - start (integer): Google result offset: 0 is the first page, 10 the second, and
//     so on. Use data.next_start for the next call
//   - hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
//   - gl (string): Country to search from (two-letter code), e.g. us, gb, de
//   - refresh (boolean): Bypass and repopulate the cache
//   - limit (integer): Rows per page of this answer (default 50, max 200). One call
//     returns at most num (max 30) results; page further with start
//   - offset (integer): Rows to skip within this answer
func (c *Client) Search(ctx context.Context, params Params) (json.RawMessage, error) {
	return c.get(ctx, "/search", params, "q")
}

func (c *Client) get(ctx context.Context, path string, params Params, required ...string) (json.RawMessage, error) {
	for _, name := range required {
		if params[name] == nil {
			return nil, fmt.Errorf("missing required parameter: %s", name)
		}
	}
	query := url.Values{}
	for name, value := range params {
		if value == nil {
			continue
		}
		text := fmt.Sprint(value)
		if token := "{" + name + "}"; strings.Contains(path, token) {
			path = strings.ReplaceAll(path, token, url.PathEscape(text))
		} else {
			query.Set(name, text)
		}
	}
	target := c.BaseURL + path
	if len(query) > 0 {
		target += "?" + query.Encode()
	}
	req, err := http.NewRequestWithContext(ctx, http.MethodGet, target, nil)
	if err != nil {
		return nil, err
	}
	req.Header.Set("Authorization", "Bearer "+c.APIKey)
	req.Header.Set("Accept", "application/json")
	req.Header.Set("User-Agent", "google-search-unofficial-sdk/0.1.0 (go)")
	res, err := c.HTTPClient.Do(req)
	if err != nil {
		return nil, err
	}
	defer res.Body.Close()
	body, err := io.ReadAll(res.Body)
	if err != nil {
		return nil, err
	}
	if res.StatusCode >= 400 {
		failure := &Error{Status: res.StatusCode, Code: "http_error", Message: string(body)}
		var detail struct{ Error, Message string }
		if json.Unmarshal(body, &detail) == nil && detail.Error != "" {
			failure.Code, failure.Message = detail.Error, detail.Message
		}
		return nil, failure
	}
	return body, nil
}
