using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Transactions
{
    /// <summary>A tag on a swap, for example <c>large_sell_txn</c>.</summary>
    public class DexTransactionTagData
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("value")]
        public int? Value { get; set; }
    }
}
