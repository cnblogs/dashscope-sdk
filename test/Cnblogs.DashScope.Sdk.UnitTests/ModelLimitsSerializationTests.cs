using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class ModelLimitsSerializationTests
{
    [Theory]
    [MemberData(nameof(NoSseData))]
    public async Task ListModelLimits_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeModelLimitList> testCase,
        Func<IDashScopeClient, Task<DashScopeModelLimitList>> act)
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

    public static TheoryData<RequestSnapshot<DashScopeModelLimitList>, Func<IDashScopeClient, Task<DashScopeModelLimitList>>>
        NoSseData
        => new()
        {
            { Snapshots.ModelLimits.FirstNoSse, client => client.ListModelLimitsAsync(pageNo: 1, pageSize: 2) },
            { Snapshots.ModelLimits.ByModelNoSse, client => client.ListModelLimitsAsync(model: "wan2.6-i2v-flash") },
            {
                Snapshots.ModelLimits.FilteredNoSse,
                client => client.ListModelLimitsAsync(name: "flash", pageNo: 1, pageSize: 2)
            },
            { Snapshots.ModelLimits.WithWorkspaceLimitNoSse, client => client.ListModelLimitsAsync(model: "qwen-plus") }
        };

    [Fact]
    public async Task ListModelLimits_NoQuery_SendsNoQueryStringAsync()
    {
        // Arrange
        const bool sse = false;
        // the response is the captured body of another case, only the request matters here
        var (client, handler) =
            await Sut.GetTestClientAsync(await Snapshots.ModelLimits.ByModelNoSse.ToResponseMessageAsync(sse));

        // Act
        await client.ListModelLimitsAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Get
                                           && ("/api/v1" + r.RequestUri!.PathAndQuery) == "/api/v1/models/limits"),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(UpdateNoSseData))]
    public async Task UpdateModelLimits_NoSse_SuccessAsync(
        RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeModelLimitsUpdateResult> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.UpdateModelLimitsAsync(testCase.RequestModel);

        // Assert
        // the update has no payload, the request id is all there is to return
        Assert.Equivalent(testCase.ResponseModel, result);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == HttpMethod.Post
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    public static TheoryData<RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>,
        DashScopeModelLimitsUpdateResult>> UpdateNoSseData
        => new()
        {
            Snapshots.ModelLimits.UpdateOverlayNoSse,
            Snapshots.ModelLimits.UpdateDeleteNoSse
        };

    [Theory]
    [MemberData(nameof(UpdateRejectedNoSseData))]
    public async Task UpdateModelLimits_NoSse_ServiceRejection_ExceptionAsync(
        RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeError> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.UpdateModelLimitsAsync(testCase.RequestModel);

        // Assert
        // the service answers with status 200 and success false, the client has to turn it into
        // an exception that keeps the error detail
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == HttpMethod.Post
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    public static TheoryData<RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeError>>
        UpdateRejectedNoSseData
        => new()
        {
            // the default workspace of an API key cannot be updated
            Snapshots.ModelLimits.UpdateDefaultWorkspaceNoSse,
            // a usage limit needs an existing request limit
            Snapshots.ModelLimits.UpdateUsageLimitOnlyNoSse
        };
}
