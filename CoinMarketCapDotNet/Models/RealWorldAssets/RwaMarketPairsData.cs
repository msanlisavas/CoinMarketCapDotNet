using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Paginated market pairs of one RWA asset.</summary>
    public class RwaMarketPairsData
    {
        /// <summary>The RWA asset the market pairs belong to.</summary>
        [JsonPropertyName("rwa_id")]
        public int? RwaId { get; set; }

        /// <summary>Asset display name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Asset symbol / ticker.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Total number of active market pairs for the asset.</summary>
        [JsonPropertyName("num_market_pairs")]
        public int? NumMarketPairs { get; set; }

        /// <summary>Array of market pair objects.</summary>
        [JsonPropertyName("market_pairs")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaMarketPairData> MarketPairs { get; set; } = new List<RwaMarketPairData>();

        /// <summary>Total number of matching records across all pages.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
