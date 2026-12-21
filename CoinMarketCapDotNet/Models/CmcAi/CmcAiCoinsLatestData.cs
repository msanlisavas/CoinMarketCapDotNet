using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>Paginated CMC AI insights per cryptocurrency.</summary>
    public class CmcAiCoinsLatestData
    {
        /// <summary>One object per requested cryptocurrency. Never a bare array at <c>data</c>.</summary>
        [JsonPropertyName("coins")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<CmcAiCoinInsightsData> Coins { get; set; } = new List<CmcAiCoinInsightsData>();

        /// <summary>Total number of matching cryptocurrencies across all pages. Placed after the <c>coins[]</c> array.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more cryptocurrencies exist beyond this page, else <c>false</c>. Placed after the <c>coins[]</c> array.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
