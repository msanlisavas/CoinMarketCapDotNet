using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.Leaderboard
{
    /// <summary>Request for a DEX token leaderboard (trending, new, gainers and losers).</summary>
    public class DexLeaderboardRequest
    {
        /// <summary>Platform IDs, comma separated</summary>
        [JsonPropertyName("platformIds")]
        public string? PlatformIds { get; set; }

        /// <summary>Time interval</summary>
        [JsonPropertyName("interval")]
        public string? Interval { get; set; }

        /// <summary>Next page cursor</summary>
        [JsonPropertyName("nextPageIndex")]
        public string? NextPageIndex { get; set; }

        /// <summary>Page size</summary>
        [JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        [JsonPropertyName("filter")]
        public DexLeaderboardFilter? Filter { get; set; }

        /// <summary>Sort field</summary>
        [JsonPropertyName("sortBy")]
        public string? SortBy { get; set; }

        /// <summary>Sort type: asc or desc</summary>
        [JsonPropertyName("sortType")]
        public string? SortType { get; set; }
    }
}
