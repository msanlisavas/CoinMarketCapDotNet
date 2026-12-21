using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.SimplePrice
{
    /// <summary>Latest-price entry for a single cryptocurrency.</summary>
    public class SimplePriceData
    {
        /// <summary>CoinMarketCap cryptocurrency ID.</summary>
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        /// <summary>Cryptocurrency name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Cryptocurrency symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Cryptocurrency slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>One quote object per <c>convert</c> / <c>convert_id</c> currency requested.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<SimplePriceQuoteData> Quotes { get; set; } = new List<SimplePriceQuoteData>();
    }
}
