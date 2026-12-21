using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>A token issued by an RWA issuer.</summary>
    public class RwaIssuerTokenData
    {
        /// <summary>Token name (e.g. <c>SpaceX tokenized stock (Backpack)</c>).</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Token symbol (e.g. <c>SPCX</c>).</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>CoinMarketCap cryptocurrency ID of the token.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>The RWA asset this token represents; <c>null</c> if not yet mapped to an RWA asset.</summary>
        [JsonPropertyName("rwa_id")]
        public int? RwaId { get; set; }
    }
}
