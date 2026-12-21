using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>A cryptocurrency currently in the CMC AI coverage set, without answer bodies.</summary>
    public class CmcAiCoinCoverageData
    {
        /// <summary>CoinMarketCap cryptocurrency ID. Integer, not a string.</summary>
        [JsonPropertyName("crypto_id")]
        public int? CryptoId { get; set; }

        /// <summary>Cryptocurrency name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>Cryptocurrency symbol.</summary>
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        /// <summary>URL-friendly lowercase slug.</summary>
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        /// <summary>Coin Detail Page URL.</summary>
        [JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>Fixed-question keys that currently have content for this cryptocurrency. May be empty.</summary>
        [JsonPropertyName("available_question_keys")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<string> AvailableQuestionKeys { get; set; } = new List<string>();

        /// <summary>Insights currently available for this cryptocurrency, across all types.</summary>
        [JsonPropertyName("num_insights")]
        public int? NumInsights { get; set; }

        /// <summary>ISO 8601 UTC time of the most recent generation. <c>null</c> if nothing has been generated yet.</summary>
        [JsonPropertyName("last_generated_at")]
        public DateTime? LastGeneratedAt { get; set; }
    }
}
