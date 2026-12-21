using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Aggregate statistics of a derivatives exchange in one convert currency.</summary>
    public class DerivativesExchangeQuoteData
    {
        /// <summary>CoinMarketCap ID of the conversion currency.</summary>
        [JsonPropertyName("convert_id")]
        public int? ConvertId { get; set; }

        /// <summary>Symbol of the conversion currency.</summary>
        [JsonPropertyName("convert_symbol")]
        public string? ConvertSymbol { get; set; }

        /// <summary>Aggregate open interest across this exchange's derivative markets, in the conversion currency.</summary>
        [JsonPropertyName("open_interest")]
        public double? OpenInterest { get; set; }

        /// <summary>Aggregate open interest in USD.</summary>
        [JsonPropertyName("open_interest_usd")]
        public double? OpenInterestUsd { get; set; }

        /// <summary>Aggregate 24h derivative trade volume in the conversion currency.</summary>
        [JsonPropertyName("derivative_volume")]
        public double? DerivativeVolume { get; set; }

        /// <summary>Aggregate 24h derivative trade volume in USD.</summary>
        [JsonPropertyName("derivative_volume_usd")]
        public double? DerivativeVolumeUsd { get; set; }

        /// <summary>Maker fee charged by this exchange (percentage).</summary>
        [JsonPropertyName("maker_fees")]
        public double? MakerFees { get; set; }

        /// <summary>Taker fee charged by this exchange (percentage).</summary>
        [JsonPropertyName("taker_fees")]
        public double? TakerFees { get; set; }

        /// <summary>Timestamp (RFC 3339 UTC) of the last update for this quote.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
