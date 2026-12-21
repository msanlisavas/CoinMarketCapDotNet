using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Kline
{
    /// <summary>An OHLCV candle. The API sends it as the row <c>[open, high, low, close, volume, timestamp, traders]</c>.</summary>
    [JsonConverter(typeof(DexKlineCandleConverter))]
    public class DexKlineCandleData
    {
        public double? Open { get; set; }
        public double? High { get; set; }
        public double? Low { get; set; }
        public double? Close { get; set; }
        public double? Volume { get; set; }

        /// <summary>Start of the candle (UTC).</summary>
        public DateTime? Timestamp { get; set; }

        /// <summary>Number of unique traders.</summary>
        public long? TraderCount { get; set; }
    }

    internal sealed class DexKlineCandleConverter : JsonConverter<DexKlineCandleData>
    {
        public override DexKlineCandleData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var row = JsonRow.Read(ref reader);
            return new DexKlineCandleData
            {
                Open = row.Double(0),
                High = row.Double(1),
                Low = row.Double(2),
                Close = row.Double(3),
                Volume = row.Double(4),
                Timestamp = row.Date(5),
                TraderCount = (long?)row.Double(6),
            };
        }

        public override void Write(Utf8JsonWriter writer, DexKlineCandleData value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, new { value.Open, value.High, value.Low, value.Close, value.Volume, value.Timestamp, value.TraderCount }, options);
    }
}
