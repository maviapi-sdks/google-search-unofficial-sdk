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
   * Search query
   */
  "q": string;
  /**
   * Only articles from the last hour, day, week, month or year. Leave out for any time.
   * One of: 1h, 1d, 7d, 30d, 1y
   */
  "when"?: string;
  /**
   * Interface language of the results, e.g. en, de, fr, pt-BR
   */
  "hl"?: string;
  /**
   * Country to search from (two-letter code), e.g. us, gb, de
   */
  "gl"?: string;
  /**
   * Bypass and repopulate the cache
   */
  "refresh"?: boolean;
  /**
   * Rows per page of this answer (default 50, max 200). Google returns at most 100
   * articles per query; narrow it with when
   */
  "limit"?: number;
  /**
   * Rows to skip within this answer
   */
  "offset"?: number;
}

export interface SearchParams {
  /**
   * Search query
   */
  "q": string;
  /**
   * How many results to return (1 to 30). Google shows about 10 per page, so 20 or 30
   * reads two or three pages
   */
  "num"?: number;
  /**
   * Google result offset: 0 is the first page, 10 the second, and so on. Use
   * data.next_start for the next call
   */
  "start"?: number;
  /**
   * Interface language of the results, e.g. en, de, fr, pt-BR
   */
  "hl"?: string;
  /**
   * Country to search from (two-letter code), e.g. us, gb, de
   */
  "gl"?: string;
  /**
   * Bypass and repopulate the cache
   */
  "refresh"?: boolean;
  /**
   * Rows per page of this answer (default 50, max 200). One call returns at most num
   * (max 30) results; page further with start
   */
  "limit"?: number;
  /**
   * Rows to skip within this answer
   */
  "offset"?: number;
}

export declare class GoogleSearchClient {
  constructor(options?: ClientOptions);
  request(path: string, params?: Record<string, unknown>, required?: string[]): Promise<Record<string, any>>;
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
  news(params: NewsParams): Promise<Record<string, any>>;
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
  search(params: SearchParams): Promise<Record<string, any>>;
}
