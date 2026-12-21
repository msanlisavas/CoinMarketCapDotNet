using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.Dex.Token.Common;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Detail
{
    /// <summary>Detailed information about a DEX token.</summary>
    public class DexTokenDetailData
    {
        /// <summary>Token name</summary>
        [JsonPropertyName("n")]
        public string? Name { get; set; }

        /// <summary>Token symbol</summary>
        [JsonPropertyName("sym")]
        public string? Symbol { get; set; }

        /// <summary>Token address</summary>
        [JsonPropertyName("addr")]
        public string? Address { get; set; }

        /// <summary>Platform name</summary>
        [JsonPropertyName("plt")]
        public string? PlatformName { get; set; }

        /// <summary>Token platform dexer name (pdex)</summary>
        [JsonPropertyName("pdex")]
        public string? PlatformDexerName { get; set; }

        /// <summary>Token platform crypto ID (pcid)</summary>
        [JsonPropertyName("pcid")]
        public int? PlatformCryptoId { get; set; }

        /// <summary>Platform ID</summary>
        [JsonPropertyName("pid")]
        public int? PlatformId { get; set; }

        /// <summary>Token decimals</summary>
        [JsonPropertyName("dec")]
        public int? Decimals { get; set; }

        /// <summary>Token creator address</summary>
        [JsonPropertyName("crt")]
        public string? CreatorAddress { get; set; }

        /// <summary>Token owner address</summary>
        [JsonPropertyName("own")]
        public string? OwnerAddress { get; set; }

        /// <summary>Renounced address</summary>
        [JsonPropertyName("rnc")]
        public string? RenouncedAddress { get; set; }

        /// <summary>Project website</summary>
        [JsonPropertyName("web")]
        public string? Website { get; set; }

        /// <summary>Twitter URL</summary>
        [JsonPropertyName("tw")]
        public string? Twitter { get; set; }

        /// <summary>Telegram URL</summary>
        [JsonPropertyName("tg")]
        public string? Telegram { get; set; }

        /// <summary>Logo URL</summary>
        [JsonPropertyName("lg")]
        public string? LogoUrl { get; set; }

        /// <summary>Token publish timestamp</summary>
        [JsonPropertyName("pubAt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PublishedAt { get; set; }

        /// <summary>Token launched timestamp</summary>
        [JsonPropertyName("lchAt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? LaunchedAt { get; set; }

        /// <summary>Fully Diluted Valuation</summary>
        [JsonPropertyName("fdv")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? FullyDilutedValuation { get; set; }

        /// <summary>Market capitalization</summary>
        [JsonPropertyName("mcap")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? MarketCap { get; set; }

        /// <summary>Total token supply</summary>
        [JsonPropertyName("ts")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalSupply { get; set; }

        /// <summary>Burned supply</summary>
        [JsonPropertyName("bs")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BurnedSupply { get; set; }

        /// <summary>Circulating supply</summary>
        [JsonPropertyName("cs")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? CirculatingSupply { get; set; }

        /// <summary>Liquidity (USD)</summary>
        [JsonPropertyName("liqUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        /// <summary>Liquidity (native)</summary>
        [JsonPropertyName("liq")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Liquidity { get; set; }

        /// <summary>Holder count</summary>
        [JsonPropertyName("hld")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? HolderCount { get; set; }

        /// <summary>Token price in USD</summary>
        [JsonPropertyName("p")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceUsd { get; set; }

        /// <summary>24h price high</summary>
        [JsonPropertyName("ph24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceHigh24h { get; set; }

        /// <summary>24h price low</summary>
        [JsonPropertyName("pl24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceLow24h { get; set; }

        /// <summary>Price last updated timestamp</summary>
        [JsonPropertyName("pt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PriceUpdatedAt { get; set; }

        /// <summary>Timestamp of the first time this token had a price</summary>
        [JsonPropertyName("fpt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstPriceAt { get; set; }

        /// <summary>Timestamp when the first pool for this token was created</summary>
        [JsonPropertyName("fpct")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstPoolCreatedAt { get; set; }

        /// <summary>Bonding curve ratio</summary>
        [JsonPropertyName("bcr")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BondingCurveRatio { get; set; }

        /// <summary>Token statistics</summary>
        [JsonPropertyName("sts")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenStatisticsData> Statistics { get; set; } = new List<DexTokenStatisticsData>();

        /// <summary>Top liquidity pools</summary>
        [JsonPropertyName("pls")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenPoolData> Pools { get; set; } = new List<DexTokenPoolData>();

        /// <summary>DEX trading URL</summary>
        [JsonPropertyName("turl")]
        public string? TradingUrl { get; set; }

        /// <summary>Number of top pools</summary>
        [JsonPropertyName("nps")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? TopPoolCount { get; set; }

        /// <summary>Pool source</summary>
        [JsonPropertyName("tsrc")]
        public string? Source { get; set; }

        /// <summary>Token risk level</summary>
        [JsonPropertyName("rl")]
        public string? RiskLevel { get; set; }

        /// <summary>Listed flag (1 = listed, 0 = unlisted)</summary>
        [JsonPropertyName("lf")]
        public int? ListedFlag { get; set; }

        /// <summary>Crypto currency ID</summary>
        [JsonPropertyName("cid")]
        public int? CryptoId { get; set; }

        /// <summary>Listing market capitalization</summary>
        [JsonPropertyName("lmc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? ListingMarketCap { get; set; }

        /// <summary>Listing self-reported market capitalization</summary>
        [JsonPropertyName("lsmc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? ListingSelfReportedMarketCap { get; set; }

        /// <summary>Listing self-reported circulating supply</summary>
        [JsonPropertyName("lsrcs")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? ListingSelfReportedCirculatingSupply { get; set; }

        /// <summary>Listing circulating supply</summary>
        [JsonPropertyName("ltcs")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? ListingCirculatingSupply { get; set; }

        /// <summary>Listing token date added</summary>
        [JsonPropertyName("ltda")]
        public string? ListingDateAdded { get; set; }

        /// <summary>Centralized exchange listings</summary>
        [JsonPropertyName("cexs")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexCentralizedExchangeData> CentralizedExchanges { get; set; } = new List<DexCentralizedExchangeData>();

        [JsonPropertyName("sig")]
        public DexTokenSignalData? Signal { get; set; }

        /// <summary>Binance exclusive code, 1 - exclusive</summary>
        [JsonPropertyName("ecs")]
        public int? BinanceExclusiveCode { get; set; }

        /// <summary>show listed alert, 1-show,0-hide</summary>
        [JsonPropertyName("la")]
        public int? ShowListedAlert { get; set; }
    }
}
