using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>An exchange that lists an RWA market.</summary>
    public class RwaExchangeData
    {
        /// <summary>CoinMarketCap exchange ID.</summary>
        [JsonPropertyName("exchange_id")]
        public int? ExchangeId { get; set; }

        /// <summary>Exchange name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Exchange slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }
    }
}
