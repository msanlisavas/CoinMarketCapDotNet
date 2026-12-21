using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Security
{
    /// <summary>Status of the main security checks on EVM chains or Solana.</summary>
    public class DexTokenSecurityDisplayData
    {
        /// <summary>EVM - Honeypot status</summary>
        [JsonPropertyName("honeypotStatus")]
        public string? HoneypotStatus { get; set; }

        /// <summary>EVM - Unverified contract status</summary>
        [JsonPropertyName("unverifiedContractStatus")]
        public string? UnverifiedContractStatus { get; set; }

        /// <summary>Solana - Mintable token status</summary>
        [JsonPropertyName("mintableStatus")]
        public string? MintableStatus { get; set; }

        /// <summary>Solana - Freezable status</summary>
        [JsonPropertyName("freezableStatus")]
        public string? FreezableStatus { get; set; }

        /// <summary>Solana - Rug pull detection</summary>
        [JsonPropertyName("rugPullStatus")]
        public string? RugPullStatus { get; set; }

        /// <summary>Solana - Fake token detection</summary>
        [JsonPropertyName("fakeTokenStatus")]
        public string? FakeTokenStatus { get; set; }
    }
}
