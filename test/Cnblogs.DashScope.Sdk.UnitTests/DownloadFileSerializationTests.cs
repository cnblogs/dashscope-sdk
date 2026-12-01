using System.Net;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;
using NSubstitute.Extensions;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class DownloadFileSerializationTests
{
    [Fact]
    public async Task DownloadFile_BatchOutputFile_ReadsTheContentEndpointAsync()
    {
        // Arrange
        var testCase = Snapshots.OpenAiCompatibleFile.GetFileContentCompatibleNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        await using var stream = await client.DownloadFileAsync("file-batch_output-c5f57bf1fbc749cdae9676ba");
        using var reader = new StreamReader(stream);
        var lines = (await reader.ReadToEndAsync()).Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Assert
        // the content endpoint answered, no detail was read and no link was followed
        Assert.Equal(2, lines.Length);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(false)
                   && r.RequestUri!.PathAndQuery == testCase.GetRequestPathAndQuery(false)),
            Arg.Any<CancellationToken>());
        _ = handler.Received(1).MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DownloadFile_OtherFile_ReadsTheDownloadLinkWithoutTheApiKeyAsync()
    {
        // Arrange
        // the content endpoint refuses the file, the detail carries its download link
        var refused = Snapshots.OpenAiCompatibleFile.GetFileContentCompatibleNotBatchOutputNoSse;
        var detail = Snapshots.File.GetFileNoSse;
        var fileContent = await File.ReadAllBytesAsync(Snapshots.File.TestFile.FullName);
        var (client, handler) = Sut.GetAuthenticatedTestClient();
        // the responses are awaited before the calls are configured, an await in between loses the call
        var refusedResponse = await refused.ToResponseMessageAsync(false);
        var detailResponse = await detail.ToResponseMessageAsync(false);
        handler.Configure()
            .MockSend(
                Arg.Is<HttpRequestMessage>(r => r.RequestUri!.AbsolutePath.EndsWith("/content")),
                Arg.Any<CancellationToken>())
            .Returns(refusedResponse);
        handler.Configure()
            .MockSend(
                Arg.Is<HttpRequestMessage>(r => r.RequestUri!.PathAndQuery == detail.GetRequestPathAndQuery(false)),
                Arg.Any<CancellationToken>())
            .Returns(detailResponse);
        handler.Configure()
            .MockSend(
                Arg.Is<HttpRequestMessage>(r => r.RequestUri!.Host.StartsWith("dashscope-file-mgr.oss-")),
                Arg.Any<CancellationToken>())
            .Returns(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(fileContent) });
        var fileId = detail.ResponseModel.Data.FileId;
        // the service writes the link with http, it answers over https as well
        var link = new UriBuilder(detail.ResponseModel.Data.Url) { Scheme = "https", Port = 443 }.Uri;

        // Act
        await using var stream = await client.DownloadFileAsync(fileId);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);

        // Assert
        Assert.Equal(fileContent, buffer.ToArray());
        _ = handler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(r => r.RequestUri!.PathAndQuery == $"/compatible-mode/v1/files/{fileId}/content"),
            Arg.Any<CancellationToken>());
        // the detail is read with the api key, the link is followed without it: the link belongs
        // to the file storage, not to DashScope
        _ = handler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.RequestUri!.PathAndQuery == detail.GetRequestPathAndQuery(false)
                   && r.Headers.Authorization != null
                   && r.Headers.Authorization.Parameter == "api-key"
                   && r.Headers.Contains("X-DashScope-WorkSpace")),
            Arg.Any<CancellationToken>());
        _ = handler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == HttpMethod.Get
                   && r.RequestUri == link
                   && r.Headers.Authorization == null
                   && r.Headers.Contains("X-DashScope-WorkSpace") == false),
            Arg.Any<CancellationToken>());
        _ = handler.Received(3).MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DownloadFile_DownloadLinkIsRefused_ThrowsAsync()
    {
        // Arrange
        var refused = Snapshots.OpenAiCompatibleFile.GetFileContentCompatibleNotBatchOutputNoSse;
        var detail = Snapshots.File.GetFileNoSse;
        var (client, handler) = Sut.GetAuthenticatedTestClient();
        var refusedResponse = await refused.ToResponseMessageAsync(false);
        var detailResponse = await detail.ToResponseMessageAsync(false);
        handler.Configure()
            .MockSend(
                Arg.Is<HttpRequestMessage>(r => r.RequestUri!.AbsolutePath.EndsWith("/content")),
                Arg.Any<CancellationToken>())
            .Returns(refusedResponse);
        handler.Configure()
            .MockSend(
                Arg.Is<HttpRequestMessage>(r => r.RequestUri!.PathAndQuery == detail.GetRequestPathAndQuery(false)),
                Arg.Any<CancellationToken>())
            .Returns(detailResponse);
        handler.Configure()
            .MockSend(
                Arg.Is<HttpRequestMessage>(r => r.RequestUri!.Host.StartsWith("dashscope-file-mgr.oss-")),
                Arg.Any<CancellationToken>())
            .Returns(new HttpResponseMessage(HttpStatusCode.Forbidden)
            {
                Content = new StringContent(
                    "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<Error>\n  <Code>AccessDenied</Code>\n"
                    + "  <Message>Request has expired</Message>\n</Error>")
            });
        var fileId = detail.ResponseModel.Data.FileId;

        // Act
        var act = () => client.DownloadFileAsync(fileId);

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(403, exception.Status);
        Assert.Contains("Request has expired", exception.Message);
    }

    [Fact]
    public async Task DownloadFile_UnknownFile_ThrowsAsync()
    {
        // Arrange
        var testCase = Snapshots.OpenAiCompatibleFile.GetFileContentCompatibleUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.DownloadFileAsync("file-fe-000000000000000000000000");

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, exception.Status);
        Assert.Equivalent(testCase.ResponseModel, exception.Error);
        // a 404 is not the refusal of the content endpoint, no detail was asked for
        _ = handler.Received(1).MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}
