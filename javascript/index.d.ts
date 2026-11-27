export declare const DEMO_KEY: string;

export interface ClientOptions {
  /** Your maviapi API key. Default: the MAVIAPI_API_KEY environment variable, then the shared demo key. */
  apiKey?: string;
  baseUrl?: string;
  /** Milliseconds. Default 120000. */
  timeout?: number;
  fetch?: typeof fetch;
}

/** An error status answered by the API. */
export declare class ApiError extends Error {
  status: number;
  code: string;
  constructor(status: number, code: string, message: string);
}

export interface NewsParams {
  /**
   * search query, e.g. "renewable energy"
   */
  "q"?: string;
  /**
   * only articles from the last hour, day, week, month or year: 1h, 1d, 7d, 30d or 1y;
   * leave out for any time
   */
  "when"?: string;
  /**
   * interface language of the results, e.g. en, de, fr, pt-BR
   */
  "hl"?: string;
  /**
   * country to search from, two-letter code, e.g. us, gb, de
   */
  "gl"?: string;
  /**
   * Rows in one page, 1 to 200 (default 50)
   */
  "limit"?: number;
  /**
   * Rows to skip before the page starts (default 0)
   */
  "offset"?: number;
  undefined?: string;
  undefined?: string;
  undefined?: string;
}

export interface SearchParams {
  /**
   * search query, e.g. "best hiking boots"
   */
  "q"?: string;
  /**
   * how many results to return, 1 to 30; Google shows about 10 per page, so 20 or 30
   * reads two or three pages
   */
  "num"?: number;
  /**
   * Google result offset: 0 is the first page, 10 the second, and so on (use next_start
   * from the previous call)
   */
  "start"?: number;
  /**
   * interface language of the results, e.g. en, de, fr, pt-BR
   */
  "hl"?: string;
  /**
   * country to search from, two-letter code, e.g. us, gb, de
   */
  "gl"?: string;
  /**
   * Rows in one page, 1 to 200 (default 50)
   */
  "limit"?: number;
  /**
   * Rows to skip before the page starts (default 0)
   */
  "offset"?: number;
  undefined?: string;
  undefined?: string;
  undefined?: string;
}

export declare class GoogleSearchClient {
  constructor(options?: ClientOptions);
  request(path: string, params?: Record<string, unknown>, required?: string[]): Promise<Record<string, any>>;
  /**
   * Recent Google News articles for a search query, in Google News' own order (up to
   * 100). Each article has its position, Google News id, headline, source name, source
   * site and domain, the Google News article link, and published_at (UTC, ISO 8601).
   *
   * Each successful request uses 5 credits.
   *
   * Parameters:
   *   q (string): search query, e.g. "renewable energy"
   *   when (string): only articles from the last hour, day, week, month or year: 1h,
   *     1d, 7d, 30d or 1y; leave out for any time
   *   hl (string): interface language of the results, e.g. en, de, fr, pt-BR
   *   gl (string): country to search from, two-letter code, e.g. us, gb, de
   *   limit (integer): Rows in one page, 1 to 200 (default 50)
   *   offset (integer): Rows to skip before the page starts (default 0)
   *   undefined (string)
   *   undefined (string)
   *   undefined (string)
   */
  news(params?: NewsParams): Promise<Record<string, any>>;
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
   *   q (string): search query, e.g. "best hiking boots"
   *   num (integer): how many results to return, 1 to 30; Google shows about 10 per
   *     page, so 20 or 30 reads two or three pages
   *   start (integer): Google result offset: 0 is the first page, 10 the second, and
   *     so on (use next_start from the previous call)
   *   hl (string): interface language of the results, e.g. en, de, fr, pt-BR
   *   gl (string): country to search from, two-letter code, e.g. us, gb, de
   *   limit (integer): Rows in one page, 1 to 200 (default 50)
   *   offset (integer): Rows to skip before the page starts (default 0)
   *   undefined (string)
   *   undefined (string)
   *   undefined (string)
   */
  search(params?: SearchParams): Promise<Record<string, any>>;
}
