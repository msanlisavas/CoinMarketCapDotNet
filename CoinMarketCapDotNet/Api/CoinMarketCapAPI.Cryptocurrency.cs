using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;
using CoinMarketCapDotNet.Models.Cryptocurrency.Ohlcv.Historical;
using CoinMarketCapDotNet.Models.Cryptocurrency.SimplePrice;
using CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        public partial class CryptocurrencyEndpoint
        {
            /// <summary>Returns a lightweight latest price for one or more cryptocurrencies, with optional inline market cap, 24h volume, 24h change, and freshness timestamp. It is a slimmed-down alternative to /v3/cryptocurrency/quotes/latest, optimized for the single most common question - "what is X worth right now" - without returning the full <c>quote</c> object.</summary>
            /// <param name="id">One or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>1,1027</c>. The preferred identifier - stable and unambiguous. At least one of <c>id</c>, <c>slug</c>, or <c>symbol</c> is required.</param>
            /// <param name="slug">Alternatively pass comma-separated cryptocurrency slugs. Example: <c>bitcoin,ethereum</c>.</param>
            /// <param name="symbol">Alternatively pass comma-separated cryptocurrency symbols. Example: <c>BTC,ETH</c>. When a symbol matches multiple assets the highest-market-cap match is returned; use <c>id</c> to disambiguate.</param>
            /// <param name="convert">Optionally calculate price in up to 120 fiat or cryptocurrency conversions at once by passing a comma-separated list of symbols. Each conversion beyond the first costs 1 additional call credit and is returned as its own entry in <c>quotes[]</c>. Cannot be used with <c>convert_id</c>.</param>
            /// <param name="convertId">Same as <c>convert</c>, but by CoinMarketCap currency ID instead of symbol. Example: <c>convert_id=2781</c>. Cannot be used with <c>convert</c>.</param>
            /// <param name="includeMarketCap">Include <c>market_cap</c> in each quote object.</param>
            /// <param name="include24hVolume">Include <c>volume_24h</c> in each quote object.</param>
            /// <param name="include24hChange">Include <c>percent_change_24h</c> in each quote object.</param>
            /// <param name="includeLastUpdated">Include <c>last_updated</c> (ISO 8601) in each quote object.</param>
            /// <param name="includeAll">Shortcut to enable <c>include_market_cap</c>, <c>include_24h_volume</c>, <c>include_24h_change</c>, and <c>include_last_updated</c> together. When <c>true</c> it wins over an individual flag set to <c>false</c>. Does not add credits.</param>
            /// <param name="precision">Round all price, market-cap, and volume values to this many decimal places. Omit for full precision.</param>
            /// <param name="skipInvalid">When multiple assets are requested, skip invalid lookups and return the valid ones rather than failing the whole request.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 5 seconds for the top 500 cryptocurrencies (<c>cmc_rank</c> 1 to 500), and every 15 seconds for the others.
            /// Plan credit use: 1 call credit per 250 cryptocurrencies returned (rounded up), plus 1 credit per <c>convert</c> / <c>convert_id</c> option beyond the first. The <c>include_*</c> flags do not add credits.
            /// </remarks>
            public async Task<ResponseList<SimplePriceData>> GetSimplePriceAsync(string? id = null, string? slug = null, string? symbol = null, string? convert = null, string? convertId = null, bool? includeMarketCap = null, bool? include24hVolume = null, bool? include24hChange = null, bool? includeLastUpdated = null, bool? includeAll = null, int? precision = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(id), id), (nameof(slug), slug), (nameof(symbol), symbol));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("id", id)
                    .Add("slug", slug)
                    .Add("symbol", symbol)
                    .Add("convert", convert)
                    .Add("convert_id", convertId)
                    .Add("include_market_cap", includeMarketCap)
                    .Add("include_24h_volume", include24hVolume)
                    .Add("include_24h_change", include24hChange)
                    .Add("include_last_updated", includeLastUpdated)
                    .Add("include_all", includeAll)
                    .Add("precision", precision)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<ResponseList<SimplePriceData>>(query.AppendTo(Endpoints.Cryptocurrency.SimplePrice), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns historical OHLCV (open, high, low, close, volume) candles for one cryptocurrency, together with the market cap and the times of the high and the low in each candle. Each candle is a compact row of 10 values instead of a nested object, so long histories stay small and load straight into charting and analysis tools.</summary>
            /// <param name="interval">Candle period. <c>1m</c> starts on UTC minutes, <c>15m</c>, <c>1h</c> and <c>4h</c> on UTC quarter-hours, hours and 4-hour blocks, <c>1d</c> on UTC days, <c>1w</c> on Mondays at 00:00 UTC, and <c>1M</c> on the first day of each month at 00:00 UTC. Values are case-sensitive: <c>1m</c> is a minute and <c>1M</c> is a month.</param>
            /// <param name="id">One CoinMarketCap cryptocurrency ID. Example: <c>1</c>. Send either <c>id</c> or <c>slug</c>.</param>
            /// <param name="slug">Alternatively, one cryptocurrency slug. Example: <c>bitcoin</c>. Send either <c>id</c> or <c>slug</c>.</param>
            /// <param name="timeStart">Start of the window, inclusive, as a Unix timestamp or ISO 8601. Rounded down to the start of its interval period. See the time window rules above.</param>
            /// <param name="timeEnd">End of the window, inclusive, as a Unix timestamp or ISO 8601. When you also send <c>time_start</c> and <c>count</c>, it does not change the window.</param>
            /// <param name="count">Number of candle periods to return, from 1 to 10000. Defaults to 10 unless you send both <c>time_start</c> and <c>time_end</c>.</param>
            /// <param name="convertId">One CoinMarketCap currency ID to return prices, volume and market cap in. Example: <c>2781</c> (USD). Defaults to USD. To get more currencies, make one request per currency.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Each candle is returned once its period has closed. A <c>1m</c> candle appears about 20 seconds after its minute ends: to poll the latest one, request <c>count=2</c> and use the newest row.
            /// Plan credit use: 1 call credit per 100 candles returned (rounded up). A request that returns no candles costs 0 credits.
            /// </remarks>
            public async Task<ResponseList<OHLCVCandleData>> GetOHLCVHistoricalV5Async(string interval, string? id = null, string? slug = null, DateTime? timeStart = null, DateTime? timeEnd = null, int? count = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.Require(interval, nameof(interval));
                QueryStringBuilder.RequireOne((nameof(id), id), (nameof(slug), slug));
                var query = new QueryStringBuilder()
                    .Add("interval", interval)
                    .Add("id", id)
                    .Add("slug", slug)
                    .Add("time_start", timeStart)
                    .Add("time_end", timeEnd)
                    .Add("count", count)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<ResponseList<OHLCVCandleData>>(query.AppendTo(Endpoints.Cryptocurrency.OHLCV.HistoricalV5), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns a paginated list of every active cryptocurrency with a token unlock (vesting) schedule that CoinMarketCap tracks. Each coin shows how much of its max supply is unlocked, still locked and not covered by the schedule, and the date, size and value of its next unlock. This is the table on the CoinMarketCap Token Unlocks page. When you call it without any filters, it returns coins sorted by their next unlock date, soonest first.</summary>
            /// <param name="cryptoId">Optionally filter to one or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>37456,29370</c>. Cannot be combined with <c>crypto_slug</c> or <c>symbol</c>.</param>
            /// <param name="cryptoSlug">Alternatively filter by comma-separated cryptocurrency slugs. Example: <c>openledger,ta-da</c>. Cannot be combined with <c>crypto_id</c> or <c>symbol</c>.</param>
            /// <param name="symbol">Alternatively filter by comma-separated cryptocurrency symbols. Example: <c>OPEN,TADA</c>. Cannot be combined with <c>crypto_id</c> or <c>crypto_slug</c>.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to skip identifiers that don't exist or have no token unlock schedule, and still return the valid ones. When <c>false</c>, any such identifier fails the request with <c>4001</c>.</param>
            /// <param name="includeSmallUnlocks">Pass <c>true</c> to include coins whose next unlock is a small unlock and coins with no upcoming unlock. By default they are left out, like the website's Small Unlocks toggle switched off, and <c>next_unlock</c> is the coin's next unlock that isn't small.</param>
            /// <param name="sort">Field to sort the list by. When sorting by <c>next_unlock_date</c>, coins with no upcoming unlock come last.</param>
            /// <param name="sortDir">Direction to order against the <c>sort</c> field. Valid values: <c>asc</c>, <c>desc</c>.</param>
            /// <param name="start">Optionally offset the start (1-based index) of the paginated list of items to return.</param>
            /// <param name="limit">Optionally specify the number of results to return. Use with <c>start</c> to page through the list.</param>
            /// <param name="convert">Optionally calculate prices and values in up to 120 fiat or cryptocurrency conversions at once by passing a comma-separated list of symbols. Example: <c>EUR,BTC</c>. Each conversion beyond the first costs 1 additional call credit and is returned as its own entry in <c>quotes[]</c>. Cannot be used with <c>convert_id</c>. Defaults to USD when both are omitted.</param>
            /// <param name="convertId">Same as <c>convert</c>, but by CoinMarketCap currency ID instead of symbol. Example: <c>convert_id=2781</c>. Cannot be used with <c>convert</c>. Defaults to <c>2781</c> (USD) when both are omitted.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds or faster. <c>schedule_last_updated</c> shows when CoinMarketCap last updated a coin's unlock schedule.
            /// Plan credit use: 1 call credit per 100 cryptocurrencies returned (rounded up), plus 1 credit per <c>convert</c> / <c>convert_id</c> option beyond the first.
            /// </remarks>
            public async Task<Response<TokenUnlocksListData>> GetTokenUnlocksListAsync(string? cryptoId = null, string? cryptoSlug = null, string? symbol = null, bool? skipInvalid = null, bool? includeSmallUnlocks = null, string? sort = null, string? sortDir = null, int? start = null, int? limit = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("crypto_slug", cryptoSlug)
                    .Add("symbol", symbol)
                    .Add("skip_invalid", skipInvalid)
                    .Add("include_small_unlocks", includeSmallUnlocks)
                    .Add("sort", sort)
                    .Add("sort_dir", sortDir)
                    .Add("start", start)
                    .Add("limit", limit)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<TokenUnlocksListData>>(query.AppendTo(Endpoints.Cryptocurrency.TokenUnlocks.List), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns the current token unlock state of the cryptocurrencies you pass by <c>crypto_id</c>, <c>crypto_slug</c> or <c>symbol</c>: unlocked, locked and untracked supply, the unlocked market cap, the next unlock, and whether the project reported the schedule itself. This is the summary at the top of the Token Unlocks tab on a coin page. Each coin is the same object that /v5/cryptocurrency/token-unlocks/list returns, in the order you requested, without paging or sorting. Inactive coins are returned too. You can pass up to 100 identifiers per request.</summary>
            /// <param name="cryptoId">One or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>11841,20947</c>. One of <c>crypto_id</c>, <c>crypto_slug</c> or <c>symbol</c> is required, and only one of them can be used per request.</param>
            /// <param name="cryptoSlug">Alternatively pass one or more comma-separated cryptocurrency slugs. Example: <c>arbitrum,sui</c>.</param>
            /// <param name="symbol">Alternatively pass one or more comma-separated cryptocurrency symbols. Example: <c>ARB,SUI</c>.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to skip identifiers that don't exist or have no token unlock schedule, and still return the valid ones. When <c>false</c>, any such identifier fails the request with <c>4001</c>.</param>
            /// <param name="includeSmallUnlocks">Pass <c>true</c> to make <c>next_unlock</c> the coin's very next unlock, small or not. By default it skips small unlocks.</param>
            /// <param name="convert">Optionally calculate prices and values in up to 120 fiat or cryptocurrency conversions at once by passing a comma-separated list of symbols. Example: <c>EUR,BTC</c>. Each conversion beyond the first costs 1 additional call credit and is returned as its own entry in <c>quotes[]</c>. Cannot be used with <c>convert_id</c>. Defaults to USD when both are omitted.</param>
            /// <param name="convertId">Same as <c>convert</c>, but by CoinMarketCap currency ID instead of symbol. Example: <c>convert_id=2781</c>. Cannot be used with <c>convert</c>. Defaults to <c>2781</c> (USD) when both are omitted.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds or faster. <c>schedule_last_updated</c> shows when CoinMarketCap last updated a coin's unlock schedule.
            /// Plan credit use: 1 call credit per 100 cryptocurrencies returned (rounded up), plus 1 credit per <c>convert</c> / <c>convert_id</c> option beyond the first.
            /// </remarks>
            public async Task<Response<TokenUnlocksLatestData>> GetTokenUnlocksLatestAsync(string? cryptoId = null, string? cryptoSlug = null, string? symbol = null, bool? skipInvalid = null, bool? includeSmallUnlocks = null, string? convert = null, string? convertId = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(cryptoId), cryptoId), (nameof(cryptoSlug), cryptoSlug), (nameof(symbol), symbol));
                QueryStringBuilder.RejectBoth(convert, convertId);
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("crypto_slug", cryptoSlug)
                    .Add("symbol", symbol)
                    .Add("skip_invalid", skipInvalid)
                    .Add("include_small_unlocks", includeSmallUnlocks)
                    .Add("convert", convert)
                    .Add("convert_id", convertId);
                return await coinMarketCapAPI.GetDataAsync<Response<TokenUnlocksLatestData>>(query.AppendTo(Endpoints.Cryptocurrency.TokenUnlocks.Latest), cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns how each cryptocurrency's supply is split between its allocations, for example Investors, Team or Treasury, and how much of each allocation has unlocked so far. This is the Allocation chart on a coin page's Token Unlocks tab. Coins are returned in the order you requested and allocations in the project's own order. You can pass up to 100 identifiers per request.</summary>
            /// <param name="cryptoId">One or more comma-separated CoinMarketCap cryptocurrency IDs. Example: <c>11841,20947</c>. One of <c>crypto_id</c>, <c>crypto_slug</c> or <c>symbol</c> is required, and only one of them can be used per request.</param>
            /// <param name="cryptoSlug">Alternatively pass one or more comma-separated cryptocurrency slugs. Example: <c>arbitrum,sui</c>.</param>
            /// <param name="symbol">Alternatively pass one or more comma-separated cryptocurrency symbols. Example: <c>ARB,SUI</c>.</param>
            /// <param name="skipInvalid">Pass <c>true</c> to skip identifiers that don't exist or have no token unlock schedule, and still return the valid ones. When <c>false</c>, any such identifier fails the request with <c>4001</c>.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 60 seconds or faster. <c>schedule_last_updated</c> shows when CoinMarketCap last updated a coin's unlock schedule.
            /// Plan credit use: 1 call credit per 100 cryptocurrencies returned (rounded up).
            /// </remarks>
            public async Task<Response<TokenUnlockAllocationsData>> GetTokenUnlockAllocationsAsync(string? cryptoId = null, string? cryptoSlug = null, string? symbol = null, bool? skipInvalid = null, CancellationToken cancellationToken = default)
            {
                QueryStringBuilder.RequireOne((nameof(cryptoId), cryptoId), (nameof(cryptoSlug), cryptoSlug), (nameof(symbol), symbol));
                var query = new QueryStringBuilder()
                    .Add("crypto_id", cryptoId)
                    .Add("crypto_slug", cryptoSlug)
                    .Add("symbol", symbol)
                    .Add("skip_invalid", skipInvalid);
                return await coinMarketCapAPI.GetDataAsync<Response<TokenUnlockAllocationsData>>(query.AppendTo(Endpoints.Cryptocurrency.TokenUnlocks.Allocations), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
