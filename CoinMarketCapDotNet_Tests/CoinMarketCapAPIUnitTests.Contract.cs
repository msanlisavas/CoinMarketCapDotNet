using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api;
using CoinMarketCapDotNet.Configuration;
using CoinMarketCapDotNet.Models.Dex.Token.Leaderboard;
using CoinMarketCapDotNet.Models.Dex.Token.MemeList;
using CoinMarketCapDotNet.Models.Dex.Token.Price;
using CoinMarketCapDotNet.Models.Exceptions;
using CoinMarketCapDotNet_Tests.StubHandlers;
using Xunit;

namespace CoinMarketCapDotNet_Tests
{
    // Requests sent by the endpoints added or rewritten in 3.0, and responses recorded from the live API
    // (Fixture/Responses, lists cut to two items).
    public partial class CoinMarketCapAPIUnitTests
    {
        private const string Token = "0xdac17f958d2ee523a2206206994597c13d831ec7";

        private static CoinMarketCapAPI Recorded(string name) => ApiWithStub(HttpStatusCode.OK,
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixture", "Responses", name + ".json")), out _);

        private static async Task<(string Method, string PathAndQuery, string? Body)> Sent(Func<CoinMarketCapAPI, Task> call)
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"status":{"error_code":"0"},"data":null}""", out var handler);
            await call(api);
            var request = handler.LastRequest!;
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync();
            return (request.Method.Method, request.RequestUri!.PathAndQuery, body);
        }

        public static TheoryData<string, Func<CoinMarketCapAPI, Task>> GetRequests => new()
        {
            { "/v2/simple/price?id=1,1027&convert=USD,EUR&include_24h_change=true", a => a.Cryptocurrency.GetSimplePriceAsync("1,1027", convert: "USD,EUR", include24hChange: true) },
            { "/v5/cryptocurrency/ohlcv/historical?interval=1d&id=1&time_start=2026-01-02T03%3A04%3A05.000Z&count=5", a => a.Cryptocurrency.GetOHLCVHistoricalV5Async("1d", id: "1", timeStart: new DateTime(2026, 1, 2, 3, 4, 5), count: 5) },
            { "/v5/cryptocurrency/token-unlocks/list?limit=5", a => a.Cryptocurrency.GetTokenUnlocksListAsync(limit: 5) },
            { "/v5/cryptocurrency/token-unlocks/latest?crypto_id=1", a => a.Cryptocurrency.GetTokenUnlocksLatestAsync(cryptoId: "1") },
            { "/v5/cryptocurrency/token-unlocks/allocations?symbol=ARB", a => a.Cryptocurrency.GetTokenUnlockAllocationsAsync(symbol: "ARB") },
            { "/v1/altcoin-season-index/latest", a => a.GlobalMetrics.GetAltcoinSeasonIndexLatestAsync() },
            { "/v1/altcoin-season-index/historical?timeframe=7d", a => a.GlobalMetrics.GetAltcoinSeasonIndexHistoricalAsync(timeframe: "7d") },
            { "/v5/cmc-ai/latest?limit=2", a => a.CmcAi.GetLatestAsync(limit: 2) },
            { "/v5/cmc-ai/coins/latest", a => a.CmcAi.GetCoinInsightsAsync() },
            { "/v5/cmc-ai/coins/map", a => a.CmcAi.GetCoinMapAsync() },
            { "/v5/exchange/derivatives/list", a => a.Derivatives.GetExchangesAsync() },
            { "/v5/exchange/derivatives/market-pairs/list/latest?exchange_id=270", a => a.Derivatives.GetMarketPairsByExchangeAsync(270) },
            { "/v5/cryptocurrency/derivatives/market-pairs/list/latest?crypto_symbol=BTC", a => a.Derivatives.GetMarketPairsByCryptocurrencyAsync(cryptoSymbol: "BTC") },
            { "/v5/derivatives/liquidations/quotes/latest?convert=USD", a => a.Derivatives.GetLiquidationsLatestAsync("USD") },
            { "/v5/derivatives/liquidations/exchange/list/latest", a => a.Derivatives.GetLiquidationsByExchangeAsync() },
            { "/v5/derivatives/liquidations/cryptocurrency/list/latest", a => a.Derivatives.GetLiquidationsByCryptocurrencyAsync() },
            { "/v5/real-world-assets/map", a => a.RealWorldAssets.GetMapAsync() },
            { "/v5/real-world-assets/info?symbol=NVDA", a => a.RealWorldAssets.GetInfoAsync(symbol: "NVDA") },
            { "/v5/real-world-assets/assets/list", a => a.RealWorldAssets.GetListAsync() },
            { "/v5/real-world-assets/quotes/latest?rwa_slug=nvidia", a => a.RealWorldAssets.GetQuotesLatestAsync(rwaSlug: "nvidia") },
            { "/v5/real-world-assets/quotes/historical?rwa_id=1", a => a.RealWorldAssets.GetQuotesHistoricalAsync(rwaId: "1") },
            { "/v5/real-world-assets/market-pairs/list?rwa_id=1", a => a.RealWorldAssets.GetMarketPairsAsync(rwaId: "1") },
            { "/v5/real-world-assets/issuers/list", a => a.RealWorldAssets.GetIssuersAsync() },
            { "/v1/tools/postman", async a => { try { await a.Tools.GetPostmanCollectionAsync(); } catch (JsonException) { } } },
            { "/v1/dex/token?platform=ethereum&address=0xabc", a => a.Dex.Token.GetTokenAsync("0xabc", "ethereum") },
            { "/v1/dex/token/price?platform=ethereum&address=0xabc", a => a.Dex.Token.GetPriceAsync("0xabc", "ethereum") },
            { "/v1/dex/token/pools?platform=ethereum&address=0xabc&size=3", a => a.Dex.Token.GetPoolsAsync("0xabc", "ethereum", size: 3) },
            { "/v1/dex/token-liquidity/query?platform=ethereum&address=0xabc", a => a.Dex.Token.GetLiquidityAsync("0xabc", "ethereum") },
            { "/v1/dex/tokens/transactions?platform=ethereum&address=0xabc&limit=50", a => a.Dex.Token.GetTransactionsAsync("0xabc", "ethereum", limit: 50) },
            { "/v1/dex/liquidity-change/list?platform=ethereum&address=0xabc&limit=5", a => a.Dex.Token.GetLiquidityChangeAsync("0xabc", "ethereum", limit: 5) },
            { "/v1/dex/security/detail?platformName=ethereum&address=0xabc", a => a.Dex.Token.GetSecurityAsync("0xabc", "ethereum") },
            { "/v1/dex/search?q=pepe%20coin", a => a.Dex.Token.SearchAsync("pepe coin") },
            { "/v4/dex/spot-pairs/latest?dex_slug=uniswap-v3&network_slug=ethereum&limit=25", a => a.Dex.Pairs.GetSpotPairsLatestAsync(dexSlug: "uniswap-v3", networkSlug: "ethereum", limit: 25) },
            { "/v4/dex/pairs/quotes/latest?contract_address=0xpair&network_slug=ethereum", a => a.Dex.Pairs.GetQuotesLatestAsync("0xpair", "ethereum") },
            { "/v1/dex/platform/list", a => a.Dex.Platform.GetListAsync() },
            { "/v1/dex/platform/detail?platformName=ethereum", a => a.Dex.Platform.GetDetailAsync("ethereum") },
            { "/v1/k-line/points?platform=ethereum&address=0xabc&interval=1h&limit=24", a => a.Dex.Kline.GetPointsAsync("0xabc", "ethereum", "1h", limit: 24) },
            { "/v1/k-line/candles?platform=ethereum&address=0xabc&interval=5m", a => a.Dex.Kline.GetCandlesAsync("0xabc", "ethereum", "5m") },
            { "/v1/dex/holders/trend/list?platform=ethereum&tokenAddress=0xabc&interval=1d", a => a.Dex.Holders.GetTrendListAsync("0xabc", "ethereum", "1d") },
            { "/v1/dex/holders/tag_count?platform=ethereum&tokenAddress=0xabc", a => a.Dex.Holders.GetTagCountAsync("0xabc", "ethereum") },
            { "/v1/dex/holders/count?platform=ethereum&tokenAddress=0xabc", a => a.Dex.Holders.GetCountAsync("0xabc", "ethereum") },
        };

        [Theory]
        [MemberData(nameof(GetRequests), DisableDiscoveryEnumeration = true)]
        public async Task Get_endpoint_sends_documented_request(string expected, Func<CoinMarketCapAPI, Task> call)
        {
            var sent = await Sent(call);

            Assert.Equal("GET", sent.Method);
            // Parameter order has no meaning, so compare the parts as sets.
            Assert.Equal(new SortedSet<string>(expected.Split('?', '&')), new SortedSet<string>(sent.PathAndQuery.Split('?', '&')));
        }

        public static TheoryData<string, string, Func<CoinMarketCapAPI, Task>> PostRequests => new()
        {
            { "/v1/dex/tokens/trending/list", "{}", a => a.Dex.Token.GetTrendingAsync() },
            { "/v1/dex/tokens/trending/list", """{"platformIds":"1","interval":"24h","pageSize":10,"filter":{"minMarketCap":1000,"volume":[{"min":"5","type":"24h"}]}}""",
                a => a.Dex.Token.GetTrendingAsync(new DexLeaderboardRequest { PlatformIds = "1", Interval = "24h", PageSize = 10, Filter = new DexLeaderboardFilter { MinMarketCap = 1000, Volume = new List<DexRangeFilter> { new() { Min = "5", Type = "24h" } } } }) },
            { "/v1/dex/new/list", """{"pageSize":5}""", a => a.Dex.Token.GetNewListAsync(new DexLeaderboardRequest { PageSize = 5 }) },
            { "/v1/dex/gainer-loser/list", "{}", a => a.Dex.Token.GetGainerLoserAsync() },
            { "/v1/dex/meme/list", """{"limit":3,"graduateFilter":{"minHolders":100}}""", a => a.Dex.Token.GetMemeListAsync(new DexMemeListRequest { Limit = 3, GraduateFilter = new DexMemeFilter { MinHolders = 100 } }) },
            { "/v1/dex/tokens/batch-query", """{"platform":"ethereum","addresses":["0xa","0xb"]}""", a => a.Dex.Token.BatchQueryAsync(new[] { "0xa", "0xb" }, "ethereum") },
            { "/v1/dex/token/price/batch", """{"tokens":[{"platform":"bsc","address":"0xa"}]}""", a => a.Dex.Token.BatchPriceAsync(new[] { new DexTokenPriceRequest { Platform = "bsc", Address = "0xa" } }) },
            { "/v1/dex/holders/list", """{"tokenAddress":"0xa","platform":"ethereum","tag":"tag_whale"}""", a => a.Dex.Holders.GetListAsync("0xa", "ethereum", "tag_whale") },
            { "/v1/dex/holders/detail", """{"tokenAddress":"0xa","walletAddress":"0xw","platform":"ethereum","tag":"tag_all"}""", a => a.Dex.Holders.GetDetailAsync("0xa", "0xw", "ethereum") },
        };

        [Theory]
        [MemberData(nameof(PostRequests), DisableDiscoveryEnumeration = true)]
        public async Task Post_endpoint_sends_documented_request(string path, string body, Func<CoinMarketCapAPI, Task> call)
        {
            var sent = await Sent(call);

            Assert.Equal("POST", sent.Method);
            Assert.Equal(path, sent.PathAndQuery);
            Assert.Equal(body, sent.Body);
        }

        [Fact]
        public async Task Required_identifiers_and_exclusive_parameters_are_validated()
        {
            var api = ApiWithStub(HttpStatusCode.OK, "{}", out var handler);

            await Assert.ThrowsAsync<ArgumentException>(() => api.Cryptocurrency.GetSimplePriceAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => api.Cryptocurrency.GetSimplePriceAsync("1", convert: "USD", convertId: "2781"));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Cryptocurrency.GetOHLCVHistoricalV5Async("", id: "1"));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Cryptocurrency.GetTokenUnlocksLatestAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => api.Derivatives.GetMarketPairsByExchangeAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => api.RealWorldAssets.GetInfoAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => api.Dex.Token.GetTokenAsync("", "ethereum"));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Dex.Token.GetTokenAsync("0xa", ""));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Dex.Token.BatchPriceAsync(Array.Empty<DexTokenPriceRequest>()));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Dex.Pairs.GetSpotPairsLatestAsync(networkSlug: "ethereum"));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Dex.Pairs.GetQuotesLatestAsync("0xpair"));
            await Assert.ThrowsAsync<ArgumentException>(() => api.Dex.Kline.GetCandlesAsync("0xa", "ethereum", ""));
            Assert.Null(handler.LastRequest);
        }

        // ---- Keyless mode and errors

        [Fact]
        public async Task Keyless_mode_calls_the_public_api_without_a_key()
        {
            var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{"status":{"error_code":0},"data":[]}""");
            using var api = new CoinMarketCapAPI(new CoinMarketCapOptions { UseKeylessPublicApi = true, ApiKey = "must-not-leak" }, new HttpClient(handler));

            await api.Cryptocurrency.GetSimplePriceAsync("1");

            Assert.Equal("https://pro-api.coinmarketcap.com/public-api/v2/simple/price?id=1", handler.LastRequest!.RequestUri!.ToString());
            Assert.False(handler.LastRequest.Headers.Contains("X-CMC_PRO_API_KEY"));
        }

        [Fact]
        public void Keyless_mode_cannot_be_combined_with_the_sandbox() =>
            Assert.Throws<ArgumentException>(() => new CoinMarketCapAPI(new CoinMarketCapOptions { UseKeylessPublicApi = true, UseSandbox = true }));

        [Theory]
        [InlineData("1001", typeof(CoinMarketCapAuthException))]
        [InlineData("1008", typeof(CoinMarketCapRateLimitException))]
        [InlineData("1022", typeof(CoinMarketCapRateLimitException))]
        [InlineData("500", typeof(CoinMarketCapServerException))]
        public async Task Error_inside_a_200_response_throws_the_matching_exception(string code, Type expected)
        {
            var api = ApiWithStub(HttpStatusCode.OK, $$$"""{"status":{"error_code":"{{{code}}}","error_message":"nope"}}""", out _);
            await Assert.ThrowsAsync(expected, () => api.Dex.Platform.GetListAsync());
        }

        // ---- Response shapes of existing endpoints that failed against the live API in 2.x

        [Fact]
        public async Task Info_by_id_reads_a_map_of_objects()
        {
            var info = await Recorded("cryptocurrency-info").Cryptocurrency.GetInfoAsync("1");
            Assert.Equal("Bitcoin", Assert.Single(Assert.Single(info.Data!)).Name);
        }

        [Fact]
        public async Task Info_by_symbol_reads_a_map_of_arrays()
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"status":{"error_code":0},"data":{"BTC":[{"id":1,"name":"Bitcoin"},{"id":2,"name":"Other"}]}}""", out _);
            Assert.Equal(2, Assert.Single((await api.Cryptocurrency.GetInfoAsync(symbols: "BTC")).Data!).Count);
        }

        [Fact]
        public async Task Category_reads_the_bare_object()
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"status":{"error_code":0},"data":{"id":"605e2ce9d41eae1066535f7c","name":"A16Z","coins":[{"id":1,"cmc_rank":null,"is_active":1}]}}""", out _);
            var category = Assert.Single((await api.Cryptocurrency.GetCategoryAsync("605e2ce9d41eae1066535f7c")).Data!);
            Assert.Equal("605e2ce9d41eae1066535f7c", category.Id);
            Assert.True(Assert.Single(category.Coins).IsActive);
        }

        [Fact]
        public async Task Community_posts_without_a_last_score_are_still_one_record()
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"status":{"error_code":0},"data":{"list":[{"post_id":"5"}],"last_score":null}}""", out _);
            Assert.Single(Assert.Single((await api.Content.GetPostLatestAsync()).Data!).List!);
        }

        [Fact]
        public async Task Exchange_assets_read_a_plain_array()
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"status":{"error_code":0},"data":[{"wallet_address":"0x1","balance":2},{"wallet_address":"0x2","balance":3}]}""", out _);
            Assert.Equal(2, Assert.Single((await api.Exchange.GetAssetsAsync("270")).Data!).Count);
        }

        [Fact]
        public async Task Categories_and_price_conversion_read_live_responses()
        {
            Assert.Equal(2, (await Recorded("cryptocurrency-categories").Cryptocurrency.GetCategoriesAsync()).Data!.Count);
            var conversion = (await Recorded("price-conversion").Tools.GetPriceConversionAsync(2, "1")).Data!;
            Assert.Equal(1, conversion.Id);
            Assert.True(conversion.Quote!["USD"].Price > 0);
        }

        [Fact]
        public async Task New_fields_of_existing_endpoints_are_read()
        {
            var global = (await Recorded("global-metrics-latest").GlobalMetrics.GetQuotesLatestAsync()).Data!;
            Assert.Equal(54.40914743, global.BitcoinDominanceYesterday);
            Assert.Equal(7681147, global.TrackedYearlyNumber!.MaxIncrementalNumber);
            Assert.Equal(1724905212742.9731, global.Quote!["USD"].TotalMarketCapYesterday);

            var index = (await Recorded("cmc20-historical").Index.GetCmc20HistoricalAsync("daily")).Data!;
            Assert.Equal(45683.18975356675, index[0].Constituents[0].PriceUsd);

            Assert.Equal(1, (await Recorded("listings-latest-v3").Cryptocurrency.GetListingLatestV3Async()).Data![0].Id);
            Assert.Equal(1, (await Recorded("quotes-latest-v3").Cryptocurrency.GetQuotesLatestV3Async("1")).Data![0].Id);
        }

        // ---- New endpoints

        [Fact]
        public async Task Simple_price_and_altcoin_season_read_live_responses()
        {
            var prices = (await Recorded("simple-price").Cryptocurrency.GetSimplePriceAsync("1,1027")).Data!;
            Assert.Equal(new[] { "BTC", "ETH" }, new[] { prices[0].Symbol, prices[1].Symbol });
            Assert.Equal("EUR", prices[0].Quotes[1].Symbol);
            Assert.Equal(41853.33165518218, prices[0].Quotes[1].Price);

            var season = (await Recorded("altcoin-season-latest").GlobalMetrics.GetAltcoinSeasonIndexLatestAsync()).Data!;
            Assert.Equal(52, season.AltcoinIndex);
            Assert.Equal(new DateTime(2026, 12, 15), season.YearlyHighDate);

            var history = (await Recorded("altcoin-season-historical").GlobalMetrics.GetAltcoinSeasonIndexHistoricalAsync()).Data!;
            Assert.Equal(72, history.Points[0].AltcoinIndex);
        }

        [Fact]
        public async Task Ohlcv_v5_reads_rows_by_position()
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"status":{"error_code":0},"data":[[1.5,3,1,2,100,5000,1797886800000,null,null,1797886859999]]}""", out _);
            var candle = Assert.Single((await api.Cryptocurrency.GetOHLCVHistoricalV5Async("1m", id: "1")).Data!);
            Assert.Equal((1.5, 3d, 1d, 2d, 100d, 5000d), (candle.Open, candle.High, candle.Low, candle.Close, candle.Volume, candle.MarketCap));
            Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1797886800000).UtcDateTime, candle.OpenTime);
            Assert.Null(candle.HighTime);
        }

        // ---- DEX

        [Fact]
        public async Task Dex_token_responses_are_read()
        {
            var token = (await Recorded("dex-token").Dex.Token.GetTokenAsync(Token, "ethereum")).Data!;
            Assert.Equal(("USDT", 6, 0.9988769289299796), (token.Symbol, token.Decimals, token.PriceUsd));
            Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1797887867000).UtcDateTime, token.PriceUpdatedAt);
            Assert.Equal(("5m", 22L), (token.Statistics[0].Interval, token.Statistics[0].TransactionCount));
            Assert.Equal("WETH", token.Pools[0].Token0!.Symbol);

            Assert.Equal(0.9988769289299796, (await Recorded("dex-token-price").Dex.Token.GetPriceAsync(Token, "ethereum")).Data!.PriceUsd);
            Assert.Equal("Ring Exchange (Ethereum)", (await Recorded("dex-token-pools").Dex.Token.GetPoolsAsync(Token, "ethereum")).Data![0].ExchangeName);
            Assert.Equal("PEPE", (await Recorded("dex-search").Dex.Token.SearchAsync("pepe")).Data!.Tokens[0].Symbol);

            var security = (await Recorded("dex-security").Dex.Token.GetSecurityAsync(Token, "ethereum")).Data![0];
            Assert.Equal(("safe", 0d, "No"), (security.SecurityLevel, security.Extra!.BuyTax, security.EvmDisplay!.UnverifiedContractStatus));

            var swaps = (await Recorded("dex-transactions").Dex.Token.GetTransactionsAsync(Token, "ethereum")).Data!;
            Assert.NotNull(swaps.LastId);
            Assert.Equal(("sell", 46041.750785, 26681397L, "large_sell_txn"), (swaps.Swaps[0].Type, swaps.Swaps[0].Token0Amount, swaps.Swaps[0].BlockHeight, swaps.Swaps[0].Tags[0].Name));

            Assert.Equal("add", (await Recorded("dex-liquidity-change").Dex.Token.GetLiquidityChangeAsync(Token, "ethereum")).Data!.Changes[0].Type);
        }

        [Fact]
        public async Task Dex_pair_platform_and_kline_responses_are_read()
        {
            var pair = (await Recorded("dex-spot-pairs").Dex.Pairs.GetSpotPairsLatestAsync(dexSlug: "uniswap-v3")).Data![0];
            Assert.Equal(("WBTC/WETH", "MTAw", "2781"), (pair.Name, pair.ScrollId, pair.Quote[0].ConvertId));
            Assert.Equal("USDC/WETH", (await Recorded("dex-pair-quotes").Dex.Pairs.GetQuotesLatestAsync("0x", "ethereum")).Data![0].Name);

            Assert.Equal("BSC", (await Recorded("dex-platform-list").Dex.Platform.GetListAsync()).Data![0].DexerName);
            Assert.Equal(1027, (await Recorded("dex-platform-detail").Dex.Platform.GetDetailAsync("ethereum")).Data!.CryptoId);

            var candle = (await Recorded("dex-candles").Dex.Kline.GetCandlesAsync(Token, "ethereum", "1h")).Data![0];
            Assert.Equal(188, candle.TraderCount);
            Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1797879600000).UtcDateTime, candle.Timestamp);
            Assert.True(candle.Low <= candle.Open && candle.High >= candle.Close);

            var point = (await Recorded("dex-points").Dex.Kline.GetPointsAsync(Token, "ethereum", "1h")).Data![0];
            Assert.Equal((0.9990110431343656, candle.Timestamp), (point.Price, point.Timestamp));
        }

        [Fact]
        public async Task Dex_holder_responses_are_read()
        {
            Assert.Equal(15537853, (await Recorded("dex-holders-count").Dex.Holders.GetCountAsync(Token, "ethereum")).Data!.Count);

            var holder = (await Recorded("dex-holders-list").Dex.Holders.GetListAsync(Token, "ethereum")).Data!.Holders[0];
            Assert.Equal(("Binance: Hot Wallet 20", 18.88741889), (holder.PublicName, holder.Percent));
            Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1562684042).UtcDateTime, holder.FirstActiveTime);
            Assert.Null(holder.SpotClearedAt); // "0" on the wire: the position is still open
        }

        [Fact]
        public async Task Dex_leaderboard_and_meme_lists_read_documented_shapes()
        {
            var api = ApiWithStub(HttpStatusCode.OK, """{"data":{"leaderboardList":[{"sym":"AAA","p":"1.5","hld":"","sts":null}],"nextPageIndex":"2"},"status":{"error_code":"0"}}""", out _);
            var page = (await api.Dex.Token.GetTrendingAsync()).Data!;
            Assert.Equal(("2", "AAA", 1.5), (page.NextPageIndex, page.Tokens[0].Symbol, page.Tokens[0].PriceUsd));
            Assert.Null(page.Tokens[0].Holders);
            Assert.Empty(page.Tokens[0].Statistics);

            api = ApiWithStub(HttpStatusCode.OK, """{"data":{"newCreations":[{"sym":"NEW","bc":"12.5"}],"graduates":null},"status":{"error_code":"0"}}""", out _);
            var memes = (await api.Dex.Token.GetMemeListAsync()).Data!;
            Assert.Equal(12.5, memes.NewCreations[0].BondingCurveProgress);
            Assert.Empty(memes.Graduates);
        }
    }
}
