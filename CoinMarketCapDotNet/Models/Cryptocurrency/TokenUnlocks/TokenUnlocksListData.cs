using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>Paginated list of cryptocurrencies with their token unlock state.</summary>
    public class TokenUnlocksListData
    {
        /// <summary>One object per cryptocurrency, ordered by <c>sort</c> / <c>sort_dir</c>.</summary>
        [JsonPropertyName("cryptocurrencies")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<TokenUnlockData> Cryptocurrencies { get; set; } = new List<TokenUnlockData>();

        /// <summary>Total number of matching cryptocurrencies across all pages.</summary>
        [JsonPropertyName("total_size")]
        public int? TotalSize { get; set; }

        /// <summary><c>true</c> if more records exist beyond this page, else <c>false</c>.</summary>
        [JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }
    }
}
