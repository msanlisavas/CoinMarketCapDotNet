using System;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Liquidity
{
    /// <summary>Total liquidity of a token at one point in time.</summary>
    public class DexTokenLiquidityData
    {
        [JsonPropertyName("snapshotTime")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? SnapshotTime { get; set; }

        [JsonPropertyName("liquidityUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }

        [JsonPropertyName("liquidity")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Liquidity { get; set; }
    }
}
