using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Quote normalized by CoinMarketCap, in one convert currency.</summary>
    public class DerivativesMarketPairQuoteData
    {
        /// <summary>CoinMarketCap ID of the conversion currency.</summary>
        [JsonPropertyName("convert_id")]
        public int? ConvertId { get; set; }

        /// <summary>Symbol of the conversion currency.</summary>
        [JsonPropertyName("convert_symbol")]
        public string? ConvertSymbol { get; set; }

        /// <summary>Normalized last price in the conversion currency.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>Normalized 24h trade volume in the conversion currency.</summary>
        [JsonPropertyName("volume_24h")]
        public double? Volume24h { get; set; }

        /// <summary>Normalized open interest in the conversion currency.</summary>
        [JsonPropertyName("open_interest")]
        public double? OpenInterest { get; set; }

        /// <summary>Timestamp (RFC 3339 UTC) of the last update.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
