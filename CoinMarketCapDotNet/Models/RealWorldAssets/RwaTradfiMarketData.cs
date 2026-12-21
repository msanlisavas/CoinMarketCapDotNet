using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>A market where a tokenized asset trades.</summary>
    public class RwaTradfiMarketData
    {
        /// <summary>Exchange listing the market.</summary>
        [JsonPropertyName("exchange")]
        public RwaExchangeData? Exchange { get; set; }

        /// <summary>The ticker as listed on that exchange.</summary>
        [JsonPropertyName("ticker")]
        public string? Ticker { get; set; }

        /// <summary>Direct link to the market/trading page on the exchange.</summary>
        [JsonPropertyName("market_url")]
        public string? MarketUrl { get; set; }
    }
}
