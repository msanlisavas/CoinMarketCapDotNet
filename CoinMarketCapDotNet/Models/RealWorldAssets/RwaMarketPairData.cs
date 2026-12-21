using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>A market pair of an RWA asset.</summary>
    public class RwaMarketPairData
    {
        /// <summary>Exchange listing the pair.</summary>
        [JsonPropertyName("exchange")]
        public RwaExchangeData? Exchange { get; set; }

        /// <summary>CoinMarketCap market (pair) ID.</summary>
        [JsonPropertyName("market_id")]
        public long? MarketId { get; set; }

        /// <summary>Pair label, e.g. <c>NVDAX/USDT</c>.</summary>
        [JsonPropertyName("market_pair")]
        public string? MarketPair { get; set; }

        /// <summary>Market category. One of <c>spot</c>, <c>derivatives</c>, <c>otc</c>, <c>perpetual</c>.</summary>
        [JsonPropertyName("category")]
        public string? Category { get; set; }

        /// <summary>Fee type. One of <c>percentage</c>, <c>no-fees</c>, <c>transactional-mining</c>, <c>unknown</c>.</summary>
        [JsonPropertyName("fee_type")]
        public string? FeeType { get; set; }

        /// <summary>Base side of the pair (the RWA token).</summary>
        [JsonPropertyName("market_pair_base")]
        public RwaMarketPairCurrencyData? MarketPairBase { get; set; }

        /// <summary>Quote side of the pair.</summary>
        [JsonPropertyName("market_pair_quote")]
        public RwaMarketPairCurrencyData? MarketPairQuote { get; set; }

        /// <summary>Price and volume as reported directly by the exchange, in the pair's quote currency.</summary>
        [JsonPropertyName("exchange_reported_quotes")]
        public RwaReportedQuoteData? ExchangeReportedQuotes { get; set; }

        /// <summary>Converted price/volume; one object per <c>convert</c>/<c>convert_id</c> currency.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<RwaMarketPairQuoteData> Quotes { get; set; } = new List<RwaMarketPairQuoteData>();
    }
}
