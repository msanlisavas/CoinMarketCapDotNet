using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Common
{
    /// <summary>One of the two tokens in a liquidity pool.</summary>
    public class DexPoolTokenData
    {
        [JsonPropertyName("addr")]
        public string? Address { get; set; }

        [JsonPropertyName("lg")]
        public string? LogoUrl { get; set; }

        [JsonPropertyName("n")]
        public string? Name { get; set; }

        [JsonPropertyName("sym")]
        public string? Symbol { get; set; }

        [JsonPropertyName("liq")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? Liquidity { get; set; }

        [JsonPropertyName("liqUsd")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? LiquidityUsd { get; set; }
    }
}
