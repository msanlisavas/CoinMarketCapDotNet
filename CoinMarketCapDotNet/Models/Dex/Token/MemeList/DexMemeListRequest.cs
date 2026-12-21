using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.MemeList
{
    /// <summary>Request for the DEX meme coin lists.</summary>
    public class DexMemeListRequest
    {
        /// <summary>Protocol code</summary>
        [JsonPropertyName("protocol")]
        public int? Protocol { get; set; }

        /// <summary>Binance exclusive flag</summary>
        [JsonPropertyName("exclusive")]
        public int? Exclusive { get; set; }

        /// <summary>Result limit</summary>
        [JsonPropertyName("limit")]
        public int? Limit { get; set; }

        [JsonPropertyName("newCreationFilter")]
        public DexMemeFilter? NewCreationFilter { get; set; }

        [JsonPropertyName("aboutGraduateFilter")]
        public DexMemeFilter? AboutGraduateFilter { get; set; }

        [JsonPropertyName("graduateFilter")]
        public DexMemeFilter? GraduateFilter { get; set; }
    }
}
