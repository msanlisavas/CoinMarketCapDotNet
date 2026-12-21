using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CoinMarketCapDotNet.Api.General
{
    /// <summary>Builds an escaped query string and leaves out parameters that are not set.</summary>
    internal sealed class QueryStringBuilder
    {
        private readonly List<string> _parts = new List<string>();

        public QueryStringBuilder Add(string name, string? value)
        {
            // Commas separate list values and are valid in a query string, so keep them readable.
            if (!string.IsNullOrWhiteSpace(value))
                _parts.Add(name + "=" + Uri.EscapeDataString(value!).Replace("%2C", ","));
            return this;
        }

        public QueryStringBuilder Add(string name, bool? value) =>
            Add(name, value.HasValue ? (value.Value ? "true" : "false") : null);

        public QueryStringBuilder Add(string name, long? value) =>
            Add(name, value?.ToString(CultureInfo.InvariantCulture));

        public QueryStringBuilder Add(string name, double? value) =>
            Add(name, value?.ToString("R", CultureInfo.InvariantCulture));

        public QueryStringBuilder Add(string name, DateTime? value) =>
            Add(name, value.HasValue ? ToUtc(value.Value).ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture) : null);

        // The API works in UTC, so a DateTime without a kind is taken as UTC, not as local time.
        private static DateTime ToUtc(DateTime value) =>
            value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(value, DateTimeKind.Utc) : value.ToUniversalTime();

        public QueryStringBuilder Add(string name, IEnumerable<string>? values) =>
            Add(name, values is null ? null : string.Join(",", values));

        public string AppendTo(string endpoint) =>
            _parts.Count == 0 ? endpoint : endpoint + "?" + string.Join("&", _parts);

        public static void Require(string? value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"'{name}' must be provided.", name);
        }

        public static void Require<T>(IEnumerable<T>? values, string name)
        {
            if (values is null || !values.Any())
                throw new ArgumentException($"'{name}' must contain at least one item.", name);
        }

        public static void RequireOne(params (string Name, string? Value)[] identifiers)
        {
            if (identifiers.All(i => string.IsNullOrWhiteSpace(i.Value)))
                throw new ArgumentException($"One of {string.Join(", ", identifiers.Select(i => $"'{i.Name}'"))} must be provided.");
        }

        public static void RejectBoth(string? convert, string? convertId)
        {
            if (!string.IsNullOrWhiteSpace(convert) && !string.IsNullOrWhiteSpace(convertId))
                throw new ArgumentException("convert and convert_id cannot be used together.");
        }
    }
}
