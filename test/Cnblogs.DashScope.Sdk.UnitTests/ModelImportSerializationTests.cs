using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class ModelImportSerializationTests
{
    [Fact]
    public async Task CreateModelImportJob_NoSse_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelImport.CreateNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.CreateModelImportJobAsync(testCase.RequestModel);

        // Assert
        // the storage is a typed object and the source is sent lower case, the service answers OSS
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
    public async Task CreateModelImportJob_Rejected_ExceptionAsync(
        RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError> testCase,
        int status)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateModelImportJobAsync(testCase.RequestModel);

        // Assert
        // the job is rejected before it is created
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(status, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    public static TheoryData<RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError>, int>
        CreateRejectedNoSseData
        => new()
        {
            // the service cannot read the bucket
            { Snapshots.ModelImport.CreateInaccessibleBucketNoSse, 500 },
            // the documentation names full as a weight type, the live API refuses it
            { Snapshots.ModelImport.CreateFullNoSse, 403 },
            // the base model cannot be imported
            { Snapshots.ModelImport.CreateUnsupportedModelNoSse, 400 },
            // the object key has no trailing slash
            { Snapshots.ModelImport.CreateNoTrailingSlashNoSse, 400 },
            // the source is not oss
            { Snapshots.ModelImport.CreateInvalidSourceNoSse, 400 },
            // the weight type is unknown
            { Snapshots.ModelImport.CreateInvalidWeightTypeNoSse, 400 }
        };

    [Theory]
    [MemberData(nameof(GetNoSseData))]
    public async Task GetModelImportJob_Tracked_SuccessAsync(RequestSnapshot<DashScopeModelImportJob> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.GetModelImportJobAsync(testCase.ResponseModel.Output.JobId);

        // Assert
        // the states were captured at their moments, a failed job carries its error code
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, job);
    }

    public static TheoryData<RequestSnapshot<DashScopeModelImportJob>> GetNoSseData
        => new()
        {
            Snapshots.ModelImport.GetRunningNoSse,
            Snapshots.ModelImport.GetSucceededNoSse,
            // the directory holds no adapter weights
            Snapshots.ModelImport.GetFailedNoSse,
            // the adapter did not pass the structure validation
            Snapshots.ModelImport.GetInvalidLoraNoSse
        };

    [Fact]
    public async Task GetModelImportJob_UnknownJob_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelImport.GetUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetModelImportJobAsync("00000000-0000-0000-0000-000000000000");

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

    [Theory]
    [MemberData(nameof(ListNoSseData))]
    public async Task ListModelImportJobs_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeModelImportJobList> testCase,
        Func<IDashScopeClient, Task<DashScopeModelImportJobList>> act)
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

    public static TheoryData<RequestSnapshot<DashScopeModelImportJobList>, Func<IDashScopeClient, Task<DashScopeModelImportJobList>>>
        ListNoSseData
        => new()
        {
            { Snapshots.ModelImport.ListNoSse, client => client.ListModelImportJobsAsync(pageNo: 1, pageSize: 10) },
            // the status filter
            { Snapshots.ModelImport.ListSucceededNoSse, client => client.ListModelImportJobsAsync(status: "SUCCESSED") },
            // the exact, system generated model id of a job
            {
                Snapshots.ModelImport.ListByModelNoSse,
                client => client.ListModelImportJobsAsync(modelName: Snapshots.ModelImport.SucceededModelId)
            },
            // the workspace holds no import job
            { Snapshots.ModelImport.ListEmptyNoSse, client => client.ListModelImportJobsAsync(pageNo: 1, pageSize: 10) }
        };

    [Fact]
    public async Task ListModelImportJobs_NoQuery_SendsNoQueryStringAsync()
    {
        // Arrange
        const bool sse = false;
        // the response is the captured body of another case, only the request matters here
        var (client, handler) = await Sut.GetTestClientAsync(await Snapshots.ModelImport.ListNoSse.ToResponseMessageAsync(sse));

        // Act
        await client.ListModelImportJobsAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Get
                                           && ("/api/v1" + r.RequestUri!.PathAndQuery) == "/api/v1/custom_models/import"),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(DeleteNoSseData))]
    public async Task DeleteModelImportJob_Finished_SuccessAsync(RequestSnapshot<DashScopeModelImportJob> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var job = await client.DeleteModelImportJobAsync(testCase.ResponseModel.Output.JobId);

        // Assert
        // the delete carries no payload and answers the deleted job, a failed one with its error code
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, job);
    }

    public static TheoryData<RequestSnapshot<DashScopeModelImportJob>> DeleteNoSseData
        => new()
        {
            Snapshots.ModelImport.DeleteNoSse,
            Snapshots.ModelImport.DeleteFailedNoSse
        };

    [Theory]
    [MemberData(nameof(DeleteRejectedNoSseData))]
    public async Task DeleteModelImportJob_Rejected_ExceptionAsync(
        RequestSnapshot<DashScopeError> testCase,
        string jobId,
        int status)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.DeleteModelImportJobAsync(jobId);

        // Assert
        // a job that did not finish cannot be deleted, an unknown one does not exist
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(status, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        // the delete carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
    }

    public static TheoryData<RequestSnapshot<DashScopeError>, string, int> DeleteRejectedNoSseData
        => new()
        {
            { Snapshots.ModelImport.DeleteRunningNoSse, Snapshots.ModelImport.RunningDeleteJobId, 400 },
            { Snapshots.ModelImport.DeleteUnknownNoSse, "00000000-0000-0000-0000-000000000000", 404 }
        };
}
