using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Holders
{
    /// <summary>Number of holders of a token.</summary>
    public class DexHoldersCountData
    {
        [JsonPropertyName("platformId")]
        public int? PlatformId { get; set; }

        [JsonPropertyName("count")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? Count { get; set; }

        [JsonPropertyName("tokenAddress")]
        public string? TokenAddress { get; set; }
    }
}
