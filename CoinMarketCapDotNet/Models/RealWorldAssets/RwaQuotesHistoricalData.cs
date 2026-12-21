using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Historical tokenized quotes of the requested RWA assets.</summary>
    public class RwaQuotesHistoricalData
    {
        /// <summary>One object per requested RWA asset, in the order requested.</summary>
        [JsonPropertyName("rwa_assets")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaAssetHistoricalData> RwaAssets { get; set; } = new List<RwaAssetHistoricalData>();
    }
}
