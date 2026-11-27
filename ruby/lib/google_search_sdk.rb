# frozen_string_literal: true

# Unofficial Google Search API client for Ruby.
# Not affiliated with Google Search. Endpoint reference: https://maviapi.com/apis/google

require "json"
require "net/http"
require "uri"

module GoogleSearchSdk
  VERSION = "0.1.0"
  DEMO_KEY = "mvk_test_playground_5f3c1a8d"

  # An error status answered by the API.
  class ApiError < StandardError
    attr_reader :status, :code

    def initialize(status, code, message)
      super("#{status} #{code}: #{message}")
      @status = status
      @code = code
    end
  end

  class Client
    # With no api_key it uses the MAVIAPI_API_KEY environment variable, then the
    # shared demo key.
    def initialize(api_key: nil, base_url: nil, timeout: 120)
      given = ->(*values) { values.find { |value| value && !value.empty? } }
      @api_key = given.call(api_key, ENV["MAVIAPI_API_KEY"], DEMO_KEY)
      root = given.call(base_url, ENV["MAVIAPI_BASE_URL"], "https://api.maviapi.com")
      @base_url = root.sub(%r{/+\z}, "") + "/v1/sites/google"
      @timeout = timeout
    end

    # Recent Google News articles for a search query, in Google News' own order (up to
    # 100). Each article has its position, Google News id, headline, source name, source
    # site and domain, the Google News article link, and published_at (UTC, ISO 8601).
    #
    # Each successful request uses 5 credits.
    #
    # Parameters:
    #   q (string): search query, e.g. "renewable energy"
    #   when (string): only articles from the last hour, day, week, month or year: 1h,
    #     1d, 7d, 30d or 1y; leave out for any time
    #   hl (string): interface language of the results, e.g. en, de, fr, pt-BR
    #   gl (string): country to search from, two-letter code, e.g. us, gb, de
    #   limit (integer): Rows in one page, 1 to 200 (default 50)
    #   offset (integer): Rows to skip before the page starts (default 0)
    #   undefined (string)
    #   undefined (string)
    #   undefined (string)
    def news(**params)
      get("/news", params, %w[])
    end

    # Google web search: the ranked organic results for a query, in Google's order (up to
    # 30 per call). Each result has its rank (position, counting from 1 across pages), a
    # stable id, title, destination url (url_resolved tells whether url is the page itself
    # or Google's result link), displayed_url, domain, source (site name), snippet, and
    # the date Google shows before the snippet (as displayed, else null). next_start is
    # the start value of the following call.
    #
    # Each successful request uses 25 credits.
    #
    # Parameters:
    #   q (string): search query, e.g. "best hiking boots"
    #   num (integer): how many results to return, 1 to 30; Google shows about 10 per
    #     page, so 20 or 30 reads two or three pages
    #   start (integer): Google result offset: 0 is the first page, 10 the second, and
    #     so on (use next_start from the previous call)
    #   hl (string): interface language of the results, e.g. en, de, fr, pt-BR
    #   gl (string): country to search from, two-letter code, e.g. us, gb, de
    #   limit (integer): Rows in one page, 1 to 200 (default 50)
    #   offset (integer): Rows to skip before the page starts (default 0)
    #   undefined (string)
    #   undefined (string)
    #   undefined (string)
    def search(**params)
      get("/search", params, %w[])
    end

    private

    def get(path, params, required)
      params = params.transform_keys(&:to_s)
      missing = required.find { |name| params[name].nil? }
      raise ArgumentError, "missing required parameter: #{missing}" if missing

      query = {}
      params.each do |name, value|
        next if value.nil?

        token = "{#{name}}"
        if path.include?(token)
          path = path.sub(token, URI.encode_www_form_component(value.to_s).gsub("+", "%20"))
        else
          query[name] = value.to_s
        end
      end
      uri = URI(@base_url + path)
      uri.query = URI.encode_www_form(query) unless query.empty?
      request = Net::HTTP::Get.new(uri)
      request["Authorization"] = "Bearer #{@api_key}"
      request["Accept"] = "application/json"
      request["User-Agent"] = "google-search-unofficial-sdk/0.1.0 (ruby)"
      response = Net::HTTP.start(uri.hostname, uri.port, use_ssl: uri.scheme == "https", read_timeout: @timeout) do |http|
        http.request(request)
      end
      data = begin
        JSON.parse(response.body.to_s)
      rescue JSON::ParserError
        nil
      end
      return data if response.is_a?(Net::HTTPSuccess)

      detail = data.is_a?(Hash) ? data : {}
      raise ApiError.new(response.code.to_i, detail["error"] || "http_error", detail["message"] || response.body.to_s[0, 200])
    end
  end
end
