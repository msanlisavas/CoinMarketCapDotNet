using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Holders
{
    /// <summary>Holders of a token.</summary>
    public class DexHoldersListData
    {
        [JsonPropertyName("holders")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexHolderData> Holders { get; set; } = new List<DexHolderData>();
    }
}
