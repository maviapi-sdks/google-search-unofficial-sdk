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

    # Google News search: recent articles for a query (headline, source, url,
    # published_at), with a selectable time window. Up to 100 articles per query.
    #
    # Each successful request uses 10 credits.
    #
    # Parameters:
    #   q (string, required): Search query
    #   when (string): Only articles from the last hour, day, week, month or year. Leave
    #     out for any time. One of: 1h, 1d, 7d, 30d, 1y
    #   hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
    #   gl (string): Country to search from (two-letter code), e.g. us, gb, de
    #   refresh (boolean): Bypass and repopulate the cache
    #   limit (integer): Rows per page of this answer (default 50, max 200). Google
    #     returns at most 100 articles per query; narrow it with when
    #   offset (integer): Rows to skip within this answer
    def news(**params)
      get("/news", params, %w[q])
    end

    # Google web search: ranked organic results (title, url, snippet, position) for a
    # query. Up to 30 results per call; use start to page further.
    #
    # Each successful request uses 25 credits.
    #
    # Parameters:
    #   q (string, required): Search query
    #   num (integer): How many results to return (1 to 30). Google shows about 10 per
    #     page, so 20 or 30 reads two or three pages
    #   start (integer): Google result offset: 0 is the first page, 10 the second, and
    #     so on. Use data.next_start for the next call
    #   hl (string): Interface language of the results, e.g. en, de, fr, pt-BR
    #   gl (string): Country to search from (two-letter code), e.g. us, gb, de
    #   refresh (boolean): Bypass and repopulate the cache
    #   limit (integer): Rows per page of this answer (default 50, max 200). One call
    #     returns at most num (max 30) results; page further with start
    #   offset (integer): Rows to skip within this answer
    def search(**params)
      get("/search", params, %w[q])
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
