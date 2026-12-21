using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.MemeList
{
    /// <summary>Meme coins grouped by their bonding curve stage.</summary>
    public class DexMemeListData
    {
        [JsonPropertyName("newCreations")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexMemeTokenData> NewCreations { get; set; } = new List<DexMemeTokenData>();

        [JsonPropertyName("aboutGraduates")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexMemeTokenData> AboutGraduates { get; set; } = new List<DexMemeTokenData>();

        [JsonPropertyName("graduates")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexMemeTokenData> Graduates { get; set; } = new List<DexMemeTokenData>();
    }
}
