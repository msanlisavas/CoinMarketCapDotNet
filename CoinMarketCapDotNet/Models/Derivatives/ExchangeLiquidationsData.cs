using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Liquidations on one exchange.</summary>
    public class ExchangeLiquidationsData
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

        /// <summary>One entry per requested convert currency.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<LiquidationQuoteData> Quotes { get; set; } = new List<LiquidationQuoteData>();
    }
}
