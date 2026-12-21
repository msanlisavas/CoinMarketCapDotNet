using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>A perpetual or futures market pair.</summary>
    public class DerivativesMarketPairData
    {
        /// <summary>The CoinMarketCap ID for this market pair.</summary>
        [JsonPropertyName("market_id")]
        public long? MarketId { get; set; }

        /// <summary>Symbol pair identifier as listed on the exchange.</summary>
        [JsonPropertyName("market_pair_symbol")]
        public string? MarketPairSymbol { get; set; }

        /// <summary>Derivative category.</summary>
        [JsonPropertyName("category")]
        public string? Category { get; set; }

        /// <summary>Fee type the exchange enforces for this market.</summary>
        [JsonPropertyName("fee_type")]
        public string? FeeType { get; set; }

        /// <summary>Whether this market pair has been flagged as an outlier.</summary>
        [JsonPropertyName("outlier_detected")]
        public bool? OutlierDetected { get; set; }

        /// <summary>Reasons this market pair is excluded from aggregate calculations, if any.</summary>
        [JsonPropertyName("exclusions")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<string> Exclusions { get; set; } = new List<string>();

        /// <summary>Exchange this market pair is listed on.</summary>
        [JsonPropertyName("exchange")]
        public DerivativesMarketPairExchangeData? Exchange { get; set; }

        /// <summary>Base currency of the market pair.</summary>
        [JsonPropertyName("market_pair_base")]
        public DerivativesMarketPairCurrencyData? MarketPairBase { get; set; }

        /// <summary>Quote currency of the market pair.</summary>
        [JsonPropertyName("market_pair_quote")]
        public DerivativesMarketPairCurrencyData? MarketPairQuote { get; set; }

        /// <summary>Quotes as reported directly by the exchange, one entry per requested conversion currency.</summary>
        [JsonPropertyName("exchange_reported_quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DerivativesReportedQuoteData> ExchangeReportedQuotes { get; set; } = new List<DerivativesReportedQuoteData>();

        /// <summary>CoinMarketCap-normalized quotes, one entry per requested conversion currency.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DerivativesMarketPairQuoteData> Quotes { get; set; } = new List<DerivativesMarketPairQuoteData>();
    }
}
