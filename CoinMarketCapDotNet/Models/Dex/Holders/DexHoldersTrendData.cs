using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Holders
{
    /// <summary>Holder statistics of a token at one point in time.</summary>
    public class DexHoldersTrendData
    {
        [JsonPropertyName("ts")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? Timestamp { get; set; }

        [JsonPropertyName("endTs")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? EndTimestamp { get; set; }

        [JsonPropertyName("platform")]
        public int? PlatformId { get; set; }

        [JsonPropertyName("tokenAddress")]
        public string? TokenAddress { get; set; }

        [JsonPropertyName("holders")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? HolderCount { get; set; }

        [JsonPropertyName("holdingRatioOfTop100")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? HoldingRatioOfTop100 { get; set; }

        [JsonPropertyName("holdingRatioOfTop50")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? HoldingRatioOfTop50 { get; set; }

        [JsonPropertyName("holdingRatioOfTop10")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? HoldingRatioOfTop10 { get; set; }

        [JsonPropertyName("totalBalanceOfTop100")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalBalanceOfTop100 { get; set; }

        [JsonPropertyName("totalBalanceOfTop50")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalBalanceOfTop50 { get; set; }

        [JsonPropertyName("totalBalanceOfTop10")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalBalanceOfTop10 { get; set; }

        [JsonPropertyName("biggerThan10DHolders")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? HoldersAbove10Usd { get; set; }

        [JsonPropertyName("avgBalanceAllHolders")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgBalanceAllHolders { get; set; }

        [JsonPropertyName("avgBalanceOfTop100")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgBalanceOfTop100 { get; set; }

        [JsonPropertyName("avgPositionCostOfTop100")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgPositionCostOfTop100 { get; set; }

        [JsonPropertyName("avgSellPriceOfTop100")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgSellPriceOfTop100 { get; set; }

        [JsonPropertyName("tagHolder")]
        public string? TagHolder { get; set; }

        [JsonPropertyName("avgBalanceUSDAllHolders")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgBalanceUSDAllHolders { get; set; }

        [JsonPropertyName("avgBalanceUSDOfTop100")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? AvgBalanceUSDOfTop100 { get; set; }

        [JsonPropertyName("tagHolderTTHM")]
        public string? TagHolderTTHM { get; set; }

        [JsonPropertyName("price")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Price { get; set; }
    }
}
