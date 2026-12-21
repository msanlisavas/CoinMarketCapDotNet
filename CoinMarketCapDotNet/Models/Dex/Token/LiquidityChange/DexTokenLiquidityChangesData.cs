using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.LiquidityChange
{
    /// <summary>A page of liquidity changes of a token.</summary>
    public class DexTokenLiquidityChangesData
    {
        /// <summary>Last ID for pagination</summary>
        [JsonPropertyName("lastId")]
        public string? LastId { get; set; }

        /// <summary>List of liquidity change transactions</summary>
        [JsonPropertyName("lcs")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenLiquidityChangeData> Changes { get; set; } = new List<DexTokenLiquidityChangeData>();

        /// <summary>total liquidity usd value</summary>
        [JsonPropertyName("tlu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? TotalLiquidityUsd { get; set; }

        /// <summary>liquidity pool count</summary>
        [JsonPropertyName("lpc")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? LiquidityPoolCount { get; set; }
    }
}
