using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;
using CoinMarketCapDotNet.Models.Derivatives;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        /// <summary>Derivatives exchanges, perpetual and futures market pairs, and liquidations.</summary>
        public class DerivativesEndpoint
        {
            private readonly CoinMarketCapAPI coinMarketCapAPI;

            public DerivativesEndpoint(CoinMarketCapAPI coinMarketCapAPI)
            {
                this.coinMarketCapAPI = coinMarketCapAPI;
            }

            /// <summary>Returns the list of derivatives exchanges CoinMarketCap tracks, sorted by 24-hour derivative volume in descending order by default. Only exchanges with active derivative trading (open interest or derivative volume &gt; 0) are returned.</summary>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="sort">Optionally specify the field used to sort the list of exchanges. Options: <c>name</c>, <c>volume_24h</c>, <c>volume_24h_adjusted</c>, <c>exchange_score</c>.</param>
            /// <param name="sortDir">Optionally specify the sort direction. Options: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="convert">Optionally calculate market quotes in multiple currencies at once by passing a comma-separated list of cryptocurrency or fiat currency symbols. Each additional convert option beyond the first requires an additional call credit. A list of supported fiat options can be found here. Each conversion is returned in its own <c>quote</c> object.</param>
            /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to <c>convert</c> outside of ID format. Ex: <c>convert_id=1,2781</c> would replace <c>convert=BTC,USD</c> in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds.
            /// Plan credit use: 1 call credit per 250 exchanges returned (rounded up) and 1 additional call credit per <c>convert</c> option beyond the first.
            /// </remarks>
            public async Task<Response<DerivativesExchangesData>> GetExchangesAsync(int? start = null, int? limit = null, string? sort = null, string? sortDir = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<DerivativesExchangesData>>(query.AppendTo(Endpoints.Derivatives.Exchanges), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns all active derivative market pairs that CoinMarketCap tracks for a given exchange.</summary>
            /// <param name="exchangeId">A CoinMarketCap exchange ID. Example: "270"</param>
            /// <param name="exchangeSlug">Alternatively pass an exchange "slug" (URL friendly all lowercase shorthand version of name with spaces replaced with hyphens). Example: "binance". One "exchange_id" *or* "exchange_slug" is required.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="sort">Optionally specify the field used to sort market pairs. Options: <c>volume_24h_strict</c>, <c>cmc_rank</c>, <c>cmc_rank_advanced</c>, <c>effective_liquidity</c>.</param>
            /// <param name="sortDir">Optionally specify the sort direction. Options: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="category">The derivative category of trading this market falls under. Options: <c>all</c>, <c>perpetual</c>, <c>futures</c>.</param>
            /// <param name="feeType">The fee type the exchange enforces for this market. Valid values: <c>all</c>, <c>percentage</c>, <c>no-fees</c>, <c>transactional-mining</c>, <c>unknown</c>.</param>
            /// <param name="matchedId">Optionally include one or more comma-delimited fiat or cryptocurrency IDs to filter market pairs by. For example <c>?matched_id=2781</c> would only return derivative markets matched against USD for the requested exchange. This parameter cannot be used when <c>matched_symbol</c> is used.</param>
            /// <param name="matchedSymbol">Optionally include one or more comma-delimited fiat or cryptocurrency symbols to filter market pairs by. For example <c>?matched_symbol=USD</c> would only return derivative markets matched against USD for the requested exchange. This parameter cannot be used when <c>matched_id</c> is used.</param>
            /// <param name="convert">Optionally calculate market quotes in multiple currencies at once by passing a comma-separated list of cryptocurrency or fiat currency symbols. Each additional convert option beyond the first requires an additional call credit. A list of supported fiat options can be found here. Each conversion is returned in its own <c>quote</c> object.</param>
            /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to <c>convert</c> outside of ID format. Ex: <c>convert_id=1,2781</c> would replace <c>convert=BTC,USD</c> in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds.
            /// Plan credit use: 1 call credit per 250 market pairs returned (rounded up) and 1 call credit per <c>convert</c> option beyond the first.
            /// </remarks>
            public async Task<Response<DerivativesExchangeMarketPairsData>> GetMarketPairsByExchangeAsync(int? exchangeId = null, string? exchangeSlug = null, int? start = null, int? limit = null, string? sort = null, string? sortDir = null, string? category = null, string? feeType = null, string? matchedId = null, string? matchedSymbol = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(exchangeId), exchangeId?.ToString(CultureInfo.InvariantCulture)), (nameof(exchangeSlug), exchangeSlug));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("exchange_id", exchangeId)
                    .Add("exchange_slug", exchangeSlug)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("category", category)
                    .Add("fee_type", feeType)
                    .Add("matched_id", matchedId)
                    .Add("matched_symbol", matchedSymbol)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<DerivativesExchangeMarketPairsData>>(query.AppendTo(Endpoints.Derivatives.MarketPairsByExchange), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns all active derivative market pairs that CoinMarketCap tracks for a given cryptocurrency, across exchanges.</summary>
            /// <param name="cryptoId">A CoinMarketCap cryptocurrency ID. Example: "1"</param>
            /// <param name="cryptoSlug">Alternatively pass a cryptocurrency "slug" (URL friendly all lowercase shorthand version of name with spaces replaced with hyphens). Example: "bitcoin".</param>
            /// <param name="cryptoSymbol">Alternatively pass a cryptocurrency symbol. Example: "BTC". One "crypto_id", "crypto_slug", *or* "crypto_symbol" is required.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="sortDir">Optionally specify the sort direction. Options: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="sort">Optionally specify the field used to sort market pairs. Options: <c>volume_24h_strict</c>, <c>cmc_rank</c>, <c>cmc_rank_advanced</c>, <c>effective_liquidity</c>.</param>
            /// <param name="category">The derivative category of trading this market falls under. Options: <c>all</c>, <c>perpetual</c>, <c>futures</c>.</param>
            /// <param name="feeType">The fee type the exchange enforces for this market. Valid values: <c>all</c>, <c>percentage</c>, <c>no-fees</c>, <c>transactional-mining</c>, <c>unknown</c>.</param>
            /// <param name="matchedId">Optionally include one or more comma-delimited fiat or cryptocurrency IDs to filter market pairs by. For example <c>?matched_id=2781</c> would only return derivative markets matched against USD for the requested exchange. This parameter cannot be used when <c>matched_symbol</c> is used.</param>
            /// <param name="matchedSymbol">Optionally include one or more comma-delimited fiat or cryptocurrency symbols to filter market pairs by. For example <c>?matched_symbol=USD</c> would only return derivative markets matched against USD for the requested exchange. This parameter cannot be used when <c>matched_id</c> is used.</param>
            /// <param name="centerType">Optionally filter by exchange center type. Options: <c>all</c>, <c>cex</c>, <c>dex</c>.</param>
            /// <param name="convert">Optionally calculate market quotes in multiple currencies at once by passing a comma-separated list of cryptocurrency or fiat currency symbols. Each additional convert option beyond the first requires an additional call credit. A list of supported fiat options can be found here. Each conversion is returned in its own <c>quote</c> object.</param>
            /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to <c>convert</c> outside of ID format. Ex: <c>convert_id=1,2781</c> would replace <c>convert=BTC,USD</c> in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds.
            /// Plan credit use: 1 call credit per 250 market pairs returned (rounded up) and 1 call credit per <c>convert</c> option beyond the first.
            /// </remarks>
            public async Task<Response<DerivativesCryptocurrencyMarketPairsData>> GetMarketPairsByCryptocurrencyAsync(int? cryptoId = null, string? cryptoSlug = null, string? cryptoSymbol = null, int? start = null, int? limit = null, string? sortDir = null, string? sort = null, string? category = null, string? feeType = null, string? matchedId = null, string? matchedSymbol = null, string? centerType = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(cryptoId), cryptoId?.ToString(CultureInfo.InvariantCulture)), (nameof(cryptoSlug), cryptoSlug), (nameof(cryptoSymbol), cryptoSymbol));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("crypto_slug", cryptoSlug)
                    .Add("crypto_symbol", cryptoSymbol)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("sort_dir", sortDir)
                    .Add("sort", sort)
                    .Add("category", category)
                    .Add("fee_type", feeType)
                    .Add("matched_id", matchedId)
                    .Add("matched_symbol", matchedSymbol)
                    .Add("center_type", centerType)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<DerivativesCryptocurrencyMarketPairsData>>(query.AppendTo(Endpoints.Derivatives.MarketPairsByCryptocurrency), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns aggregate perpetual and futures liquidation values across every exchange that CoinMarketCap tracks, summed over rolling 1-hour, 4-hour, and 24-hour windows. These are the global headline figures shown on the CoinMarketCap liquidations chart.</summary>
            /// <param name="convert">Optionally calculate values in up to 120 fiat or cryptocurrency conversions at once by passing a comma-separated list of symbols. Example: <c>EUR,BTC</c>. Each conversion beyond the first costs 1 additional call credit and is returned as its own entry in <c>quotes[]</c>. Cannot be used with <c>convert_id</c>. Defaults to USD when both are omitted.</param>
            /// <param name="convertId">Same as <c>convert</c>, but by CoinMarketCap currency ID instead of symbol. Example: <c>convert_id=2781</c>. Cannot be used with <c>convert</c>. Defaults to <c>2781</c> (USD) when both are omitted.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds.
            /// Plan credit use: 1 call credit per request, plus 1 credit per <c>convert</c> / <c>convert_id</c> option beyond the first.
            /// </remarks>
            public async Task<Response<LiquidationsLatestData>> GetLiquidationsLatestAsync(string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<LiquidationsLatestData>>(query.AppendTo(Endpoints.Derivatives.LiquidationsLatest), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a paginated, sorted list of the derivatives exchanges that CoinMarketCap tracks, each with its perpetual and futures liquidation values over rolling 1-hour, 4-hour, and 24-hour windows. This is the per-exchange leaderboard shown on the CoinMarketCap liquidations chart. When you call it without any filters, it returns every tracked exchange sorted by <c>total_liquidations_24h</c> in descending order.</summary>
            /// <param name="exchangeId">Optionally filter to one or more comma-separated CoinMarketCap exchange IDs. Example: <c>270,294</c>. Cannot be used with <c>exchange_slug</c>.</param>
            /// <param name="exchangeSlug">Alternatively filter by comma-separated exchange slugs. Example: <c>binance,bybit</c>. Cannot be used with <c>exchange_id</c>.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation: nonexistent identifiers in a filter list are skipped and valid ones are still returned. When <c>false</c>, any nonexistent value fails the request with <c>4001</c>.</param>
            /// <param name="sort">Field to sort the list by (values compared in USD terms). Valid values: <c>total_liquidations_1h</c>, <c>total_liquidations_4h</c>, <c>total_liquidations_24h</c>.</param>
            /// <param name="sortDir">Direction to order against the <c>sort</c> field. Valid values: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use with <c>start</c> to page through the list.</param>
            /// <param name="convert">Optionally calculate values in up to 120 fiat or cryptocurrency conversions at once by passing a comma-separated list of symbols. Example: <c>EUR,BTC</c>. Each conversion beyond the first costs 1 additional call credit and is returned as its own entry in <c>quotes[]</c>. Cannot be used with <c>convert_id</c>. Defaults to USD when both are omitted.</param>
            /// <param name="convertId">Same as <c>convert</c>, but by CoinMarketCap currency ID instead of symbol. Example: <c>convert_id=2781</c>. Cannot be used with <c>convert</c>. Defaults to <c>2781</c> (USD) when both are omitted.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds.
            /// Plan credit use: 1 call credit per 250 exchanges returned (rounded up), plus 1 credit per <c>convert</c> / <c>convert_id</c> option beyond the first.
            /// </remarks>
            public async Task<Response<ExchangeLiquidationsListData>> GetLiquidationsByExchangeAsync(string? exchangeId = null, string? exchangeSlug = null, bool? skipInvalid = null, string? sort = null, string? sortDir = null, int? start = null, int? limit = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("exchange_id", exchangeId)
                    .Add("exchange_slug", exchangeSlug)
                    .Add("skip_invalid", skipInvalid)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<ExchangeLiquidationsListData>>(query.AppendTo(Endpoints.Derivatives.LiquidationsByExchange), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a paginated, sorted list of cryptocurrencies, each with its perpetual and futures liquidation values over rolling 1-hour, 4-hour, and 24-hour windows, aggregated across every exchange that trades its derivatives. This is the per-coin leaderboard shown on the CoinMarketCap liquidations chart. When you call it without any filters, it returns every tracked cryptocurrency sorted by <c>total_liquidations_24h</c> in descending order.</summary>
            /// <param name="cryptoId">Optionally filter to one or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>1,1027</c>. Cannot be combined with <c>crypto_slug</c> or <c>symbol</c>.</param>
            /// <param name="cryptoSlug">Alternatively filter by comma-separated cryptocurrency slugs. Example: <c>bitcoin,ethereum</c>. Cannot be combined with <c>crypto_id</c> or <c>symbol</c>.</param>
            /// <param name="symbol">Alternatively filter by comma-separated cryptocurrency symbols. Example: <c>BTC,ETH</c>. Cannot be combined with <c>crypto_id</c> or <c>crypto_slug</c>.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation: nonexistent identifiers in a filter list are skipped and valid ones are still returned. When <c>false</c>, any nonexistent value fails the request with <c>4001</c>.</param>
            /// <param name="sort">Field to sort the list by (values compared in USD terms). Valid values: <c>total_liquidations_1h</c>, <c>total_liquidations_4h</c>, <c>total_liquidations_24h</c>.</param>
            /// <param name="sortDir">Direction to order against the <c>sort</c> field. Valid values: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use with <c>start</c> to page through the list.</param>
            /// <param name="convert">Optionally calculate values in up to 120 fiat or cryptocurrency conversions at once by passing a comma-separated list of symbols. Example: <c>EUR,BTC</c>. Each conversion beyond the first costs 1 additional call credit and is returned as its own entry in <c>quotes[]</c>. Cannot be used with <c>convert_id</c>. Defaults to USD when both are omitted.</param>
            /// <param name="convertId">Same as <c>convert</c>, but by CoinMarketCap currency ID instead of symbol. Example: <c>convert_id=2781</c>. Cannot be used with <c>convert</c>. Defaults to <c>2781</c> (USD) when both are omitted.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds.
            /// Plan credit use: 1 call credit per 250 cryptocurrencies returned (rounded up), plus 1 credit per <c>convert</c> / <c>convert_id</c> option beyond the first.
            /// </remarks>
            public async Task<Response<CryptocurrencyLiquidationsListData>> GetLiquidationsByCryptocurrencyAsync(string? cryptoId = null, string? cryptoSlug = null, string? symbol = null, bool? skipInvalid = null, string? sort = null, string? sortDir = null, int? start = null, int? limit = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("crypto_slug", cryptoSlug)
                    .Add("symbol", symbol)
                    .Add("skip_invalid", skipInvalid)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<CryptocurrencyLiquidationsListData>>(query.AppendTo(Endpoints.Derivatives.LiquidationsByCryptocurrency), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
