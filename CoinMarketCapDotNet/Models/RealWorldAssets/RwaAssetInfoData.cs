using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Static metadata of one RWA asset.</summary>
    public class RwaAssetInfoData
    {
        /// <summary>Asset display name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Asset symbol / ticker.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>URL-friendly lowercase slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>Company website. <c>null</c> for non-equity types (<c>commodity</c> / <c>currency</c> / <c>government_security</c> / <c>real_estate</c>).</summary>
        [JsonPropertyName("website")]
        public string? Website { get; set; }

        /// <summary>Employee count. <c>null</c> for non-equity types (unknown is <c>null</c>, not <c>0</c>).</summary>
        [JsonPropertyName("employees")]
        public int? Employees { get; set; }

        /// <summary>Founding date (ISO 8601 date). <c>null</c> for non-equity types.</summary>
        [JsonPropertyName("founded")]
        public string? Founded { get; set; }

        /// <summary>Industry classification. <c>null</c> for non-equity types.</summary>
        [JsonPropertyName("industry")]
        public string? Industry { get; set; }

        /// <summary>SEC CIK number. <c>null</c> for non-equity / non-US assets.</summary>
        [JsonPropertyName("cik")]
        public string? Cik { get; set; }

        /// <summary>About block (descriptive static metadata).</summary>
        [JsonPropertyName("about")]
        public RwaAboutData? About { get; set; }

        /// <summary>RWA asset ID; distinct namespace from <c>crypto_id</c>.</summary>
        [JsonPropertyName("rwa_id")]
        public int? RwaId { get; set; }

        /// <summary>Asset type. One of <c>stock</c>, <c>commodity</c>, <c>currency</c>, <c>government_security</c>, <c>etf</c>, <c>real_estate</c>. Drives nominal-field nullability above.</summary>
        [JsonPropertyName("asset_type")]
        public string? AssetType { get; set; }

        /// <summary>RWA market-cap rank (1 = highest). RWA-specific ranking, distinct from <c>cmc_rank</c>.</summary>
        [JsonPropertyName("rwa_rank")]
        public int? RwaRank { get; set; }

        /// <summary><c>true</c> if at least one token exists for this asset; <c>false</c> if there are no tokenized assets.</summary>
        [JsonPropertyName("has_tokens")]
        public bool? HasTokens { get; set; }

        /// <summary>Primary listing exchange (e.g. <c>Nasdaq</c>). <c>null</c> for non-equity types.</summary>
        [JsonPropertyName("primary_exchange")]
        public string? PrimaryExchange { get; set; }
    }
}
