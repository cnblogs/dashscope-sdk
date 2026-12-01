using System.Text;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using Microsoft.Extensions.AI;
using NSubstitute;
using NSubstitute.Extensions;

namespace Cnblogs.DashScope.AI.UnitTests;

public class HostedFileClientTests
{
    private static readonly byte[] Content = Encoding.UTF8.GetBytes("This is the content of the file.");

    [Fact]
    public async Task HostedFileClient_Upload_ReturnsUploadedFileAndLeavesStreamOpenAsync()
    {
        // Arrange
        var file = Snapshots.OpenAiCompatibleFile.UploadFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleUploadFileAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        var client = dashScopeClient.AsHostedFileClient();
        var stream = new MemoryStream(Content);

        // Act
        var hostedFile = await client.UploadAsync(stream, "text/plain", file.Filename);

        // Assert
        _ = dashScopeClient.Received(1).OpenAiCompatibleUploadFileAsync(stream, file.Filename, "file-extract", Arg.Any<CancellationToken>());
        Assert.Equal(file.Id.Value, hostedFile.FileId);
        Assert.Equal(file.Filename, hostedFile.Name);
        Assert.Equal(file.Bytes, hostedFile.SizeInBytes);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(file.CreatedAt), hostedFile.CreatedAt);
        Assert.Equal("file-extract", hostedFile.Purpose);
        Assert.Equal("text/plain", hostedFile.MediaType);
        Assert.Same(file, hostedFile.RawRepresentation);
        Assert.True(stream.CanRead);
    }

    [Fact]
    public async Task HostedFileClient_UploadWithPurpose_PassesPurposeAsync()
    {
        // Arrange
        var file = Snapshots.OpenAiCompatibleFile.UploadFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleUploadFileAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        await client.UploadAsync(new MemoryStream(Content), options: new HostedFileClientOptions { Purpose = "batch" });

        // Assert
        _ = dashScopeClient.Received(1).OpenAiCompatibleUploadFileAsync(
            Arg.Any<Stream>(),
            Arg.Any<string>(),
            "batch",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HostedFileClient_UploadFileStream_UsesItsNameAsync()
    {
        // Arrange
        var file = Snapshots.OpenAiCompatibleFile.UploadFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleUploadFileAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        var client = dashScopeClient.AsHostedFileClient();
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".pdf");
        File.WriteAllBytes(path, Content);
        HostedFileContent hostedFile;
        await using (var stream = File.OpenRead(path))
        {
            // Act
            hostedFile = await client.UploadAsync(stream);

            // Assert
            _ = dashScopeClient.Received(1).OpenAiCompatibleUploadFileAsync(
                stream,
                Path.GetFileName(path),
                "file-extract",
                Arg.Any<CancellationToken>());
        }

        Assert.Equal("application/pdf", hostedFile.MediaType);
        File.Delete(path);
    }

    [Theory]
    [InlineData("application/pdf", ".pdf")]
    [InlineData("application/vnd.openxmlformats-officedocument.wordprocessingml.document", ".docx")]
    [InlineData("application/x-unknown", "")]
    public async Task HostedFileClient_UploadWithoutName_GeneratesNameWithExtensionAsync(string mediaType, string expectedExtension)
    {
        // Arrange
        var file = Snapshots.OpenAiCompatibleFile.UploadFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleUploadFileAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var hostedFile = await client.UploadAsync(new MemoryStream(Content), mediaType);

        // Assert
        _ = dashScopeClient.Received(1).OpenAiCompatibleUploadFileAsync(
            Arg.Any<Stream>(),
            Arg.Is<string>(name => name.EndsWith(expectedExtension, StringComparison.Ordinal)
                                    && name.Length == 32 + expectedExtension.Length
                                    && name.Take(32).All(char.IsAsciiHexDigit)),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
        Assert.Equal(mediaType, hostedFile.MediaType);
    }

    [Fact]
    public async Task HostedFileClient_GetFileInfo_ReturnsFileAsync()
    {
        // Arrange
        var file = Snapshots.OpenAiCompatibleFile.GetFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleGetFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var hostedFile = await client.GetFileInfoAsync(file.Id.Value);

        // Assert
        _ = dashScopeClient.Received(1).OpenAiCompatibleGetFileAsync(file.Id, Arg.Any<CancellationToken>());
        Assert.Equal(file.Id.Value, Assert.IsType<HostedFileContent>(hostedFile).FileId);
        Assert.Equal(file.Filename, hostedFile.Name);
        // the service reports no media type, it is guessed from the name
        Assert.Equal("text/plain", hostedFile.MediaType);
        Assert.Equal(file.Bytes, hostedFile.SizeInBytes);
        Assert.Equal(file.Purpose, hostedFile.Purpose);
        Assert.Same(file, hostedFile.RawRepresentation);
    }

    [Fact]
    public async Task HostedFileClient_GetFileInfo_NotFound_ReturnsNullAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleGetFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DashScopeFile>(new DashScopeException("https://example.com/compatible-mode/v1/files/file-fe-x", 404, null, "No such File object: file-fe-x.")));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var hostedFile = await client.GetFileInfoAsync("file-fe-x");

        // Assert
        Assert.Null(hostedFile);
    }

    [Fact]
    public async Task HostedFileClient_ListFiles_FollowsPagesUntilHasMoreIsFalseAsync()
    {
        // Arrange
        var first = Snapshots.OpenAiCompatibleFile.ListFileCompatibleNoSse.ResponseModel.Data[0];
        var second = new DashScopeFile("file-fe-l92iyRvJm9vHCCfonLckf1o2", "file", 6, 1764480070, "file1.txt", "file-extract", "processed");
        var third = new DashScopeFile("7a0e86ae-a534-48a3-b7e0-4235d52ca54e", "file", 504, 1795941584, "t2i-valid.zip", null, "processed");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleListFilesAsync(Arg.Any<string?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(
                Task.FromResult(new DashScopeOpenAiCompatibleFileList("list", true, [first, second])),
                Task.FromResult(new DashScopeOpenAiCompatibleFileList("list", false, [third])));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var files = await client.ListFilesAsync(new HostedFileClientOptions { Purpose = "file-extract" }).ToListAsync();

        // Assert
        Assert.Equal([first.Id.Value, second.Id.Value, third.Id.Value], files.Select(f => f.FileId));
        // the cursor is the id of the last file of the page before, the purpose filters the list
        _ = dashScopeClient.Received(1).OpenAiCompatibleListFilesAsync(null, null, null, null, "file-extract", Arg.Any<CancellationToken>());
        _ = dashScopeClient.Received(1).OpenAiCompatibleListFilesAsync(second.Id.Value, null, null, null, "file-extract", Arg.Any<CancellationToken>());
        Assert.Null(files[2].Purpose);
        Assert.Equal("application/zip", files[2].MediaType);
    }

    [Fact]
    public async Task HostedFileClient_ListFiles_RespectsLimitAsync()
    {
        // Arrange
        var first = Snapshots.OpenAiCompatibleFile.ListFileCompatibleNoSse.ResponseModel.Data[0];
        var second = new DashScopeFile("file-fe-l92iyRvJm9vHCCfonLckf1o2", "file", 6, 1764480070, "file1.txt", "file-extract", "processed");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleListFilesAsync(Arg.Any<string?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new DashScopeOpenAiCompatibleFileList("list", true, [first, second])));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var files = await client.ListFilesAsync(new HostedFileClientOptions { Limit = 1 }).ToListAsync();

        // Assert
        Assert.Equal([first.Id.Value], files.Select(f => f.FileId));
        // the limit is the page size, and no second page is asked for
        _ = dashScopeClient.Received(1).OpenAiCompatibleListFilesAsync(null, 1, null, null, null, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HostedFileClient_ListFiles_LimitIsNotSet_AsksForEveryFileAsync()
    {
        // Arrange
        var first = Snapshots.OpenAiCompatibleFile.ListFileCompatibleNoSse.ResponseModel.Data[0];
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleListFilesAsync(Arg.Any<string?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new DashScopeOpenAiCompatibleFileList("list", false, [first])));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var files = await client.ListFilesAsync().ToListAsync();

        // Assert
        Assert.Single(files);
        _ = dashScopeClient.Received(1).OpenAiCompatibleListFilesAsync(null, null, null, null, null, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task HostedFileClient_ListFiles_LimitIsNotPositive_ReturnsNothingAsync(int limit)
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var files = await client.ListFilesAsync(new HostedFileClientOptions { Limit = limit }).ToListAsync();

        // Assert
        Assert.Empty(files);
        _ = dashScopeClient.DidNotReceive().OpenAiCompatibleListFilesAsync(
            Arg.Any<string?>(),
            Arg.Any<int?>(),
            Arg.Any<string?>(),
            Arg.Any<string?>(),
            Arg.Any<string?>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HostedFileClient_Delete_ReturnsDeletedAsync()
    {
        // Arrange
        var result = Snapshots.OpenAiCompatibleFile.DeleteFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleDeleteFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(result));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var deleted = await client.DeleteAsync(result.Id.Value);

        // Assert
        Assert.True(deleted);
        _ = dashScopeClient.Received(1).OpenAiCompatibleDeleteFileAsync(result.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HostedFileClient_Delete_NotFound_ReturnsFalseAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleDeleteFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DashScopeDeleteFileResult>(new DashScopeException("https://example.com/compatible-mode/v1/files/file-fe-x", 404, null, "No such File object: file-fe-x.")));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var deleted = await client.DeleteAsync("file-fe-x");

        // Assert
        Assert.False(deleted);
    }

    [Fact]
    public async Task HostedFileClient_Download_ReadsTheContentAndNamesTheFileAsync()
    {
        // Arrange
        var file = Snapshots.OpenAiCompatibleFile.UploadFileCompatibleNoSse.ResponseModel;
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleGetFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        dashScopeClient.Configure()
            .DownloadFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Stream>(new MemoryStream(Content)));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        await using var stream = await client.DownloadAsync(file.Id.Value);

        // Assert
        // which endpoint serves the content of a file is up to the DashScope client
        Assert.Equal(file.Filename, stream.FileName);
        Assert.Equal("text/plain", stream.MediaType);
        var dataContent = await stream.ToDataContentAsync();
        Assert.Equal(Content, dataContent.Data.ToArray());
        _ = dashScopeClient.Received(1).DownloadFileAsync(file.Id, Arg.Any<CancellationToken>());
        _ = dashScopeClient.DidNotReceive().OpenAiCompatibleGetFileContentAsync(
            Arg.Any<DashScopeFileId>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HostedFileClient_Download_UnknownFile_ThrowsAsync()
    {
        // Arrange
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleGetFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<DashScopeFile>(new DashScopeException("https://example.com/compatible-mode/v1/files/file-fe-x", 404, null, "No such File object: file-fe-x.")));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var act = () => client.DownloadAsync("file-fe-x");

        // Assert
        var exception = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, exception.Status);
        _ = dashScopeClient.DidNotReceive().DownloadFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HostedFileClient_UploadAndDownloadDataContent_RoundTripAsync()
    {
        // Arrange
        var file = new DashScopeFile("file-fe-d20f4070d57148a8b22ce014", "file", 636, 1796036747, "doc.pdf", "file-extract", "processed");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.Configure()
            .OpenAiCompatibleUploadFileAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        dashScopeClient.Configure()
            .OpenAiCompatibleGetFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(file));
        dashScopeClient.Configure()
            .DownloadFileAsync(Arg.Any<DashScopeFileId>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Stream>(new MemoryStream(Content)));
        var client = dashScopeClient.AsHostedFileClient();

        // Act
        var hostedFile = await client.UploadAsync(new DataContent(Content, "application/pdf") { Name = "doc.pdf" });
        var downloaded = await client.DownloadAsDataContentAsync(hostedFile.FileId);

        // Assert
        _ = dashScopeClient.Received(1).OpenAiCompatibleUploadFileAsync(Arg.Any<Stream>(), "doc.pdf", "file-extract", Arg.Any<CancellationToken>());
        Assert.Equal("application/pdf", downloaded.MediaType);
        Assert.Equal("doc.pdf", downloaded.Name);
        Assert.Equal(Content, downloaded.Data.ToArray());
    }

    [Fact]
    public void HostedFileClient_GetService_ReturnsMetadataAndClients()
    {
        // Arrange
        var baseAddress = new Uri("https://dashscope.aliyuncs.com/api/v1");
        var dashScopeClient = Substitute.For<IDashScopeClient>();
        dashScopeClient.BaseAddress.Returns(baseAddress);
        var client = dashScopeClient.AsHostedFileClient();
        IHostedFileClient fileClient = client;

        // Act
        var metadata = fileClient.GetService<HostedFileClientMetadata>();
        var innerClient = fileClient.GetService<IDashScopeClient>();
        var self = fileClient.GetService<IHostedFileClient>();
        var withKey = fileClient.GetService(typeof(HostedFileClientMetadata), "key");

        // Assert
        Assert.Equal("dashscope", metadata?.ProviderName);
        Assert.Equal(baseAddress, metadata?.ProviderUri);
        Assert.Same(dashScopeClient, innerClient);
        Assert.Same(client, self);
        Assert.Null(withKey);
    }
}
