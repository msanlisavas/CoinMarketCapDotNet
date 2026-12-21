using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An RWA token issuer.</summary>
    public class RwaIssuerSummaryData
    {
        /// <summary>Issuer display name (e.g. <c>Backpack</c>).</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Issuer website; <c>null</c> when absent.</summary>
        [JsonPropertyName("website")]
        public string? Website { get; set; }

        /// <summary>Single small-size logo URL; <c>null</c> when the issuer has no logo.</summary>
        [JsonPropertyName("logo")]
        public string? Logo { get; set; }

        /// <summary>Issuer ID (24-char hex), the stable identifier for issuer lookups.</summary>
        [JsonPropertyName("issuer_id")]
        public string? IssuerId { get; set; }

        /// <summary>Number of linked tokens (cryptos) for this issuer; may be <c>0</c>.</summary>
        [JsonPropertyName("num_tokens")]
        public int? NumTokens { get; set; }
    }
}
