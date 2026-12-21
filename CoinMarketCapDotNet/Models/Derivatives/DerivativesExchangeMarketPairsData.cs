using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Derivative market pairs of one exchange.</summary>
    public class DerivativesExchangeMarketPairsData
    {
        /// <summary>The CoinMarketCap ID for this exchange.</summary>
        [JsonPropertyName("exchange_id")]
        public int? ExchangeId { get; set; }

        /// <summary>The name of this exchange.</summary>
        [JsonPropertyName("exchange_name")]
        public string? ExchangeName { get; set; }

        /// <summary>The slug for this exchange.</summary>
        [JsonPropertyName("exchange_slug")]
        public string? ExchangeSlug { get; set; }

        /// <summary>Number of derivative market pairs CoinMarketCap tracks for this exchange.</summary>
        [JsonPropertyName("num_market_pairs")]
        public int? NumMarketPairs { get; set; }

        /// <summary>Reported 24h trade volume across all derivative market pairs for this exchange in USD.</summary>
        [JsonPropertyName("volume_24h")]
        public double? Volume24h { get; set; }

        /// <summary>Array of derivative market pairs for this exchange.</summary>
        [JsonPropertyName("market_pairs")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DerivativesMarketPairData> MarketPairs { get; set; } = new List<DerivativesMarketPairData>();
    }
}
