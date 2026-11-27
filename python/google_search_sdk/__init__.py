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

    def news(self, *, q: Optional[str] = None, when: Optional[str] = None, hl: Optional[str] = None, gl: Optional[str] = None, limit: Optional[int] = None, offset: Optional[int] = None, undefined: Optional[str] = None, undefined: Optional[str] = None, undefined: Optional[str] = None) -> Dict[str, Any]:
        """
        Recent Google News articles for a search query, in Google News' own order (up to
        100). Each article has its position, Google News id, headline, source name, source
        site and domain, the Google News article link, and published_at (UTC, ISO 8601).

        Each successful request uses 5 credits.

        Parameters:
          q (string): search query, e.g. "renewable energy"
          when (string): only articles from the last hour, day, week, month or year: 1h,
            1d, 7d, 30d or 1y; leave out for any time
          hl (string): interface language of the results, e.g. en, de, fr, pt-BR
          gl (string): country to search from, two-letter code, e.g. us, gb, de
          limit (integer): Rows in one page, 1 to 200 (default 50)
          offset (integer): Rows to skip before the page starts (default 0)
          undefined (string)
          undefined (string)
          undefined (string)
        """
        return self._get("/news", {"q": q, "when": when, "hl": hl, "gl": gl, "limit": limit, "offset": offset, undefined: undefined, undefined: undefined, undefined: undefined})

    def search(self, *, q: Optional[str] = None, num: Optional[int] = None, start: Optional[int] = None, hl: Optional[str] = None, gl: Optional[str] = None, limit: Optional[int] = None, offset: Optional[int] = None, undefined: Optional[str] = None, undefined: Optional[str] = None, undefined: Optional[str] = None) -> Dict[str, Any]:
        """
        Google web search: the ranked organic results for a query, in Google's order (up to
        30 per call). Each result has its rank (position, counting from 1 across pages), a
        stable id, title, destination url (url_resolved tells whether url is the page itself
        or Google's result link), displayed_url, domain, source (site name), snippet, and
        the date Google shows before the snippet (as displayed, else null). next_start is
        the start value of the following call.

        Each successful request uses 25 credits.

        Parameters:
          q (string): search query, e.g. "best hiking boots"
          num (integer): how many results to return, 1 to 30; Google shows about 10 per
            page, so 20 or 30 reads two or three pages
          start (integer): Google result offset: 0 is the first page, 10 the second, and
            so on (use next_start from the previous call)
          hl (string): interface language of the results, e.g. en, de, fr, pt-BR
          gl (string): country to search from, two-letter code, e.g. us, gb, de
          limit (integer): Rows in one page, 1 to 200 (default 50)
          offset (integer): Rows to skip before the page starts (default 0)
          undefined (string)
          undefined (string)
          undefined (string)
        """
        return self._get("/search", {"q": q, "num": num, "start": start, "hl": hl, "gl": gl, "limit": limit, "offset": offset, undefined: undefined, undefined: undefined, undefined: undefined})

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
