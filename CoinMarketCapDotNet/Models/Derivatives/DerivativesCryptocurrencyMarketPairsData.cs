using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Derivative market pairs of one cryptocurrency, across exchanges.</summary>
    public class DerivativesCryptocurrencyMarketPairsData
    {
        /// <summary>The CoinMarketCap ID for this cryptocurrency.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>The name of this cryptocurrency.</summary>
        [JsonPropertyName("crypto_name")]
        public string? CryptoName { get; set; }

        /// <summary>The symbol of this cryptocurrency.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Number of derivative market pairs CoinMarketCap tracks for this cryptocurrency across all exchanges.</summary>
        [JsonPropertyName("num_market_pairs")]
        public int? NumMarketPairs { get; set; }

        /// <summary>Array of derivative market pairs for this cryptocurrency, across exchanges.</summary>
        [JsonPropertyName("market_pairs")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DerivativesMarketPairData> MarketPairs { get; set; } = new List<DerivativesMarketPairData>();
    }
}
