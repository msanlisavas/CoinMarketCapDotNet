using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;

namespace CoinMarketCapDotNet.Models.GlobalMetrics.Latest
{
    public class GlobalMetricsLatestData
    {
        [JsonPropertyName("btc_dominance")]
        public double? BitcoinDominance { get; set; }

        [JsonPropertyName("eth_dominance")]
        public double? EthereumDominance { get; set; }

        [JsonPropertyName("active_cryptocurrencies")]
        public int? ActiveCryptocurrencies { get; set; }

        [JsonPropertyName("total_cryptocurrencies")]
        public int? TotalCryptocurrencies { get; set; }

        [JsonPropertyName("active_market_pairs")]
        public int? ActiveMarketPairs { get; set; }

        [JsonPropertyName("active_exchanges")]
        public int? ActiveExchanges { get; set; }

        [JsonPropertyName("total_exchanges")]
        public int? TotalExchanges { get; set; }

        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }
        [JsonPropertyName("quote")]
        public Dictionary<string, GlobalMetricsLatestQuoteData>? Quote { get; set; }

        [JsonPropertyName("defi_volume_24h")]
        public double? DefiVolume24h { get; set; }

        [JsonPropertyName("defi_volume_24h_reported")]
        public double? DefiVolume24hReported { get; set; }

        [JsonPropertyName("defi_market_cap")]
        public double? DefiMarketCap { get; set; }

        [JsonPropertyName("defi_24h_percentage_change")]
        public double? Defi24hPercentageChange { get; set; }

        [JsonPropertyName("stablecoin_volume_24h")]
        public double? StablecoinVolume24h { get; set; }

        [JsonPropertyName("stablecoin_volume_24h_reported")]
        public double? StablecoinVolume24hReported { get; set; }

        [JsonPropertyName("stablecoin_market_cap")]
        public double? StablecoinMarketCap { get; set; }

        [JsonPropertyName("stablecoin_24h_percentage_change")]
        public double? Stablecoin24hPercentageChange { get; set; }

        [JsonPropertyName("derivatives_volume_24h")]
        public double? DerivativesVolume24h { get; set; }

        [JsonPropertyName("derivatives_volume_24h_reported")]
        public double? DerivativesVolume24hReported { get; set; }

        [JsonPropertyName("derivatives_24h_percentage_change")]
        public double? Derivatives24hPercentageChange { get; set; }

        [JsonPropertyName("btc_dominance_yesterday")]
        public double? BitcoinDominanceYesterday { get; set; }

        [JsonPropertyName("btc_dominance_24h_percentage_change")]
        public double? BitcoinDominance24hPercentageChange { get; set; }

        [JsonPropertyName("eth_dominance_yesterday")]
        public double? EthereumDominanceYesterday { get; set; }

        [JsonPropertyName("eth_dominance_24h_percentage_change")]
        public double? EthereumDominance24hPercentageChange { get; set; }

        [JsonPropertyName("total_crypto_dex_currencies")]
        public int? TotalCryptoDexCurrencies { get; set; }

        [JsonPropertyName("today_incremental_crypto_number")]
        public int? TodayIncrementalCryptoNumber { get; set; }

        [JsonPropertyName("past_24h_incremental_crypto_number")]
        public int? Past24hIncrementalCryptoNumber { get; set; }

        [JsonPropertyName("past_7d_incremental_crypto_number")]
        public int? Past7dIncrementalCryptoNumber { get; set; }

        [JsonPropertyName("past_30d_incremental_crypto_number")]
        public int? Past30dIncrementalCryptoNumber { get; set; }

        [JsonPropertyName("today_change_percent")]
        public double? TodayChangePercent { get; set; }

        [JsonPropertyName("tracked_yearly_number")]
        public TrackedYearlyNumberData? TrackedYearlyNumber { get; set; }
    }
}
