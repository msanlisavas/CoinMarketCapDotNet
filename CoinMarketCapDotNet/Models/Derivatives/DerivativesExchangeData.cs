using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>A derivatives exchange with its aggregate statistics.</summary>
    public class DerivativesExchangeData
    {
        /// <summary>The CoinMarketCap ID for this exchange.</summary>
        [JsonPropertyName("exchange_id")]
        public int? ExchangeId { get; set; }

        /// <summary>The name of this exchange.</summary>
        [JsonPropertyName("exchange_name")]
        public string? ExchangeName { get; set; }

        /// <summary>The slug for this exchange.</summary>
        [JsonPropertyName("exchange_slug")]
        public string? ExchangeSlug { get; set; }

        /// <summary>Number of active derivative market pairs CoinMarketCap tracks for this exchange.</summary>
        [JsonPropertyName("num_market_pairs")]
        public int? NumMarketPairs { get; set; }

        /// <summary>Fiat currencies accepted by this exchange.</summary>
        [JsonPropertyName("fiats")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<string> Fiats { get; set; } = new List<string>();

        /// <summary>CoinMarketCap's traffic score for this exchange.</summary>
        [JsonPropertyName("traffic_score")]
        public double? TrafficScore { get; set; }

        /// <summary>CoinMarketCap derivative-volume rank for this exchange (lower is higher).</summary>
        [JsonPropertyName("rank")]
        public int? Rank { get; set; }

        /// <summary>CoinMarketCap's overall exchange score.</summary>
        [JsonPropertyName("exchange_score")]
        public double? ExchangeScore { get; set; }

        /// <summary>CoinMarketCap's liquidity score for this exchange's derivatives markets.</summary>
        [JsonPropertyName("liquidity_score")]
        public double? LiquidityScore { get; set; }

        /// <summary>Timestamp (RFC 3339 UTC) of the last update for this exchange's aggregate stats.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

        /// <summary>Per-conversion-currency aggregate quotes, one entry per requested <c>convert</c> / <c>convert_id</c>.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DerivativesExchangeQuoteData> Quotes { get; set; } = new List<DerivativesExchangeQuoteData>();
    }
}
