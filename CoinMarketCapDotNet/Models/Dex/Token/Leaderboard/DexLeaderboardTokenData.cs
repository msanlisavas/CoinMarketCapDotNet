using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.Dex.Token.Common;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Leaderboard
{
    /// <summary>A token on a DEX leaderboard.</summary>
    public class DexLeaderboardTokenData
    {
        /// <summary>Token name (n)</summary>
        [JsonPropertyName("n")]
        public string? Name { get; set; }

        /// <summary>Token symbol (sym)</summary>
        [JsonPropertyName("sym")]
        public string? Symbol { get; set; }

        /// <summary>Token address (addr)</summary>
        [JsonPropertyName("addr")]
        public string? Address { get; set; }

        /// <summary>Token platform name (plt)</summary>
        [JsonPropertyName("plt")]
        public string? PlatformName { get; set; }

        /// <summary>Token platform ID (pid)</summary>
        [JsonPropertyName("pid")]
        public int? PlatformId { get; set; }

        /// <summary>Token platform dexer name (pdex)</summary>
        [JsonPropertyName("pdex")]
        public string? PlatformDexerName { get; set; }

        /// <summary>Token platform crypto ID (pcid)</summary>
        [JsonPropertyName("pcid")]
        public int? PlatformCryptoId { get; set; }

        /// <summary>Token website (web)</summary>
        [JsonPropertyName("web")]
        public string? Website { get; set; }

        /// <summary>Twitter (tw)</summary>
        [JsonPropertyName("tw")]
        public string? Twitter { get; set; }

        /// <summary>Telegram (tg)</summary>
        [JsonPropertyName("tg")]
        public string? Telegram { get; set; }

        /// <summary>Logo URL (lg)</summary>
        [JsonPropertyName("lg")]
        public string? LogoUrl { get; set; }

        /// <summary>Publish timestamp in ms (pubAt)</summary>
        [JsonPropertyName("pubAt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PublishedAt { get; set; }

        /// <summary>Launch timestamp in ms (lchAt)</summary>
        [JsonPropertyName("lchAt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? LaunchedAt { get; set; }

        /// <summary>Fully Diluted Valuation (fdv)</summary>
        [JsonPropertyName("fdv")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? FullyDilutedValuation { get; set; }

        /// <summary>Market Cap (mcap)</summary>
        [JsonPropertyName("mcap")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? MarketCap { get; set; }

        /// <summary>Liquidity USD (liqUsd)</summary>
        [JsonPropertyName("liqUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        /// <summary>Liquidity (liq)</summary>
        [JsonPropertyName("liq")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Liquidity { get; set; }

        /// <summary>Holder count (hld)</summary>
        [JsonPropertyName("hld")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? Holders { get; set; }

        /// <summary>Price USD (p)</summary>
        [JsonPropertyName("p")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceUsd { get; set; }

        /// <summary>native Price (np)</summary>
        [JsonPropertyName("np")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceNative { get; set; }

        /// <summary>Price timestamp (pt)</summary>
        [JsonPropertyName("pt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PriceUpdatedAt { get; set; }

        /// <summary>24h Volume USD (v24h)</summary>
        [JsonPropertyName("v24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Volume24h { get; set; }

        /// <summary>24h Transactions (t24h)</summary>
        [JsonPropertyName("t24h")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? Transactions24h { get; set; }

        /// <summary>24h Price Change (ch24h)</summary>
        [JsonPropertyName("ch24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceChange24h { get; set; }

        /// <summary>Top Holder Rate (thr)</summary>
        [JsonPropertyName("thr")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TopHolderRate { get; set; }

        /// <summary>Developer Holder Rate (dhr)</summary>
        [JsonPropertyName("dhr")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? DeveloperHolderRate { get; set; }

        /// <summary>Bonding Curve Ratio (bcr)</summary>
        [JsonPropertyName("bcr")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BondingCurveRatio { get; set; }

        /// <summary>Holder Count (hcnt)</summary>
        [JsonPropertyName("hcnt")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? HolderCount { get; set; }

        /// <summary>token Source (src) — e.g. four.meme, pump.fun, moonshot</summary>
        [JsonPropertyName("tsrc")]
        public string? Source { get; set; }

        /// <summary>Token statistics (sts)</summary>
        [JsonPropertyName("sts")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenStatisticsData> Statistics { get; set; } = new List<DexTokenStatisticsData>();

        /// <summary>Token security status</summary>
        [JsonPropertyName("rl")]
        public string? RiskLevel { get; set; }

        /// <summary>total supply (ts)</summary>
        [JsonPropertyName("ts")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalSupply { get; set; }

        /// <summary>burn supply (bs)</summary>
        [JsonPropertyName("bs")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BurnedSupply { get; set; }

        /// <summary>decimals</summary>
        [JsonPropertyName("dec")]
        public int? Decimals { get; set; }

        [JsonPropertyName("sig")]
        public DexTokenSignalData? Signal { get; set; }

        /// <summary>Meme binance exclusive Score</summary>
        [JsonPropertyName("beScore")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BinanceExclusiveScore { get; set; }

        /// <summary>Meme binance exclusive rank</summary>
        [JsonPropertyName("beRank")]
        public int? BinanceExclusiveRank { get; set; }

        /// <summary>Token platform acronym name</summary>
        [JsonPropertyName("pltA")]
        public string? PlatformAcronym { get; set; }

        /// <summary>Binance exclusive code, 1 - exclusive</summary>
        [JsonPropertyName("ecs")]
        public int? BinanceExclusiveCode { get; set; }

        /// <summary>Token tags</summary>
        [JsonPropertyName("tags")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<string> Tags { get; set; } = new List<string>();
    }
}
