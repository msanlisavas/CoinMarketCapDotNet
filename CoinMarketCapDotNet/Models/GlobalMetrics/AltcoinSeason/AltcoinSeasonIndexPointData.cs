using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.GlobalMetrics.AltcoinSeason
{
    /// <summary>Single Altcoin Season Index sample in a historical series.</summary>
    public class AltcoinSeasonIndexPointData
    {
        /// <summary>Sample time (ISO 8601).</summary>
        [JsonPropertyName("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>Altcoin Season Index value (0-100).</summary>
        [JsonPropertyName("altcoin_index")]
        public int? AltcoinIndex { get; set; }

        /// <summary>Altcoin market capitalization at sample time (USD).</summary>
        [JsonPropertyName("altcoin_marketcap")]
        public double? AltcoinMarketcap { get; set; }
    }
}
