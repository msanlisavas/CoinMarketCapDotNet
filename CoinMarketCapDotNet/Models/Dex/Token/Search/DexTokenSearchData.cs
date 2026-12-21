using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Search
{
    /// <summary>Tokens that match a search.</summary>
    public class DexTokenSearchData
    {
        [JsonPropertyName("total")]
        public int? Total { get; set; }

        [JsonPropertyName("tks")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenSearchResultData> Tokens { get; set; } = new List<DexTokenSearchResultData>();
    }
}
