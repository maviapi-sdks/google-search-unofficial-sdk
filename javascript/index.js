// Unofficial Google Search API client for JavaScript and TypeScript.
// Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google

export const DEMO_KEY = "mvk_test_playground_5f3c1a8d";

/** An error status answered by the API. */
export class ApiError extends Error {
  constructor(status, code, message) {
    super(`${status} ${code}: ${message}`);
    this.name = "ApiError";
    this.status = status;
    this.code = code;
  }
}

export class GoogleSearchClient {
  /**
   * With no apiKey it uses the MAVIAPI_API_KEY environment variable, then the
   * shared demo key.
   */
  constructor({ apiKey, baseUrl, timeout = 120_000, fetch: fetcher } = {}) {
    const env = globalThis.process?.env ?? {};
    this.apiKey = apiKey || env.MAVIAPI_API_KEY || DEMO_KEY;
    let root = baseUrl || env.MAVIAPI_BASE_URL || "https://api.maviapi.com";
    while (root.endsWith("/")) root = root.slice(0, -1);
    this.baseUrl = root + "/v1/sites/google";
    this.timeout = timeout;
    this.fetch = fetcher ?? ((...args) => globalThis.fetch(...args));
  }

  /**
   * Recent Google News articles for a search query, in Google News' own order (up to
   * 100). Each article has its position, Google News id, headline, source name, source
   * site and domain, the Google News article link, and published_at (UTC, ISO 8601).
   *
   * Each successful request uses 5 credits.
   */
  news(params = {}) {
    return this.request("/news", params, []);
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
   */
  search(params = {}) {
    return this.request("/search", params, []);
  }

  /** GET one endpoint path. Parameters named in the path go there, the rest in the query. */
  async request(path, params = {}, required = []) {
    for (const name of required) {
      if (params[name] == null) throw new TypeError(`Missing required parameter: ${name}`);
    }
    const query = new URLSearchParams();
    for (const [name, value] of Object.entries(params)) {
      if (value == null) continue;
      const token = `{${name}}`;
      if (path.includes(token)) path = path.replace(token, encodeURIComponent(String(value)));
      else query.set(name, String(value));
    }
    const search = query.toString();
    const response = await this.fetch(this.baseUrl + path + (search ? `?${search}` : ""), {
      headers: {
        Authorization: `Bearer ${this.apiKey}`,
        Accept: "application/json",
        "User-Agent": "google-search-unofficial-sdk/0.1.0 (javascript)",
      },
      signal: AbortSignal.timeout(this.timeout),
    });
    const text = await response.text();
    let body = null;
    try {
      body = JSON.parse(text);
    } catch {}
    if (!response.ok) {
      throw new ApiError(response.status, body?.error ?? "http_error", body?.message ?? text.slice(0, 200));
    }
    return body;
  }
}
