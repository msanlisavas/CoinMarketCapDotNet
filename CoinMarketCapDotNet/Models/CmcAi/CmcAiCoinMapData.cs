using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>Paginated list of cryptocurrencies with CMC AI coverage.</summary>
    public class CmcAiCoinMapData
    {
        /// <summary>Supported cryptocurrencies. Never a bare array at <c>data</c>.</summary>
        [JsonPropertyName("coins")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<CmcAiCoinCoverageData> Coins { get; set; } = new List<CmcAiCoinCoverageData>();

        /// <summary>Total supported cryptocurrencies across all pages. Placed after the <c>coins[]</c> array.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>. Placed after the <c>coins[]</c> array.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
