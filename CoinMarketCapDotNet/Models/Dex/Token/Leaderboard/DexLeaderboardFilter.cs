using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Leaderboard
{
    /// <summary>Filters for the DEX token leaderboards. Leave a property <c>null</c> to not filter by it.</summary>
    public class DexLeaderboardFilter
    {
        /// <summary>Whether to hide four.meme tokens</summary>
        [JsonPropertyName("hideFourMeme")]
        public bool? HideFourMeme { get; set; }

        /// <summary>Whether to hide PumpFun tokens</summary>
        [JsonPropertyName("hidePumpFun")]
        public bool? HidePumpFun { get; set; }

        /// <summary>Whether to hide Moonshot tokens</summary>
        [JsonPropertyName("hideMoonshot")]
        public bool? HideMoonshot { get; set; }

        /// <summary>Only include tokens that passed audit</summary>
        [JsonPropertyName("auditPassed")]
        public bool? AuditPassed { get; set; }

        /// <summary>Only include tokens with social media presence</summary>
        [JsonPropertyName("social")]
        public bool? Social { get; set; }

        /// <summary>Minimum token age in minutes</summary>
        [JsonPropertyName("minAge")]
        public int? MinAge { get; set; }

        /// <summary>Maximum token age in minutes</summary>
        [JsonPropertyName("maxAge")]
        public int? MaxAge { get; set; }

        /// <summary>Minimum market cap (USD)</summary>
        [JsonPropertyName("minMarketCap")]
        public double? MinMarketCap { get; set; }

        /// <summary>Maximum market cap (USD)</summary>
        [JsonPropertyName("maxMarketCap")]
        public double? MaxMarketCap { get; set; }

        /// <summary>Minimum liquidity (USD)</summary>
        [JsonPropertyName("minLiquidity")]
        public double? MinLiquidity { get; set; }

        /// <summary>Maximum liquidity (USD)</summary>
        [JsonPropertyName("maxLiquidity")]
        public double? MaxLiquidity { get; set; }

        /// <summary>Volume filter ranges (e.g. 1000~5000)</summary>
        [JsonPropertyName("volume")]
        public List<DexRangeFilter>? Volume { get; set; }

        /// <summary>Transaction count filter ranges</summary>
        [JsonPropertyName("txns")]
        public List<DexRangeFilter>? Txns { get; set; }

        /// <summary>Buy count filter ranges</summary>
        [JsonPropertyName("buys")]
        public List<DexRangeFilter>? Buys { get; set; }

        /// <summary>Sell count filter ranges</summary>
        [JsonPropertyName("sells")]
        public List<DexRangeFilter>? Sells { get; set; }

        /// <summary>Price range filter ranges</summary>
        [JsonPropertyName("priceChange")]
        public List<DexRangeFilter>? PriceChange { get; set; }

        /// <summary>Boost filter type</summary>
        [JsonPropertyName("boostType")]
        public string? BoostType { get; set; }
    }
}
