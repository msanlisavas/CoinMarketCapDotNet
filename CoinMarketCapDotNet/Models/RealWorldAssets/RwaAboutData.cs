using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>Descriptive metadata of an RWA asset.</summary>
    public class RwaAboutData
    {
        /// <summary>Asset description (may contain Markdown).</summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>Single small-size logo URL; <c>null</c> when absent.</summary>
        [JsonPropertyName("logo")]
        public string? Logo { get; set; }

        /// <summary>Official asset/company website URL. <c>null</c> when absent.</summary>
        [JsonPropertyName("website")]
        public string? Website { get; set; }

        /// <summary>ISO 8601 date the asset was added to CoinMarketCap.</summary>
        [JsonPropertyName("date_added")]
        public DateTime? DateAdded { get; set; }
    }
}
