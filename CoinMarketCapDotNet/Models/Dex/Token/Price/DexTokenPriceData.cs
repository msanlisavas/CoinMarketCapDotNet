using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Price
{
    /// <summary>Latest price of a DEX token.</summary>
    public class DexTokenPriceData
    {
        /// <summary>Platform ID</summary>
        [JsonPropertyName("pid")]
        public int? PlatformId { get; set; }

        /// <summary>Platform dexer name</summary>
        [JsonPropertyName("pdex")]
        public string? PlatformDexerName { get; set; }

        /// <summary>Platform crypto ID</summary>
        [JsonPropertyName("pcid")]
        public int? PlatformCryptoId { get; set; }

        /// <summary>Token address</summary>
        [JsonPropertyName("a")]
        public string? Address { get; set; }

        /// <summary>Token name</summary>
        [JsonPropertyName("n")]
        public string? Name { get; set; }

        /// <summary>Token symbol</summary>
        [JsonPropertyName("sym")]
        public string? Symbol { get; set; }

        /// <summary>Logo URL</summary>
        [JsonPropertyName("lg")]
        public string? LogoUrl { get; set; }

        /// <summary>Current price (USD)</summary>
        [JsonPropertyName("p")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceUsd { get; set; }

        /// <summary>Price change in last 1 hour (percentage)</summary>
        [JsonPropertyName("pc1h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceChange1h { get; set; }

        /// <summary>Price change in last 24 hours (percentage)</summary>
        [JsonPropertyName("pc24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceChange24h { get; set; }

        /// <summary>Price change in last 7 days (percentage)</summary>
        [JsonPropertyName("pc7d")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceChange7d { get; set; }

        /// <summary>24-hour trading volume (USD)</summary>
        [JsonPropertyName("v24h")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Volume24h { get; set; }

        /// <summary>Liquidity (USD)</summary>
        [JsonPropertyName("l")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        /// <summary>Timestamp of price data</summary>
        [JsonPropertyName("ts")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? Timestamp { get; set; }

        /// <summary>Market cap</summary>
        [JsonPropertyName("mc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? MarketCap { get; set; }

        /// <summary>Timestamp (Unix milliseconds) of the first time this token had a price.</summary>
        [JsonPropertyName("fpt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstPriceAt { get; set; }

        /// <summary>Timestamp (Unix milliseconds) when the first pool for this token was created.</summary>
        [JsonPropertyName("fpct")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstPoolCreatedAt { get; set; }
    }
}
