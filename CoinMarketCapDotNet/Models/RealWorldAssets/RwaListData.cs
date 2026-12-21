using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Paginated list of RWA assets with market data.</summary>
    public class RwaListData
    {
        /// <summary>Array of RWA asset objects (market data), sorted per the <c>sort</c> parameter.</summary>
        [JsonPropertyName("rwa_assets")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaAssetData> RwaAssets { get; set; } = new List<RwaAssetData>();

        /// <summary>Total number of matching records across all pages.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
