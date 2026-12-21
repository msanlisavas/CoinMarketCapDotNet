using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Static metadata of the requested RWA assets.</summary>
    public class RwaInfoData
    {
        /// <summary>Array of static-metadata objects, one per requested RWA asset.</summary>
        [JsonPropertyName("rwa_assets")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaAssetInfoData> RwaAssets { get; set; } = new List<RwaAssetInfoData>();
    }
}
