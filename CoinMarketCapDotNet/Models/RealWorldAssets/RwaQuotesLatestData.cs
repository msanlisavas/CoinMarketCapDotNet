using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Latest market data of the requested RWA assets.</summary>
    public class RwaQuotesLatestData
    {
        /// <summary>Array of RWA asset objects (latest market data), one per requested asset.</summary>
        [JsonPropertyName("rwa_assets")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaAssetQuotesData> RwaAssets { get; set; } = new List<RwaAssetQuotesData>();
    }
}
