using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An on-chain token that represents an RWA asset.</summary>
    public class RwaTokenData
    {
        /// <summary>CoinMarketCap cryptocurrency ID of the token.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Token symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Token name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Issuer ID (24-char hex); <c>null</c> when the token is not linked to a tracked issuer.</summary>
        [JsonPropertyName("issuer_id")]
        public string? IssuerId { get; set; }

        /// <summary>Token issuer name (e.g. Backed Finance, Paxos); <c>null</c> when unknown.</summary>
        [JsonPropertyName("issuer_name")]
        public string? IssuerName { get; set; }

        /// <summary>Token price in USD; <c>null</c> when unavailable.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>Token market cap; <c>null</c> when unavailable.</summary>
        [JsonPropertyName("market_cap")]
        public double? MarketCap { get; set; }

        /// <summary>Token 24h volume; <c>null</c> when unavailable.</summary>
        [JsonPropertyName("volume_24h")]
        public double? Volume24h { get; set; }
    }
}
