using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.CmcAi
{
    /// <summary>A single CMC AI insight: a fixed question, a trending question, or a top-news headline, plus its generated answer and sources.</summary>
    public class CmcAiInsightData
    {
        /// <summary>Insight type. One of <c>fixed_question</c>, <c>trending_question</c>, <c>top_news</c>. Never empty.</summary>
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>Display text: the question for <c>fixed_question</c>, the headline for <c>trending_question</c> and <c>top_news</c>. Never empty.</summary>
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>24-character hex id for this generated answer. Changes on regeneration, so a caller can detect content that needs re-translation. For <c>trending_question</c> and <c>top_news</c> it is also the item id. Never empty.</summary>
        [JsonPropertyName("answer_id")]
        public string? AnswerId { get; set; }

        /// <summary>Stable semantic key for the question template. Set for <c>fixed_question</c>, <c>null</c> for <c>trending_question</c> and <c>top_news</c>. Market-level keys (on <c>/v5/cmc-ai/latest</c>): <c>altcoin_performance</c>, <c>trending_narratives</c>, <c>bullish_momentum</c>, <c>upcoming_events</c>, <c>market_sentiment</c>, <c>kol_discussion</c>. Coin-level keys (on <c>/v5/cmc-ai/coins/latest</c>): <c>price_up</c>, <c>price_down</c>, <c>future_price</c>, <c>sentiment</c>, <c>latest_news</c>, <c>overview</c>, <c>roadmap</c>, <c>codebase</c>. <c>price_up</c> and <c>price_down</c> are mutually exclusive.</summary>
        [JsonPropertyName("question_key")]
        public string? QuestionKey { get; set; }

        /// <summary>Two-section markdown answer, split from the stored blob using the same TLDR detection as the CoinMarketCap front end. No other edits are applied.</summary>
        [JsonPropertyName("answer")]
        public CmcAiAnswerData? Answer { get; set; }

        /// <summary>Source references, capped by <c>sources_limit</c>. May be empty.</summary>
        [JsonPropertyName("sources")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<CmcAiSourceData> Sources { get; set; } = new List<CmcAiSourceData>();

        /// <summary>True total sources for this insight, before <c>sources_limit</c> is applied.</summary>
        [JsonPropertyName("sources_count")]
        public int? SourcesCount { get; set; }

        /// <summary><c>true</c> if <c>sources[]</c> has fewer entries than <c>sources_count</c>.</summary>
        [JsonPropertyName("sources_truncated")]
        public bool? SourcesTruncated { get; set; }

        /// <summary>ISO 8601 UTC time the answer was generated. Never empty.</summary>
        [JsonPropertyName("generated_at")]
        public DateTime? GeneratedAt { get; set; }
    }
}
