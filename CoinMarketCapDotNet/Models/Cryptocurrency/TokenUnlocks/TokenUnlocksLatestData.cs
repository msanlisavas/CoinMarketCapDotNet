using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>Token unlock state of the requested cryptocurrencies.</summary>
    public class TokenUnlocksLatestData
    {
        /// <summary>One object per requested cryptocurrency, in request order.</summary>
        [JsonPropertyName("cryptocurrencies")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<TokenUnlockData> Cryptocurrencies { get; set; } = new List<TokenUnlockData>();
    }
}
