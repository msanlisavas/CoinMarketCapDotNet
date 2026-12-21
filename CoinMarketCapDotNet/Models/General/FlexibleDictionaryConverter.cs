using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.General
{
    /// <summary>
    /// CoinMarketCap returns the <c>data</c> of one endpoint in several shapes, depending on the identifiers sent:
    /// a map of objects (<c>{"1":{...}}</c>, by ID), a map of arrays (<c>{"BTC":[{...}]}</c>, by symbol),
    /// the bare object when only one record is requested, or a plain array. This converter reads all of them
    /// into the one dictionary shape the models expose.
    /// </summary>
    internal sealed class FlexibleDictionaryConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert) =>
            typeToConvert.IsGenericType
            && typeToConvert.GetGenericTypeDefinition() == typeof(Dictionary<,>)
            && typeToConvert.GetGenericArguments()[0] == typeof(string);

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var valueType = typeToConvert.GetGenericArguments()[1];
            return (JsonConverter)Activator.CreateInstance(typeof(FlexibleDictionaryConverter<>).MakeGenericType(valueType))!;
        }
    }

    internal sealed class FlexibleDictionaryConverter<T> : JsonConverter<Dictionary<string, T>>
    {
        private static readonly bool ValueIsList =
            typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(List<>);

        private static readonly HashSet<string> RecordFields = new HashSet<string>(
            (ValueIsList ? typeof(T).GetGenericArguments()[0] : typeof(T))
                .GetProperties()
                .Select(p => p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? p.Name));

        public override Dictionary<string, T>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            var result = new Dictionary<string, T>();

            if (root.ValueKind == JsonValueKind.Array)
            {
                AddValue(result, "0", root, options);
                return result;
            }

            if (root.ValueKind != JsonValueKind.Object)
                throw new JsonException($"Expected an object or an array for 'data' but found {root.ValueKind}.");

            if (IsSingleRecord(root))
            {
                var key = root.TryGetProperty("id", out var id) ? id.ToString() : "0";
                AddValue(result, key, root, options);
                return result;
            }

            foreach (var property in root.EnumerateObject())
                AddValue(result, property.Name, property.Value, options);
            return result;
        }

        public override void Write(Utf8JsonWriter writer, Dictionary<string, T> value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, value, options);

        // A map of records only has objects and arrays as values, so any scalar field marks a record. A record whose
        // scalar fields are all null is recognized by its property names.
        private static bool IsSingleRecord(JsonElement element)
        {
            var isKnown = true;
            var count = 0;
            foreach (var property in element.EnumerateObject())
            {
                if (property.Value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
                    return true;
                isKnown &= RecordFields.Contains(property.Name);
                count++;
            }
            return isKnown && count > 0;
        }

        private static void AddValue(Dictionary<string, T> result, string key, JsonElement value, JsonSerializerOptions options)
        {
            if (value.ValueKind == JsonValueKind.Null) return;

            if (ValueIsList && value.ValueKind != JsonValueKind.Array)
            {
                // One record where the model has a list of them.
                Add(result, key, JsonSerializer.Deserialize<T>("[" + value.GetRawText() + "]", options));
            }
            else if (!ValueIsList && value.ValueKind == JsonValueKind.Array)
            {
                // Several records under one key (a symbol shared by several coins). The first keeps the key,
                // the others get "key:index", so that none is lost.
                var index = 0;
                foreach (var item in value.EnumerateArray())
                {
                    Add(result, index == 0 ? key : key + ":" + index.ToString(CultureInfo.InvariantCulture), item.Deserialize<T>(options));
                    index++;
                }
            }
            else
            {
                Add(result, key, value.Deserialize<T>(options));
            }
        }

        private static void Add(Dictionary<string, T> result, string key, T? value)
        {
            if (value is not null) result[key] = value;
        }
    }
}
