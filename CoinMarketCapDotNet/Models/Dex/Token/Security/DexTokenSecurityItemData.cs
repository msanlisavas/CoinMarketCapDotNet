using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Security
{
    /// <summary>One security check of a token.</summary>
    public class DexTokenSecurityItemData
    {
        /// <summary>Rule code</summary>
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>Risk classification code</summary>
        [JsonPropertyName("riskCode")]
        public string? RiskCode { get; set; }

        /// <summary>Risk level</summary>
        [JsonPropertyName("riskyLevel")]
        public string? RiskyLevel { get; set; }

        /// <summary>Whether the risk was hit</summary>
        [JsonPropertyName("isHit")]
        public bool? IsHit { get; set; }

        /// <summary>Display order</summary>
        [JsonPropertyName("order")]
        public int? Order { get; set; }

        /// <summary>Risk description</summary>
        [JsonPropertyName("des")]
        public string? Description { get; set; }

        /// <summary>Group ID for categorization</summary>
        [JsonPropertyName("groupId")]
        public string? GroupId { get; set; }
    }
}
