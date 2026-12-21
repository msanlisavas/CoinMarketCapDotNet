using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Common
{
    /// <summary>Trading statistics of a token over one interval.</summary>
    public class DexTokenStatisticsData
    {
        /// <summary>Stat type, e.g., '1h', '24h', '7d'</summary>
        [JsonPropertyName("tp")]
        public string? Interval { get; set; }

        /// <summary>Total volume (string formatted)</summary>
        [JsonPropertyName("vu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? VolumeUsd { get; set; }

        /// <summary>Total number of transactions</summary>
        [JsonPropertyName("txs")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? TransactionCount { get; set; }

        /// <summary>Number of buy transactions</summary>
        [JsonPropertyName("nb")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? BuyCount { get; set; }

        /// <summary>Number of sell transactions</summary>
        [JsonPropertyName("ns")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? SellCount { get; set; }

        /// <summary>Buy volume</summary>
        [JsonPropertyName("bvu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? BuyVolumeUsd { get; set; }

        /// <summary>Sell volume</summary>
        [JsonPropertyName("svu")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? SellVolumeUsd { get; set; }

        /// <summary>Number of unique buyers</summary>
        [JsonPropertyName("but")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? UniqueBuyers { get; set; }

        /// <summary>Number of unique sellers</summary>
        [JsonPropertyName("sut")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? UniqueSellers { get; set; }

        /// <summary>Price change rate (e.g. 5.23 means +5.23%)</summary>
        [JsonPropertyName("pc")]
        [JsonConverter(typeof(LenientDoubleConverter))]
        public double? PriceChange { get; set; }

        /// <summary>Number of unique traders</summary>
        [JsonPropertyName("ut")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? UniqueTraders { get; set; }
    }
}
