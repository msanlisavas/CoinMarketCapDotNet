# Migrating from CoinMarketCapDotNet v2 to v3

v3 adds every endpoint that CoinMarketCap documents today and corrects the ones that did not match the live API. If you do not use `api.Dex`, most code compiles unchanged.

## DEX: new parameters and models

The v2 DEX methods sent parameters that the API does not know (`network_slug`, `token_address`, `keyword`), and their models did not match the responses. They failed, or returned empty or unrelated data. v3 follows the documented contract.

| v2 | v3 |
|----|----|
| `Dex.Token.GetTokenAsync(address, networkSlug: "ethereum")` | `Dex.Token.GetTokenAsync(address, platform: "ethereum")` |
| `Dex.Token.GetTrendingAsync(networkSlug, limit)` | `Dex.Token.GetTrendingAsync(new DexLeaderboardRequest { PlatformIds = "1", PageSize = 10 })` |
| `GetNewListAsync`, `GetGainerLoserAsync` with separate parameters | the same `DexLeaderboardRequest` |
| `GetMemeListAsync` with separate parameters | `new DexMemeListRequest { ... }`. The result has `NewCreations`, `AboutGraduates` and `Graduates`. |
| `BatchPriceAsync(addresses, networkSlug)` | `BatchPriceAsync(new[] { new DexTokenPriceRequest { Platform = "ethereum", Address = "0x..." } })` |
| `BatchQueryAsync(addresses, networkSlug)` | `BatchQueryAsync(addresses, platform)` |
| `Dex.Holders.GetListAsync(address, networkSlug, limit, ...)` | `Dex.Holders.GetListAsync(tokenAddress, platform, tag: "tag_all")` |

Positional calls such as `GetPriceAsync("0x...", "ethereum")` keep working.

Return types that changed shape:

| Method | `Data` in v3 |
|--------|--------------|
| `GetTrendingAsync`, `GetNewListAsync`, `GetGainerLoserAsync` | `DexLeaderboardData`: rows in `.Tokens`, plus paging fields |
| `SearchAsync` | `DexTokenSearchData`: `.Tokens`, `.Total` |
| `GetTransactionsAsync` | `DexTokenTransactionsData`: `.Swaps`, `.LastId` |
| `GetLiquidityChangeAsync` | `DexTokenLiquidityChangesData`: `.Changes`, `.LastId` |
| `GetLiquidityAsync`, `GetSecurityAsync` | a list |
| `Holders.GetListAsync` | `DexHoldersListData`: `.Holders` |
| `Holders.GetTagCountAsync` | `DexHoldersTagCountData`: `.Tags` |

The model namespaces are flatter: `Models.Dex.Holders`, `Models.Dex.Kline`, `Models.Dex.Pairs`, `Models.Dex.Platform`.

## Other type changes

| Member | v2 | v3 | Why |
|--------|----|----|-----|
| `CategoryData.Id` | `int` | `string?` | Category IDs are hexadecimal strings |
| `PriceConversionData.Id` | `string?` | `int?` | The API returns a number |
| `CoinData.CmcRank`, `CoinData.NumMarketPairs` | `int` | `int?` | |
| `AirdropData.TotalPrize`, `AirdropsData.TotalPrize` | `int?` | `decimal?` | Values can exceed `int` |

`ICoinMarketCapAPI` has three new members: `RealWorldAssets`, `Derivatives` and `CmcAi`. Add them to your own implementations.

## Errors inside HTTP 200 responses

CoinMarketCap's own codes (1001 to 1011, 1022) now give the same typed exceptions as the matching HTTP status. For example, 1008 throws `CoinMarketCapRateLimitException`.

## Obsolete methods

CoinMarketCap has deprecated these endpoints. The methods still work, with a compiler warning.

| Obsolete | Use |
|----------|-----|
| `GetListingLatestAsync` (v1) | `GetListingLatestV3Async` |
| `GetQuotesLatestAsync` (v2) | `GetQuotesLatestV3Async` |
| `GetQuotesHistoricalV2Async` | `GetQuotesHistoricalV3Async` |
| `GetOHCLVHistoricalAsync` (v2) | `GetOHLCVHistoricalV5Async` |
