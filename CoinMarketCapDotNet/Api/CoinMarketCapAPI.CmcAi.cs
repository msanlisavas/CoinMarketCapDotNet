using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;
using CoinMarketCapDotNet.Models.CmcAi;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        /// <summary>CMC AI questions, answers and top news, as shown on CoinMarketCap.</summary>
        public class CmcAiEndpoint
        {
            private readonly CoinMarketCapAPI coinMarketCapAPI;

            public CmcAiEndpoint(CoinMarketCapAPI coinMarketCapAPI)
            {
                this.coinMarketCapAPI = coinMarketCapAPI;
            }

            /// <summary>Returns the CMC AI questions, answers, and top news from the CoinMarketCap homepage. Use it when you want a market briefing as structured data in a dashboard, terminal, or research product.</summary>
            /// <param name="type">Optionally filter by insight type. Comma-separated. Allowed: <c>fixed_question</c>, <c>trending_question</c>, <c>top_news</c>. Example: <c>top_news</c> or <c>fixed_question,trending_question</c>.</param>
            /// <param name="sourcesLimit">Max source URLs to return per insight. Default 10, max 100. Pass <c>0</c> to return an empty <c>sources[]</c> while still populating <c>sources_count</c>.</param>
            /// <param name="start">1-based offset of the paginated list to return.</param>
            /// <param name="limit">Number of results to return. Use with <c>start</c> to page through the list. Default 100, max 250.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Responses may be up to 1 minute old. See the cadence list above for how often content is regenerated.
            /// Plan credit use: 1 call credit per request. Repeat calls that return the same content are not charged.
            /// </remarks>
            public async Task<Response<CmcAiLatestData>> GetLatestAsync(string? type = null, int? sourcesLimit = null, int? start = null, int? limit = null, CancellationToken cancellationToken = default)
            {
                var query = new QueryStringBuilder()
                    .Add("type", type)
                    .Add("sources_limit", sourcesLimit)
                    .Add("start", start)
                    .Add("limit", limit);
                return await coinMarketCapAPI.GetDataAsync<Response<CmcAiLatestData>>(query.AppendTo(Endpoints.CmcAi.Latest), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns the CMC AI questions and answers for a cryptocurrency. Use it to attach explainers to any asset you already display, including why the price moved today, what people are saying, what is on the roadmap, and the latest news. Exactly one of <c>crypto_id</c>, <c>slug</c>, or <c>symbol</c> is required; they are mutually exclusive.</summary>
            /// <param name="cryptoId">One or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>1,1027</c>. Mutually exclusive with <c>slug</c> and <c>symbol</c>.</param>
            /// <param name="slug">Alternatively pass comma-separated cryptocurrency slugs. Example: <c>bitcoin,ethereum</c>. Mutually exclusive with <c>crypto_id</c> and <c>symbol</c>.</param>
            /// <param name="symbol">Alternatively pass comma-separated cryptocurrency symbols. Example: <c>BTC,ETH</c>. Mutually exclusive with <c>crypto_id</c> and <c>slug</c>.</param>
            /// <param name="type">Optionally filter by insight type. Comma-separated. Allowed: <c>fixed_question</c>, <c>trending_question</c>, <c>top_news</c>. Example: <c>top_news</c> or <c>fixed_question,trending_question</c>.</param>
            /// <param name="questionKey">Optionally filter fixed questions by semantic key. Comma-separated. Allowed: <c>price_up</c>, <c>price_down</c>, <c>future_price</c>, <c>sentiment</c>, <c>latest_news</c>, <c>overview</c>, <c>roadmap</c>, <c>codebase</c>. Ignored for non-fixed types.</param>
            /// <param name="sourcesLimit">Max source URLs to return per insight. Default 10, max 100. Pass <c>0</c> to return an empty <c>sources[]</c> while still populating <c>sources_count</c>.</param>
            /// <param name="skipInvalid">When requesting multiple cryptocurrencies, pass <c>true</c> to skip unresolvable identifiers and still return the valid ones. When <c>false</c> (default), any unresolvable identifier fails the whole request with <c>4001</c>.</param>
            /// <param name="start">1-based offset of the paginated list to return.</param>
            /// <param name="limit">Number of results to return. Use with <c>start</c> to page through the list. Default 100, max 250.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Responses may be up to 1 minute old. See the cadence list above for how often each question is regenerated.
            /// Plan credit use: 1 call credit per cryptocurrency returned. Skipped coins and empty-insight coins are free. Repeat calls that return the same content for a coin are not charged.
            /// </remarks>
            public async Task<Response<CmcAiCoinsLatestData>> GetCoinInsightsAsync(string? cryptoId = null, string? slug = null, string? symbol = null, string? type = null, string? questionKey = null, int? sourcesLimit = null, bool? skipInvalid = null, int? start = null, int? limit = null, CancellationToken cancellationToken = default)
            {
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("slug", slug)
                    .Add("symbol", symbol)
                    .Add("type", type)
                    .Add("question_key", questionKey)
                    .Add("sources_limit", sourcesLimit)
                    .Add("skip_invalid", skipInvalid)
                    .Add("start", start)
                    .Add("limit", limit);
                return await coinMarketCapAPI.GetDataAsync<Response<CmcAiCoinsLatestData>>(query.AppendTo(Endpoints.CmcAi.CoinsLatest), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns the cryptocurrencies for which CMC AI currently writes Coin Detail Page content. Call this before /v5/cmc-ai/coins/latest when you need to know which coins are covered, and which of those currently have an empty <c>insights[]</c>. No answer bodies are returned here.</summary>
            /// <param name="cryptoId">One or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>1,1027</c>. Mutually exclusive with <c>slug</c> and <c>symbol</c>.</param>
            /// <param name="slug">Alternatively pass comma-separated cryptocurrency slugs. Example: <c>bitcoin,ethereum</c>. Mutually exclusive with <c>crypto_id</c> and <c>symbol</c>.</param>
            /// <param name="symbol">Alternatively pass comma-separated cryptocurrency symbols. Example: <c>BTC,ETH</c>. Mutually exclusive with <c>crypto_id</c> and <c>slug</c>.</param>
            /// <param name="sort">Field used to sort the list. One of <c>cmc_rank</c>, <c>crypto_id</c>, <c>name</c>. Default <c>cmc_rank</c>.</param>
            /// <param name="start">1-based offset of the paginated list to return.</param>
            /// <param name="limit">Number of results to return. Use with <c>start</c> to page through the list. Default 100, max 250.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Responses may be up to 1 minute old.
            /// Plan credit use: 1 call credit per request. Repeat calls that return the same content are not charged.
            /// </remarks>
            public async Task<Response<CmcAiCoinMapData>> GetCoinMapAsync(string? cryptoId = null, string? slug = null, string? symbol = null, string? sort = null, int? start = null, int? limit = null, CancellationToken cancellationToken = default)
            {
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("slug", slug)
                    .Add("symbol", symbol)
                    .Add("sort", sort)
                    .Add("start", start)
                    .Add("limit", limit);
                return await coinMarketCapAPI.GetDataAsync<Response<CmcAiCoinMapData>>(query.AppendTo(Endpoints.CmcAi.CoinsMap), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
