using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.General
{
    /// <summary>Reads a number that may arrive as a JSON number, a numeric string, an empty string or <c>null</c>. The DEX API sends most numbers as strings.</summary>
    internal sealed class LenientDoubleConverter : JsonConverter<double?>
    {
        public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;
            if (reader.TokenType == JsonTokenType.Number) return reader.GetDouble();
            if (reader.TokenType != JsonTokenType.String) throw new JsonException($"Cannot convert {reader.TokenType} to a number.");

            var text = reader.GetString();
            if (string.IsNullOrWhiteSpace(text)) return null;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) return value;
            throw new JsonException($"Cannot convert '{text}' to a number.");
        }

        public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteNumberValue(value.Value);
            else writer.WriteNullValue();
        }
    }

    /// <summary>Integer counterpart of <see cref="LenientDoubleConverter"/>.</summary>
    internal sealed class LenientInt64Converter : JsonConverter<long?>
    {
        public override long? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;
            if (reader.TokenType == JsonTokenType.Number)
                return reader.TryGetInt64(out var number) ? number : checked((long)reader.GetDouble());
            if (reader.TokenType != JsonTokenType.String) throw new JsonException($"Cannot convert {reader.TokenType} to an integer.");

            var text = reader.GetString();
            if (string.IsNullOrWhiteSpace(text)) return null;
            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)) return value;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var real)) return checked((long)real);
            throw new JsonException($"Cannot convert '{text}' to an integer.");
        }

        public override void Write(Utf8JsonWriter writer, long? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteNumberValue(value.Value);
            else writer.WriteNullValue();
        }
    }
}
