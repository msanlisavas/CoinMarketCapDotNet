using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.LiquidityChange
{
    /// <summary>A transaction that added or removed liquidity.</summary>
    public class DexTokenLiquidityChangeData
    {
        [JsonPropertyName("ts")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? Timestamp { get; set; }

        [JsonPropertyName("tp")]
        public string? Type { get; set; }

        [JsonPropertyName("eid")]
        public int? ExchangeId { get; set; }

        [JsonPropertyName("en")]
        public string? ExchangeName { get; set; }

        [JsonPropertyName("f")]
        public string? FactoryAddress { get; set; }

        [JsonPropertyName("t0a")]
        public string? Token0Address { get; set; }

        [JsonPropertyName("t1a")]
        public string? Token1Address { get; set; }

        [JsonPropertyName("t0s")]
        public string? Token0Symbol { get; set; }

        [JsonPropertyName("t1s")]
        public string? Token1Symbol { get; set; }

        [JsonPropertyName("a0")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Token0Amount { get; set; }

        [JsonPropertyName("a1")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Token1Amount { get; set; }

        [JsonPropertyName("tu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalUsd { get; set; }

        [JsonPropertyName("m")]
        public string? MakerAddress { get; set; }

        [JsonPropertyName("txn")]
        public string? TransactionHash { get; set; }

        [JsonPropertyName("h")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? BlockHeight { get; set; }

        [JsonPropertyName("txId")]
        public string? TransactionId { get; set; }

        [JsonPropertyName("lgid")]
        public string? LogId { get; set; }
    }
}
