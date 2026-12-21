using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Dex.Token.MemeList
{
    /// <summary>Filters for one category of meme coins. Leave a property <c>null</c> to not filter by it.</summary>
    public class DexMemeFilter
    {
        /// <summary>Whether top holders collectively hold less than a certain threshold</summary>
        [JsonPropertyName("topHoldersLessThan")]
        public bool? TopHoldersLessThan { get; set; }

        /// <summary>Whether the developer has sold all of their tokens</summary>
        [JsonPropertyName("devSoldAll")]
        public bool? DevSoldAll { get; set; }

        /// <summary>dev still holding</summary>
        [JsonPropertyName("devStillHolding")]
        public bool? DevStillHolding { get; set; }

        /// <summary>Whether the token has social media presence</summary>
        [JsonPropertyName("social")]
        public bool? Social { get; set; }

        /// <summary>Minimum token age in minutes (≥0)</summary>
        [JsonPropertyName("minAge")]
        public int? MinAge { get; set; }

        /// <summary>Maximum token age in minutes (≥0)</summary>
        [JsonPropertyName("maxAge")]
        public int? MaxAge { get; set; }

        /// <summary>Minimum market cap in USD (≥0)</summary>
        [JsonPropertyName("minMarketCap")]
        public double? MinMarketCap { get; set; }

        /// <summary>Maximum market cap in USD (≥0)</summary>
        [JsonPropertyName("maxMarketCap")]
        public double? MaxMarketCap { get; set; }

        /// <summary>Minimum liquidity value in USD (≥0)</summary>
        [JsonPropertyName("minLiquidity")]
        public double? MinLiquidity { get; set; }

        /// <summary>Maximum liquidity value in USD (≥0)</summary>
        [JsonPropertyName("maxLiquidity")]
        public double? MaxLiquidity { get; set; }

        /// <summary>Minimum bonding curve value (≥0)</summary>
        [JsonPropertyName("minBondingCurve")]
        public double? MinBondingCurve { get; set; }

        /// <summary>Maximum bonding curve value (≥0)</summary>
        [JsonPropertyName("maxBondingCurve")]
        public double? MaxBondingCurve { get; set; }

        /// <summary>Minimum DEX holding amount (≥0)</summary>
        [JsonPropertyName("minDevHolding")]
        public double? MinDevHolding { get; set; }

        /// <summary>Maximum DEX holding amount (≥0)</summary>
        [JsonPropertyName("maxDevHolding")]
        public double? MaxDevHolding { get; set; }

        /// <summary>Minimum number of token holders (≥0)</summary>
        [JsonPropertyName("minHolders")]
        public int? MinHolders { get; set; }

        /// <summary>Maximum number of token holders (≥0)</summary>
        [JsonPropertyName("maxHolders")]
        public int? MaxHolders { get; set; }

        /// <summary>Minimum trading volume (≥0)</summary>
        [JsonPropertyName("minVolume")]
        public double? MinVolume { get; set; }

        /// <summary>Maximum trading volume (≥0)</summary>
        [JsonPropertyName("maxVolume")]
        public double? MaxVolume { get; set; }

        /// <summary>Minimum 24h transaction count (≥0)</summary>
        [JsonPropertyName("minTxns")]
        public long? MinTxns { get; set; }

        /// <summary>Maximum 24h transaction count (≥0)</summary>
        [JsonPropertyName("maxTxns")]
        public long? MaxTxns { get; set; }

        /// <summary>Minimum 24h buy transaction count (≥0)</summary>
        [JsonPropertyName("minBuys")]
        public long? MinBuys { get; set; }

        /// <summary>Maximum 24h buy transaction count (≥0)</summary>
        [JsonPropertyName("maxBuys")]
        public long? MaxBuys { get; set; }

        /// <summary>Minimum 24h sell transaction count (≥0)</summary>
        [JsonPropertyName("minSells")]
        public long? MinSells { get; set; }

        /// <summary>Maximum 24h sell transaction count (≥0)</summary>
        [JsonPropertyName("maxSells")]
        public long? MaxSells { get; set; }

        /// <summary>Minimum Top10Holding (≥0)</summary>
        [JsonPropertyName("minTop10Holding")]
        public double? MinTop10Holding { get; set; }

        /// <summary>Maximum Top10Holding (≥0)</summary>
        [JsonPropertyName("maxTop10Holding")]
        public double? MaxTop10Holding { get; set; }

        /// <summary>Minimum Snipers (≥0)</summary>
        [JsonPropertyName("minSnipers")]
        public double? MinSnipers { get; set; }

        /// <summary>Maximum Snipers (≥0)</summary>
        [JsonPropertyName("maxSnipers")]
        public double? MaxSnipers { get; set; }

        /// <summary>Minimum Insiders (≥0)</summary>
        [JsonPropertyName("minInsiders")]
        public double? MinInsiders { get; set; }

        /// <summary>Maximum Insiders (≥0)</summary>
        [JsonPropertyName("maxInsiders")]
        public double? MaxInsiders { get; set; }
    }
}
