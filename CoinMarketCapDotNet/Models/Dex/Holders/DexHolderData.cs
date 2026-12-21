using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Holders
{
    /// <summary>A holder of a token, with balance and trading results.</summary>
    public class DexHolderData
    {
        [JsonPropertyName("walletAddress")]
        public string? WalletAddress { get; set; }

        [JsonPropertyName("tokenAddress")]
        public string? TokenAddress { get; set; }

        [JsonPropertyName("tokenAccount")]
        public string? TokenAccount { get; set; }

        [JsonPropertyName("platformId")]
        public int? PlatformId { get; set; }

        [JsonPropertyName("platformCryptoId")]
        public int? PlatformCryptoId { get; set; }

        [JsonPropertyName("dexerPlatformName")]
        public string? DexerPlatformName { get; set; }

        [JsonPropertyName("balance")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Balance { get; set; }

        [JsonPropertyName("actualBalance")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? ActualBalance { get; set; }

        [JsonPropertyName("percent")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Percent { get; set; }

        [JsonPropertyName("totalSupply")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalSupply { get; set; }

        [JsonPropertyName("nativeBalance")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? NativeBalance { get; set; }

        [JsonPropertyName("price")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Price { get; set; }

        [JsonPropertyName("spotPosition")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SpotPosition { get; set; }

        [JsonPropertyName("netBuyAmount")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? NetBuyAmount { get; set; }

        [JsonPropertyName("buyVolume")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BuyVolume { get; set; }

        [JsonPropertyName("sellVolume")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SellVolume { get; set; }

        [JsonPropertyName("buyUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BuyUsd { get; set; }

        [JsonPropertyName("sellUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SellUsd { get; set; }

        [JsonPropertyName("buyCount")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? BuyCount { get; set; }

        [JsonPropertyName("sellCount")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? SellCount { get; set; }

        [JsonPropertyName("avgBuyPriceUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgBuyPriceUsd { get; set; }

        [JsonPropertyName("avgSellPriceUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgSellPriceUsd { get; set; }

        [JsonPropertyName("realizedPnl")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? RealizedPnl { get; set; }

        [JsonPropertyName("realizedPnlPercent")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? RealizedPnlPercent { get; set; }

        [JsonPropertyName("blockHeight")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? BlockHeight { get; set; }

        [JsonPropertyName("firstActiveTime")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FirstActiveTime { get; set; }

        [JsonPropertyName("lastActiveTime")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? LastActiveTime { get; set; }

        [JsonPropertyName("walletCreateTime")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? WalletCreateTime { get; set; }

        [JsonPropertyName("spotOpenTs")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? SpotOpenedAt { get; set; }

        [JsonPropertyName("spotClearanceTs")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? SpotClearedAt { get; set; }

        [JsonPropertyName("fundingSource")]
        public string? FundingSource { get; set; }

        [JsonPropertyName("fundingTime")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? FundingTime { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("publicName")]
        public string? PublicName { get; set; }

        [JsonPropertyName("logoUrl")]
        public string? LogoUrl { get; set; }

        [JsonPropertyName("tags")]
        public string? Tags { get; set; }

        [JsonPropertyName("addressExplorerUrl")]
        public string? AddressExplorerUrl { get; set; }

        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        [JsonPropertyName("tokenSymbol")]
        public string? TokenSymbol { get; set; }

        [JsonPropertyName("tokenLogo")]
        public string? TokenLogo { get; set; }

        [JsonPropertyName("lowLiquidityFlag")]
        public int? LowLiquidityFlag { get; set; }

        [JsonPropertyName("memePumpInnerFlag")]
        public int? MemePumpInnerFlag { get; set; }

        [JsonPropertyName("blackListFlag")]
        public int? BlackListFlag { get; set; }

        [JsonPropertyName("stableCoinFlag")]
        public int? StableCoinFlag { get; set; }

        [JsonPropertyName("riskLevelFlag")]
        public int? RiskLevelFlag { get; set; }
    }
}
