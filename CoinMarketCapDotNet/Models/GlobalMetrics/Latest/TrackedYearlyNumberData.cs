using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.GlobalMetrics.Latest
{
    /// <summary>The highest and lowest number of new cryptocurrencies and DEX tokens tracked in a single day over the past year.</summary>
    public class TrackedYearlyNumberData
    {
        [JsonPropertyName("maxIncrementalNumber")]
        public long? MaxIncrementalNumber { get; set; }

        [JsonPropertyName("minIncrementalNumber")]
        public long? MinIncrementalNumber { get; set; }

        [JsonPropertyName("maxIncrementalDate")]
        public DateTime? MaxIncrementalDate { get; set; }

        [JsonPropertyName("minIncrementalDate")]
        public DateTime? MinIncrementalDate { get; set; }
    }
}
