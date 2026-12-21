using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Platform
{
    /// <summary>A blockchain platform supported by the DEX API.</summary>
    public class DexPlatformData
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("n")]
        public string? Name { get; set; }

        [JsonPropertyName("i")]
        public string? IconUrl { get; set; }

        [JsonPropertyName("uf")]
        public string? TokenExplorerUrlFormat { get; set; }

        [JsonPropertyName("dn")]
        public string? DexerName { get; set; }

        [JsonPropertyName("txuf")]
        public string? TransactionExplorerUrlFormat { get; set; }

        [JsonPropertyName("v")]
        public bool? IsVisible { get; set; }

        [JsonPropertyName("p")]
        public bool? IsPinned { get; set; }

        [JsonPropertyName("addrUrl")]
        public string? AddressExplorerUrlFormat { get; set; }

        [JsonPropertyName("chId")]
        public int? ChainId { get; set; }

        [JsonPropertyName("puf")]
        public string? PoolExplorerUrlFormat { get; set; }

        [JsonPropertyName("wcId")]
        public int? WrappedNativeTokenId { get; set; }

        [JsonPropertyName("hl")]
        public int? HighlightFlag { get; set; }

        [JsonPropertyName("ho")]
        public int? HighlightOrder { get; set; }

        [JsonPropertyName("pltA")]
        public string? Acronym { get; set; }

        [JsonPropertyName("cid")]
        public int? CryptoId { get; set; }

        [JsonPropertyName("na")]
        public string? NativeCoinAddress { get; set; }
    }
}
