using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class TemporaryApiKeySerializationTests
{
    [Fact]
    public async Task TemporaryApiKey_Create_DefaultTtlAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.TemporaryApiKey.CreateNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var apiKey = await client.CreateTemporaryApiKeyAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, apiKey);
    }

    [Fact]
    public async Task TemporaryApiKey_Create_WithTtlAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.TemporaryApiKey.CreateWithTtlNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var apiKey = await client.CreateTemporaryApiKeyAsync(1800);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, apiKey);
    }
}
