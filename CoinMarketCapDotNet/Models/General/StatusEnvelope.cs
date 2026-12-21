using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.General
{
    /// <summary>Reads only the <c>status</c> block of a response and skips <c>data</c>, whatever its shape.</summary>
    internal sealed class StatusEnvelope
    {
        [JsonPropertyName("status")]
        public Status? Status { get; set; }
    }
}
