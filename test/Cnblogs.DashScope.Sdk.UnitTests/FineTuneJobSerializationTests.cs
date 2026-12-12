using System.Globalization;
using System.Text;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class FineTuneJobSerializationTests
{
    // The hyper parameters of a job hold loosely typed values: the deserializer keeps the
    // numbers of the response as JsonElement, which never equals the boxed number of a
    // snapshot. They are compared through a canonical text of their JSON, the rest of the job
    // with Assert.Equivalent.
    private static void AssertFineTuneJob(DashScopeFineTuneJob expected, DashScopeFineTuneJob? actual)
    {
        Assert.NotNull(actual);
        AssertFineTuneJobOutput(expected.Output, actual.Output);
        Assert.Equal(expected.RequestId, actual.RequestId);
    }

    // The numbers are formatted by .NET on both sides, so the 5.0E-5 the service echoes equals
    // the 5E-05 of a snapshot.
    private static string CanonicalHyperParameters(Dictionary<string, object?>? parameters)
    {
        var text = new StringBuilder();
        if (parameters == null)
        {
            return string.Empty;
        }

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(parameters));
        foreach (var property in document.RootElement.EnumerateObject())
        {
            var value = property.Value;
            text.Append(property.Name).Append('=');
            text.Append(value.ValueKind == JsonValueKind.Number
                ? value.GetDouble().ToString("R", CultureInfo.InvariantCulture)
                : value.GetRawText());
            text.AppendLine();
        }

        return text.ToString();
    }

    [Theory]
    [MemberData(nameof(ListNoSseData))]
    public async Task ListFineTuneJobs_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeFineTuneJobList> testCase,
        Func<IDashScopeClient, Task<DashScopeFineTuneJobList>> act)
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

    public static TheoryData<RequestSnapshot<DashScopeFineTuneJobList>, Func<IDashScopeClient, Task<DashScopeFineTuneJobList>>>
        ListNoSseData
        => new()
        {
            { Snapshots.FineTunes.FirstNoSse, client => client.ListFineTuneJobsAsync(pageNo: 1, pageSize: 1) },
            { Snapshots.FineTunes.ByModelNoSse, client => client.ListFineTuneJobsAsync(model: "facechain-finetune") }
        };

    [Fact]
    public async Task ListFineTuneJobs_NoQuery_SendsNoQueryStringAsync()
    {
        // Arrange
        const bool sse = false;
        // the response is the captured body of another case, only the request matters here
        var (client, handler) =
            await Sut.GetTestClientAsync(await Snapshots.FineTunes.ByModelNoSse.ToResponseMessageAsync(sse));

        // Act
        await client.ListFineTuneJobsAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Get
                                           && ("/api/v1" + r.RequestUri!.PathAndQuery) == "/api/v1/fine-tunes"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetFineTuneJobLogs_NoPaging_SendsNoQueryStringAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.LogsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var logs = await client.GetFineTuneJobLogsAsync("ft-202611211737-8a9a");

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, logs);
    }

    [Fact]
    public async Task GetFineTuneJobLogs_WithPaging_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.LogsPagedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        // the log of the job has five lines, the second and the third are read
        var logs = await client.GetFineTuneJobLogsAsync("ft-202611211737-8a9a", offset: 1, line: 2);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, logs);
    }

    [Theory]
    [MemberData(nameof(CreateRejectedNoSseData))]
    public async Task CreateFineTuneJob_InvalidRequest_ExceptionAsync(
        RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeError> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateFineTuneJobAsync(testCase.RequestModel);

        // Assert
        // the job is rejected before it is created: a dataset that does not exist, a batch size
        // below the minimum of the model, or a throttled route
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(testCase.Name == "create-fine-tune-rate-limited" ? 429 : 400, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(CreateNoSseData))]
    public async Task CreateFineTuneJob_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.CreateFineTuneJobAsync(testCase.RequestModel);

        // Assert
        // the dataset of the request is a typed object, and the empty training file ids go to the
        // wire as an empty array
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        AssertFineTuneJob(testCase.ResponseModel, job);
    }

    public static TheoryData<RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob>> CreateNoSseData
        => new()
        {
            Snapshots.FineTunes.CreateTextSftNoSse,
            Snapshots.FineTunes.CreateTextLoraNoSse,
            Snapshots.FineTunes.CreateTextCancelNoSse,
            Snapshots.FineTunes.CreateTextFlashNoSse,
            Snapshots.FineTunes.CreateImageNoSse
        };

    [Theory]
    [MemberData(nameof(TrackedNoSseData))]
    public async Task GetFineTuneJob_Tracked_SuccessAsync(RequestSnapshot<DashScopeFineTuneJob> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.GetFineTuneJobAsync(testCase.ResponseModel.Output.JobId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        AssertFineTuneJob(testCase.ResponseModel, job);
    }

    public static TheoryData<RequestSnapshot<DashScopeFineTuneJob>> TrackedNoSseData
        => new()
        {
            Snapshots.FineTunes.GetTextSftRunningNoSse,
            Snapshots.FineTunes.GetTextSftSucceededNoSse,
            Snapshots.FineTunes.GetTextLoraRunningNoSse,
            Snapshots.FineTunes.GetTextLoraSucceededNoSse,
            Snapshots.FineTunes.GetTextCancelRunningNoSse,
            Snapshots.FineTunes.GetTextCancelingNoSse,
            Snapshots.FineTunes.GetTextCanceledNoSse,
            Snapshots.FineTunes.GetAfterDeleteNoSse,
            Snapshots.FineTunes.GetImageRunningNoSse,
            Snapshots.FineTunes.GetImageSucceededNoSse,
            Snapshots.FineTunes.GetTextFlashSucceededNoSse
        };

    [Theory]
    [MemberData(nameof(LogsNoSseData))]
    public async Task GetFineTuneJobLogs_NoPaging_SuccessAsync(
        RequestSnapshot<DashScopeFineTuneJobLogs> testCase,
        string jobId)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var logs = await client.GetFineTuneJobLogsAsync(jobId);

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
            // the log of a running job is still empty
            { Snapshots.FineTunes.GetTextSftLogsRunningNoSse, "ft-202611291620-0c17" },
            // the complete log of a succeeded job
            { Snapshots.FineTunes.GetTextSftLogsNoSse, "ft-202611291620-0c17" },
            { Snapshots.FineTunes.GetTextLoraLogsNoSse, "ft-202611291620-3f11" },
            { Snapshots.FineTunes.GetTextFlashLogsNoSse, "ft-202611291803-8ffb" },
            // the final accounting of a cancelled job
            { Snapshots.FineTunes.GetTextCanceledLogsNoSse, "ft-202611291700-cac5" }
        };

    [Fact]
    public async Task GetFineTuneJobLogs_LongLog_PagedSuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.GetImageLogsPagedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        // the log of the image job holds 72 lines, the last four are read
        var logs = await client.GetFineTuneJobLogsAsync("ft-202611291639-892f", offset: 68, line: 4);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, logs);
    }

    [Fact]
    public async Task CancelFineTuneJob_Running_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.CancelNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.CancelFineTuneJobAsync("ft-202611291700-cac5");

        // Assert
        // the cancel carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, result);
    }

    [Fact]
    public async Task CancelFineTuneJob_Canceled_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.CancelCanceledNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CancelFineTuneJobAsync("ft-202611291700-cac5");

        // Assert
        // a job that reached a final status cannot be cancelled again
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
    public async Task DeleteFineTuneJob_Canceled_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.DeleteNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.DeleteFineTuneJobAsync("ft-202611291700-cac5");

        // Assert
        // the delete carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, result);
    }

    [Fact]
    public async Task ListFineTuneJobs_Account_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.AccountNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var list = await client.ListFineTuneJobsAsync(pageNo: 1, pageSize: 20);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equal(testCase.ResponseModel.RequestId, list.RequestId);
        Assert.Equivalent(
            testCase.ResponseModel.Output with { Jobs = new List<DashScopeFineTuneJobOutput>() },
            list.Output with { Jobs = new List<DashScopeFineTuneJobOutput>() });
        Assert.Equal(testCase.ResponseModel.Output.Jobs.Count, list.Output.Jobs.Count);
        for (var i = 0; i < list.Output.Jobs.Count; i++)
        {
            AssertFineTuneJobOutput(testCase.ResponseModel.Output.Jobs[i], list.Output.Jobs[i]);
        }
    }

    private static void AssertFineTuneJobOutput(DashScopeFineTuneJobOutput expected, DashScopeFineTuneJobOutput? actual)
    {
        Assert.NotNull(actual);
        var expectedParameters = expected.HyperParameters;
        var actualParameters = actual.HyperParameters;
        expected.HyperParameters = null;
        actual.HyperParameters = null;
        Assert.Equivalent(expected, actual);
        Assert.Equal(
            CanonicalHyperParameters(expectedParameters),
            CanonicalHyperParameters(actualParameters));
    }

    public static TheoryData<RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeError>>
        CreateRejectedNoSseData
        => new()
        {
            // the dataset does not exist
            Snapshots.FineTunes.CreateUnknownDatasetNoSse,
            // the batch size is below the minimum of the model
            Snapshots.FineTunes.CreateTextFlashInvalidBatchSizeNoSse,
            // the create route is rate limited, the throttling error carries no request id
            Snapshots.FineTunes.CreateRateLimitedNoSse
        };

    [Fact]
    public async Task GetFineTuneJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.GetUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetFineTuneJobAsync("ft-000000000000-0000");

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
    public async Task CancelFineTuneJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.CancelUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CancelFineTuneJobAsync("ft-000000000000-0000");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(404, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        // the cancel carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteFineTuneJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.DeleteUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.DeleteFineTuneJobAsync("ft-000000000000-0000");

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
}
