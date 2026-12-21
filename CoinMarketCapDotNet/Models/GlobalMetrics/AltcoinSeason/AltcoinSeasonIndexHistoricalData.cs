using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.GlobalMetrics.AltcoinSeason
{
    /// <summary>Altcoin Season Index historical series for a timeframe.</summary>
    public class AltcoinSeasonIndexHistoricalData
    {
        /// <summary>Requested timeframe (7d, 30d, or 90d).</summary>
        [JsonPropertyName("timeframe")]
        public string? Timeframe { get; set; }

        /// <summary>Historical points sorted by timestamp (oldest first).</summary>
        [JsonPropertyName("points")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<AltcoinSeasonIndexPointData> Points { get; set; } = new List<AltcoinSeasonIndexPointData>();
    }
}
