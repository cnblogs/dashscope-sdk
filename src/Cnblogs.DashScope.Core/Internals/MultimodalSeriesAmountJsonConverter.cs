using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// JSON converter for <see cref="MultimodalSeriesAmount"/>, a number or a string on the wire.
/// </summary>
internal class MultimodalSeriesAmountJsonConverter : JsonConverter<MultimodalSeriesAmount>
{
    /// <inheritdoc />
    public override MultimodalSeriesAmount? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Number when reader.TryGetInt32(out var amount) => new MultimodalSeriesAmount(amount),
            JsonTokenType.String => new MultimodalSeriesAmount(reader.GetString()!),
            JsonTokenType.Null => null,
            _ => throw new JsonException("Invalid token for MultimodalSeriesAmount, valid type is int or string")
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, MultimodalSeriesAmount value, JsonSerializerOptions options)
    {
        if (value.Amount.HasValue)
        {
            writer.WriteNumberValue(value.Amount.Value);
            return;
        }

        if (value.Value != null)
        {
            writer.WriteStringValue(value.Value);
            return;
        }

        throw new JsonException($"Invalid {nameof(MultimodalSeriesAmount)} value, must be an int or a string");
    }
}
