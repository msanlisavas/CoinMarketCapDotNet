using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>One requested cryptocurrency and its current CMC AI insights.</summary>
    public class CmcAiCoinInsightsData
    {
        /// <summary>CoinMarketCap cryptocurrency ID.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Cryptocurrency name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Cryptocurrency symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>URL-friendly lowercase slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>Insight objects for this cryptocurrency. Empty when the coin is covered but no content has been generated yet.</summary>
        [JsonPropertyName("insights")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<CmcAiInsightData> Insights { get; set; } = new List<CmcAiInsightData>();
    }
}
