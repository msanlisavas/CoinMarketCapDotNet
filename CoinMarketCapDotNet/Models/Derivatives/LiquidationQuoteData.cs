using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Liquidations over rolling windows, in one convert currency.</summary>
    public class LiquidationQuoteData
    {
        /// <summary>CoinMarketCap ID of the convert currency (e.g. <c>2781</c> for USD). Always present.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Symbol of the convert currency (e.g. <c>USD</c>). Always present.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Total notional liquidated in the rolling 1h window, in the convert currency.</summary>
        [JsonPropertyName("total_liquidations_1h")]
        public double? TotalLiquidations1h { get; set; }

        /// <summary>Longs liquidated (forced sells) in the rolling 1h window.</summary>
        [JsonPropertyName("long_liquidations_1h")]
        public double? LongLiquidations1h { get; set; }

        /// <summary>Shorts liquidated (forced buys) in the rolling 1h window.</summary>
        [JsonPropertyName("short_liquidations_1h")]
        public double? ShortLiquidations1h { get; set; }

        /// <summary>Total notional liquidated in the rolling 4h window.</summary>
        [JsonPropertyName("total_liquidations_4h")]
        public double? TotalLiquidations4h { get; set; }

        /// <summary>Longs liquidated (forced sells) in the rolling 4h window.</summary>
        [JsonPropertyName("long_liquidations_4h")]
        public double? LongLiquidations4h { get; set; }

        /// <summary>Shorts liquidated (forced buys) in the rolling 4h window.</summary>
        [JsonPropertyName("short_liquidations_4h")]
        public double? ShortLiquidations4h { get; set; }

        /// <summary>Total notional liquidated in the rolling 24h window.</summary>
        [JsonPropertyName("total_liquidations_24h")]
        public double? TotalLiquidations24h { get; set; }

        /// <summary>Longs liquidated (forced sells) in the rolling 24h window.</summary>
        [JsonPropertyName("long_liquidations_24h")]
        public double? LongLiquidations24h { get; set; }

        /// <summary>Shorts liquidated (forced buys) in the rolling 24h window.</summary>
        [JsonPropertyName("short_liquidations_24h")]
        public double? ShortLiquidations24h { get; set; }

        /// <summary>ISO 8601 timestamp of the last aggregation for this quote.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
