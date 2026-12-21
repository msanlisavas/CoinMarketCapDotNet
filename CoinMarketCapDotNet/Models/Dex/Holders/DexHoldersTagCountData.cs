using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Holders
{
    /// <summary>Holder counts of a token, grouped by tag.</summary>
    public class DexHoldersTagCountData
    {
        [JsonPropertyName("holders")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexHolderTagData> Tags { get; set; } = new List<DexHolderTagData>();

        [JsonPropertyName("platformId")]
        public int? PlatformId { get; set; }

        [JsonPropertyName("tokenAddress")]
        public string? TokenAddress { get; set; }
    }
}
