using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An RWA token issuer with its linked tokens.</summary>
    public class RwaIssuerData
    {
        /// <summary>Issuer display name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Issuer website; <c>null</c> when absent.</summary>
        [JsonPropertyName("website")]
        public string? Website { get; set; }

        /// <summary>Single small-size logo URL; <c>null</c> when the issuer has no logo.</summary>
        [JsonPropertyName("logo")]
        public string? Logo { get; set; }

        /// <summary>Tokens issued by this issuer.</summary>
        [JsonPropertyName("tokens")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaIssuerTokenData> Tokens { get; set; } = new List<RwaIssuerTokenData>();

        /// <summary>Issuer ID (24-char hex).</summary>
        [JsonPropertyName("issuer_id")]
        public string? IssuerId { get; set; }

        /// <summary>Total linked tokens for this issuer.</summary>
        [JsonPropertyName("num_tokens")]
        public int? NumTokens { get; set; }

        /// <summary>Total number of matching records across all pages.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
