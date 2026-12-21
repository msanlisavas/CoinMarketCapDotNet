using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.Ohlcv.Historical
{
    /// <summary>
    /// A historical OHLCV candle of <c>/v5/cryptocurrency/ohlcv/historical</c>. The API sends it as the row
    /// <c>[open, high, low, close, volume, marketCap, openTime, highTime, lowTime, closeTime]</c>.
    /// </summary>
    [JsonConverter(typeof(OHLCVCandleConverter))]
    public class OHLCVCandleData
    {
        public double? Open { get; set; }
        public double? High { get; set; }
        public double? Low { get; set; }
        public double? Close { get; set; }

        /// <summary>Volume in the period for <c>1d</c>, <c>1w</c> and <c>1M</c>. For shorter intervals, the rolling 24-hour volume at the close.</summary>
        public double? Volume { get; set; }

        /// <summary>Market cap at the close of the period.</summary>
        public double? MarketCap { get; set; }

        public DateTime? OpenTime { get; set; }

        /// <summary>Time of the high price. <c>null</c> for <c>1m</c> candles.</summary>
        public DateTime? HighTime { get; set; }

        /// <summary>Time of the low price. <c>null</c> for <c>1m</c> candles.</summary>
        public DateTime? LowTime { get; set; }

        public DateTime? CloseTime { get; set; }
    }

    internal sealed class OHLCVCandleConverter : JsonConverter<OHLCVCandleData>
    {
        public override OHLCVCandleData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var row = JsonRow.Read(ref reader);
            return new OHLCVCandleData
            {
                Open = row.Double(0),
                High = row.Double(1),
                Low = row.Double(2),
                Close = row.Double(3),
                Volume = row.Double(4),
                MarketCap = row.Double(5),
                OpenTime = row.Date(6),
                HighTime = row.Date(7),
                LowTime = row.Date(8),
                CloseTime = row.Date(9),
            };
        }

        public override void Write(Utf8JsonWriter writer, OHLCVCandleData value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, new { value.Open, value.High, value.Low, value.Close, value.Volume, value.MarketCap, value.OpenTime, value.HighTime, value.LowTime, value.CloseTime }, options);
    }
}
