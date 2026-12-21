using System;
using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;
using CoinMarketCapDotNet.Models.General;
using CoinMarketCapDotNet.Models.RealWorldAssets;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        /// <summary>Real World Assets (RWA): tokenized stocks, commodities, currencies, government securities, ETFs and real estate.</summary>
        public class RealWorldAssetsEndpoint
        {
            private readonly CoinMarketCapAPI coinMarketCapAPI;

            public RealWorldAssetsEndpoint(CoinMarketCapAPI coinMarketCapAPI)
            {
                this.coinMarketCapAPI = coinMarketCapAPI;
            }

            /// <summary>Returns a mapping of all Real-World Asset (RWA) assets to their unique <c>rwa_id</c>. Use this lightweight lookup to resolve the correct <c>rwa_id</c> (the stable identifier we recommend over symbols/tickers) before calling the heavier info, asset-list, market-pairs, or historical endpoints. No market data is returned here.</summary>
            /// <param name="assetType">Optionally filter by asset type. One of <c>stock</c>, <c>commodity</c>, <c>currency</c>, <c>government_security</c>, <c>etf</c>, <c>real_estate</c>.</param>
            /// <param name="symbol">Optionally pass a comma-separated list of RWA asset symbols / tickers to return IDs for. If passed, other filter options are ignored. Example: <c>NVDA,GOLD</c>.</param>
            /// <param name="sort">Optionally specify the field used to sort the list. Options: <c>rwa_id</c>, <c>rwa_rank</c>, <c>name</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 30 seconds.
            /// Plan credit use: No credit is needed when querying this endpoint.
            /// </remarks>
            public async Task<Response<RwaMapData>> GetMapAsync(string? assetType = null, string? symbol = null, string? sort = null, int? start = null, int? limit = null, CancellationToken cancellationToken = default)
            {
                var query = new QueryStringBuilder()
                    .Add("asset_type", assetType)
                    .Add("symbol", symbol)
                    .Add("sort", sort)
                    .Add("start", start)
                    .Add("limit", limit);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaMapData>>(query.AppendTo(Endpoints.RealWorldAssets.Map), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns static metadata for one or more Real-World Asset (RWA) assets: nominal/company fields plus an About block (description, logo, website). Mirrors <c>/v2/cryptocurrency/info</c>. No market data is returned here — use <c>/v5/real-world-assets/assets/list</c> for tokenized quotes. At least one of <c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c> is required, and only one identifier type may be used per request.</summary>
            /// <param name="rwaId">One or more comma-separated RWA asset IDs. Example: <c>1,2</c>. At least one of <c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c> is required.</param>
            /// <param name="rwaSlug">Alternatively pass RWA asset slugs. Example: <c>gold,nvidia</c>.</param>
            /// <param name="symbol">Alternatively pass RWA asset symbols / tickers. Example: <c>NVDA,GOLD</c>.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation rules. When requesting records on multiple RWA assets an error is returned if no match is found for one or more requested assets. If set to <c>true</c>, invalid lookups will be skipped allowing valid assets to still be returned.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 30 seconds.
            /// Plan credit use: 1 call credit per 250 RWA assets returned (rounded up).
            /// </remarks>
            public async Task<Response<RwaInfoData>> GetInfoAsync(string? rwaId = null, string? rwaSlug = null, string? symbol = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(rwaId), rwaId), (nameof(rwaSlug), rwaSlug), (nameof(symbol), symbol));
                var query = new QueryStringBuilder()
                    .Add("rwa_id", rwaId)
                    .Add("rwa_slug", rwaSlug)
                    .Add("symbol", symbol)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaInfoData>>(query.AppendTo(Endpoints.RealWorldAssets.Info), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a paginated list of tracked Real-World Asset (RWA) assets with their tokenized aggregate quotes — average tokenized price, tokenized market cap, and 24h tokenized volume. Static metadata is not returned here — use <c>/v5/real-world-assets/info</c> for that. Mirrors the <c>/listings</c> market-data convention. Results default to <c>rwa_rank</c> ascending.</summary>
            /// <param name="rwaId">One or more comma-separated RWA asset IDs. Example: <c>1,2</c>. Only one identifier type (<c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c>) may be used per request.</param>
            /// <param name="rwaSlug">Alternatively pass RWA asset slugs. Example: <c>nvidia,gold</c>.</param>
            /// <param name="symbol">Alternatively pass RWA asset symbols / tickers. Example: <c>NVDA,GOLD</c>.</param>
            /// <param name="assetType">Optionally filter by asset type. One of <c>stock</c>, <c>commodity</c>, <c>currency</c>, <c>government_security</c>, <c>etf</c>, <c>real_estate</c>.</param>
            /// <param name="sort">Optionally specify the field used to sort the list. Options: <c>rwa_rank</c>, <c>tokenized_market_cap</c>, <c>tokenized_volume_24h</c>, <c>average_tokenized_price</c>, <c>symbol</c>.</param>
            /// <param name="sortDir">Optionally specify the sort direction. Options: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="convert">Optionally calculate market quotes in up to 120 currencies at once by passing a comma-separated list of cryptocurrency or fiat currency symbols. Each additional convert option beyond the first requires an additional call credit. Each conversion is returned in its own "quote" object. This parameter cannot be used when <c>convert_id</c> is used.</param>
            /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to <c>convert</c> outside of ID format. Ex: convert_id=2781 would replace convert=USD in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation rules. When requesting records on multiple RWA assets an error is returned if no match is found for one or more requested assets. If set to <c>true</c>, invalid lookups will be skipped allowing valid assets to still be returned.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 1 minute. When <c>convert</c> or <c>convert_id</c> is a cryptocurrency, its conversion rate updates every 5 seconds for the top 500 cryptocurrencies (<c>cmc_rank</c> 1 to 500) and every 15 seconds for the others.
            /// Plan credit use: 1 call credit per 250 RWA assets returned (rounded up), plus 1 credit per <c>convert</c>/<c>convert_id</c> beyond the first.
            /// </remarks>
            public async Task<Response<RwaListData>> GetListAsync(string? rwaId = null, string? rwaSlug = null, string? symbol = null, string? assetType = null, string? sort = null, string? sortDir = null, int? start = null, int? limit = null, string? convert = null, string? convertId = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("rwa_id", rwaId)
                    .Add("rwa_slug", rwaSlug)
                    .Add("symbol", symbol)
                    .Add("asset_type", assetType)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("convert", convert)
                    .Add("convert_id", convertId)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaListData>>(query.AppendTo(Endpoints.RealWorldAssets.List), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns the latest market data for one or more Real-World Asset (RWA) assets: tokenized aggregate values (average tokenized price, market cap, 24h volume), the underlying on-chain tokens with their individual prices, and the TradFi markets where the asset trades. A zoom-in on specific assets by identifier, in contrast to the paginated <c>/v5/real-world-assets/assets/list</c>. No static metadata here — use <c>/v5/real-world-assets/info</c>. At least one of <c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c> is required, and only one identifier type may be used per request.</summary>
            /// <param name="rwaId">One or more comma-separated RWA asset IDs. Example: <c>1,2</c>. Only one identifier type (<c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c>) may be used per request.</param>
            /// <param name="rwaSlug">Alternatively pass RWA asset slugs. Example: <c>nvidia,gold</c>.</param>
            /// <param name="symbol">Alternatively pass RWA asset symbols / tickers. Example: <c>NVDA,GOLD</c>.</param>
            /// <param name="convert">Optionally calculate market quotes in up to 120 currencies at once by passing a comma-separated list of cryptocurrency or fiat currency symbols. Each additional convert option beyond the first requires an additional call credit. Each conversion is returned in its own "quote" object. This parameter cannot be used when <c>convert_id</c> is used.</param>
            /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to <c>convert</c> outside of ID format. Ex: convert_id=2781 would replace convert=USD in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation rules. When requesting records on multiple RWA assets an error is returned if no match is found for one or more requested assets. If set to <c>true</c>, invalid lookups will be skipped allowing valid assets to still be returned.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds. When <c>convert</c> or <c>convert_id</c> is a cryptocurrency, its conversion rate updates every 5 seconds for the top 500 cryptocurrencies (<c>cmc_rank</c> 1 to 500) and every 15 seconds for the others.
            /// Plan credit use: 1 call credit per 250 RWA assets returned (rounded up), plus 1 credit per <c>convert</c>/<c>convert_id</c> beyond the first.
            /// </remarks>
            public async Task<Response<RwaQuotesLatestData>> GetQuotesLatestAsync(string? rwaId = null, string? rwaSlug = null, string? symbol = null, string? convert = null, string? convertId = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(rwaId), rwaId), (nameof(rwaSlug), rwaSlug), (nameof(symbol), symbol));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("rwa_id", rwaId)
                    .Add("rwa_slug", rwaSlug)
                    .Add("symbol", symbol)
                    .Add("convert", convert)
                    .Add("convert_id", convertId)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaQuotesLatestData>>(query.AppendTo(Endpoints.RealWorldAssets.QuotesLatest), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a time series of tokenized aggregate values for one or more Real-World Asset (RWA) assets: the average tokenized price, tokenized market cap and 24h tokenized volume, with one data point per interval period. For the current values, use /v5/real-world-assets/quotes/latest. For the history of one underlying token, call /v3/cryptocurrency/quotes/historical with the token's <c>crypto_id</c>.</summary>
            /// <param name="rwaId">One or more comma-separated RWA asset IDs. Example: <c>1,2</c>. Only one identifier type (<c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c>) may be used per request.</param>
            /// <param name="rwaSlug">Alternatively pass RWA asset slugs. Example: <c>nvidia,gold</c>.</param>
            /// <param name="symbol">Alternatively pass RWA asset symbols / tickers. Example: <c>NVDA,GOLD</c>.</param>
            /// <param name="timeStart">Start of the window, inclusive, as a Unix timestamp or ISO 8601. Rounded down to the start of its interval period. See the time window rules above.</param>
            /// <param name="timeEnd">End of the window, inclusive, as a Unix timestamp or ISO 8601. Rounded down to the start of its interval period. See the time window rules above.</param>
            /// <param name="count">Number of interval periods to return, from 1 to 10000. Defaults to 10 unless you send both <c>time_start</c> and <c>time_end</c>.</param>
            /// <param name="interval">Interval between data points. Calendar intervals (<c>hourly</c>, <c>daily</c>, <c>weekly</c>, <c>monthly</c>, <c>yearly</c>) return the first value in each calendar period. Relative intervals return the first value every N minutes (<c>5m</c> to <c>45m</c>), hours (<c>1h</c> to <c>12h</c>) or days (<c>1d</c> to <c>365d</c>). Sub-daily intervals have lookback limits, listed above.</param>
            /// <param name="convert">Calculate the tokenized values in up to 3 fiat or cryptocurrency currencies, as a comma-separated list of symbols. Each currency beyond the first costs 1 more call credit and returns its own set of <c>quotes</c> entries, tagged with <c>convert_id</c> and <c>convert_symbol</c>. This parameter cannot be used when <c>convert_id</c> is used.</param>
            /// <param name="convertId">Calculate the tokenized values by CoinMarketCap ID instead of symbol, up to 3 IDs. This option is identical to <c>convert</c> outside of ID format. Ex: convert_id=2781 would replace convert=USD in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation rules. When requesting records on multiple RWA assets an error is returned if no match is found for one or more requested assets. If set to <c>true</c>, invalid lookups will be skipped allowing valid assets to still be returned. Skipped identifiers are listed in <c>status.notice</c>. If no identifier is valid, the request fails with <c>400</c>.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 5 minutes.
            /// Plan credit use: 1 call credit per 100 data points returned (rounded up), counted across all requested assets, plus 1 credit per <c>convert</c>/<c>convert_id</c> beyond the first. A request that returns no data points costs 0 credits.
            /// </remarks>
            public async Task<Response<RwaQuotesHistoricalData>> GetQuotesHistoricalAsync(string? rwaId = null, string? rwaSlug = null, string? symbol = null, DateTime? timeStart = null, DateTime? timeEnd = null, int? count = null, string? interval = null, string? convert = null, string? convertId = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(rwaId), rwaId), (nameof(rwaSlug), rwaSlug), (nameof(symbol), symbol));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("rwa_id", rwaId)
                    .Add("rwa_slug", rwaSlug)
                    .Add("symbol", symbol)
                    .Add("time_start", timeStart)
                    .Add("time_end", timeEnd)
                    .Add("count", count)
                    .Add("interval", interval)
                    .Add("convert", convert)
                    .Add("convert_id", convertId)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaQuotesHistoricalData>>(query.AppendTo(Endpoints.RealWorldAssets.QuotesHistorical), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Lists all active markets CoinMarketCap tracks for a single Real-World Asset (RWA) asset's underlying tokens. Requires exactly one of <c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c>. Mirrors <c>/v1/cryptocurrency/market-pairs/latest</c>.</summary>
            /// <param name="rwaId">A single RWA asset by <c>rwa_id</c>. Example: <c>2</c>. Only one identifier type (<c>rwa_id</c>, <c>rwa_slug</c>, or <c>symbol</c>) may be used per request.</param>
            /// <param name="rwaSlug">Alternatively pass the RWA asset slug. Example: <c>nvidia</c>.</param>
            /// <param name="symbol">Alternatively pass the RWA asset symbol / ticker. Example: <c>NVDA</c>.</param>
            /// <param name="sort">Optionally specify the field used to sort the market pairs. Options: <c>volume_24h</c>, <c>price</c>.</param>
            /// <param name="sortDir">Optionally specify the sort direction. Options: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="convert">Optionally calculate market quotes in up to 120 currencies at once by passing a comma-separated list of cryptocurrency or fiat currency symbols. Each additional convert option beyond the first requires an additional call credit. Each conversion is returned in its own "quote" object. This parameter cannot be used when <c>convert_id</c> is used.</param>
            /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to <c>convert</c> outside of ID format. Ex: convert_id=2781 would replace convert=USD in your query. This parameter cannot be used when <c>convert</c> is used.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 1 minute.
            /// Plan credit use: 1 call credit per 250 market pairs returned (rounded up), plus 1 credit per <c>convert</c>/<c>convert_id</c> beyond the first.
            /// </remarks>
            public async Task<Response<RwaMarketPairsData>> GetMarketPairsAsync(string? rwaId = null, string? rwaSlug = null, string? symbol = null, string? sort = null, string? sortDir = null, int? start = null, int? limit = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(rwaId), rwaId), (nameof(rwaSlug), rwaSlug), (nameof(symbol), symbol));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("rwa_id", rwaId)
                    .Add("rwa_slug", rwaSlug)
                    .Add("symbol", symbol)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaMarketPairsData>>(query.AppendTo(Endpoints.RealWorldAssets.MarketPairs), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a paginated list of all token issuers CoinMarketCap tracks for RWA assets (e.g. Backed Assets, bStocks, Backpack), each with a count of linked tokens but not the tokens themselves. To retrieve a single issuer with its linked tokens, use <c>/v5/real-world-assets/issuers</c> (Issuer). Mirrors the <c>/v1/cryptocurrency/categories</c> (list) vs <c>/v1/cryptocurrency/category</c> (single) split.</summary>
            /// <param name="issuerId">Optionally filter to one or more comma-separated issuer IDs (24-char hex). Example: <c>6a2d54b697c45356b1a634f4</c>.</param>
            /// <param name="active">Optionally filter by active status. Omit to return all issuers.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the "start" parameter to determine your own pagination size.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to relax request validation rules. When requesting records on multiple RWA assets an error is returned if no match is found for one or more requested assets. If set to <c>true</c>, invalid lookups will be skipped allowing valid assets to still be returned.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 30 seconds.
            /// Plan credit use: 1 call credit per request, no matter the query size.
            /// </remarks>
            public async Task<Response<RwaIssuersData>> GetIssuersAsync(string? issuerId = null, bool? active = null, int? start = null, int? limit = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                var query = new QueryStringBuilder()
                    .Add("issuer_id", issuerId)
                    .Add("active", active)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaIssuersData>>(query.AppendTo(Endpoints.RealWorldAssets.Issuers), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a single issuer with its full list of linked tokens (the cryptos issued by that issuer, each tied to an RWA asset). Requires a single <c>issuer_id</c>, which you can obtain from <c>/v5/real-world-assets/issuers/list</c> (Issuers List). Mirrors <c>/v1/cryptocurrency/category</c>, which returns one category with its nested coins.</summary>
            /// <param name="issuerId">A single issuer ID (24-char hex). Example: <c>6a2d54b697c45356b1a634f4</c>. Obtain it from <c>/v5/real-world-assets/issuers/list</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) into the linked-tokens list.</param>
            /// <param name="limit">Optionally specify the page size for the linked-tokens list. Default 100, max 250.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 30 seconds.
            /// Plan credit use: 1 call credit per request, no matter the query size.
            /// </remarks>
            public async Task<Response<RwaIssuerData>> GetIssuerAsync(string issuerId, int? start = null, int? limit = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.Require(issuerId, nameof(issuerId));
                var query = new QueryStringBuilder()
                    .Add("issuer_id", issuerId)
                    .Add("start", start)
                    .Add("limit", limit);
                return await coinMarketCapAPI.GetDataAsync<Response<RwaIssuerData>>(query.AppendTo(Endpoints.RealWorldAssets.Issuer), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
