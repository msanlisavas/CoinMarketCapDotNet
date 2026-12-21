using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>One cryptocurrency's token unlock state.</summary>
    public class TokenUnlockData
    {
        /// <summary>CoinMarketCap cryptocurrency ID.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Cryptocurrency name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Cryptocurrency symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Cryptocurrency slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>The coin's CoinMarketCap market-cap rank. <c>null</c> when the coin is unranked.</summary>
        [JsonPropertyName("cmc_rank")]
        public int? CmcRank { get; set; }

        /// <summary>Max supply, the base for every <c>*_percentage</c> field. <c>null</c> when the supply has no cap.</summary>
        [JsonPropertyName("max_supply")]
        public double? MaxSupply { get; set; }

        /// <summary><c>true</c> when the coin's supply has no cap.</summary>
        [JsonPropertyName("infinite_supply")]
        public bool? InfiniteSupply { get; set; }

        /// <summary>Total supply.</summary>
        [JsonPropertyName("total_supply")]
        public double? TotalSupply { get; set; }

        /// <summary>Circulating supply verified by CoinMarketCap.</summary>
        [JsonPropertyName("circulating_supply")]
        public double? CirculatingSupply { get; set; }

        /// <summary>Circulating supply reported by the project. <c>null</c> if the project hasn't reported one.</summary>
        [JsonPropertyName("self_reported_circulating_supply")]
        public double? SelfReportedCirculatingSupply { get; set; }

        /// <summary>Tokens unlocked to date under the schedule. This is the Unlocked Circulating Supply (UCS) shown on the coin page.</summary>
        [JsonPropertyName("unlocked_amount")]
        public double? UnlockedAmount { get; set; }

        /// <summary>Tokens still locked under the schedule.</summary>
        [JsonPropertyName("locked_amount")]
        public double? LockedAmount { get; set; }

        /// <summary>Part of the max supply that the schedule doesn't cover: max supply minus <c>unlocked_amount</c> and <c>locked_amount</c>.</summary>
        [JsonPropertyName("untracked_amount")]
        public double? UntrackedAmount { get; set; }

        /// <summary><c>unlocked_amount</c> as percentage points of max supply (<c>41.8721</c> means 41.8721%).</summary>
        [JsonPropertyName("unlocked_percentage")]
        public double? UnlockedPercentage { get; set; }

        /// <summary><c>locked_amount</c> as percentage points of max supply.</summary>
        [JsonPropertyName("locked_percentage")]
        public double? LockedPercentage { get; set; }

        /// <summary><c>untracked_amount</c> as percentage points of max supply.</summary>
        [JsonPropertyName("untracked_percentage")]
        public double? UntrackedPercentage { get; set; }

        /// <summary><c>true</c> when the project supplied the unlock schedule itself.</summary>
        [JsonPropertyName("self_reported")]
        public bool? SelfReported { get; set; }

        /// <summary>When CoinMarketCap last updated this coin's unlock schedule. For the time of the price, see <c>quotes[].last_updated</c>.</summary>
        [JsonPropertyName("schedule_last_updated")]
        public DateTime? ScheduleLastUpdated { get; set; }

        /// <summary>The coin's next unlock. Unless <c>include_small_unlocks=true</c>, it is the next unlock that isn't small. <c>null</c> when there is none, for example after vesting has finished.</summary>
        [JsonPropertyName("next_unlock")]
        public NextTokenUnlockData? NextUnlock { get; set; }

        /// <summary>One entry per requested convert currency.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<TokenUnlockQuoteData> Quotes { get; set; } = new List<TokenUnlockQuoteData>();
    }
}
