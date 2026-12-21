using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Security
{
    /// <summary>Extra security metadata of a token.</summary>
    public class DexTokenSecurityExtraData
    {
        /// <summary>Buy tax</summary>
        [JsonPropertyName("buyTax")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BuyTax { get; set; }

        /// <summary>Sell tax</summary>
        [JsonPropertyName("sellTax")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SellTax { get; set; }

        /// <summary>Whether the token is flagged by third-party security vendors</summary>
        [JsonPropertyName("isFlaggedByVendor")]
        public bool? IsFlaggedByVendor { get; set; }

        /// <summary>Whether the token contract is verified</summary>
        [JsonPropertyName("isVerified")]
        public bool? IsVerified { get; set; }

        /// <summary>Whether the token has been reported by users or security platforms</summary>
        [JsonPropertyName("isReported")]
        public bool? IsReported { get; set; }

        /// <summary>Data source of the security information</summary>
        [JsonPropertyName("source")]
        public string? Source { get; set; }
    }
}
