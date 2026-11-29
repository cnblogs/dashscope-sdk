using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class ModelPermissionsSerializationTests
{
    [Theory]
    [MemberData(nameof(NoSseData))]
    public async Task ListModelPermissions_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeModelPermissionList> testCase,
        ModelPermissionsQuery query)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var list = await client.ListModelPermissionsAsync(query);

        // Assert
        // the request equivalence also tells that only the set filters go to the query
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, list);
    }

    public static TheoryData<RequestSnapshot<DashScopeModelPermissionList>, ModelPermissionsQuery> NoSseData
        => new()
        {
            { Snapshots.ModelPermissions.FirstNoSse, new ModelPermissionsQuery { PageNo = 1, PageSize = 2 } },
            { Snapshots.ModelPermissions.ByNameNoSse, new ModelPermissionsQuery { Name = "deepseek-v4-flash" } },
            {
                Snapshots.ModelPermissions.AuthorizedNoSse,
                new ModelPermissionsQuery
                {
                    AuthorizationScope = "AUTHORIZED",
                    Action = "INFERENCE",
                    PageNo = 1,
                    PageSize = 20
                }
            },
            { Snapshots.ModelPermissions.GrantedFineTuneNoSse, new ModelPermissionsQuery { Model = "qwen-plus" } },
            {
                Snapshots.ModelPermissions.NotAuthorizedNoSse,
                new ModelPermissionsQuery { Model = "qwen-plus", AuthorizationScope = "AUTHORIZED" }
            }
        };

    [Fact]
    public async Task ListModelPermissions_NoQuery_SendsNoQueryStringAsync()
    {
        // Arrange
        const bool sse = false;
        // the response is the captured body of another case, only the request matters here
        var (client, handler) =
            await Sut.GetTestClientAsync(await Snapshots.ModelPermissions.GrantedFineTuneNoSse.ToResponseMessageAsync(sse));

        // Act
        await client.ListModelPermissionsAsync();

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Get
                                           && ("/api/v1" + r.RequestUri!.PathAndQuery) == "/api/v1/models/permissions"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ListModelPermissions_DefaultWorkspace_ServiceRejection_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelPermissions.DefaultWorkspaceNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ListModelPermissionsAsync(new ModelPermissionsQuery { PageNo = 1, PageSize = 2 });

        // Assert
        // the service answers with status 200 and success false, the client has to turn it into
        // an exception that keeps the error detail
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
    [MemberData(nameof(UpdateNoSseData))]
    public async Task UpdateModelPermissions_NoSse_SuccessAsync(
        RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult> testCase,
        string? accessAllEntities)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var result = await client.UpdateModelPermissionsAsync(testCase.RequestModel, accessAllEntities);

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

    public static TheoryData<RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?,
        DashScopeModelPermissionsUpdateResult>, string?> UpdateNoSseData
        => new()
        {
            // the flow starts with turning the one click authorization off
            { Snapshots.ModelPermissions.CloseNoSse, "CLOSE" },
            { Snapshots.ModelPermissions.UpdateNoSse, null },
            { Snapshots.ModelPermissions.FineTuneNoSse, null },
            { Snapshots.ModelPermissions.RevokeFineTuneNoSse, null },
            { Snapshots.ModelPermissions.RevokeNoSse, null },
            // and ends with turning it on again
            { Snapshots.ModelPermissions.OpenNoSse, "OPEN" }
        };

    [Fact]
    public async Task UpdateModelPermissions_UnknownModel_ServiceRejection_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ModelPermissions.UnknownModelNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.UpdateModelPermissionsAsync(testCase.RequestModel);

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
}
