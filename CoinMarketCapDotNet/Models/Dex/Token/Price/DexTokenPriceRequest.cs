using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Price
{
    /// <summary>Identifies one token of a batch price request.</summary>
    public class DexTokenPriceRequest
    {
        [JsonPropertyName("platform")]
        public string? Platform { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }
    }
}
