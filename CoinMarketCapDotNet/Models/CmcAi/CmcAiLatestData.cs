using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>Paginated CMC AI insights shown on the CoinMarketCap homepage.</summary>
    public class CmcAiLatestData
    {
        /// <summary>Insight objects. Never a bare array at <c>data</c>.</summary>
        [JsonPropertyName("insights")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<CmcAiInsightData> Insights { get; set; } = new List<CmcAiInsightData>();

        /// <summary>Total matching insights across all pages. Placed after the <c>insights[]</c> array.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more insights exist beyond this page, else <c>false</c>. Placed after the <c>insights[]</c> array.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
