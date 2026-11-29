using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class FineTuneJobSerializationTests
{
    [Theory]
    [MemberData(nameof(ListNoSseData))]
    public async Task ListFineTuneJobs_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeFineTuneJobList> testCase,
        FineTuneJobsQuery query)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var list = await client.ListFineTuneJobsAsync(query);

        // Assert
        // the request equivalence also tells that only the set filters go to the query
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, list);
    }

    public static TheoryData<RequestSnapshot<DashScopeFineTuneJobList>, FineTuneJobsQuery> ListNoSseData
        => new()
        {
            { Snapshots.FineTunes.FirstNoSse, new FineTuneJobsQuery { PageNo = 1, PageSize = 1 } },
            { Snapshots.FineTunes.ByModelNoSse, new FineTuneJobsQuery { Model = "facechain-finetune" } }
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

    [Fact]
    public async Task CreateFineTuneJob_UnknownDataset_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.CreateUnknownDatasetNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateFineTuneJobAsync(testCase.RequestModel);

        // Assert
        // the dataset does not exist, the job is rejected before it is created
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

    [Fact]
    public async Task CreateFineTuneJob_RateLimited_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.FineTunes.CreateRateLimitedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateFineTuneJobAsync(testCase.RequestModel);

        // Assert
        // the create route is rate limited, the throttling error carries no request id
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(429, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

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
