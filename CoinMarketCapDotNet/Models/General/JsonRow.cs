using System;
using System.Globalization;
using System.Text.Json;

namespace CoinMarketCapDotNet.Models.General
{
    /// <summary>Reads the compact rows (<c>[open, high, low, ...]</c>) that chart endpoints return, by position.</summary>
    internal readonly struct JsonRow
    {
        private readonly JsonElement _row;

        private JsonRow(JsonElement row) => _row = row;

        public static JsonRow Read(ref Utf8JsonReader reader)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException($"Expected an array but found {reader.TokenType}.");
            return new JsonRow(JsonElement.ParseValue(ref reader));
        }

        public double? Double(int index)
        {
            if (!TryGet(index, out var value)) return null;
            return value.ValueKind == JsonValueKind.Number
                ? value.GetDouble()
                : double.Parse(value.GetString()!, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        public DateTime? Date(int index)
        {
            if (!TryGet(index, out var value)) return null;
            return value.ValueKind == JsonValueKind.Number
                ? UnixTimestampDateTimeConverter.FromUnix(value.GetInt64())
                : value.GetDateTime();
        }

        private bool TryGet(int index, out JsonElement value)
        {
            value = default;
            if (index >= _row.GetArrayLength()) return false;
            value = _row[index];
            return value.ValueKind != JsonValueKind.Null;
        }
    }
}
