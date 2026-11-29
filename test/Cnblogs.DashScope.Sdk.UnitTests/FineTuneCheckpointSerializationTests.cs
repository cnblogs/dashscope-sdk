using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class FineTuneCheckpointSerializationTests
{
    private const string FaceChainJobId = "ft-202611211737-8a9a";
    private const string TextSftJobId = "ft-202611291620-0c17";
    private const string ImageJobId = "ft-202611291639-892f";
    private const string UnknownJobId = "ft-000000000000-0000";

    [Theory]
    [MemberData(nameof(ListNoSseData))]
    public async Task ListFineTuneJobCheckpoints_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeFineTuneCheckpointList> testCase,
        string jobId)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var checkpoints = await client.ListFineTuneJobCheckpointsAsync(jobId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, checkpoints);
    }

    public static TheoryData<RequestSnapshot<DashScopeFineTuneCheckpointList>, string> ListNoSseData
        => new()
        {
            { Snapshots.FineTuneCheckpoints.FaceChainNoSse, FaceChainJobId },
            { Snapshots.FineTuneCheckpoints.TextLoRaNoSse, "ft-202611291620-3f11" },
            { Snapshots.FineTuneCheckpoints.TextFlashNoSse, "ft-202611291803-8ffb" },
            { Snapshots.FineTuneCheckpoints.TextSftRunningNoSse, TextSftJobId },
            { Snapshots.FineTuneCheckpoints.TextSftNoSse, TextSftJobId },
            { Snapshots.FineTuneCheckpoints.TextSftExportingNoSse, TextSftJobId },
            { Snapshots.FineTuneCheckpoints.TextSftExportedNoSse, TextSftJobId }
        };

    [Fact]
    public async Task ListFineTuneJobCheckpoints_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ListUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ListFineTuneJobCheckpointsAsync(UnknownJobId);

        // Assert
        // unlike the job lookup this route answers an unknown job with status 200 and a code,
        // the client has to turn it into an exception that keeps the error detail
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExportFineTuneJobCheckpoint_Accepted_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ExportNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.ExportFineTuneJobCheckpointAsync(TextSftJobId, "checkpoint-12", "sdk-text-sft-epoch-1");

        // Assert
        // the model name goes to the query string
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, result);
    }

    [Fact]
    public async Task ExportFineTuneJobCheckpoint_Again_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ExportAgainNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ExportFineTuneJobCheckpointAsync(TextSftJobId, "checkpoint-12", "sdk-text-sft-epoch-1");

        // Assert
        // a rejected export is answered with status 200 and a code, not with output false
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExportFineTuneJobCheckpoint_UnknownCheckpoint_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ExportUnknownCheckpointNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ExportFineTuneJobCheckpointAsync(TextSftJobId, "checkpoint-999", "sdk-x");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExportFineTuneJobCheckpoint_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ExportUnknownJobNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ExportFineTuneJobCheckpointAsync(UnknownJobId, "checkpoint-1", "sdk-export");

        // Assert
        // the export answers an unknown job with status 200 and a code as well
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(ValidationResultsNoSseData))]
    public async Task ListFineTuneJobValidationResults_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeFineTuneValidationResultList> testCase,
        string jobId)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var results = await client.ListFineTuneJobValidationResultsAsync(jobId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, results);
    }

    public static TheoryData<RequestSnapshot<DashScopeFineTuneValidationResultList>, string> ValidationResultsNoSseData
        => new()
        {
            // the image model produced a preview after every epoch
            { Snapshots.FineTuneCheckpoints.ImageValidationResultsNoSse, ImageJobId },
            // the facechain model has no validation previews
            { Snapshots.FineTuneCheckpoints.ValidationResultsEmptyNoSse, FaceChainJobId }
        };

    [Fact]
    public async Task GetFineTuneJobValidationDetails_Image_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ImageValidationDetailsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var details = await client.GetFineTuneJobValidationDetailsAsync(ImageJobId, "checkpoint-3", pageNo: 1, pageSize: 10);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, details);
    }

    [Fact]
    public async Task GetFineTuneJobValidationDetails_SecondPage_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ImageValidationDetailsPagedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var details = await client.GetFineTuneJobValidationDetailsAsync(ImageJobId, "checkpoint-6", pageNo: 2, pageSize: 1);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, details);
    }

    [Fact]
    public async Task GetFineTuneJobValidationDetails_UnsupportedModel_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ValidationDetailsUnsupportedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetFineTuneJobValidationDetailsAsync(FaceChainJobId, "checkpoint-1");

        // Assert
        // the request is sent without paging, the service does not support the model family
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(500, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ListFineTuneJobValidationResults_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ValidationResultsUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ListFineTuneJobValidationResultsAsync(UnknownJobId);

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetFineTuneJobValidationDetails_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTuneCheckpoints.ValidationDetailsUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetFineTuneJobValidationDetailsAsync(UnknownJobId, "checkpoint-1");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
    }
}
