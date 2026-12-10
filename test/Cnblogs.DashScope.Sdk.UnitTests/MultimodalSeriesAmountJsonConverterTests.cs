using System.Text.Json;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class MultimodalSeriesAmountJsonConverterTests
{
    private static readonly JsonSerializerOptions SerializerOptions =
        new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    [Theory]
    [MemberData(nameof(Data))]
    public void MultimodalSeriesAmountJsonConverter_Serialize_Success(MultimodalSeriesAmount? seriesAmount, string json)
    {
        // Arrange
        var obj = new TestObj(seriesAmount);

        // Act
        var actual = JsonSerializer.Serialize(obj, SerializerOptions);

        // Assert
        Assert.Equal(json, actual);
    }

    [Theory]
    [MemberData(nameof(Data))]
    public void MultimodalSeriesAmountJsonConverter_Deserialize_Success(MultimodalSeriesAmount? seriesAmount, string json)
    {
        // Act
        var obj = JsonSerializer.Deserialize<TestObj>(json, SerializerOptions);

        // Assert
        Assert.Equivalent(new TestObj(seriesAmount), obj);
    }

    [Theory]
    [MemberData(nameof(InvalidJson))]
    public void MultimodalSeriesAmountJsonConverter_InvalidJson_Exception(string json)
    {
        // Act
        var act = () => JsonSerializer.Deserialize<TestObj>(json, SerializerOptions);

        // Assert
        Assert.Throws<JsonException>(act);
    }

    public record TestObj(MultimodalSeriesAmount? SeriesAmount);

    public static TheoryData<MultimodalSeriesAmount?, string> Data
        => new()
        {
            { new MultimodalSeriesAmount(4), @"{""series_amount"":4}" },
            { MultimodalSeriesAmount.Auto, @"{""series_amount"":""auto""}" },
            // a number in its string form is written back as the string it was read from
            { new MultimodalSeriesAmount("4"), @"{""series_amount"":""4""}" },
            { null, @"{""series_amount"":null}" }
        };

    public static TheoryData<string> InvalidJson
        => new()
        {
            @"{""series_amount"":{}}",
            @"{""series_amount"":[]}",
            @"{""series_amount"":true}",
            @"{""series_amount"":4.5}"
        };
}
