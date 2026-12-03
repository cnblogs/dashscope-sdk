using System.Net;
using System.Net.Http.Headers;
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
        // the link is read like any signed url, so the stream tells the media type the storage named
        Assert.IsType<DashScopeDownloadStream>(stream);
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

    [Fact]
    public async Task DownloadFromUrl_SignedUrl_ReadsWithoutTheApiKeyAsync()
    {
        // Arrange
        // the url of a generated image: signed, it belongs to the storage of the result, not to DashScope
        const string url = "https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/xxx.png?Expires=1796316562&OSSAccessKeyId=key&Signature=abc%3D";
        var image = new byte[] { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3 };
        var (client, handler) = Sut.GetAuthenticatedTestClient();
        handler.Configure()
            .MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(image) });

        // Act
        await using var stream = await client.DownloadFromUrlAsync(url);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);

        // Assert
        Assert.Equal(image, buffer.ToArray());
        // the client is authenticated, the url is signed: the download carries neither the api key nor the workspace
        _ = handler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == HttpMethod.Get
                   && r.RequestUri == new Uri(url)
                   && r.Headers.Authorization == null
                   && r.Headers.Contains("X-DashScope-WorkSpace") == false),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("image/png", "image/png")]
    [InlineData("text/plain; charset=utf-8", "text/plain")]
    [InlineData(null, null)]
    public async Task DownloadFromUrl_ReportsTheMediaTypeTheResponseNamedAsync(string? contentType, string? mediaType)
    {
        // Arrange
        const string url = "https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/xxx.png?Expires=1&Signature=abc";
        var (client, handler) = Sut.GetTestClient();
        var image = new ByteArrayContent(new byte[] { 0x89, 0x50, 0x4E, 0x47 });
        image.Headers.ContentType = contentType is null ? null : MediaTypeHeaderValue.Parse(contentType);
        handler.Configure()
            .MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(new HttpResponseMessage(HttpStatusCode.OK) { Content = image });

        // Act
        await using var stream = await client.DownloadFromUrlAsync(url);
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);

        // Assert
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, buffer.ToArray());
        // the media type of the Content-Type header without its parameters, null when the response named none
        Assert.Equal(mediaType, stream.MediaType);
    }

    [Theory]
    [InlineData(
        "http://dashscope-result-sh.oss-cn-shanghai.aliyuncs.com/1d/4/image.png",
        "https://dashscope-result-sh.oss-cn-shanghai.aliyuncs.com/1d/4/image.png")]
    [InlineData(
        "http://dashscope-file-mgr.oss-cn-beijing.aliyuncs.com:80/a/b.jsonl?Signature=x",
        "https://dashscope-file-mgr.oss-cn-beijing.aliyuncs.com/a/b.jsonl?Signature=x")]
    [InlineData(
        "https://p4-fdl.klingai.com/ksc2/image.png?cacheKey=x",
        "https://p4-fdl.klingai.com/ksc2/image.png?cacheKey=x")]
    public async Task DownloadFromUrl_HttpLink_IsRequestedOverHttpsAsync(string url, string requested)
    {
        // Arrange
        var (client, handler) = Sut.GetTestClient();
        handler.Configure()
            .MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("content") });

        // Act
        await using var stream = await client.DownloadFromUrlAsync(url);
        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();

        // Assert
        Assert.Equal("content", content);
        // the service writes some links with http, they answer over https: port 80 becomes 443, any other port stays
        _ = handler.Received(1).MockSend(
            Arg.Is<HttpRequestMessage>(r => r.RequestUri == new Uri(requested)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DownloadFromUrl_Refused_ThrowsAsync()
    {
        // Arrange
        const string url = "https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/xxx.png?Expires=1&Signature=abc";
        var (client, handler) = Sut.GetTestClient();
        handler.Configure()
            .MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(new HttpResponseMessage(HttpStatusCode.Forbidden)
            {
                Content = new StringContent(
                    "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<Error>\n  <Code>AccessDenied</Code>\n"
                    + "  <Message>Request has expired</Message>\n</Error>")
            });

        // Act
        var act = () => client.DownloadFromUrlAsync(url);

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(403, exception.Status);
        // the signature is left out of the reported url
        Assert.Equal("https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/xxx.png", exception.ApiUrl);
        Assert.Contains("Request has expired", exception.Message);
    }

    [Fact]
    public async Task DownloadFromUrl_NoResponse_ThrowsAsync()
    {
        // Arrange
        var (client, handler) = Sut.GetTestClient();
        handler.Configure()
            .MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>())
            .Returns(_ => throw new HttpRequestException("No such host is known."));

        // Act
        var act = () => client.DownloadFromUrlAsync("https://dashscope-result-bj.oss-cn-beijing.aliyuncs.com/xxx.png");

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(0, exception.Status);
        Assert.Contains("No such host is known.", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task DownloadFromUrl_EmptyUrl_ThrowsAsync(string? url)
    {
        // Arrange
        var (client, handler) = Sut.GetTestClient();

        // Act
        var act = () => client.DownloadFromUrlAsync(url!);

        // Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(act);
        _ = handler.DidNotReceive().MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("/api/v1/files")]
    [InlineData("example.com/a.png")]
    [InlineData("ftp://example.com/a.png")]
    [InlineData("--nologo")]
    public async Task DownloadFromUrl_UrlThatIsNoHttpLink_ThrowsAsync(string url)
    {
        // Arrange
        var (client, handler) = Sut.GetTestClient();

        // Act
        var act = () => client.DownloadFromUrlAsync(url);

        // Assert
        // an UriBuilder would take the last one for a host name
        await Assert.ThrowsAsync<UriFormatException>(act);
        _ = handler.DidNotReceive().MockSend(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}
