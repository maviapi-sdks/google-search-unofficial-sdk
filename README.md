# Google Search Unofficial SDK

Unofficial **Google Search API** client for Python, JavaScript/TypeScript, Go, PHP, Ruby, Java and C#. Google Search as JSON: ranked web results and news search for any query.

- **2 endpoints**, each returning JSON, with one method per endpoint in every language.
- **Works with no setup.** With no key, a client uses a shared demo key (30 requests a minute and 300 a day per network).
- **Your own key lifts the limit.** [Create a free key](https://maviapi.com/sign-up?utm_source=github&utm_medium=readme&utm_campaign=sdk-google): a 7-day trial with 5,000 credits, no card.
- **Kept working.** The API is hosted by [maviapi](https://maviapi.com/apis/google?utm_source=github&utm_medium=readme&utm_campaign=sdk-google), which monitors it and repairs it when the website changes.

> This project is not affiliated with, endorsed by or sponsored by Google Search (google.com). All trademarks belong to their owners.

## Quick start

### Python

```bash
pip install "git+https://github.com/maviapi-sdks/google-search-unofficial-sdk#subdirectory=python"
```

```python
from google_search_sdk import GoogleSearchClient

client = GoogleSearchClient()  # or GoogleSearchClient("mvk_live_...")
result = client.search(q="best hiking boots")
print(result)
```

### JavaScript / TypeScript

```bash
npm install github:maviapi-sdks/google-search-unofficial-sdk
```

```javascript
import { GoogleSearchClient } from "google-search-unofficial-sdk";

const client = new GoogleSearchClient(); // or new GoogleSearchClient({ apiKey: "mvk_live_..." })
const result = await client.search({ q: "best hiking boots" });
console.log(result);
```

### Go

```bash
go get github.com/maviapi-sdks/google-search-unofficial-sdk
```

```go
package main

import (
	"context"
	"fmt"
	"log"

	googlesearch "github.com/maviapi-sdks/google-search-unofficial-sdk"
)

func main() {
	client := googlesearch.New("") // or googlesearch.New("mvk_live_...")
	result, err := client.Search(context.Background(), googlesearch.Params{"q": "best hiking boots"})
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(string(result))
}
```

### PHP

```bash
composer config repositories.google-search-unofficial-sdk vcs https://github.com/maviapi-sdks/google-search-unofficial-sdk
composer require maviapi-sdks/google-search-unofficial-sdk:dev-main
```

```php
<?php

require 'vendor/autoload.php';

use GoogleSearchSdk\GoogleSearchClient;

$client = new GoogleSearchClient(); // or new GoogleSearchClient('mvk_live_...')
$result = $client->search(q: 'best hiking boots');
print_r($result);
```

### Ruby

```ruby
# Gemfile
gem "google_search_sdk", git: "https://github.com/maviapi-sdks/google-search-unofficial-sdk", branch: "main"
```

```ruby
require "google_search_sdk"

client = GoogleSearchSdk::Client.new # or GoogleSearchSdk::Client.new(api_key: "mvk_live_...")
result = client.search(q: "best hiking boots")
puts result
```

### Java

```xml
<!-- pom.xml: the JitPack repository, then the dependency -->
<repository>
  <id>jitpack.io</id>
  <url>https://jitpack.io</url>
</repository>

<dependency>
  <groupId>com.github.maviapi-sdks</groupId>
  <artifactId>google-search-unofficial-sdk</artifactId>
  <version>main-SNAPSHOT</version>
</dependency>
```

The client is one file with no dependencies, so you can also copy [`GoogleSearchClient.java`](java/src/main/java/com/maviapi/googlesearch/GoogleSearchClient.java) into your project.

```java
import com.maviapi.googlesearch.GoogleSearchClient;
import java.util.Map;

public class Example {
    public static void main(String[] args) {
        GoogleSearchClient client = new GoogleSearchClient(); // or new GoogleSearchClient("mvk_live_...")
        String json = client.search(Map.of("q", "best hiking boots"));
        System.out.println(json);
    }
}
```

### C#

```bash
git clone https://github.com/maviapi-sdks/google-search-unofficial-sdk
dotnet add reference google-search-unofficial-sdk/csharp/GoogleSearchSdk.csproj
```

The client is one file with no dependencies, so you can also copy [`GoogleSearchClient.cs`](csharp/GoogleSearchClient.cs) into your project.

```csharp
using GoogleSearchSdk;

var client = new GoogleSearchClient(); // or new GoogleSearchClient("mvk_live_...")
var result = await client.SearchAsync(new Dictionary<string, object?> { ["q"] = "best hiking boots" });
Console.WriteLine(result);
```

## Endpoints

| Endpoint | What it returns | Credits per call |
|---|---|---|
| [`GET /news`](#get-news) | Recent Google News articles for a search query, in Google News' own order. | 5 |
| [`GET /search`](#get-search) | Google web search: the ranked organic results for a query, in Google's order. | 25 |

Try each one in the browser on the [Google Search API page](https://maviapi.com/apis/google?utm_source=github&utm_medium=readme&utm_campaign=sdk-google).

## Authentication

A client takes the key you give it. With none, it reads the `MAVIAPI_API_KEY` environment variable, and then uses the shared demo key (30 requests a minute and 300 a day per network). To get your own, [sign up](https://maviapi.com/sign-up?utm_source=github&utm_medium=readme&utm_campaign=sdk-google) and create a key on the [keys page](https://maviapi.com/dashboard/keys). A successful request uses the credits its endpoint lists; a failed request is free. Plans are on the [pricing page](https://maviapi.com/pricing?utm_source=github&utm_medium=readme&utm_campaign=sdk-google).

## Errors

A request the API answers with an error status raises an `ApiError` (in Go, returns an `*Error`) with the HTTP status, a machine-readable code and a message. In Java it carries the status and the response body.

| Status | Code | Meaning |
|---|---|---|
| 400 | `bad_request` | A parameter is missing or cannot be used (`bad_request`), or, with the `x-maviapi-strict: 1` request header, a query param the operation does not take was sent (`unknown_param`, with the names in `params`). |
| 401 | `missing_api_key` | No API key was sent, or the key is invalid or revoked (`missing_api_key`, `invalid_api_key`). |
| 402 | `credit_limit_reached` | The plan's credits for this period are used up. |
| 403 | `account_banned` | The account that owns the key is suspended. |
| 410 | `cursor_expired` | The stored copy of the list this cursor walks is gone. Start the list again without cursor. |
| 429 | `rate_limited` | Too many requests for this key (`rate_limited`), or too many at once for its plan (`concurrency_limited`). Wait the number of seconds in `Retry-After`. |
| 502 | `scrape_failed` | The source site could not be read this time. Retrying later usually works. |

## Endpoint reference

Base URL: `https://api.maviapi.com/v1/sites/google`. API version 2026-12-03. The same contract is in [`openapi.json`](openapi.json).

### `GET /news`

Recent Google News articles for a search query, in Google News' own order.

Up to 100 articles. published_at is UTC, ISO 8601.

Each successful request uses 5 credits.

An answer is kept up to 6 hours and given again to the same request; `age` (or the `Age` header) says how old it is. Send `max_age` in seconds for a younger one, or `max_age=0` to read the site now.

Methods: `news` (Python, JavaScript/TypeScript, PHP, Ruby, Java) · `News` (Go) · `NewsAsync` (C#)

Parameters:

- `q` (string, optional): search query, e.g. "renewable energy". Example: `renewable energy`.
- `when` (string, optional): only articles from the last hour, day, week, month or year: 1h, 1d, 7d, 30d or 1y; leave out for any time.
- `hl` (string, optional): interface language of the results, e.g. en, de, fr, pt-BR. Example: `en`.
- `gl` (string, optional): country to search from, two-letter code, e.g. us, gb, de. Example: `us`.
- `limit` (integer, optional): Rows in one page, 1 to 200 (default 50).
- `offset` (integer, optional): Rows to skip before the page starts (default 0).
- `fields` (string, optional): Row fields to keep in a list answer, comma separated (at most 50). A dot reaches into an object, or into each object of an array (venue.city). A name no row has is a 400 that lists the fields a row has.
- `cursor` (string, optional): pagination.next_cursor of the previous page, sent with the same other params: the next page of the same stored copy of the list, so a walk never skips or repeats a row when the cache refreshes or the site reorders. A cursor for other params is 400 invalid_cursor; a copy that is gone is 410 cursor_expired (start again without cursor).
- `max_age` (integer, optional): Serve a stored answer only when it was read at most this many seconds ago (0 to 86400); older, the site is read again. Without it a stored answer is served up to the operation's x-maviapi-stored-for seconds old. 0 is refresh=true. Any other value is 400 invalid_max_age.

<details>
<summary>Example response</summary>

```json
{
  "data": {
    "query": "renewable energy",
    "when": null,
    "hl": "en",
    "gl": "us",
    "count": 92,
    "articles": [
      {
        "position": 1,
        "id": "CBMirAFBVV95cUxNbFB3LTk5cXZIUmtKSXp1Z2RqQlVhRjhSc1hDYnpOMmY1NEVKbDBldnBQN2pUMEtGbDNMc2szemp4RzVQM2paZkNUSWxtZ1BtaUZCaEVqcHYxczBlZ2dYcTVFVFo3TXFZNGdJTUFocTJpTnpXSHV4WHdPa3g4NnZjRjNzUTNObjVNc0dGLUZfX251MGRXWnlmUmZKckhoeE9vSVRnRWhfbVFQV1NU0gGyAUFVX3lxTE44ZWZ5QXk0ZTI0UzA3UmVPc0FNRzFtNjRpNUJsZS0zUU51RUNKbGN4MTVuZlVSSi1kV0J1YXB0YUxQNDlOV1FUeFZ5TkdrWi13Q2Vtbjl5NVA1RHpuZFVzMWcwQ0VGT1oySUtIdUhGbzZoWWNMMzRjT2JvRmNCTW5HN0dLSUhYbmpGNHFHTHNjZEVRVFk5M1pRb1V1T1piRGhIN2c0Sk1CNjdTN0hoSXdjTWc",
        "headline": "How bipartisan permitting bill could reshape the energy landscape, including data centers",
        "source": "ABC News - Breaking News, Latest News and Videos",
        "source_url": "https://abcnews.com",
        "domain": "abcnews.com",
        "url": "https://news.google.com/rss/articles/CBMirAFBVV95cUxNbFB3LTk5cXZIUmtKSXp1Z2RqQlVhRjhSc1hDYnpOMmY1NEVKbDBldnBQN2pUMEtGbDNMc2szemp4RzVQM2paZkNUSWxtZ1BtaUZCaEVqcHYxczBlZ2dYcTVFVFo3TXFZNGdJTUFocTJpTnpXSHV4WHdPa3g4NnZjRjNzUTNObjVNc0dGLUZfX251MGRXWnlmUmZKckhoeE9vSVRnRWhfbVFQV1NU0gGyAUFVX3lxTE44ZWZ5QXk0ZTI0UzA3UmVPc0FNRzFtNjRpNUJsZS0zUU51RUNKbGN4MTVuZlVSSi1kV0J1YXB0YUxQNDlOV1FUeFZ5TkdrWi13Q2Vtbjl5NVA1RHpuZFVzMWcwQ0VGT1oySUtIdUhGbzZoWWNMMzRjT2JvRmNCTW5HN0dLSUhYbmpGNHFHTHNjZEVRVFk5M1pRb1V1T1piRGhIN2c0Sk1CNjdTN0hoSXdjTWc?oc=5",
        "published_at": "2026-12-02T18:46:35.000Z"
      }
    ],
    "pagination": {
      "count": 92,
      "has_more": false,
      "next_cursor": null
    },
    "fetched_at": "2026-12-03T07:51:44.460Z",
    "age": 0
  },
  "cached": null,
  "source": null,
  "pagination": {
    "total": null,
    "limit": null,
    "offset": null,
    "count": null,
    "has_more": null,
    "next_cursor": null
  },
  "fetched_at": "2026-11-25T09:30:00.000Z",
  "age": 0
}
```

</details>

### `GET /search`

Google web search: the ranked organic results for a query, in Google's order.

Up to 30 results per call. position counts from 1 across pages. url_resolved tells whether url is the page itself or Google's result link. The date Google shows before the snippet is given as displayed, else null. next_start is the start value of the following call.

Each successful request uses 25 credits.

An answer is kept up to 6 hours and given again to the same request; `age` (or the `Age` header) says how old it is. Send `max_age` in seconds for a younger one, or `max_age=0` to read the site now.

Methods: `search` (Python, JavaScript/TypeScript, PHP, Ruby, Java) · `Search` (Go) · `SearchAsync` (C#)

Parameters:

- `q` (string, optional): search query, e.g. "best hiking boots". Example: `best hiking boots`.
- `num` (integer, optional): how many results to return, 1 to 30; Google shows about 10 per page, so 20 or 30 reads two or three pages. Example: `10`.
- `start` (integer, optional): Google result offset: 0 is the first page, 10 the second, and so on (use next_start from the previous call). Example: `0`.
- `hl` (string, optional): interface language of the results, e.g. en, de, fr, pt-BR. Example: `en`.
- `gl` (string, optional): country to search from, two-letter code, e.g. us, gb, de. Example: `us`.
- `limit` (integer, optional): Rows in one page, 1 to 200 (default 50).
- `offset` (integer, optional): Rows to skip before the page starts (default 0).
- `fields` (string, optional): Row fields to keep in a list answer, comma separated (at most 50). A dot reaches into an object, or into each object of an array (venue.city). A name no row has is a 400 that lists the fields a row has.
- `cursor` (string, optional): pagination.next_cursor of the previous page, sent with the same other params: the next page of the same stored copy of the list, so a walk never skips or repeats a row when the cache refreshes or the site reorders. A cursor for other params is 400 invalid_cursor; a copy that is gone is 410 cursor_expired (start again without cursor).
- `max_age` (integer, optional): Serve a stored answer only when it was read at most this many seconds ago (0 to 86400); older, the site is read again. Without it a stored answer is served up to the operation's x-maviapi-stored-for seconds old. 0 is refresh=true. Any other value is 400 invalid_max_age.

<details>
<summary>Example response</summary>

```json
{
  "data": {
    "query": "best hiking boots",
    "hl": "en",
    "gl": "us",
    "start": 0,
    "count": 9,
    "next_start": 10,
    "results": [
      {
        "position": 1,
        "id": "a9156317db4e4142",
        "title": "Best Hiking Boots of 2026",
        "url": "https://bettertrail.com/outdoor-gear/best-hiking-boots",
        "url_resolved": true,
        "displayed_url": "https://bettertrail.com › outdoor-gear › best-hiking-boots",
        "domain": "bettertrail.com",
        "source": "Better Trail",
        "snippet": "See the best hiking boots of 2026, field-tested by our team of experts, from top brands like Hoka, Merrell, Salomon, La Sportiva, Keen, ...",
        "date": "Nov 23, 2026"
      }
    ],
    "pagination": {
      "count": 9,
      "has_more": false,
      "next_cursor": null
    },
    "fetched_at": "2026-12-03T07:51:50.066Z",
    "age": 0
  },
  "cached": null,
  "source": null,
  "pagination": {
    "total": null,
    "limit": null,
    "offset": null,
    "count": null,
    "has_more": null,
    "next_cursor": null
  },
  "fetched_at": "2026-11-25T09:30:00.000Z",
  "age": 0
}
```

</details>

## More

- [Google Search API page](https://maviapi.com/apis/google?utm_source=github&utm_medium=readme&utm_campaign=sdk-google): live examples and the changelog.
- [OpenAPI document](https://api.maviapi.com/v1/apis/google/openapi.json) and [Postman collection](https://api.maviapi.com/v1/apis/google/postman.json).
- [maviapi MCP server](https://maviapi.com/docs#mcp): the same API as tools for Claude, Cursor and other AI agents.
- [All maviapi APIs](https://maviapi.com/apis?utm_source=github&utm_medium=readme&utm_campaign=sdk-google). Need a website that is not there? [Ask for it](https://maviapi.com/?utm_source=github&utm_medium=readme&utm_campaign=sdk-google) and get an API for it.

Other unofficial SDKs: [Airbnb](https://github.com/maviapi-sdks/airbnb-unofficial-sdk) · [Amazon Türkiye](https://github.com/maviapi-sdks/amazon-tr-unofficial-sdk) · [Booking.com](https://github.com/maviapi-sdks/booking-unofficial-sdk) · [Brave Search](https://github.com/maviapi-sdks/search-brave-unofficial-sdk) · [FlightList](https://github.com/maviapi-sdks/flightlist-unofficial-sdk) · [GetYourGuide](https://github.com/maviapi-sdks/getyourguide-unofficial-sdk) · [Google Maps](https://github.com/maviapi-sdks/google-maps-unofficial-sdk) · [Hepsiburada](https://github.com/maviapi-sdks/hepsiburada-unofficial-sdk) · [Instagram](https://github.com/maviapi-sdks/instagram-unofficial-sdk) · [Kiwi.com](https://github.com/maviapi-sdks/kiwi-unofficial-sdk) · [Madrid Cultural Agenda](https://github.com/maviapi-sdks/madrid-cultural-agenda-unofficial-sdk) · [MarineTraffic](https://github.com/maviapi-sdks/marinetraffic-unofficial-sdk) · [Speedtest](https://github.com/maviapi-sdks/speedtest-unofficial-sdk) · [Trainline](https://github.com/maviapi-sdks/trainline-unofficial-sdk) · [Trendyol](https://github.com/maviapi-sdks/trendyol-unofficial-sdk) · [Tripadvisor](https://github.com/maviapi-sdks/tripadvisor-unofficial-sdk) · [Yemeksepeti](https://github.com/maviapi-sdks/yemeksepeti-unofficial-sdk) · [YouTube](https://github.com/maviapi-sdks/youtube-unofficial-sdk)

## License

MIT. See [LICENSE](LICENSE).
