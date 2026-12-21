using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Security
{
    /// <summary>Security report of a token.</summary>
    public class DexTokenSecurityData
    {
        /// <summary>Platform name</summary>
        [JsonPropertyName("platformName")]
        public string? PlatformName { get; set; }

        /// <summary>Platform ID</summary>
        [JsonPropertyName("platformId")]
        public int? PlatformId { get; set; }

        /// <summary>Token contract address</summary>
        [JsonPropertyName("tokenContractAddress")]
        public string? TokenContractAddress { get; set; }

        /// <summary>Overall security level</summary>
        [JsonPropertyName("securityLevel")]
        public string? SecurityLevel { get; set; }

        /// <summary>Overall category level</summary>
        [JsonPropertyName("categoryLevel")]
        public string? CategoryLevel { get; set; }

        /// <summary>Overall security batch level</summary>
        [JsonPropertyName("securityBatchLevel")]
        public int? SecurityBatchLevel { get; set; }

        [JsonPropertyName("extra")]
        public DexTokenSecurityExtraData? Extra { get; set; }

        /// <summary>Detailed security items</summary>
        [JsonPropertyName("securityItems")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexTokenSecurityItemData> SecurityItems { get; set; } = new List<DexTokenSecurityItemData>();

        [JsonPropertyName("evmDisplay")]
        public DexTokenSecurityDisplayData? EvmDisplay { get; set; }

        [JsonPropertyName("solanaDisplay")]
        public DexTokenSecurityDisplayData? SolanaDisplay { get; set; }

        /// <summary>token security exist</summary>
        [JsonPropertyName("exist")]
        public bool? Exists { get; set; }

        /// <summary>token security exist</summary>
        [JsonPropertyName("tags")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<string> Tags { get; set; } = new List<string>();
    }
}
