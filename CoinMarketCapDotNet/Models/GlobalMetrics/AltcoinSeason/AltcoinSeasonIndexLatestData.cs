using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.GlobalMetrics.AltcoinSeason
{
    /// <summary>Altcoin Season Index latest snapshot.</summary>
    public class AltcoinSeasonIndexLatestData
    {
        /// <summary>Altcoin Season Index (0-100). Values above 75 indicate altcoin season; below 25 indicate Bitcoin season.</summary>
        [JsonPropertyName("altcoin_index")]
        public int? AltcoinIndex { get; set; }

        /// <summary>Altcoin market capitalization (USD).</summary>
        [JsonPropertyName("altcoin_marketcap")]
        public double? AltcoinMarketcap { get; set; }

        /// <summary>Snapshot timestamp (ISO 8601).</summary>
        [JsonPropertyName("snapshot_time")]
        public DateTime? SnapshotTime { get; set; }

        /// <summary>Highest index value in the past year.</summary>
        [JsonPropertyName("yearly_high")]
        public int? YearlyHigh { get; set; }

        /// <summary>Date of yearly high (ISO 8601 date).</summary>
        [JsonPropertyName("yearly_high_date")]
        public DateTime? YearlyHighDate { get; set; }

        /// <summary>Lowest index value in the past year.</summary>
        [JsonPropertyName("yearly_low")]
        public int? YearlyLow { get; set; }

        /// <summary>Date of yearly low (ISO 8601 date).</summary>
        [JsonPropertyName("yearly_low_date")]
        public DateTime? YearlyLowDate { get; set; }
    }
}
