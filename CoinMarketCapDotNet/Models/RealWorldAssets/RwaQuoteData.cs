using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Tokenized values of an RWA asset in one convert currency.</summary>
    public class RwaQuoteData
    {
        /// <summary>CoinMarketCap ID of the quote currency.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Symbol of the quote currency.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Aggregate tokenized price in the converted currency.</summary>
        [JsonPropertyName("average_tokenized_price")]
        public double? AverageTokenizedPrice { get; set; }

        /// <summary>Aggregate tokenized market cap in the converted currency.</summary>
        [JsonPropertyName("tokenized_market_cap")]
        public double? TokenizedMarketCap { get; set; }

        /// <summary>Aggregate 24h tokenized volume in the converted currency.</summary>
        [JsonPropertyName("tokenized_volume_24h")]
        public double? TokenizedVolume24h { get; set; }

        /// <summary>ISO 8601 timestamp of the quote.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
