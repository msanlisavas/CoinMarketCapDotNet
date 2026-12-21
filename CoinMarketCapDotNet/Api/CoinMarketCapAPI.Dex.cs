using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;
using CoinMarketCapDotNet.Models.Dex.Holders;
using CoinMarketCapDotNet.Models.Dex.Kline;
using CoinMarketCapDotNet.Models.Dex.Pairs;
using CoinMarketCapDotNet.Models.Dex.Platform;
using CoinMarketCapDotNet.Models.Dex.Token.Common;
using CoinMarketCapDotNet.Models.Dex.Token.Detail;
using CoinMarketCapDotNet.Models.Dex.Token.Leaderboard;
using CoinMarketCapDotNet.Models.Dex.Token.Liquidity;
using CoinMarketCapDotNet.Models.Dex.Token.LiquidityChange;
using CoinMarketCapDotNet.Models.Dex.Token.MemeList;
using CoinMarketCapDotNet.Models.Dex.Token.Price;
using CoinMarketCapDotNet.Models.Dex.Token.Search;
using CoinMarketCapDotNet.Models.Dex.Token.Security;
using CoinMarketCapDotNet.Models.Dex.Token.Transactions;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        /// <summary>DEX data: tokens, pairs, platforms, price charts and holders.</summary>
        public class DexEndpoint
        {
            public DexEndpoint(CoinMarketCapAPI coinMarketCapAPI)
            {
                Token = new TokenSubEndpoint(coinMarketCapAPI);
                Pairs = new PairsSubEndpoint(coinMarketCapAPI);
                Platform = new PlatformSubEndpoint(coinMarketCapAPI);
                Kline = new KlineSubEndpoint(coinMarketCapAPI);
                Holders = new HoldersSubEndpoint(coinMarketCapAPI);
            }

            /// <summary>DEX tokens.</summary>
            public TokenSubEndpoint Token { get; }

            /// <summary>DEX trading pairs.</summary>
            public PairsSubEndpoint Pairs { get; }

            /// <summary>Blockchain platforms supported by the DEX API.</summary>
            public PlatformSubEndpoint Platform { get; }

            /// <summary>DEX price charts.</summary>
            public KlineSubEndpoint Kline { get; }

            /// <summary>Token holders.</summary>
            public HoldersSubEndpoint Holders { get; }

            /// <summary>DEX tokens.</summary>
            public class TokenSubEndpoint
            {
                private readonly CoinMarketCapAPI coinMarketCapAPI;

                public TokenSubEndpoint(CoinMarketCapAPI coinMarketCapAPI)
                {
                    this.coinMarketCapAPI = coinMarketCapAPI;
                }

                /// <summary>Returns the trending DEX tokens.</summary>
                /// <param name="request">Paging, sorting and filters. Omit for the defaults.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexLeaderboardData>> GetTrendingAsync(DexLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
                {
                    var body = request ?? new DexLeaderboardRequest();
                    return await coinMarketCapAPI.PostDataAsync<Response<DexLeaderboardData>>(Endpoints.Dex.Token.TrendingList, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns detailed information for several tokens on one platform.</summary>
                /// <param name="addresses">Token contract addresses.</param>
                /// <param name="platform">Platform name, for example <c>ethereum</c> or <c>solana</c>.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexTokenDetailData>> BatchQueryAsync(IEnumerable<string> addresses, string platform, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(addresses, nameof(addresses));
                    QueryStringBuilder.Require(platform, nameof(platform));
                    var body = new { platform, addresses = new List<string>(addresses) };
                    return await coinMarketCapAPI.PostDataAsync<ResponseList<DexTokenDetailData>>(Endpoints.Dex.Token.BatchQuery, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns the latest prices of several tokens, which can be on different platforms.</summary>
                /// <param name="tokens">The tokens to price.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexTokenPriceData>> BatchPriceAsync(IEnumerable<DexTokenPriceRequest> tokens, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(tokens, nameof(tokens));
                    var body = new { tokens = new List<DexTokenPriceRequest>(tokens) };
                    return await coinMarketCapAPI.PostDataAsync<ResponseList<DexTokenPriceData>>(Endpoints.Dex.Token.BatchPrice, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns newly launched DEX tokens.</summary>
                /// <param name="request">Paging, sorting and filters. Omit for the defaults.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexLeaderboardData>> GetNewListAsync(DexLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
                {
                    var body = request ?? new DexLeaderboardRequest();
                    return await coinMarketCapAPI.PostDataAsync<Response<DexLeaderboardData>>(Endpoints.Dex.Token.NewList, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns meme coins grouped by stage: new creations, about to graduate, and graduated.</summary>
                /// <param name="request">Protocol, limit and filters. Omit for the defaults.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexMemeListData>> GetMemeListAsync(DexMemeListRequest? request = null, CancellationToken cancellationToken = default)
                {
                    var body = request ?? new DexMemeListRequest();
                    return await coinMarketCapAPI.PostDataAsync<Response<DexMemeListData>>(Endpoints.Dex.Token.MemeList, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns the top gaining and losing DEX tokens.</summary>
                /// <param name="request">Paging, sorting and filters. Omit for the defaults.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexLeaderboardData>> GetGainerLoserAsync(DexLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
                {
                    var body = request ?? new DexLeaderboardRequest();
                    return await coinMarketCapAPI.PostDataAsync<Response<DexLeaderboardData>>(Endpoints.Dex.Token.GainerLoserList, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get detailed information for a specific token</summary>
                /// <param name="platform">Platform name</param>
                /// <param name="address">Token address</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexTokenDetailData>> GetTokenAsync(string address, string platform, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexTokenDetailData>>(query.AppendTo(Endpoints.Dex.Token.Detail), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get current price for a specific token</summary>
                /// <param name="platform">Platform name</param>
                /// <param name="address">Token address</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexTokenPriceData>> GetPriceAsync(string address, string platform, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexTokenPriceData>>(query.AppendTo(Endpoints.Dex.Token.Price), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get all pools for a specific token</summary>
                /// <param name="platform">Platform name</param>
                /// <param name="address">Token address</param>
                /// <param name="size">size</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexTokenPoolData>> GetPoolsAsync(string address, string platform, int? size = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address)
                        .Add("size", size);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexTokenPoolData>>(query.AppendTo(Endpoints.Dex.Token.Pools), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get liquidity information for a specific token</summary>
                /// <param name="platform">Platform name</param>
                /// <param name="address">Token address</param>
                /// <param name="interval">Time interval</param>
                /// <param name="limit">Result limit</param>
                /// <param name="to">End timestamp</param>
                /// <param name="needLatest">Whether to include latest value</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexTokenLiquidityData>> GetLiquidityAsync(string address, string platform, string? interval = null, int? limit = null, long? to = null, bool? needLatest = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address)
                        .Add("interval", interval)
                        .Add("limit", limit)
                        .Add("to", to)
                        .Add("needLatest", needLatest);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexTokenLiquidityData>>(query.AppendTo(Endpoints.Dex.Token.Liquidity), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get swap/trade history for a token</summary>
                /// <param name="platform">Blockchain platform name (bsc/sol/etc)</param>
                /// <param name="address">Token contract address</param>
                /// <param name="type">Transaction type (0 for buy, 1 for sell)</param>
                /// <param name="types">Transaction types filter, supports: buy, sell, open, close, add, reduce</param>
                /// <param name="maker">Maker address, support comma separated list</param>
                /// <param name="sortBy">Field to sort by (currently only supports 'time')</param>
                /// <param name="sortType">Sort direction ('asc' or 'desc', default is 'desc')</param>
                /// <param name="startTime">Start timestamp (inclusive)</param>
                /// <param name="endTime">End timestamp (inclusive)</param>
                /// <param name="minVolume">Minimum volume (inclusive)</param>
                /// <param name="maxVolume">Maximum volume (inclusive)</param>
                /// <param name="lastId">Cursor for pagination, format: ts_txHash_logId</param>
                /// <param name="limit">Result limit</param>
                /// <param name="version">Version</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexTokenTransactionsData>> GetTransactionsAsync(string address, string platform, int? type = null, IEnumerable<string>? types = null, string? maker = null, string? sortBy = null, string? sortType = null, long? startTime = null, long? endTime = null, double? minVolume = null, double? maxVolume = null, string? lastId = null, int? limit = null, string? version = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address)
                        .Add("type", type)
                        .Add("types", types)
                        .Add("maker", maker)
                        .Add("sortBy", sortBy)
                        .Add("sortType", sortType)
                        .Add("startTime", startTime)
                        .Add("endTime", endTime)
                        .Add("minVolume", minVolume)
                        .Add("maxVolume", maxVolume)
                        .Add("lastId", lastId)
                        .Add("limit", limit)
                        .Add("version", version);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexTokenTransactionsData>>(query.AppendTo(Endpoints.Dex.Token.Transactions), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get security audit information for a token</summary>
                /// <param name="platformName">Platform name</param>
                /// <param name="address">Token address</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexTokenSecurityData>> GetSecurityAsync(string address, string platformName, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platformName, nameof(platformName));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platformName", platformName)
                        .Add("address", address);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexTokenSecurityData>>(query.AppendTo(Endpoints.Dex.Token.Security), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Search for tokens by keyword</summary>
                /// <param name="keyword">Search keyword</param>
                /// <param name="platform">Platform filter</param>
                /// <param name="sort">Sort field</param>
                /// <param name="limit">Result limit</param>
                /// <param name="code">Code filter</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexTokenSearchData>> SearchAsync(string keyword, string? platform = null, string? sort = null, int? limit = null, string? code = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(keyword, nameof(keyword));
                    var query = new QueryStringBuilder()
                        .Add("q", keyword)
                        .Add("platform", platform)
                        .Add("sort", sort)
                        .Add("limit", limit)
                        .Add("code", code);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexTokenSearchData>>(query.AppendTo(Endpoints.Dex.Token.Search), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get liquidity change history for a token</summary>
                /// <param name="platform">Blockchain platform name (bsc/sol/etc)</param>
                /// <param name="address">Token contract address</param>
                /// <param name="type">Liquidity change type</param>
                /// <param name="maker">Maker address, support comma separated list</param>
                /// <param name="sortBy">Field to sort by (currently only supports 'ts')</param>
                /// <param name="sortType">Sort direction ('asc' or 'desc', default is 'desc')</param>
                /// <param name="startTime">Start timestamp (inclusive)</param>
                /// <param name="endTime">End timestamp (inclusive)</param>
                /// <param name="minVolume">Minimum USD volume (inclusive)</param>
                /// <param name="maxVolume">Maximum USD volume (inclusive)</param>
                /// <param name="lastId">Cursor for pagination, format: ts_txHash_logId</param>
                /// <param name="limit">Result limit</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexTokenLiquidityChangesData>> GetLiquidityChangeAsync(string address, string platform, int? type = null, string? maker = null, string? sortBy = null, string? sortType = null, long? startTime = null, long? endTime = null, double? minVolume = null, double? maxVolume = null, string? lastId = null, int? limit = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address)
                        .Add("type", type)
                        .Add("maker", maker)
                        .Add("sortBy", sortBy)
                        .Add("sortType", sortType)
                        .Add("startTime", startTime)
                        .Add("endTime", endTime)
                        .Add("minVolume", minVolume)
                        .Add("maxVolume", maxVolume)
                        .Add("lastId", lastId)
                        .Add("limit", limit);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexTokenLiquidityChangesData>>(query.AppendTo(Endpoints.Dex.Token.LiquidityChange), cancellationToken).ConfigureAwait(false);
                }
            }

            /// <summary>DEX trading pairs.</summary>
            public class PairsSubEndpoint
            {
                private readonly CoinMarketCapAPI coinMarketCapAPI;

                public PairsSubEndpoint(CoinMarketCapAPI coinMarketCapAPI)
                {
                    this.coinMarketCapAPI = coinMarketCapAPI;
                }

                /// <summary>Returns the active DEX spot pairs with their latest market data. The API requires a DEX, by <c>dex_id</c> or <c>dex_slug</c>, and answers HTTP 400 without one.</summary>
                /// <param name="dexId">One or more comma-separated CoinMarketCap dex exchange ids</param>
                /// <param name="dexSlug">Alternatively, one or more comma-separated dex exchange names in URL friendly shorthand slug format (all lowercase, spaces replaced with hyphens). At least one id or slug is required.</param>
                /// <param name="networkSlug">Alternatively, one or more comma-separated network names in URL friendly shorthand slug format (all lowercase, spaces replaced with hyphens). At least one id or slug is required.</param>
                /// <param name="limit">Optionally specify the number of results to return. Use this parameter and the start parameter to determine your own pagination size.</param>
                /// <param name="networkId">One or more comma-separated CoinMarketCap cryptocurrency network ids.</param>
                /// <param name="baseAssetId">One or more comma-separated CoinMarketCap cryptocurrency ids.</param>
                /// <param name="baseAssetSymbol">Alternatively, one or more comma-separated network symbol in URL friendly shorthand slug format (all lowercase, spaces replaced with hyphens).At least one id or slug is required.</param>
                /// <param name="baseAssetContractAddress">Alternatively, one base asset contract address in URL friendly shorthand slug format (all lowercase, spaces replaced with hyphens).At least one id or slug is required.</param>
                /// <param name="baseAssetUcid">One or more comma-separated CoinMarketCap cryptocurrency IDs.</param>
                /// <param name="quoteAssetId">One or more comma-separated CoinMarketCap cryptocurrency ids.</param>
                /// <param name="quoteAssetSymbol">Alternatively, one or more comma-separated network symbol in URL friendly shorthand slug format (all lowercase, spaces replaced with hyphens). At least one id or slug is required.</param>
                /// <param name="quoteAssetContractAddress">Alternatively, one quote asset contract address in URL friendly shorthand slug format (all lowercase, spaces replaced with hyphens). At least one id or slug is required.</param>
                /// <param name="quoteAssetUcid">One or more comma-separated CoinMarketCap cryptocurrency IDs.</param>
                /// <param name="scrollId">After your initial query, the API responds with the initial set of results and a scroll_ids. To retrieve the next set of results, provide this scroll_id of the last JSON with your follow-up request. scroll_id is an alternative to traditional pagination techniques.</param>
                /// <param name="liquidityMin">Optionally specify a threshold of minimum liquidity to filter results by.</param>
                /// <param name="liquidityMax">Optionally specify a threshold of maximum liquidity to filter results by.</param>
                /// <param name="volume24hMin">Optionally specify a threshold of minimum 24 hour USD volume to filter results by.</param>
                /// <param name="volume24hMax">Optionally specify a threshold of maximum 24 hour USD volume to filter results by.</param>
                /// <param name="noOfTransactions24hMin">Optionally specify a threshold of minimum 24h no. of transactions to filter results by.</param>
                /// <param name="noOfTransactions24hMax">Optionally specify a threshold of maximum 24h no. of transactions to filter results by.</param>
                /// <param name="percentChange24hMin">Optionally specify a threshold of minimum 24 hour percent change to filter results by.</param>
                /// <param name="percentChange24hMax">Optionally specify a threshold of maximum 24 hour percent change to filter results by.</param>
                /// <param name="sort">Default:<c>"volume_24h"</c> Valid values: <c>"volume_24h"</c> <c>"liquidity"</c> <c>"no_of_transactions_24h"</c> <c>"percent_change_24h"</c> // todo Sort the list of dex spot pairs by.</param>
                /// <param name="sortDir">Default:<c>"desc"</c> Valid values: <c>"desc"</c> <c>"asc"</c> The direction in which to order dex spot pairs against the specified sort.</param>
                /// <param name="aux">Default:<c>""</c> Valid values: <c>"pool_created"</c> <c>"percent_pooled_base_asset"</c> <c>"num_transactions_24h"</c> <c>"pool_base_asset"</c> <c>"pool_quote_asset"</c> <c>"24h_volume_quote_asset"</c> <c>"total_supply_quote_asset"</c> <c>"total_supply_base_asset"</c> <c>"holders"</c> <c>"buy_tax"</c> <c>"sell_tax"</c> <c>"security_scan"</c> <c>"24h_no_of_buys"</c> <c>"24h_no_of_sells"</c> <c>"24h_buy_volume"</c> <c>"24h_sell_volume"</c> Optionally specify a comma-separated list of supplemental data fields to return.</param>
                /// <param name="reverseOrder">Pass true to invert the order of a spot pair. For example, a trading pair is set up as Token B/Token A in the contract and is commonly referred to as Token A/Token B. Using reverse_order would change the order to reflect the true Token B/Token A pairing as it exists in the pool.</param>
                /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to convert outside of ID format. Ex: convert_id=1,2781 would replace convert=BTC,USD in your query. This parameter cannot be used when convert is used.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexPairData>> GetSpotPairsLatestAsync(string? dexId = null, string? dexSlug = null, string? networkSlug = null, int? limit = null, string? networkId = null, string? baseAssetId = null, string? baseAssetSymbol = null, string? baseAssetContractAddress = null, string? baseAssetUcid = null, string? quoteAssetId = null, string? quoteAssetSymbol = null, string? quoteAssetContractAddress = null, string? quoteAssetUcid = null, string? scrollId = null, double? liquidityMin = null, double? liquidityMax = null, double? volume24hMin = null, double? volume24hMax = null, double? noOfTransactions24hMin = null, double? noOfTransactions24hMax = null, double? percentChange24hMin = null, double? percentChange24hMax = null, string? sort = null, string? sortDir = null, string? aux = null, bool? reverseOrder = null, string? convertId = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.RequireOne((nameof(dexId), dexId), (nameof(dexSlug), dexSlug));
                    var query = new QueryStringBuilder()
                        .Add("dex_id", dexId)
                        .Add("dex_slug", dexSlug)
                        .Add("network_slug", networkSlug)
                        .Add("limit", limit)
                        .Add("network_id", networkId)
                        .Add("base_asset_id", baseAssetId)
                        .Add("base_asset_symbol", baseAssetSymbol)
                        .Add("base_asset_contract_address", baseAssetContractAddress)
                        .Add("base_asset_ucid", baseAssetUcid)
                        .Add("quote_asset_id", quoteAssetId)
                        .Add("quote_asset_symbol", quoteAssetSymbol)
                        .Add("quote_asset_contract_address", quoteAssetContractAddress)
                        .Add("quote_asset_ucid", quoteAssetUcid)
                        .Add("scroll_id", scrollId)
                        .Add("liquidity_min", liquidityMin)
                        .Add("liquidity_max", liquidityMax)
                        .Add("volume_24h_min", volume24hMin)
                        .Add("volume_24h_max", volume24hMax)
                        .Add("no_of_transactions_24h_min", noOfTransactions24hMin)
                        .Add("no_of_transactions_24h_max", noOfTransactions24hMax)
                        .Add("percent_change_24h_min", percentChange24hMin)
                        .Add("percent_change_24h_max", percentChange24hMax)
                        .Add("sort", sort)
                        .Add("sort_dir", sortDir)
                        .Add("aux", aux)
                        .Add("reverse_order", reverseOrder)
                        .Add("convert_id", convertId);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexPairData>>(query.AppendTo(Endpoints.Dex.Pairs.SpotPairsLatest), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns the latest market quotes of one or more DEX pairs, by their contract addresses.</summary>
                /// <param name="contractAddress">One or more comma-separated contract addresses.</param>
                /// <param name="networkSlug">Alternatively, one network names in URL friendly shorthand "slug" format (all lowercase, spaces replaced with hyphens).</param>
                /// <param name="networkId">One or more CoinMarketCap cryptocurrency network ids</param>
                /// <param name="aux">Default:<c>""</c> Valid values: <c>"pool_created"</c> <c>"percent_pooled_base_asset"</c> <c>"num_transactions_24h"</c> <c>"pool_base_asset"</c> <c>"pool_quote_asset"</c> <c>"24h_volume_quote_asset"</c> <c>"total_supply_quote_asset"</c> <c>"total_supply_base_asset"</c> <c>"holders"</c> <c>"buy_tax"</c> <c>"sell_tax"</c> <c>"security_scan"</c> <c>"24h_no_of_buys"</c> <c>"24h_no_of_sells"</c> <c>"24h_buy_volume"</c> <c>"24h_sell_volume"</c> Optionally specify a comma-separated list of supplemental data fields to return.</param>
                /// <param name="convertId">Optionally calculate market quotes by CoinMarketCap ID instead of symbol. This option is identical to convert outside of ID format. Ex: convert_id=1,2781 would replace convert=BTC,USD in your query. This parameter cannot be used when convert is used.</param>
                /// <param name="skipInvalid">Pass true to relax request validation rules. When requesting records on multiple spot pairs an error is returned if no match is found for 1 or more requested spot pairs. If set to true, invalid lookups will be skipped allowing valid spot pairs to still be returned.</param>
                /// <param name="reverseOrder">Pass true to invert the order of a spot pair. For example, a trading pair is set up as Token B/Token A in the contract and is commonly referred to as Token A/Token B. Using reverse_order would change the order to reflect the true Token B/Token A pairing as it exists in the pool.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexPairData>> GetQuotesLatestAsync(string contractAddress, string? networkSlug = null, string? networkId = null, string? aux = null, string? convertId = null, bool? skipInvalid = null, bool? reverseOrder = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(contractAddress, nameof(contractAddress));
                    QueryStringBuilder.RequireOne((nameof(networkId), networkId), (nameof(networkSlug), networkSlug));
                    var query = new QueryStringBuilder()
                        .Add("contract_address", contractAddress)
                        .Add("network_slug", networkSlug)
                        .Add("network_id", networkId)
                        .Add("aux", aux)
                        .Add("convert_id", convertId)
                        .Add("skip_invalid", skipInvalid)
                        .Add("reverse_order", reverseOrder);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexPairData>>(query.AppendTo(Endpoints.Dex.Pairs.QuotesLatest), cancellationToken).ConfigureAwait(false);
                }
            }

            /// <summary>Blockchain platforms supported by the DEX API.</summary>
            public class PlatformSubEndpoint
            {
                private readonly CoinMarketCapAPI coinMarketCapAPI;

                public PlatformSubEndpoint(CoinMarketCapAPI coinMarketCapAPI)
                {
                    this.coinMarketCapAPI = coinMarketCapAPI;
                }

                /// <summary>Get list of all supported platforms</summary>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexPlatformData>> GetListAsync(CancellationToken cancellationToken = default)
                {
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexPlatformData>>(Endpoints.Dex.Platform.List, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get detailed information for a specific platform</summary>
                /// <param name="platformName">Platform name</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexPlatformData>> GetDetailAsync(string platformName, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platformName, nameof(platformName));
                    var query = new QueryStringBuilder()
                        .Add("platformName", platformName);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexPlatformData>>(query.AppendTo(Endpoints.Dex.Platform.Detail), cancellationToken).ConfigureAwait(false);
                }
            }

            /// <summary>DEX price charts.</summary>
            public class KlineSubEndpoint
            {
                private readonly CoinMarketCapAPI coinMarketCapAPI;

                public KlineSubEndpoint(CoinMarketCapAPI coinMarketCapAPI)
                {
                    this.coinMarketCapAPI = coinMarketCapAPI;
                }

                /// <summary>Returns K-line price points of a token or pool.</summary>
                /// <param name="platform">Platform name or id</param>
                /// <param name="address">Token or pool address</param>
                /// <param name="interval">Kline interval: 1s/5s/30s/1min/3min/5min/15min/30min/1h/2h/4h/6h/8h/12h/1d/3d/1w/1m</param>
                /// <param name="from">Start timestamp (UNIX epoch)</param>
                /// <param name="to">End timestamp (UNIX epoch)</param>
                /// <param name="unit">Kline unit: usd, native, quote</param>
                /// <param name="limit">Number of points to load</param>
                /// <param name="pm">Kline type: p (price), m (marketcap)</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexKlinePointData>> GetPointsAsync(string address, string platform, string interval, long? from = null, long? to = null, string? unit = null, int? limit = null, string? pm = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    QueryStringBuilder.Require(interval, nameof(interval));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address)
                        .Add("interval", interval)
                        .Add("from", from)
                        .Add("to", to)
                        .Add("unit", unit)
                        .Add("limit", limit)
                        .Add("pm", pm);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexKlinePointData>>(query.AppendTo(Endpoints.Dex.Kline.Points), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns K-line (OHLCV) candles of a token or pool.</summary>
                /// <param name="platform">Platform name or id</param>
                /// <param name="address">Token or pool address</param>
                /// <param name="interval">Kline interval: 1s/5s/30s/1min/3min/5min/15min/30min/1h/2h/4h/6h/8h/12h/1d/3d/1w/1m</param>
                /// <param name="from">Start timestamp (UNIX epoch)</param>
                /// <param name="to">End timestamp (UNIX epoch)</param>
                /// <param name="unit">Kline unit: usd, native, quote</param>
                /// <param name="limit">Number of candles to load</param>
                /// <param name="pm">Kline type: p (price), m (marketcap)</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexKlineCandleData>> GetCandlesAsync(string address, string platform, string interval, long? from = null, long? to = null, string? unit = null, int? limit = null, string? pm = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(address, nameof(address));
                    QueryStringBuilder.Require(interval, nameof(interval));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("address", address)
                        .Add("interval", interval)
                        .Add("from", from)
                        .Add("to", to)
                        .Add("unit", unit)
                        .Add("limit", limit)
                        .Add("pm", pm);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexKlineCandleData>>(query.AppendTo(Endpoints.Dex.Kline.Candles), cancellationToken).ConfigureAwait(false);
                }
            }

            /// <summary>Token holders.</summary>
            public class HoldersSubEndpoint
            {
                private readonly CoinMarketCapAPI coinMarketCapAPI;

                public HoldersSubEndpoint(CoinMarketCapAPI coinMarketCapAPI)
                {
                    this.coinMarketCapAPI = coinMarketCapAPI;
                }

                /// <summary>Returns the holders of a token.</summary>
                /// <param name="tokenAddress">Token contract address.</param>
                /// <param name="platform">Platform name, for example <c>ethereum</c> or <c>solana</c>.</param>
                /// <param name="tag">Holder group: <c>tag_all</c>, <c>tag_kol</c>, <c>tag_smart_money</c>, <c>tag_whale</c>, <c>tag_bot</c>, <c>tag_sniper</c> or <c>tag_dev</c>.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexHoldersListData>> GetListAsync(string tokenAddress, string platform, string tag = "tag_all", CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(tokenAddress, nameof(tokenAddress));
                    QueryStringBuilder.Require(platform, nameof(platform));
                    var body = new { tokenAddress, platform, tag };
                    return await coinMarketCapAPI.PostDataAsync<Response<DexHoldersListData>>(Endpoints.Dex.Holders.List, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Returns one holder of a token.</summary>
                /// <param name="tokenAddress">Token contract address.</param>
                /// <param name="walletAddress">Wallet address.</param>
                /// <param name="platform">Platform name, for example <c>ethereum</c> or <c>solana</c>.</param>
                /// <param name="tag">Holder group: <c>tag_all</c>, <c>tag_kol</c>, <c>tag_smart_money</c>, <c>tag_whale</c>, <c>tag_bot</c>, <c>tag_sniper</c> or <c>tag_dev</c>.</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexHolderData>> GetDetailAsync(string tokenAddress, string walletAddress, string platform, string tag = "tag_all", CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(tokenAddress, nameof(tokenAddress));
                    QueryStringBuilder.Require(walletAddress, nameof(walletAddress));
                    QueryStringBuilder.Require(platform, nameof(platform));
                    var body = new { tokenAddress, walletAddress, platform, tag };
                    return await coinMarketCapAPI.PostDataAsync<Response<DexHolderData>>(Endpoints.Dex.Holders.Detail, body, cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get detailed information for holders trend list</summary>
                /// <param name="platform">Platform name or id</param>
                /// <param name="tokenAddress">Token address</param>
                /// <param name="interval">Kline interval: 1d</param>
                /// <param name="from">start timestamp</param>
                /// <param name="to">End timestamp</param>
                /// <param name="limit">Number of to load</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<ResponseList<DexHoldersTrendData>> GetTrendListAsync(string tokenAddress, string platform, string interval, long? from = null, long? to = null, int? limit = null, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(tokenAddress, nameof(tokenAddress));
                    QueryStringBuilder.Require(interval, nameof(interval));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("tokenAddress", tokenAddress)
                        .Add("interval", interval)
                        .Add("from", from)
                        .Add("to", to)
                        .Add("limit", limit);
                    return await coinMarketCapAPI.GetDataAsync<ResponseList<DexHoldersTrendData>>(query.AppendTo(Endpoints.Dex.Holders.TrendList), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get detailed information for holders tag count</summary>
                /// <param name="platform">platform</param>
                /// <param name="tokenAddress">tokenAddress</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexHoldersTagCountData>> GetTagCountAsync(string tokenAddress, string platform, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(tokenAddress, nameof(tokenAddress));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("tokenAddress", tokenAddress);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexHoldersTagCountData>>(query.AppendTo(Endpoints.Dex.Holders.TagCount), cancellationToken).ConfigureAwait(false);
                }

                /// <summary>Get detailed information for holders count</summary>
                /// <param name="platform">platform</param>
                /// <param name="tokenAddress">tokenAddress</param>
                /// <param name="cancellationToken">Cancellation token.</param>
                public async Task<Response<DexHoldersCountData>> GetCountAsync(string tokenAddress, string platform, CancellationToken cancellationToken = default)
                {
                    QueryStringBuilder.Require(platform, nameof(platform));
                    QueryStringBuilder.Require(tokenAddress, nameof(tokenAddress));
                    var query = new QueryStringBuilder()
                        .Add("platform", platform)
                        .Add("tokenAddress", tokenAddress);
                    return await coinMarketCapAPI.GetDataAsync<Response<DexHoldersCountData>>(query.AppendTo(Endpoints.Dex.Holders.Count), cancellationToken).ConfigureAwait(false);
                }
            }
        }
    }
}
