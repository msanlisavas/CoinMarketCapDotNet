using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>Supply allocations of the requested cryptocurrencies.</summary>
    public class TokenUnlockAllocationsData
    {
        /// <summary>One object per requested cryptocurrency, in request order.</summary>
        [JsonPropertyName("cryptocurrencies")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<TokenUnlockAllocationsCryptocurrencyData> Cryptocurrencies { get; set; } = new List<TokenUnlockAllocationsCryptocurrencyData>();
    }
}
