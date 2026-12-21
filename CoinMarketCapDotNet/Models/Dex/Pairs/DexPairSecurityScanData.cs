using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Pairs
{
    /// <summary>Security scan of a trading pair by Go+.</summary>
    public class DexPairSecurityScanData
    {
        [JsonPropertyName("third_party")]
        public DexPairThirdPartyScanData? ThirdParty { get; set; }

        [JsonPropertyName("aggregated")]
        public DexPairAggregatedScanData? Aggregated { get; set; }
    }
}
