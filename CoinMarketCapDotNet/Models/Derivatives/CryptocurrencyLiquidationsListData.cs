using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Paginated liquidations by cryptocurrency.</summary>
    public class CryptocurrencyLiquidationsListData
    {
        /// <summary>One object per cryptocurrency, ordered by <c>sort</c> / <c>sort_dir</c>. Never a bare array at <c>data</c>.</summary>
        [JsonPropertyName("cryptocurrencies")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<CryptocurrencyLiquidationsData> Cryptocurrencies { get; set; } = new List<CryptocurrencyLiquidationsData>();

        /// <summary>Total number of matching cryptocurrencies across all pages. Placed after the <c>cryptocurrencies[]</c> array.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>. Placed after the <c>cryptocurrencies[]</c> array.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
