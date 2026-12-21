
using System;
using System.Globalization;
using Newtonsoft.Json;

namespace RealtimeRegister.Client
{
    /// <summary>
    /// Writes a model's <see cref="DateTime"/> in UTC with a <c>Z</c>, so a timestamp never
    /// goes out without its zone: a value of kind <c>Local</c> is converted from local time,
    /// one of kind <c>Unspecified</c> is taken as UTC (the rule the filter handles follow).
    /// The fraction keeps its digits, trailing zeros dropped: <c>2025-01-02T00:00:00Z</c>,
    /// <c>2025-01-02T00:00:00.5Z</c>.
    /// </summary>
    /// <remarks>
    /// Newtonsoft's default writes a <c>Local</c> value with the machine's offset and an
    /// <c>Unspecified</c> one with no zone at all, which the api refuses in a request body.
    /// Reading is left to the serializer: a response is read as before.
    /// </remarks>
    internal sealed class UtcDateTimeConverter : JsonConverter
    {
        /// <inheritdoc/>
        public override bool CanConvert(Type objectType) =>
            objectType == typeof(DateTime) || objectType == typeof(DateTime?);

        /// <inheritdoc/>
        public override bool CanRead => false;

        /// <inheritdoc/>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) =>
            throw new NotSupportedException("UtcDateTimeConverter only writes");

        /// <inheritdoc/>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime time)
            {
                writer.WriteValue(Format(time));
            }
            else
            {
                writer.WriteNull();
            }
        }

        /// <summary>The wire spelling of <paramref name="value"/>: UTC with a <c>Z</c>.</summary>
        public static string Format(DateTime value)
        {
            var utc = value.Kind switch
            {
                DateTimeKind.Local => value.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
                _ => value,
            };
            return utc.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFF'Z'", CultureInfo.InvariantCulture);
        }
    }
}
