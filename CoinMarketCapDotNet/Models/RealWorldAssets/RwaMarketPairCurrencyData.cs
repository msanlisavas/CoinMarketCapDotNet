using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.RealWorldAssets
{
    /// <summary>One side of an RWA market pair.</summary>
    public class RwaMarketPairCurrencyData
    {
        /// <summary>Underlying token's CoinMarketCap cryptocurrency ID.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>Symbol as the exchange labels it.</summary>
        [JsonPropertyName("exchange_symbol")]
        public string? ExchangeSymbol { get; set; }

        /// <summary>Currency type. One of <c>cryptocurrency</c>, <c>fiat</c>.</summary>
        [JsonPropertyName("currency_type")]
        public string? CurrencyType { get; set; }
    }
}
