using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>One cryptocurrency and how its supply splits between allocations.</summary>
    public class TokenUnlockAllocationsCryptocurrencyData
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

        /// <summary>Max supply, the base for every <c>*_percentage</c> field. <c>null</c> when the supply has no cap.</summary>
        [JsonPropertyName("max_supply")]
        public double? MaxSupply { get; set; }

        /// <summary>When CoinMarketCap last updated this coin's unlock schedule.</summary>
        [JsonPropertyName("schedule_last_updated")]
        public DateTime? ScheduleLastUpdated { get; set; }

        /// <summary>One entry per allocation, in the project's own order.</summary>
        [JsonPropertyName("allocations")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<TokenUnlockAllocationData> Allocations { get; set; } = new List<TokenUnlockAllocationData>();
    }
}
