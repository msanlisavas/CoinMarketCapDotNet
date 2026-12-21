using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Transactions
{
    /// <summary>A page of swaps of a token.</summary>
    public class DexTokenTransactionsData
    {
        /// <summary>List of swap transactions</summary>
        [JsonPropertyName("swaps")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenTransactionData> Swaps { get; set; } = new List<DexTokenTransactionData>();

        /// <summary>Last ID for pagination</summary>
        [JsonPropertyName("lastId")]
        public string? LastId { get; set; }
    }
}
