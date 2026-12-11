using System.Text.Json;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class DashScopeResponseFormatJsonConverterTests
{
    private static readonly JsonSerializerOptions SerializerOptions =
        new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    [Theory]
    [MemberData(nameof(Data))]
    public void DashScopeResponseFormatJsonConverter_Serialize_Success(DashScopeResponseFormat? responseFormat, string json)
    {
        // Arrange
        var obj = new TestObj(responseFormat);

        // Act
        var actual = JsonSerializer.Serialize(obj, SerializerOptions);

        // Assert
        Assert.Equal(json, actual);
    }

    [Theory]
    [MemberData(nameof(Jsons))]
    public void DashScopeResponseFormatJsonConverter_Deserialize_RoundTripsToJson_Success(string json)
    {
        // Act
        var obj = JsonSerializer.Deserialize<TestObj>(json, SerializerOptions);
        var actual = JsonSerializer.Serialize(obj, SerializerOptions);

        // Assert
        Assert.Equal(json, actual);
    }

    [Fact]
    public void DashScopeResponseFormatJsonConverter_StringForm_ReadsBackTheSharedInstances()
    {
        // Act
        var url = JsonSerializer.Deserialize<TestObj>(@"{""response_format"":""url""}", SerializerOptions);
        var b64Json = JsonSerializer.Deserialize<TestObj>(@"{""response_format"":""b64_json""}", SerializerOptions);

        // Assert
        Assert.Same(DashScopeResponseFormat.Url, url!.ResponseFormat);
        Assert.Same(DashScopeResponseFormat.B64Json, b64Json!.ResponseFormat);
    }

    [Fact]
    public void DashScopeResponseFormatJsonConverter_JsonSchemaObject_ReadsTheSchema_Success()
    {
        // Act
        var obj = JsonSerializer.Deserialize<TestObj>(
            @"{""response_format"":{""type"":""json_schema"",""json_schema"":{""name"":""answer"",""schema"":{""type"":""string""},""strict"":true}}}",
            SerializerOptions);

        // Assert
        var schema = obj!.ResponseFormat!.Schema;
        Assert.Equal("answer", schema!.Name);
        Assert.True(schema.Strict);
        Assert.Equal(@"{""type"":""string""}", JsonSerializer.Serialize(schema.Schema, SerializerOptions));
    }

    [Theory]
    [MemberData(nameof(InvalidJson))]
    public void DashScopeResponseFormatJsonConverter_InvalidJson_Exception(string json)
    {
        // Act
        var act = () => JsonSerializer.Deserialize<TestObj>(json, SerializerOptions);

        // Assert
        Assert.Throws<JsonException>(act);
    }

    private record TestObj(DashScopeResponseFormat? ResponseFormat);

    public static TheoryData<DashScopeResponseFormat?, string> Data
        => new()
        {
            // the shared instances opt into the string form of the qwen-image sync calls
            { DashScopeResponseFormat.Url, @"{""response_format"":""url""}" },
            { DashScopeResponseFormat.B64Json, @"{""response_format"":""b64_json""}" },
            // structured output and caller-created instances keep the object form
            { DashScopeResponseFormat.Text, @"{""response_format"":{""type"":""text""}}" },
            { DashScopeResponseFormat.JsonObject, @"{""response_format"":{""type"":""json_object""}}" },
            { new DashScopeResponseFormat("url"), @"{""response_format"":{""type"":""url""}}" },
            {
                DashScopeResponseFormat.JsonSchema(
                    new DashScopeJsonSchema("answer", JsonDocument.Parse(@"{""type"":""string""}").RootElement.Clone(), true)),
                @"{""response_format"":{""type"":""json_schema"",""json_schema"":{""name"":""answer"",""schema"":{""type"":""string""},""strict"":true}}}"
            },
            { null, @"{""response_format"":null}" }
        };

    public static TheoryData<string> Jsons
        => new(Data.Select(x => (string)x[1]));

    public static TheoryData<string> InvalidJson
        => new()
        {
            @"{""response_format"":{}}",
            @"{""response_format"":{""json_schema"":{}}}",
            @"{""response_format"":{""type"":1}}",
            @"{""response_format"":[]}",
            @"{""response_format"":true}",
            @"{""response_format"":4.5}"
        };
}
