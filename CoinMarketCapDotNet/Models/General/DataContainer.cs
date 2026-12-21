using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.General
{
    [JsonConverter(typeof(DataContainerConverterFactory))]
    public class DataContainer<T>
    {
        [JsonPropertyName("data")]
        public List<T> Data { get; set; } = new List<T>();
    }

    /// <summary>
    /// The sandbox wraps some lists twice (<c>"data":{"data":[...]}</c>), while the production API returns
    /// the documented <c>"data":[...]</c>. This converter reads both.
    /// </summary>
    internal sealed class DataContainerConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert) =>
            typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(DataContainer<>);

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
            (JsonConverter)Activator.CreateInstance(
                typeof(DataContainerConverter<>).MakeGenericType(typeToConvert.GetGenericArguments()[0]))!;
    }

    internal sealed class DataContainerConverter<T> : JsonConverter<DataContainer<T>>
    {
        public override DataContainer<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var list = document.RootElement;
            if (list.ValueKind == JsonValueKind.Object && !list.TryGetProperty("data", out list))
                return new DataContainer<T>();
            return new DataContainer<T> { Data = list.Deserialize<List<T>>(options) ?? new List<T>() };
        }

        public override void Write(Utf8JsonWriter writer, DataContainer<T> value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("data");
            JsonSerializer.Serialize(writer, value.Data, options);
            writer.WriteEndObject();
        }
    }
}
