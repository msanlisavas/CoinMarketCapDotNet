using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Leaderboard
{
    /// <summary>A page of a DEX token leaderboard. Which paging fields are set depends on the endpoint.</summary>
    public class DexLeaderboardData
    {
        [JsonPropertyName("leaderboardList")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexLeaderboardTokenData> Tokens { get; set; } = new List<DexLeaderboardTokenData>();

        [JsonPropertyName("total")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? Total { get; set; }

        [JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        [JsonPropertyName("currentPage")]
        public int? CurrentPage { get; set; }

        [JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        [JsonPropertyName("hasNextPage")]
        public bool? HasNextPage { get; set; }

        [JsonPropertyName("nextPageIndex")]
        public string? NextPageIndex { get; set; }

        [JsonPropertyName("lastUpdateTime")]
        [JsonConverter(typeof(UnixTimestampDateTimeConverter))]
        public DateTime? LastUpdateTime { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }
    }
}
