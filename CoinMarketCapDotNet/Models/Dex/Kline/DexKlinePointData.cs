using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Kline
{
    /// <summary>A price point. The API sends it as the row <c>[price, volume, timestamp]</c>.</summary>
    [JsonConverter(typeof(DexKlinePointConverter))]
    public class DexKlinePointData
    {
        public double? Price { get; set; }
        public double? Volume { get; set; }

        /// <summary>Time of the point (UTC).</summary>
        public DateTime? Timestamp { get; set; }
    }

    internal sealed class DexKlinePointConverter : JsonConverter<DexKlinePointData>
    {
        public override DexKlinePointData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var row = JsonRow.Read(ref reader);
            return new DexKlinePointData { Price = row.Double(0), Volume = row.Double(1), Timestamp = row.Date(2) };
        }

        public override void Write(Utf8JsonWriter writer, DexKlinePointData value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, new { value.Price, value.Volume, value.Timestamp }, options);
    }
}
