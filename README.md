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
| [`GET /news`](#get-news) | Google News search: recent articles for a query (headline, source, url, published_at), with a selectable time window. | 10 |
| [`GET /search`](#get-search) | Google web search: ranked organic results (title, url, snippet, position) for a query. | 25 |

Try each one in the browser on the [Google Search API page](https://maviapi.com/apis/google?utm_source=github&utm_medium=readme&utm_campaign=sdk-google).

## Authentication

A client takes the key you give it. With none, it reads the `MAVIAPI_API_KEY` environment variable, and then uses the shared demo key (30 requests a minute and 300 a day per network). To get your own, [sign up](https://maviapi.com/sign-up?utm_source=github&utm_medium=readme&utm_campaign=sdk-google) and create a key on the [keys page](https://maviapi.com/dashboard/keys). A successful request uses the credits its endpoint lists; a failed request is free. Plans are on the [pricing page](https://maviapi.com/pricing?utm_source=github&utm_medium=readme&utm_campaign=sdk-google).

## Errors

A request the API answers with an error status raises an `ApiError` (in Go, returns an `*Error`) with the HTTP status, a machine-readable code and a message. In Java it carries the status and the response body.

| Status | Code | Meaning |
|---|---|---|
| 400 | `bad_request` | A parameter is missing or cannot be used. |
| 401 | `missing_api_key` | No API key was sent, or the key is invalid or revoked (`missing_api_key`, `invalid_api_key`). |
| 402 | `credit_limit_reached` | The plan's credits for this period are used up. |
| 403 | `account_banned` | The account that owns the key is suspended. |
| 429 | `rate_limited` | Too many requests for this key (`rate_limited`), or too many at once for its plan (`concurrency_limited`). Wait the number of seconds in `Retry-After`. |
| 502 | `scrape_failed` | The source site could not be read this time. Retrying later usually works. |

## Endpoint reference

Base URL: `https://api.maviapi.com/v1/sites/google`. API version 2026-11-24. The same contract is in [`openapi.json`](openapi.json).

### `GET /news`

Google News search: recent articles for a query (headline, source, url, published_at), with a selectable time window. Up to 100 articles per query.

Each successful request uses 10 credits.

Methods: `news` (Python, JavaScript/TypeScript, PHP, Ruby, Java) · `News` (Go) · `NewsAsync` (C#)

Parameters:

- `q` (string, required): Search query. Example: `renewable energy`.
- `when` (string, optional): Only articles from the last hour, day, week, month or year. Leave out for any time. One of: `1h`, `1d`, `7d`, `30d`, `1y`. Example: `1d`.
- `hl` (string, optional): Interface language of the results, e.g. en, de, fr, pt-BR. Example: `en`.
- `gl` (string, optional): Country to search from (two-letter code), e.g. us, gb, de. Example: `us`.
- `refresh` (boolean, optional): Bypass and repopulate the cache. Example: `false`.
- `limit` (integer, optional): Rows per page of this answer (default 50, max 200). Google returns at most 100 articles per query; narrow it with when. Example: `50`.
- `offset` (integer, optional): Rows to skip within this answer. Example: `0`.

<details>
<summary>Example response</summary>

```json
{
  "data": {
    "query": "renewable energy",
    "when": "1d",
    "hl": "en",
    "gl": "us",
    "count": 100,
    "articles": [
      {
        "position": 1,
        "id": "CBMiakFVX3lxTE...",
        "headline": "Uruguay shows the way on renewable energy",
        "source": "National Catholic Reporter",
        "source_url": "https://www.ncronline.org",
        "domain": "ncronline.org",
        "url": "https://news.google.com/rss/articles/CBMiakFVX3lxTE...?oc=5",
        "published_at": "2026-11-17T10:00:00.000Z"
      }
    ]
  },
  "cached": false,
  "source": "google:news",
  "pagination": {
    "total": 10,
    "limit": 50,
    "offset": 0,
    "count": 10,
    "has_more": false
  }
}
```

</details>

### `GET /search`

Google web search: ranked organic results (title, url, snippet, position) for a query. Up to 30 results per call; use start to page further.

Each successful request uses 25 credits.

Methods: `search` (Python, JavaScript/TypeScript, PHP, Ruby, Java) · `Search` (Go) · `SearchAsync` (C#)

Parameters:

- `q` (string, required): Search query. Example: `best hiking boots`.
- `num` (integer, optional): How many results to return (1 to 30). Google shows about 10 per page, so 20 or 30 reads two or three pages. Example: `10`.
- `start` (integer, optional): Google result offset: 0 is the first page, 10 the second, and so on. Use data.next_start for the next call. Example: `0`.
- `hl` (string, optional): Interface language of the results, e.g. en, de, fr, pt-BR. Example: `en`.
- `gl` (string, optional): Country to search from (two-letter code), e.g. us, gb, de. Example: `us`.
- `refresh` (boolean, optional): Bypass and repopulate the cache. Example: `false`.
- `limit` (integer, optional): Rows per page of this answer (default 50, max 200). One call returns at most num (max 30) results; page further with start. Example: `50`.
- `offset` (integer, optional): Rows to skip within this answer. Example: `0`.

<details>
<summary>Example response</summary>

```json
{
  "data": {
    "query": "best hiking boots",
    "hl": "en",
    "gl": "us",
    "start": 0,
    "count": 10,
    "next_start": 10,
    "results": [
      {
        "position": 1,
        "id": "3f9a1c0d2b7e4a51",
        "title": "Best Hiking Boots of 2026",
        "url": "https://bettertrail.com/outdoor-gear/best-hiking-boots",
        "url_resolved": true,
        "displayed_url": "https://bettertrail.com › outdoor-gear › best-hiking-boots",
        "domain": "bettertrail.com",
        "source": "Better Trail",
        "snippet": "One of the best all-around boots we've tested, the Salomon X Ultra 5 Mid GTX delivers...",
        "date": "12 Aug 2026"
      }
    ]
  },
  "cached": false,
  "source": "google:search",
  "pagination": {
    "total": 10,
    "limit": 50,
    "offset": 0,
    "count": 10,
    "has_more": false
  }
}
```

</details>

## More

- [Google Search API page](https://maviapi.com/apis/google?utm_source=github&utm_medium=readme&utm_campaign=sdk-google): live examples and the changelog.
- [OpenAPI document](https://api.maviapi.com/v1/apis/google/openapi.json) and [Postman collection](https://api.maviapi.com/v1/apis/google/postman.json).
- [maviapi MCP server](https://maviapi.com/docs#mcp): the same API as tools for Claude, Cursor and other AI agents.
- [All maviapi APIs](https://maviapi.com/apis?utm_source=github&utm_medium=readme&utm_campaign=sdk-google). Need a website that is not there? [Ask for it](https://maviapi.com/?utm_source=github&utm_medium=readme&utm_campaign=sdk-google) and get an API for it.

Other unofficial SDKs: [Airbnb](https://github.com/maviapi-sdks/airbnb-unofficial-sdk) · [Booking.com](https://github.com/maviapi-sdks/booking-unofficial-sdk) · [GetYourGuide](https://github.com/maviapi-sdks/getyourguide-unofficial-sdk) · [Kiwi.com](https://github.com/maviapi-sdks/kiwi-unofficial-sdk) · [MarineTraffic](https://github.com/maviapi-sdks/marinetraffic-unofficial-sdk) · [Speedtest](https://github.com/maviapi-sdks/speedtest-unofficial-sdk) · [Trainline](https://github.com/maviapi-sdks/trainline-unofficial-sdk) · [Trendyol](https://github.com/maviapi-sdks/trendyol-unofficial-sdk) · [Tripadvisor](https://github.com/maviapi-sdks/tripadvisor-unofficial-sdk) · [Yemeksepeti](https://github.com/maviapi-sdks/yemeksepeti-unofficial-sdk)

## License

MIT. See [LICENSE](LICENSE).
