using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Aggregate liquidations across all tracked exchanges.</summary>
    public class LiquidationsLatestData
    {
        /// <summary>One entry per requested convert currency. Never a bare array at <c>data</c>.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<LiquidationQuoteData> Quotes { get; set; } = new List<LiquidationQuoteData>();
    }
}
