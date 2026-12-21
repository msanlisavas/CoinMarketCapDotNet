using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>Liquidations of one cryptocurrency.</summary>
    public class CryptocurrencyLiquidationsData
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

        /// <summary>The coin's CoinMarketCap market-cap rank.</summary>
        [JsonPropertyName("cmc_rank")]
        public int? CmcRank { get; set; }

        /// <summary>One entry per requested convert currency.</summary>
        [JsonPropertyName("quotes")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<LiquidationQuoteData> Quotes { get; set; } = new List<LiquidationQuoteData>();
    }
}
