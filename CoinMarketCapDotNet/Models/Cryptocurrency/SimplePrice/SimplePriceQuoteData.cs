using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.SimplePrice
{
    /// <summary>Latest price of a cryptocurrency in one convert currency.</summary>
    public class SimplePriceQuoteData
    {
        /// <summary>Convert currency symbol (e.g. <c>USD</c>).</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Latest price in the convert currency.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>Market cap in the convert currency. Present only when <c>include_market_cap</c> (or <c>include_all</c>) is true.</summary>
        [JsonPropertyName("market_cap")]
        public double? MarketCap { get; set; }

        /// <summary>24-hour trading volume in the convert currency. Present only when <c>include_24h_volume</c> (or <c>include_all</c>) is true.</summary>
        [JsonPropertyName("volume_24h")]
        public double? Volume24h { get; set; }

        /// <summary>24-hour price change percentage. Present only when <c>include_24h_change</c> (or <c>include_all</c>) is true.</summary>
        [JsonPropertyName("percent_change_24h")]
        public double? PercentChange24h { get; set; }

        /// <summary>ISO 8601 timestamp of the price. Present only when <c>include_last_updated</c> (or <c>include_all</c>) is true.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
