// This file holds integration tests that require a live CoinMarketCap API key in the fixture.
// They are not run automatically; nullable analysis is disabled here to avoid noise on response-chain dereferences.
#nullable disable

using CoinMarketCapDotNet.Api;
using CoinMarketCapDotNet.Models.Dex.Token.Price;
using CoinMarketCapDotNet_Tests.Collection;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace CoinMarketCapDotNet_Tests
{
    [Collection("CoinMarketCapAPICollection")]
    public class CoinMarketCapAPITests
    {
        private readonly CoinMarketCapAPIFixture _fixture;

        public CoinMarketCapAPITests(CoinMarketCapAPIFixture fixture)
        {
            _fixture = fixture;
        }

        #region Api
        [Fact]
        public async Task GetMapAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetMapAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetInfoAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetInfoAsync("", "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data[0].FirstOrDefault().Symbol == "BTC");

        }
        [Fact]
        public async Task GetListingLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetListingLatestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetListingHistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetListingHistoricalAsync(DateTime.UtcNow);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0 && result.Data[0].DateAdded.GetValueOrDefault() == DateTime.UtcNow.Date);

        }

        [Fact]
        public async Task GetListingNewAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetListingNewAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetTrendingGainersLosersAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetTrendingGainersLosersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetTrendingLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetTrendingLatestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetTrendingMostVisitedAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetTrendingMostVisitedAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetMarketPairsLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetMarketPairsLatestAsync("", "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Symbol == "BTC");

        }
        [Fact]
        public async Task GetOHCLVLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetOHLCVLatestAsync("", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data[0].FirstOrDefault().Symbol == "BTC");

        }
        [Fact]
        public async Task GetOHCLVLatestAsync_ReturnsMultipleExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetOHLCVLatestAsync("", "BTC,ETH");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data[0].FirstOrDefault().Symbol == "BTC" && result.Data[1].FirstOrDefault().Symbol == "ETH");

        }
        [Fact]
        public async Task GetOHCLVHistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetOHCLVHistoricalAsync("", "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data[0].FirstOrDefault().Symbol == "BTC");

        }
        [Fact]
        public async Task GetPricePerformanceStatsLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetPricePerformanceStatsLatestAsync("", "", "ACA");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count == 1);

        }
        [Fact]
        public async Task GetQuotesHistoricalV2Async_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetQuotesHistoricalV2Async("", "BTC", DateTime.UtcNow.AddDays(-20), DateTime.UtcNow);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0 && result.Data[0].Symbol == "BTC");

        }
        [Fact]
        public async Task GetQuotesHistoricalV3Async_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetQuotesHistoricalV3Async("", "BTC", DateTime.UtcNow.AddDays(-20), DateTime.UtcNow);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0 && result.Data.First().Value.Symbol == "BTC");

        }
        [Fact]
        public async Task GetQuotesLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetQuotesLatestAsync("", "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data[0].FirstOrDefault().Symbol == "BTC");

        }
        [Fact]
        public async Task GetCategoryAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetCategoryAsync("1");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null && result.Data[0].Id == "1");

        }
        [Fact]
        public async Task GetCategoriesAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetCategoriesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetAirdropAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetAirdropAsync("1");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetAirdropsAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Cryptocurrency.GetAirdropsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetFiatMapAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Fiat.GetMapAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetAssetsAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetAssetsAsync("270");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetExchangeInfoAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetInfoAsync("", "binance");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0 && result.Data[0].Slug == "binance");

        }
        [Fact]
        public async Task GetExchangeMapAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetMapAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetExchangeListingLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetListingLatestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetExchangeMarketPairLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetMarketPairsAsync("", "binance");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null && result.Data.Slug == "binance");

        }
        [Fact]
        public async Task GetExchangeQuotesHistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetQuotesHistoricalAsync("", "binance");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null && result.Data[0].Slug == "binance");

        }
        [Fact]
        public async Task GetExchangeQuotesLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Exchange.GetQuotesLatestAsync("", "binance");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null && result.Data[0].Slug == "binance");

        }
        [Fact]
        public async Task GetGlobalMetricsQuotesHistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.GlobalMetrics.GetQuotesHistoricalAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetGlobalMetricsQuotesLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.GlobalMetrics.GetQuotesLatestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null);

        }
        [Fact]
        public async Task GetToolsPriceConversionAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Tools.GetPriceConversionAsync(100, "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null && result.Data.Symbol == "BTC");

        }
        [Fact]
        public async Task GetBlockchainStatisticsLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Blockchain.GetStatisticsLatestAsync("1,2,1027");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data != null && result.Data.Count == 3);

        }
        [Fact]
        public async Task GetKeyInfoAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Key.GetKeyInfoAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Plan.RateLimitMinute > 0);

        }
        [Fact]
        public async Task GetContentLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Content.GetContentLatestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetCommunityTrendingTokenAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Community.GetTrendingTokenAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetCommunityTrendingTopicAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Community.GetTrendingTopicAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetContentPostCommentsAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Content.GetPostCommentsAsync("1");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetContentPostsLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Content.GetPostLatestAsync("", "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetContentPostsTopAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act
            var result = await coinMarketCapAPI.Content.GetPostTopAsync("", "", "BTC");

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);

        }
        [Fact]
        public async Task GetContentPostsTopAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Content.GetPostTopAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetContentPostsLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Content.GetPostLatestAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetContentPostCommentsAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Content.GetPostCommentsAsync("1");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetCommunityTrendingTopicAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Community.GetTrendingTopicAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetCommunityTrendingTokenAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Community.GetTrendingTokenAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetKeyInfoAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Key.GetKeyInfoAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetContentLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Content.GetContentLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetToolsPriceConversionAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Tools.GetPriceConversionAsync(100, "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetGlobalMetricsQuotesLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.GlobalMetrics.GetQuotesLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetGlobalMetricsQuotesHistoricalAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.GlobalMetrics.GetQuotesHistoricalAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetExchangQuotesLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetQuotesLatestAsync("", "binance");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetExchangQuotesHistoricalLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetQuotesHistoricalAsync("", "binance");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetExchangMarketPairLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetMarketPairsAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetExchangListingLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetListingLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetExchangeMapAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetMapAsync("", "binance");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetExchangeInfoAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetInfoAsync("", "binance");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetAssetsAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Exchange.GetAssetsAsync("270");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetAirdropAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetAirdropAsync("1");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetAirdropsAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetAirdropsAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetCategoriesAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetCategoriesAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }

        [Fact]
        public async Task GetCategoryAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetCategoryAsync("1");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetAirdropAsync_ThrowsException_WhenIdIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetAirdropAsync("");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetCategoryAsync_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetCategoryAsync("");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetQuotesLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetQuotesLatestAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetQuotesLatestAsync_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetQuotesLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetQuotesHistoricalV2Async_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetQuotesHistoricalV2Async("", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetQuotesHistoricalV2Async_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetQuotesHistoricalV2Async();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetQuotesHistoricalV3Async_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetQuotesHistoricalV3Async("", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetQuotesHistoricalV3Async_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetQuotesHistoricalV3Async();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetPricePerformanceStatsLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetPricePerformanceStatsLatestAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetPricePerformanceStatsLatestAsync_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetPricePerformanceStatsLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }

        [Fact]
        public async Task GetOHCLVHistoricalAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetOHCLVHistoricalAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetOHCLVHistoricalAsync_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetOHCLVHistoricalAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetOHCLVLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetOHLCVLatestAsync("", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetOHCLVLatestAsync_ThrowsException_WhenIdAndSymbolIsNull()
        {
            _fixture.SetSandboxMode(true); // use sandbox mode
            // Arrange
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetOHLCVLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetMarketPairsLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetMarketPairsLatestAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetTrendingMostVisitedAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetTrendingMostVisitedAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetTrendingLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetTrendingLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetTrendingGainersLosersAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetTrendingGainersLosersAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetListingNewAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetListingNewAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }

        [Fact]
        public async Task GetInfoAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetInfoAsync("", "", "BTC");
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }

        [Fact]
        public async Task GetMapAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetMapAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetListingLatestAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetListingLatestAsync();
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }
        [Fact]
        public async Task GetListingHistoricalAsync_ThrowsException_WhenApiReturnsError()
        {
            // Arrange
            var apiKey = "invalid_api_key";
            var coinMarketCapAPI = new CoinMarketCapAPI(apiKey);

            // Act & Assert
            await Assert.ThrowsAnyAsync<Exception>(async () =>
            {
                await coinMarketCapAPI.Cryptocurrency.GetListingHistoricalAsync(DateTime.UtcNow);
            });

            _fixture.Dispose(); // Reset shared fixture after using a different API key
        }

        // v2.x endpoints (Fear & Greed, CMC indices, V3 variants, DEX) — these are not served by
        // sandbox-api.coinmarketcap.com, so these tests intentionally hit the production API using
        // the key configured in CoinMarketCapAPIFixture. Requires a plan that includes each endpoint;
        // DEX endpoints in particular require Standard+ (v2.2.0+ of this wrapper).

        [Fact]
        public async Task FearAndGreed_GetLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.FearAndGreed.GetLatestAsync();

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.NotNull(result.Data.Value);
        }

        [Fact]
        public async Task FearAndGreed_GetHistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.FearAndGreed.GetHistoricalAsync(limit: 10);

            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);
        }

        [Fact]
        public async Task Index_GetCmc100LatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.Index.GetCmc100LatestAsync();

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.NotNull(result.Data.Value);
        }

        [Fact]
        public async Task Index_GetCmc100HistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.Index.GetCmc100HistoricalAsync(interval: "daily", count: 7);

            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);
        }

        [Fact]
        public async Task Index_GetCmc20LatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.Index.GetCmc20LatestAsync();

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.NotNull(result.Data.Value);
        }

        [Fact]
        public async Task Index_GetCmc20HistoricalAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.Index.GetCmc20HistoricalAsync(interval: "daily", count: 7);

            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);
        }

        [Fact]
        public async Task GetListingLatestV3Async_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.Cryptocurrency.GetListingLatestV3Async(limit: 5);

            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);
        }

        [Fact]
        public async Task GetQuotesLatestV3Async_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);
            var coinMarketCapAPI = _fixture.CoinMarketCapAPI;

            var result = await coinMarketCapAPI.Cryptocurrency.GetQuotesLatestV3Async(symbol: "BTC");

            Assert.NotNull(result);
            Assert.True(result.Data.Count > 0);
        }

        // DEX test inputs — well-known mainnet addresses on Ethereum. CMC's v4 DEX API is case-sensitive
        // for address lookups and expects lowercase, so these are all kept lowercase.
        private const string DexNetwork = "ethereum";
        private const string DexTokenUsdt = "0xdac17f958d2ee523a2206206994597c13d831ec7";       // USDT
        private const string DexTokenWeth = "0xc02aaa39b223fe8d0a0e5c4f27ead9083c756cc2";       // WETH
        private const string DexPairUsdcWeth = "0x88e6a0c2ddd26feeb64f039a2c41296fcb3f5640";     // Uniswap V3 USDC/WETH 0.05%
        private const string DexHolderBinanceHot = "0x28c6c06298d514db089934071355e5743bf21d60"; // Binance hot wallet 14
        private const string DexSlug = "uniswap-v3";

        [Fact]
        public async Task Dex_Token_GetTrendingAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetTrendingAsync();

            Assert.NotEmpty(result.Data.Tokens);
        }

        [Fact]
        public async Task Dex_Token_BatchQueryAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.BatchQueryAsync(new[] { DexTokenUsdt, DexTokenWeth }, DexNetwork);

            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Dex_Token_BatchPriceAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.BatchPriceAsync(new[] { new DexTokenPriceRequest { Platform = DexNetwork, Address = DexTokenUsdt } });

            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Dex_Token_GetNewListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetNewListAsync();

            Assert.NotEmpty(result.Data.Tokens);
        }

        [Fact]
        public async Task Dex_Token_GetMemeListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetMemeListAsync();

            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Dex_Token_GetGainerLoserAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetGainerLoserAsync();

            Assert.NotEmpty(result.Data.Tokens);
        }

        [Fact]
        public async Task Dex_Token_GetTokenAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetTokenAsync(DexTokenUsdt, DexNetwork);

            Assert.Equal("USDT", result.Data.Symbol);
        }

        [Fact]
        public async Task Dex_Token_GetPriceAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetPriceAsync(DexTokenUsdt, DexNetwork);

            Assert.True(result.Data.PriceUsd > 0);
        }

        [Fact]
        public async Task Dex_Token_GetPoolsAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetPoolsAsync(DexTokenUsdt, DexNetwork);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Token_GetLiquidityAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetLiquidityAsync(DexTokenUsdt, DexNetwork, limit: 10);

            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Dex_Token_GetTransactionsAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetTransactionsAsync(DexTokenUsdt, DexNetwork, limit: 10);

            Assert.NotEmpty(result.Data.Swaps);
        }

        [Fact]
        public async Task Dex_Token_GetSecurityAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetSecurityAsync(DexTokenUsdt, DexNetwork);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Token_SearchAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.SearchAsync("pepe");

            Assert.NotEmpty(result.Data.Tokens);
        }

        [Fact]
        public async Task Dex_Token_GetLiquidityChangeAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Token.GetLiquidityChangeAsync(DexTokenUsdt, DexNetwork, limit: 10);

            Assert.NotEmpty(result.Data.Changes);
        }

        [Fact]
        public async Task Dex_Pairs_GetSpotPairsLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Pairs.GetSpotPairsLatestAsync(dexSlug: DexSlug, networkSlug: DexNetwork, limit: 10);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Pairs_GetQuotesLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Pairs.GetQuotesLatestAsync(DexPairUsdcWeth, networkSlug: DexNetwork);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Platform_GetListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Platform.GetListAsync();

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Platform_GetDetailAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Platform.GetDetailAsync(DexNetwork);

            Assert.Equal("Ethereum", result.Data.Name);
        }

        [Fact]
        public async Task Dex_Kline_GetPointsAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Kline.GetPointsAsync(DexTokenUsdt, DexNetwork, "1h", limit: 24);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Kline_GetCandlesAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Kline.GetCandlesAsync(DexTokenUsdt, DexNetwork, "1h", limit: 24);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task Dex_Holders_GetListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Holders.GetListAsync(DexTokenUsdt, DexNetwork);

            Assert.NotEmpty(result.Data.Holders);
        }

        [Fact]
        public async Task Dex_Holders_GetDetailAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Holders.GetDetailAsync(DexTokenUsdt, DexHolderBinanceHot, DexNetwork);

            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Dex_Holders_GetTrendListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Holders.GetTrendListAsync(DexTokenUsdt, DexNetwork, "1d", limit: 7);

            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task Dex_Holders_GetTagCountAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Holders.GetTagCountAsync(DexTokenUsdt, DexNetwork);

            Assert.NotEmpty(result.Data.Tags);
        }

        [Fact]
        public async Task Dex_Holders_GetCountAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Dex.Holders.GetCountAsync(DexTokenUsdt, DexNetwork);

            Assert.True(result.Data.Count > 0);
        }
        #endregion

        #region Endpoints added in 3.0
        [Fact]
        public async Task GetSimplePriceAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Cryptocurrency.GetSimplePriceAsync("1");

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task GetOHLCVHistoricalV5Async_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Cryptocurrency.GetOHLCVHistoricalV5Async("1d", id: "1", count: 5);

            Assert.NotEmpty(result.Data);
        }

        [Fact]
        public async Task GetTokenUnlocksListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Cryptocurrency.GetTokenUnlocksListAsync(limit: 5);

            Assert.NotEmpty(result.Data.Cryptocurrencies);
        }

        [Fact]
        public async Task GetAltcoinSeasonIndexLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.GlobalMetrics.GetAltcoinSeasonIndexLatestAsync();

            Assert.NotNull(result.Data.AltcoinIndex);
        }

        [Fact]
        public async Task CmcAi_GetLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.CmcAi.GetLatestAsync();

            Assert.NotEmpty(result.Data.Insights);
        }

        [Fact]
        public async Task Derivatives_GetExchangesAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Derivatives.GetExchangesAsync(limit: 5);

            Assert.NotEmpty(result.Data.Exchanges);
        }

        [Fact]
        public async Task Derivatives_GetLiquidationsLatestAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.Derivatives.GetLiquidationsLatestAsync();

            Assert.NotEmpty(result.Data.Quotes);
        }

        [Fact]
        public async Task RealWorldAssets_GetListAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.RealWorldAssets.GetListAsync(limit: 5);

            Assert.NotEmpty(result.Data.RwaAssets);
        }

        [Fact]
        public async Task RealWorldAssets_GetIssuersAsync_ReturnsExpectedData()
        {
            _fixture.SetSandboxMode(false);

            var result = await _fixture.CoinMarketCapAPI.RealWorldAssets.GetIssuersAsync(limit: 5);

            Assert.NotEmpty(result.Data.Issuers);
        }
        #endregion
    }

}