using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Paginated list of RWA token issuers.</summary>
    public class RwaIssuersData
    {
        /// <summary>Array of issuer objects.</summary>
        [JsonPropertyName("issuers")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaIssuerSummaryData> Issuers { get; set; } = new List<RwaIssuerSummaryData>();

        /// <summary>Total number of matching records across all pages.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
