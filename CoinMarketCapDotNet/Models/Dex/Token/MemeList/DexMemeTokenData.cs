using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.MemeList
{
    /// <summary>A meme coin.</summary>
    public class DexMemeTokenData
    {
        /// <summary>Token platform ID</summary>
        [JsonPropertyName("plt")]
        public int? PlatformId { get; set; }

        /// <summary>chain platform id</summary>
        [JsonPropertyName("cid")]
        public string? ChainId { get; set; }

        /// <summary>Platform crypto id</summary>
        [JsonPropertyName("pr")]
        public int? PlatformCryptoId { get; set; }

        /// <summary>Platform name</summary>
        [JsonPropertyName("pn")]
        public string? PlatformName { get; set; }

        /// <summary>Item link</summary>
        [JsonPropertyName("it")]
        public string? ItemUrl { get; set; }

        /// <summary>Token address</summary>
        [JsonPropertyName("addr")]
        public string? Address { get; set; }

        /// <summary>Name of the token</summary>
        [JsonPropertyName("n")]
        public string? Name { get; set; }

        /// <summary>Symbol of the token</summary>
        [JsonPropertyName("sym")]
        public string? Symbol { get; set; }

        /// <summary>URL to the token's logo image</summary>
        [JsonPropertyName("lg")]
        public string? LogoUrl { get; set; }

        /// <summary>Twitter URL</summary>
        [JsonPropertyName("tw")]
        public string? Twitter { get; set; }

        /// <summary>Official website URL</summary>
        [JsonPropertyName("web")]
        public string? Website { get; set; }

        /// <summary>Telegram URL</summary>
        [JsonPropertyName("tg")]
        public string? Telegram { get; set; }

        /// <summary>Token protocol type: 1001=Pump.fun, 1002=Moonshot, 2001=Four.meme</summary>
        [JsonPropertyName("pt")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? ProtocolType { get; set; }

        /// <summary>Timestamp when the token was published, in milliseconds since epoch</summary>
        [JsonPropertyName("pubAt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PublishedAt { get; set; }

        /// <summary>Number of decimals</summary>
        [JsonPropertyName("dec")]
        public int? Decimals { get; set; }

        /// <summary>Total supply of the token</summary>
        [JsonPropertyName("tp")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalSupply { get; set; }

        /// <summary>Bonding curve progress percentage (0~1)</summary>
        [JsonPropertyName("bc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BondingCurveProgress { get; set; }

        /// <summary>Market capitalization in USD</summary>
        [JsonPropertyName("mcap")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? MarketCap { get; set; }

        /// <summary>Liquidity value in USD</summary>
        [JsonPropertyName("liq")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        /// <summary>Trading volume in USD over the last 24 hours</summary>
        [JsonPropertyName("vu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Volume24h { get; set; }

        /// <summary>Native price of the token (in native currency, e.g., SOL)</summary>
        [JsonPropertyName("np")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceNative { get; set; }

        /// <summary>Price of the token in USD</summary>
        [JsonPropertyName("p")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceUsd { get; set; }

        /// <summary>Total number of transactions associated with this token</summary>
        [JsonPropertyName("txs")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? TransactionCount { get; set; }

        /// <summary>Number of buy transactions in the last 24 hours</summary>
        [JsonPropertyName("nb")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? BuyCount24h { get; set; }

        /// <summary>Number of sell transactions in the last 24 hours</summary>
        [JsonPropertyName("ns")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? SellCount24h { get; set; }

        /// <summary>Percentage of tokens held by top 10 wallets</summary>
        [JsonPropertyName("htp")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Top10HoldingPercentage { get; set; }

        /// <summary>Percentage of tokens held by developer wallets</summary>
        [JsonPropertyName("hdp")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? DeveloperHoldingPercentage { get; set; }

        /// <summary>Percentage of tokens held by sniper wallets</summary>
        [JsonPropertyName("hsp")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SniperHoldingPercentage { get; set; }

        /// <summary>Percentage of tokens held by insider wallets</summary>
        [JsonPropertyName("hip")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? InsiderHoldingPercentage { get; set; }

        /// <summary>Percentage of tokens sold by DEX developers</summary>
        [JsonPropertyName("dsp")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? DeveloperSoldPercentage { get; set; }

        /// <summary>Number of times the token has migrated from a DEX</summary>
        [JsonPropertyName("dmc")]
        public int? DeveloperMigrationCount { get; set; }

        /// <summary>Migration status</summary>
        [JsonPropertyName("ms")]
        public int? MigrationStatus { get; set; }

        /// <summary>Timestamp when the token was migrated, in milliseconds since epoch</summary>
        [JsonPropertyName("mt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? MigratedAt { get; set; }

        /// <summary>Name of the DEX where the token was migrated to</summary>
        [JsonPropertyName("md")]
        public string? MigratedDexName { get; set; }

        /// <summary>Total number of unique token holders</summary>
        [JsonPropertyName("h")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? HolderCount { get; set; }

        /// <summary>Binance exclusive code, 1 - exclusive</summary>
        [JsonPropertyName("ecs")]
        public int? BinanceExclusiveCode { get; set; }
    }
}
