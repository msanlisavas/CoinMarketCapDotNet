using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Derivatives
{
    /// <summary>One side of a derivative market pair.</summary>
    public class DerivativesMarketPairCurrencyData
    {
        /// <summary>CoinMarketCap ID for the base currency.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>CoinMarketCap canonical symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Symbol as listed on the exchange.</summary>
        [JsonPropertyName("exchange_symbol")]
        public string? ExchangeSymbol { get; set; }

        /// <summary>Currency type.</summary>
        [JsonPropertyName("currency_type")]
        public string? CurrencyType { get; set; }
    }
}
