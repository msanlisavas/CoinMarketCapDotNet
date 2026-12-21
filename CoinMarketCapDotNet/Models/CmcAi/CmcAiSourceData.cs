using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>A canonical source URL for an insight. The only field on a source object.</summary>
    public class CmcAiSourceData
    {
        /// <summary>Canonical full source URL. Tracking params are stripped; <c>twitter.com</c> is normalised to <c>x.com</c>.</summary>
        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
