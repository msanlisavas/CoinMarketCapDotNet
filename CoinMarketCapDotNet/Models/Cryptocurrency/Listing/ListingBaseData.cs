using CoinMarketCapDotNet.Models.General;
using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.Listing
{
    public class ListingBaseData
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
        public int? CMCRank { get; set; }

        [JsonPropertyName("num_market_pairs")]
        public int? NumMarketPairs { get; set; }

        [JsonPropertyName("circulating_supply")]
        public decimal? CirculatingSupply { get; set; }

        [JsonPropertyName("total_supply")]
        public decimal? TotalSupply { get; set; }

        [JsonPropertyName("max_supply")]
        public decimal? MaxSupply { get; set; }

        [JsonPropertyName("infinite_supply")]
        public bool? InfiniteSupply { get; set; }

        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

        [JsonPropertyName("date_added")]
        public DateTime? DateAdded { get; set; }

        [JsonPropertyName("tags")]
        public List<string> Tags { get; set; } = new List<string>();


        [JsonPropertyName("platform")]
        public PlatformData? Platform { get; set; }

        [JsonPropertyName("quote")]
        public Dictionary<string, QuoteData>? Quote { get; set; }

        [JsonPropertyName("is_active")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? IsActive { get; set; }

        [JsonPropertyName("is_fiat")]
        public int? IsFiat { get; set; }

        [JsonPropertyName("self_reported_circulating_supply")]
        public decimal? SelfReportedCirculatingSupply { get; set; }

        [JsonPropertyName("self_reported_market_cap")]
        public decimal? SelfReportedMarketCap { get; set; }

        [JsonPropertyName("market_cap_by_total_supply")]
        public decimal? MarketCapByTotalSupply { get; set; }

        [JsonPropertyName("tvl_ratio")]
        public double? TvlRatio { get; set; }

        [JsonPropertyName("minted_market_cap")]
        public double? MintedMarketCap { get; set; }
    }
}
