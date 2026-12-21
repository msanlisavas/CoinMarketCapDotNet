using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>The coin's next unlock. Unless <c>include_small_unlocks=true</c>, it is the next unlock that isn't small. <c>null</c> when there is none, for example after vesting has finished.</summary>
    public class NextTokenUnlockData
    {
        /// <summary>Time of the unlock.</summary>
        [JsonPropertyName("date")]
        public DateTime? Date { get; set; }

        /// <summary>Tokens released.</summary>
        [JsonPropertyName("amount")]
        public double? Amount { get; set; }

        /// <summary><c>amount</c> as percentage points of max supply.</summary>
        [JsonPropertyName("amount_percentage")]
        public double? AmountPercentage { get; set; }

        /// <summary><c>true</c> when CoinMarketCap counts this unlock as small, the same rule as the website's Small Unlocks toggle. Can only be <c>true</c> with <c>include_small_unlocks=true</c>.</summary>
        [JsonPropertyName("is_small_unlock")]
        public bool? IsSmallUnlock { get; set; }

        /// <summary>How the unlock splits between the coin's allocations.</summary>
        [JsonPropertyName("allocations")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<NextTokenUnlockAllocationData> Allocations { get; set; } = new List<NextTokenUnlockAllocationData>();
    }
}
