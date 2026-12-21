using System;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Pairs
{
    /// <summary>Quote of a DEX trading pair in one convert currency.</summary>
    public class DexPairQuoteEntry
    {
        /// <summary>Price in the specified currency for this spot pair.</summary>
        [JsonPropertyName("price")]
        public double? Price { get; set; }

        /// <summary>Total liquidity available currently in the specified currency. This field will return null if not available.</summary>
        [JsonPropertyName("liquidity")]
        public double? Liquidity { get; set; }

        /// <summary>id of specified currency.</summary>
        [JsonPropertyName("convert_id")]
        public string? ConvertId { get; set; }

        /// <summary>Price of the base asset in quote asset for this spot pair.</summary>
        [JsonPropertyName("price_by_quote_asset")]
        public double? PriceByQuoteAsset { get; set; }

        /// <summary>Timestamp (ISO 8601) of when the conversion currency's current value was referenced for this conversion.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

        /// <summary>Reported 24 hour volume in the specified spot pair in the specified currency.</summary>
        [JsonPropertyName("volume_24h")]
        public double? Volume24h { get; set; }

        /// <summary>1 hour price change percentage in the specified spot pair in the specified currency.</summary>
        [JsonPropertyName("percent_change_price_1h")]
        public double? PercentChangePrice1h { get; set; }

        /// <summary>24 hour price change percentage in the specified spot pair in the specified currency.</summary>
        [JsonPropertyName("percent_change_price_24h")]
        public double? PercentChangePrice24h { get; set; }

        /// <summary>Fully Diluted Value = (Total Supply - Burned Supply) * Price. Returned in the specified currency.</summary>
        [JsonPropertyName("fully_diluted_value")]
        public double? FullyDilutedValue { get; set; }

        /// <summary>24 hours buy volume of the asset</summary>
        [JsonPropertyName("24h_buy_volume")]
        public double? BuyVolume24h { get; set; }

        /// <summary>24 hours sell volume of the asset</summary>
        [JsonPropertyName("24h_sell_volume")]
        public double? SellVolume24h { get; set; }
    }
}
