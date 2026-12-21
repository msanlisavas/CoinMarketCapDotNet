using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Search
{
    /// <summary>A token found by a search.</summary>
    public class DexTokenSearchResultData
    {
        [JsonPropertyName("pltId")]
        public int? PlatformId { get; set; }

        [JsonPropertyName("plt")]
        public string? PlatformName { get; set; }

        [JsonPropertyName("plti")]
        public int? PlatformCryptoId { get; set; }

        [JsonPropertyName("n")]
        public string? Name { get; set; }

        [JsonPropertyName("s")]
        public string? Symbol { get; set; }

        [JsonPropertyName("addr")]
        public string? Address { get; set; }

        [JsonPropertyName("pt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PublishedAt { get; set; }

        [JsonPropertyName("lt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? LaunchedAt { get; set; }

        [JsonPropertyName("w")]
        public string? Website { get; set; }

        [JsonPropertyName("x")]
        public string? Twitter { get; set; }

        [JsonPropertyName("l")]
        public string? LogoUrl { get; set; }

        [JsonPropertyName("pu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceUsd { get; set; }

        [JsonPropertyName("pc24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceChange24h { get; set; }

        [JsonPropertyName("dec")]
        public int? Decimals { get; set; }

        [JsonPropertyName("tsup")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalSupply { get; set; }

        [JsonPropertyName("fpt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstPriceAt { get; set; }

        [JsonPropertyName("fpct")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstPoolCreatedAt { get; set; }

        [JsonPropertyName("v24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Volume24h { get; set; }

        [JsonPropertyName("fdv")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? FullyDilutedValuation { get; set; }

        [JsonPropertyName("mc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? MarketCap { get; set; }

        [JsonPropertyName("liq")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        [JsonPropertyName("ts")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? Timestamp { get; set; }

        [JsonPropertyName("lf")]
        public int? ListedFlag { get; set; }

        [JsonPropertyName("cid")]
        public int? CryptoId { get; set; }

        [JsonPropertyName("bnCid")]
        public string? BinanceCryptoId { get; set; }

        [JsonPropertyName("ut24h")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? UniqueTraders24h { get; set; }

        /// <summary>Binance exclusive code, 1 - exclusive</summary>
        [JsonPropertyName("ecs")]
        public int? BinanceExclusiveCode { get; set; }

        /// <summary>Search relevance score</summary>
        [JsonPropertyName("ssc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SearchScore { get; set; }

        /// <summary>Comma-separated pinned types based on sort fields: ido,alpha,trending or null</summary>
        [JsonPropertyName("pin")]
        public string? PinnedTypes { get; set; }
    }
}
