using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Holders
{
    /// <summary>Holders with one tag.</summary>
    public class DexHolderTagData
    {
        [JsonPropertyName("tag")]
        public string? Tag { get; set; }

        [JsonPropertyName("hc")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? HolderCount { get; set; }

        [JsonPropertyName("tb")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalBalance { get; set; }

        [JsonPropertyName("hr")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? HoldingRatio { get; set; }
    }
}
