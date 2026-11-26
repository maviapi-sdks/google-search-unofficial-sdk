"""Unofficial Google Search API client for Python.

Google Search as JSON: ranked web results and news search for any query.

Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google
"""

from __future__ import annotations

import json
import os
import urllib.error
import urllib.parse
import urllib.request
from typing import Any, Dict, Optional

__version__ = "0.1.0"
__all__ = ["GoogleSearchClient", "ApiError", "DEMO_KEY"]

DEMO_KEY = "mvk_test_playground_5f3c1a8d"


class ApiError(Exception):
    """An error status answered by the API."""

    def __init__(self, status: int, code: str, message: str) -> None:
        super().__init__(f"{status} {code}: {message}")
        self.status = status
        self.code = code
        self.message = message


class GoogleSearchClient:
    """Google Search API client.

    With no api_key it uses the MAVIAPI_API_KEY environment variable, then the
    shared demo key.
    """

    def __init__(
        self,
        api_key: Optional[str] = None,
        *,
        base_url: Optional[str] = None,
        timeout: float = 120.0,
    ) -> None:
        self.api_key = api_key or os.environ.get("MAVIAPI_API_KEY") or DEMO_KEY
        root = base_url or os.environ.get("MAVIAPI_BASE_URL") or "https://api.maviapi.com"
        self.base_url = root.rstrip("/") + "/v1/sites/google"
        self.timeout = timeout

    def news(self, *, q: str, when: Optional[str] = None, hl: Optional[str] = None, gl: Optional[str] = None, refresh: Optional[bool] = None, limit: Optional[int] = None, offset: Optional[int] = None) -> Dict[str, Any]:
        """
        Google News search: recent articles for a query (headline, source, url,
        published_at), with a selectable time window. Up to 100 articles per query.

        Each successful request uses 10 credits.

        Parameters:
          q (string, required): Search query
          when (string): Only articles from the last hour, day, week, month or year. Leave
            out for any time. One of: 1h, 1d, 7d, 30d, 1y
          hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
          gl (string): Country to search from (two-letter code), e.g. us, gb, de
          refresh (boolean): Bypass and repopulate the cache
          limit (integer): Rows per page of this answer (default 50, max 200). Google
            returns at most 100 articles per query; narrow it with when
          offset (integer): Rows to skip within this answer
        """
        return self._get("/news", {"q": q, "when": when, "hl": hl, "gl": gl, "refresh": refresh, "limit": limit, "offset": offset})

    def search(self, *, q: str, num: Optional[int] = None, start: Optional[int] = None, hl: Optional[str] = None, gl: Optional[str] = None, refresh: Optional[bool] = None, limit: Optional[int] = None, offset: Optional[int] = None) -> Dict[str, Any]:
        """
        Google web search: ranked organic results (title, url, snippet, position) for a
        query. Up to 30 results per call; use start to page further.

        Each successful request uses 25 credits.

        Parameters:
          q (string, required): Search query
          num (integer): How many results to return (1 to 30). Google shows about 10 per
            page, so 20 or 30 reads two or three pages
          start (integer): Google result offset: 0 is the first page, 10 the second, and
            so on. Use data.next_start for the next call
          hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
          gl (string): Country to search from (two-letter code), e.g. us, gb, de
          refresh (boolean): Bypass and repopulate the cache
          limit (integer): Rows per page of this answer (default 50, max 200). One call
            returns at most num (max 30) results; page further with start
          offset (integer): Rows to skip within this answer
        """
        return self._get("/search", {"q": q, "num": num, "start": start, "hl": hl, "gl": gl, "refresh": refresh, "limit": limit, "offset": offset})

    def _get(self, path: str, params: Dict[str, Any]) -> Dict[str, Any]:
        query = {}
        for name, value in params.items():
            if value is None:
                continue
            text = str(value).lower() if isinstance(value, bool) else str(value)
            token = "{" + name + "}"
            if token in path:
                path = path.replace(token, urllib.parse.quote(text, safe=""))
            else:
                query[name] = text
        url = self.base_url + path + ("?" + urllib.parse.urlencode(query) if query else "")
        request = urllib.request.Request(
            url,
            headers={
                "Authorization": "Bearer " + self.api_key,
                "Accept": "application/json",
                "User-Agent": "google-search-unofficial-sdk/0.1.0 (python)",
            },
        )
        try:
            with urllib.request.urlopen(request, timeout=self.timeout) as response:
                return json.loads(response.read())
        except urllib.error.HTTPError as error:
            body = error.read().decode("utf-8", "replace")
            try:
                detail = json.loads(body)
            except ValueError:
                detail = None
            if not isinstance(detail, dict):
                detail = {}
            raise ApiError(
                error.code,
                str(detail.get("error", "http_error")),
                str(detail.get("message", body[:200])),
            ) from None
