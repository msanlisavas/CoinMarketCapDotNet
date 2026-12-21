using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Quote as reported by the exchange, in one convert currency.</summary>
    public class DerivativesReportedQuoteData
    {
        /// <summary>CoinMarketCap ID of the conversion currency.</summary>
        [JsonPropertyName("convert_id")]
        public int? ConvertId { get; set; }

        /// <summary>Symbol of the conversion currency.</summary>
        [JsonPropertyName("convert_symbol")]
        public string? ConvertSymbol { get; set; }

        /// <summary>Last reported price in the conversion currency.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>24h trade volume denominated in the base currency.</summary>
        [JsonPropertyName("volume_24h_base")]
        public double? Volume24hBase { get; set; }

        /// <summary>24h trade volume denominated in the conversion currency.</summary>
        [JsonPropertyName("volume_24h_quote")]
        public double? Volume24hQuote { get; set; }

        /// <summary>Open interest in the conversion currency.</summary>
        [JsonPropertyName("open_interest")]
        public double? OpenInterest { get; set; }

        /// <summary>Index price the exchange uses for this contract.</summary>
        [JsonPropertyName("index_price")]
        public double? IndexPrice { get; set; }

        /// <summary>Spread between the contract price and the index price (basis).</summary>
        [JsonPropertyName("index_basis")]
        public double? IndexBasis { get; set; }

        /// <summary>Current funding rate (perpetuals only).</summary>
        [JsonPropertyName("funding_rate")]
        public double? FundingRate { get; set; }

        /// <summary>Timestamp (RFC 3339 UTC) of the last update from the exchange.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

        /// <summary>Share of this market pair in the exchange's total 24h derivative volume.</summary>
        [JsonPropertyName("volume_percentage")]
        public double? VolumePercentage { get; set; }
    }
}
