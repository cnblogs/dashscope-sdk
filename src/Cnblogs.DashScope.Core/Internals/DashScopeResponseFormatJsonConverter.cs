using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core.Internals;

/// <summary>
/// JSON converter for <see cref="DashScopeResponseFormat"/>, an object on the wire for structured
/// output, or a string for the response_format of the qwen-image sync calls.
/// </summary>
internal class DashScopeResponseFormatJsonConverter : JsonConverter<DashScopeResponseFormat>
{
    /// <inheritdoc />
    public override DashScopeResponseFormat? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var format = reader.GetString()!;
            return format switch
            {
                "url" => DashScopeResponseFormat.Url,
                "b64_json" => DashScopeResponseFormat.B64Json,
                _ => new DashScopeResponseFormat(format)
            };
        }

        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.StartObject)
        {
            var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
            if (element.TryGetProperty("type", out var type) == false
                || type.ValueKind != JsonValueKind.String)
            {
                throw new JsonException("Invalid DashScopeResponseFormat object, the type must be a string");
            }

            DashScopeJsonSchema? schema = null;
            if (element.TryGetProperty("json_schema", out var jsonSchema)
                && jsonSchema.ValueKind != JsonValueKind.Null)
            {
                schema = jsonSchema.Deserialize<DashScopeJsonSchema>(options);
            }

            return new DashScopeResponseFormat(type.GetString()!, schema);
        }

        throw new JsonException("Invalid token for DashScopeResponseFormat, valid type is string or object");
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, DashScopeResponseFormat value, JsonSerializerOptions options)
    {
        // the string form is reserved for the response_format of the qwen-image sync calls, only
        // the shared static instances opt into it; every other value keeps the object form
        if (ReferenceEquals(value, DashScopeResponseFormat.Url))
        {
            writer.WriteStringValue("url");
            return;
        }

        if (ReferenceEquals(value, DashScopeResponseFormat.B64Json))
        {
            writer.WriteStringValue("b64_json");
            return;
        }

        writer.WriteStartObject();
        writer.WriteString("type", value.Type);
        if (value.Schema != null)
        {
            writer.WritePropertyName("json_schema");
            JsonSerializer.Serialize(writer, value.Schema, options);
        }

        writer.WriteEndObject();
    }
}
