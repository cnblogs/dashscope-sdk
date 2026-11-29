using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core.Internals;

internal class DashScopeDateTimeConvertor : JsonConverter<DateTime>
{
    // the space separated form of the task APIs, and the ISO form of the checkpoint and deployment APIs
    private static readonly string[] DateTimeFormats =
    {
        "yyyy-MM-dd HH:mm:ss.fff", "yyyy-MM-dd HH:mm:ss.FFF", "yyyy-MM-ddTHH:mm:ss.fff", "yyyy-MM-ddTHH:mm:ss.FFF"
    };

    /// <inheritdoc />
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var date = reader.GetString();
        foreach (var format in DateTimeFormats)
        {
            if (DateTime.TryParseExact(
                    date,
                    format,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var value))
            {
                return value;
            }
        }

        // a time zone offset is dropped instead of being converted, the wall clock time is kept
        return DateTimeOffset.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out var offsetTime)
            ? offsetTime.DateTime
            : throw new JsonException($"Failed to parse task date, value: {date}");
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(DateTimeFormats[0]));
    }
}
