using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An RWA asset with its latest market data, underlying tokens and markets.</summary>
    public class RwaAssetQuotesData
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

        /// <summary>Aggregate price across the underlying tokens.</summary>
        [JsonPropertyName("average_tokenized_price")]
        public double? AverageTokenizedPrice { get; set; }

        /// <summary>Aggregate tokenized market cap.</summary>
        [JsonPropertyName("tokenized_market_cap")]
        public double? TokenizedMarketCap { get; set; }

        /// <summary>Aggregate 24h tokenized volume.</summary>
        [JsonPropertyName("tokenized_volume_24h")]
        public double? TokenizedVolume24h { get; set; }

        /// <summary>ISO 8601 timestamp of the market data.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

        /// <summary>Underlying on-chain tokens representing this asset. May be empty when the asset has no tokenized representation.</summary>
        [JsonPropertyName("tokens")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaTokenData> Tokens { get; set; } = new List<RwaTokenData>();

        /// <summary>Crypto exchanges where the tokenized asset trades. May be empty if no tracked market exists for this asset.</summary>
        [JsonPropertyName("tradfi_markets")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaTradfiMarketData> TradfiMarkets { get; set; } = new List<RwaTradfiMarketData>();

        /// <summary>Convertible tokenized values; one object per <c>convert</c>/<c>convert_id</c> currency.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaQuoteData> Quotes { get; set; } = new List<RwaQuoteData>();
    }
}
