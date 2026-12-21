using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>Two-section markdown answer, split from the stored blob using the same TLDR detection as the CoinMarketCap front end. No other edits are applied.</summary>
    public class CmcAiAnswerData
    {
        /// <summary>TLDR section as markdown, returned as the model produced it.</summary>
        [JsonPropertyName("tldr")]
        public string? Tldr { get; set; }

        /// <summary>Everything after the TLDR (Deep Dive, Conclusion) as markdown, as the model produced it.</summary>
        [JsonPropertyName("body")]
        public string? Body { get; set; }
    }
}
