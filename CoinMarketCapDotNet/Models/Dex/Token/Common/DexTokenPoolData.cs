using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Common
{
    /// <summary>A liquidity pool of a token.</summary>
    public class DexTokenPoolData
    {
        [JsonPropertyName("addr")]
        public string? Address { get; set; }

        [JsonPropertyName("v24")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Volume24h { get; set; }

        [JsonPropertyName("pubAt")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? PublishedAt { get; set; }

        [JsonPropertyName("t0")]
        public DexPoolTokenData? Token0 { get; set; }

        [JsonPropertyName("t1")]
        public DexPoolTokenData? Token1 { get; set; }

        [JsonPropertyName("bidx")]
        public int? BaseTokenIndex { get; set; }

        [JsonPropertyName("exid")]
        public int? ExchangeId { get; set; }

        [JsonPropertyName("exn")]
        public string? ExchangeName { get; set; }

        [JsonPropertyName("liqUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        [JsonPropertyName("fa")]
        public string? FactoryAddress { get; set; }

        [JsonPropertyName("lr")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LockedRate { get; set; }

        [JsonPropertyName("br")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BurnedRate { get; set; }

        [JsonPropertyName("top")]
        public bool? IsTopPool { get; set; }

        [JsonPropertyName("mi")]
        public bool? IsMemeInnerPool { get; set; }
    }
}
