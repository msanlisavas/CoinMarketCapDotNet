using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Pairs
{
    /// <summary>Aggregated result of the contract checks.</summary>
    public class DexPairAggregatedScanData
    {
        [JsonPropertyName("contract_verified")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? ContractVerified { get; set; }

        [JsonPropertyName("honeypot")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? Honeypot { get; set; }
    }
}
