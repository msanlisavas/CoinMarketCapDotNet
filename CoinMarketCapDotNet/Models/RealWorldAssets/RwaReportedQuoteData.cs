using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Price and volume as reported by the exchange.</summary>
    public class RwaReportedQuoteData
    {
        /// <summary>Reported price.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>24h volume in base units.</summary>
        [JsonPropertyName("volume_24h_base")]
        public double? Volume24hBase { get; set; }

        /// <summary>24h volume in quote units.</summary>
        [JsonPropertyName("volume_24h_quote")]
        public double? Volume24hQuote { get; set; }

        /// <summary>ISO 8601 timestamp.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
