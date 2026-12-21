using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Transactions
{
    /// <summary>A swap transaction.</summary>
    public class DexTokenTransactionData
    {
        [JsonPropertyName("ts")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? Timestamp { get; set; }

        [JsonPropertyName("tp")]
        public string? Type { get; set; }

        [JsonPropertyName("t0a")]
        public string? Token0Address { get; set; }

        [JsonPropertyName("t1a")]
        public string? Token1Address { get; set; }

        [JsonPropertyName("t0s")]
        public string? Token0Symbol { get; set; }

        [JsonPropertyName("t1s")]
        public string? Token1Symbol { get; set; }

        [JsonPropertyName("eid")]
        public int? ExchangeId { get; set; }

        [JsonPropertyName("en")]
        public string? ExchangeName { get; set; }

        [JsonPropertyName("f")]
        public string? FactoryAddress { get; set; }

        [JsonPropertyName("a0")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Token0Amount { get; set; }

        [JsonPropertyName("a1")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Token1Amount { get; set; }

        [JsonPropertyName("t0pu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Token0PriceUsd { get; set; }

        [JsonPropertyName("t1pu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Token1PriceUsd { get; set; }

        [JsonPropertyName("q")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceInQuote { get; set; }

        [JsonPropertyName("v")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? ValueUsd { get; set; }

        [JsonPropertyName("qi")]
        public int? QuoteIndex { get; set; }

        [JsonPropertyName("ma")]
        public string? MakerAddress { get; set; }

        [JsonPropertyName("ex")]
        public bool? IsExcluded { get; set; }

        [JsonPropertyName("txtp")]
        public int? TransactionType { get; set; }

        [JsonPropertyName("tx")]
        public string? TransactionHash { get; set; }

        [JsonPropertyName("h")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? BlockHeight { get; set; }

        [JsonPropertyName("txId")]
        public string? TransactionId { get; set; }

        [JsonPropertyName("lgid")]
        public string? LogId { get; set; }

        [JsonPropertyName("t0t")]
        public bool? IsToken0Top { get; set; }

        [JsonPropertyName("t1t")]
        public bool? IsToken1Top { get; set; }

        [JsonPropertyName("tags")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTransactionTagData> Tags { get; set; } = new List<DexTransactionTagData>();

        [JsonPropertyName("tc")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? TransactionCount { get; set; }

        [JsonPropertyName("kn")]
        public string? KolName { get; set; }

        [JsonPropertyName("kpn")]
        public string? KolPublicName { get; set; }

        [JsonPropertyName("klu")]
        public string? KolLogoUrl { get; set; }

        [JsonPropertyName("t0pt")]
        public string? Token0PositionType { get; set; }

        [JsonPropertyName("t1pt")]
        public string? Token1PositionType { get; set; }
    }
}
