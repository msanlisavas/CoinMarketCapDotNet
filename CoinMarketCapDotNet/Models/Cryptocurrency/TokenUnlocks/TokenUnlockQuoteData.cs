using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>Token unlock values in one convert currency.</summary>
    public class TokenUnlockQuoteData
    {
        /// <summary>CoinMarketCap ID of the convert currency (e.g. <c>2781</c> for USD).</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Symbol of the convert currency (e.g. <c>USD</c>).</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>The coin's latest price in the convert currency.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>Unlocked market cap (UMC): <c>price</c> × <c>unlocked_amount</c>.</summary>
        [JsonPropertyName("unlocked_market_cap")]
        public double? UnlockedMarketCap { get; set; }

        /// <summary>Value of the next unlock: <c>price</c> × <c>next_unlock.amount</c>. <c>null</c> when <c>next_unlock</c> is <c>null</c>.</summary>
        [JsonPropertyName("next_unlock_value")]
        public double? NextUnlockValue { get; set; }

        /// <summary>Time of the price used.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
    }
}
