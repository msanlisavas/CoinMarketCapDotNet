using System.Text.Json.Serialization;
using System;

namespace CoinMarketCapDotNet.Models.GlobalMetrics.Latest
{
    public class GlobalMetricsLatestQuoteData
    {
        [JsonPropertyName("total_market_cap")]
        public double? TotalMarketCap { get; set; }

        [JsonPropertyName("total_volume_24h")]
        public double? TotalVolume24h { get; set; }

        [JsonPropertyName("total_volume_24h_reported")]
        public double? TotalVolume24hReported { get; set; }

        [JsonPropertyName("altcoin_volume_24h")]
        public double? AltcoinVolume24h { get; set; }

        [JsonPropertyName("altcoin_volume_24h_reported")]
        public double? AltcoinVolume24hReported { get; set; }

        [JsonPropertyName("altcoin_market_cap")]
        public double? AltcoinMarketCap { get; set; }

        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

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

        [JsonPropertyName("total_market_cap_yesterday")]
        public double? TotalMarketCapYesterday { get; set; }

        [JsonPropertyName("total_volume_24h_yesterday")]
        public double? TotalVolume24hYesterday { get; set; }

        [JsonPropertyName("total_market_cap_yesterday_percentage_change")]
        public double? TotalMarketCapYesterdayPercentageChange { get; set; }

        [JsonPropertyName("total_volume_24h_yesterday_percentage_change")]
        public double? TotalVolume24hYesterdayPercentageChange { get; set; }
    }
}
