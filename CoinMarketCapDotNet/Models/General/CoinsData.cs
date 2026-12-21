using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace CoinMarketCapDotNet.Models.General
{
    public class CoinsData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        [JsonPropertyName("cmc_rank")]
        public int? CmcRank { get; set; }

        [JsonPropertyName("num_market_pairs")]
        public int? NumMarketPairs { get; set; }

        [JsonPropertyName("circulating_supply")]
        public double? CirculatingSupply { get; set; }

        [JsonPropertyName("total_supply")]
        public double? TotalSupply { get; set; }

        [JsonPropertyName("market_cap_by_total_supply")]
        public double? MarketCapByTotalSupply { get; set; }

        [JsonPropertyName("max_supply")]
        public double? MaxSupply { get; set; }

        [JsonPropertyName("last_updated")]
        public string? LastUpdated { get; set; }

        [JsonPropertyName("date_added")]
        public string? DateAdded { get; set; }
        [JsonPropertyName("tags")]
        public List<string> Tags { get; set; } = new List<string>();
        [JsonPropertyName("platform")]
        public PlatformData? Platform { get; set; }
        [JsonPropertyName("quote")]
        public Dictionary<string, QuoteData>? Quotes { get; set; }

        [JsonPropertyName("is_active")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? IsActive { get; set; }

        [JsonPropertyName("is_fiat")]
        public int? IsFiat { get; set; }

        [JsonPropertyName("infinite_supply")]
        public bool? InfiniteSupply { get; set; }

        [JsonPropertyName("self_reported_circulating_supply")]
        public double? SelfReportedCirculatingSupply { get; set; }

        [JsonPropertyName("self_reported_market_cap")]
        public double? SelfReportedMarketCap { get; set; }

        [JsonPropertyName("tvl_ratio")]
        public double? TvlRatio { get; set; }

        [JsonPropertyName("minted_market_cap")]
        public double? MintedMarketCap { get; set; }
    }
}
