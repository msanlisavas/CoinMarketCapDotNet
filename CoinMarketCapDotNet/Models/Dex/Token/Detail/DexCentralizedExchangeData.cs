using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Token.Detail
{
    /// <summary>A centralized exchange that lists a token.</summary>
    public class DexCentralizedExchangeData
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        [JsonPropertyName("n")]
        public string? Name { get; set; }

        [JsonPropertyName("lg")]
        public string? LogoUrl { get; set; }

        [JsonPropertyName("wst")]
        public string? Website { get; set; }

        [JsonPropertyName("cat")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<string> Categories { get; set; } = new List<string>();
    }
}
