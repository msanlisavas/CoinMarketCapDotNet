using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An RWA asset with its historical tokenized quotes.</summary>
    public class RwaAssetHistoricalData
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

        /// <summary>The time series: one entry per data point per convert currency, oldest first and grouped by currency in the order requested. Empty when the asset has no tokens or no data in the window.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaHistoricalQuoteData> Quotes { get; set; } = new List<RwaHistoricalQuoteData>();

        /// <summary>RWA asset ID; the stable identifier to use across the RWA family.</summary>
        [JsonPropertyName("rwa_id")]
        public int? RwaId { get; set; }

        /// <summary>Asset type. One of <c>stock</c>, <c>commodity</c>, <c>currency</c>, <c>government_security</c>, <c>etf</c>, <c>real_estate</c>.</summary>
        [JsonPropertyName("asset_type")]
        public string? AssetType { get; set; }

        /// <summary>Current RWA market-cap rank (1 = highest), not the rank at each data point. RWA-specific ranking, distinct from <c>cmc_rank</c>.</summary>
        [JsonPropertyName("rwa_rank")]
        public int? RwaRank { get; set; }

        /// <summary><c>true</c> if at least one token exists for this asset; <c>false</c> if there are no tokenized assets, in which case <c>quotes</c> is empty.</summary>
        [JsonPropertyName("has_tokens")]
        public bool? HasTokens { get; set; }
    }
}
