using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>List of derivatives exchanges.</summary>
    public class DerivativesExchangesData
    {
        /// <summary>Array of derivatives exchanges, sorted per the <c>sort</c> and <c>sort_dir</c> parameters.</summary>
        [JsonPropertyName("exchanges")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DerivativesExchangeData> Exchanges { get; set; } = new List<DerivativesExchangeData>();
    }
}
