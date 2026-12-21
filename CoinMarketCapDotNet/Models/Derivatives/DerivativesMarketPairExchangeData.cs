using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Exchange that lists a market pair.</summary>
    public class DerivativesMarketPairExchangeData
    {
        /// <summary>CoinMarketCap ID for the exchange.</summary>
        [JsonPropertyName("exchange_id")]
        public int? ExchangeId { get; set; }

        /// <summary>Exchange name.</summary>
        [JsonPropertyName("exchange_name")]
        public string? ExchangeName { get; set; }

        /// <summary>Exchange slug.</summary>
        [JsonPropertyName("exchange_slug")]
        public string? ExchangeSlug { get; set; }
    }
}
