using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Leaderboard
{
    /// <summary>A minimum and maximum for one metric over one period.</summary>
    public class DexRangeFilter
    {
        /// <summary>Minimum value as string, e.g., 1000</summary>
        [JsonPropertyName("min")]
        public string? Min { get; set; }

        /// <summary>Maximum value as string, e.g., 5000</summary>
        [JsonPropertyName("max")]
        public string? Max { get; set; }

        /// <summary>Metric type, e.g. Refer to RangeFilterStatType for valid values. 5m, 1h, 4h, 24h</summary>
        [JsonPropertyName("type")]
        public string? Type { get; set; }
    }
}
