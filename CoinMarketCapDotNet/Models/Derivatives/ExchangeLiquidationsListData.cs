using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Paginated liquidations by exchange.</summary>
    public class ExchangeLiquidationsListData
    {
        /// <summary>One object per exchange, ordered by <c>sort</c> / <c>sort_dir</c>. Never a bare array at <c>data</c>.</summary>
        [JsonPropertyName("exchanges")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<ExchangeLiquidationsData> Exchanges { get; set; } = new List<ExchangeLiquidationsData>();

        /// <summary>Total number of matching exchanges across all pages. Placed after the <c>exchanges[]</c> array.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>. Placed after the <c>exchanges[]</c> array.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
