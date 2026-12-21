using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>One data point of an RWA time series, in one convert currency.</summary>
    public class RwaHistoricalQuoteData
    {
        /// <summary>Start of the interval period the data point belongs to (ISO 8601, UTC).</summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>CoinMarketCap ID of the convert currency (<c>2781</c> for USD).</summary>
        [JsonPropertyName("convert_id")]
        public int? ConvertId { get; set; }

        /// <summary>Symbol of the convert currency.</summary>
        [JsonPropertyName("convert_symbol")]
        public string? ConvertSymbol { get; set; }

        /// <summary>Aggregate price across the underlying tokens, in the convert currency.</summary>
        [JsonPropertyName("average_tokenized_price")]
        public double? AverageTokenizedPrice { get; set; }

        /// <summary>Aggregate tokenized market cap, in the convert currency.</summary>
        [JsonPropertyName("tokenized_market_cap")]
        public double? TokenizedMarketCap { get; set; }

        /// <summary>Aggregate trailing 24h tokenized volume, in the convert currency.</summary>
        [JsonPropertyName("tokenized_volume_24h")]
        public double? TokenizedVolume24h { get; set; }
    }
}
