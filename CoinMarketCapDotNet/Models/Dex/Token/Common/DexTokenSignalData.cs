using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Common
{
    /// <summary>Signal statistics of a token.</summary>
    public class DexTokenSignalData
    {
        /// <summary>highestPrice / firstSignalPrice</summary>
        [JsonPropertyName("mtp")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? MaxPriceMultiple { get; set; }

        /// <summary>push count</summary>
        [JsonPropertyName("psc")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? PushCount { get; set; }
    }
}
