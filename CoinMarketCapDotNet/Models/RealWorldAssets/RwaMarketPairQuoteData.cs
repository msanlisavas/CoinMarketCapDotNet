using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Price and volume in one convert currency.</summary>
    public class RwaMarketPairQuoteData
    {
        /// <summary>CoinMarketCap ID of the quote currency.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Symbol of the quote currency.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Converted price.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>Converted 24h volume.</summary>
        [JsonPropertyName("volume_24h")]
        public double? Volume24h { get; set; }

        /// <summary>ISO 8601 timestamp.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
