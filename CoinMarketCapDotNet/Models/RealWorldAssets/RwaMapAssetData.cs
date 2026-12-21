using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An RWA asset and its identifiers.</summary>
    public class RwaMapAssetData
    {
        /// <summary>RWA asset ID; the stable identifier to use across the RWA family.</summary>
        [JsonPropertyName("rwa_id")]
        public int? RwaId { get; set; }

        /// <summary>Asset display name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Asset symbol / ticker.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>URL-friendly lowercase slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>Asset type. One of <c>stock</c>, <c>commodity</c>, <c>currency</c>, <c>government_security</c>, <c>etf</c>, <c>real_estate</c>.</summary>
        [JsonPropertyName("asset_type")]
        public string? AssetType { get; set; }

        /// <summary>RWA market-cap rank (1 = highest). RWA-specific ranking, distinct from <c>cmc_rank</c>.</summary>
        [JsonPropertyName("rwa_rank")]
        public int? RwaRank { get; set; }

        /// <summary><c>true</c> if at least one token exists for this asset; <c>false</c> if there are no tokenized assets.</summary>
        [JsonPropertyName("has_tokens")]
        public bool? HasTokens { get; set; }

        /// <summary>ISO 8601 timestamp of the earliest price data CoinMarketCap holds for the underlying asset, for example 2009 for gold; <c>null</c> if none. The tokenized history in /v5/real-world-assets/quotes/historical starts later, no earlier than January 1, 2020.</summary>
        [JsonPropertyName("first_historical_data")]
        public DateTime? FirstHistoricalData { get; set; }

        /// <summary>ISO 8601 timestamp of the most recent historical data point available; <c>null</c> if none.</summary>
        [JsonPropertyName("last_historical_data")]
        public DateTime? LastHistoricalData { get; set; }
    }
}
