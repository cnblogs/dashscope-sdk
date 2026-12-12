using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class ModelCompressionSerializationTests
{
    private const string UnknownJobId = "quant-000000000000-0000";

    [Fact]
    public async Task ListModelCompressionTemplates_NoArguments_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.TemplatesNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var templates = await client.ListModelCompressionTemplatesAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, templates);
    }

    [Theory]
    [MemberData(nameof(TemplatesFilteredNoSseData))]
    public async Task ListModelCompressionTemplates_Filtered_SuccessAsync(
        RequestSnapshot<DashScopeModelCompressionTemplateList> testCase,
        string model,
        string? lang)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var templates = await client.ListModelCompressionTemplatesAsync(model, lang);

        // Assert
        // the request equivalence also tells that only the set filters go to the query
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, templates);
    }

    public static TheoryData<RequestSnapshot<DashScopeModelCompressionTemplateList>, string, string?> TemplatesFilteredNoSseData
        => new()
        {
            // a base model: its custom models only
            { Snapshots.ModelCompression.TemplatesByBaseModelNoSse, "qwen3-8b", null },
            { Snapshots.ModelCompression.TemplatesByFlashBaseModelNoSse, "qwen3.5-flash-2026-02-23", null },
            // the id of a custom model
            { Snapshots.ModelCompression.TemplatesByTunedModelNoSse, "qwen3.5-flash-2026-02-23-ft-202611291803-8ffb", null },
            // the same in English
            { Snapshots.ModelCompression.TemplatesInEnglishNoSse, "qwen3.5-flash-2026-02-23-ft-202611291803-8ffb", "en-US" }
        };

    [Fact]
    public async Task ListModelCompressionTemplates_NoCustomModel_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        // the capture was taken without the workspace header, which hides every custom model
        var testCase = Snapshots.ModelCompression.TemplatesNoWorkspaceNoSse;
        var (client, _) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var templates = await client.ListModelCompressionTemplatesAsync();

        // Assert
        Assert.Empty(templates.Output.CustomModels);
        Assert.Equal(6, templates.Output.BaseModels.Count);
    }

    [Fact]
    public async Task CreateModelCompressionJob_NoSse_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.CreateNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.CreateModelCompressionJobAsync(testCase.RequestModel);

        // Assert
        // the id of the compressed model is answered from the creation on
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, job);
    }

    [Theory]
    [MemberData(nameof(CreateRejectedNoSseData))]
    public async Task CreateModelCompressionJob_Rejected_ExceptionAsync(
        RequestSnapshot<DashScopeCreateModelCompressionJobRequest, DashScopeError> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateModelCompressionJobAsync(testCase.RequestModel);

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(400, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    public static TheoryData<RequestSnapshot<DashScopeCreateModelCompressionJobRequest, DashScopeError>>
        CreateRejectedNoSseData
        => new()
        {
            // a base model
            Snapshots.ModelCompression.CreateBaseModelNoSse,
            // without the workspace header the service does not see the model
            Snapshots.ModelCompression.CreateNoWorkspaceNoSse
        };

    [Theory]
    [MemberData(nameof(TrackedNoSseData))]
    public async Task GetModelCompressionJob_Tracked_SuccessAsync(RequestSnapshot<DashScopeModelCompressionJob> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.GetModelCompressionJobAsync(testCase.ResponseModel.Output.JobId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, job);
    }

    public static TheoryData<RequestSnapshot<DashScopeModelCompressionJob>> TrackedNoSseData
        => new()
        {
            Snapshots.ModelCompression.GetRunningNoSse,
            Snapshots.ModelCompression.GetCancelingNoSse,
            Snapshots.ModelCompression.GetCanceledNoSse,
            Snapshots.ModelCompression.GetLoRaSucceededNoSse,
            Snapshots.ModelCompression.GetSucceededNoSse
        };

    [Theory]
    [MemberData(nameof(ListNoSseData))]
    public async Task ListModelCompressionJobs_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeModelCompressionJobList> testCase,
        Func<IDashScopeClient, Task<DashScopeModelCompressionJobList>> act)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var list = await act(client);

        // Assert
        // the request equivalence also tells that only the set filters go to the query
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, list);
    }

    public static TheoryData<RequestSnapshot<DashScopeModelCompressionJobList>, Func<IDashScopeClient, Task<DashScopeModelCompressionJobList>>>
        ListNoSseData
        => new()
        {
            { Snapshots.ModelCompression.ListAllNoSse, client => client.ListModelCompressionJobsAsync(pageNo: 1, pageSize: 20) },
            {
                Snapshots.ModelCompression.ListSucceededNoSse,
                client => client.ListModelCompressionJobsAsync(status: "SUCCEEDED", pageSize: 20)
            }
        };

    [Theory]
    [MemberData(nameof(LogsNoSseData))]
    public async Task GetModelCompressionJobLogs_NoPaging_SuccessAsync(
        RequestSnapshot<DashScopeFineTuneJobLogs> testCase,
        string jobId)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var logs = await client.GetModelCompressionJobLogsAsync(jobId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, logs);
    }

    public static TheoryData<RequestSnapshot<DashScopeFineTuneJobLogs>, string> LogsNoSseData
        => new()
        {
            // the log of a running job is empty
            { Snapshots.ModelCompression.LogsRunningNoSse, "quant-202611291935-0af4" },
            // the log of a succeeded job
            { Snapshots.ModelCompression.LogsNoSse, "quant-202611291935-0af4" },
            { Snapshots.ModelCompression.LoRaLogsNoSse, "quant-202611291933-9a44" }
        };

    [Fact]
    public async Task DeleteModelCompressionJob_Succeeded_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.DeleteNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.DeleteModelCompressionJobAsync("quant-202611291933-9a44");

        // Assert
        // the delete carries no payload, the compressed model is kept
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel, result);
    }

    [Fact]
    public async Task CancelModelCompressionJob_Running_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.CancelRunningNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.CancelModelCompressionJobAsync("quant-202611291930-202a");

        // Assert
        // the cancel carries no payload, the outcome is a plain string
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equal("success", result.Output);
        Assert.Equal(testCase.ResponseModel.RequestId, result.RequestId);
    }

    [Fact]
    public async Task CancelModelCompressionJob_Finished_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.CancelSucceededNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CancelModelCompressionJobAsync("quant-202611291935-0af4");

        // Assert
        // a job that reached a final status cannot be cancelled
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(400, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteModelCompressionJob_Canceled_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.DeleteCanceledNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.DeleteModelCompressionJobAsync("quant-202611291930-202a");

        // Assert
        // the delete carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel, result);
    }

    [Fact]
    public async Task DeleteModelCompressionJob_Running_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.DeleteRunningNoSse;
        var (client, _) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.DeleteModelCompressionJobAsync("quant-202611291933-9a44");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(400, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
    }

    [Fact]
    public async Task GetModelCompressionJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.GetUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetModelCompressionJobAsync(UnknownJobId);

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
    public async Task GetModelCompressionJobLogs_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.LogsUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetModelCompressionJobLogsAsync(UnknownJobId);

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
    public async Task CancelModelCompressionJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.CancelUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CancelModelCompressionJobAsync(UnknownJobId);

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteModelCompressionJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.DeleteUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.DeleteModelCompressionJobAsync(UnknownJobId);

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteModelCompressionJob_RateLimited_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelCompression.DeleteRateLimitedNoSse;
        var (client, _) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.DeleteModelCompressionJobAsync(UnknownJobId);

        // Assert
        // the routes are rate limited, the throttling error carries no request id
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(429, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
    }
}
