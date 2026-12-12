using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class DeploymentSerializationTests
{
    private const string LoRaDeployment = "qwen3-8b-d387a33bff5c";
    private const string MuDeployment = "text-embedding-v4-068d46098c9b-1129";
    private const string ApiMuDeployment = "text-embedding-v4-0491d1eaf799";
    private const string UnknownDeployment = "nonexistent-deployment";
    private const string MrDeployment = "auto-model-3452d090";

    [Theory]
    [MemberData(nameof(ModelsNoSseData))]
    public async Task ListDeployableModels_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeDeployableModelList> testCase,
        Func<IDashScopeClient, Task<DashScopeDeployableModelList>> act)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var page = await act(client);

        // Assert
        // the request equivalence also tells that only the set filters go to the query
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, page);
    }

    public static TheoryData<RequestSnapshot<DashScopeDeployableModelList>, Func<IDashScopeClient, Task<DashScopeDeployableModelList>>>
        ModelsNoSseData
        => new()
        {
            {
                Snapshots.Deployments.ModelsNoSse,
                client => client.ListDeployableModelsAsync(pageNo: 1, pageSize: 6, modelSource: "base", version: "v1.0")
            },
            {
                Snapshots.Deployments.CustomModelsNoSse,
                client => client.ListDeployableModelsAsync(pageNo: 1, pageSize: 100, modelSource: "custom", version: "v1.0")
            },
            {
                Snapshots.Deployments.DtuModelsNoSse,
                client => client.ListDeployableModelsAsync(pageNo: 1, pageSize: 1, modelSource: "base", plan: "dtu")
            }
        };

    [Theory]
    [MemberData(nameof(ListNoSseData))]
    public async Task ListDeployments_NoSse_SuccessAsync(
        RequestSnapshot<DashScopeDeploymentList> testCase,
        Func<IDashScopeClient, Task<DashScopeDeploymentList>> act)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var page = await act(client);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, page);
    }

    public static TheoryData<RequestSnapshot<DashScopeDeploymentList>, Func<IDashScopeClient, Task<DashScopeDeploymentList>>>
        ListNoSseData
        => new()
        {
            { Snapshots.Deployments.EmptyNoSse, client => client.ListDeploymentsAsync(pageNo: 1, pageSize: 10) },
            {
                Snapshots.Deployments.EmptyThroughputReservationsNoSse,
                client => client.ListDeploymentsAsync(pageNo: 1, pageSize: 10, plan: "ptu")
            }
        };

    [Fact]
    public async Task CreateDeployment_LoRa_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.CreateLoRaNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.CreateDeploymentAsync(testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Theory]
    [MemberData(nameof(CreateModelUnitRejectedNoSseData))]
    public async Task CreateDeployment_ModelUnitRejected_ExceptionAsync(
        RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeError> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateDeploymentAsync(testCase.RequestModel);

        // Assert
        // the model unit commodity has to be activated for the account, and the creation is
        // refused as long as it carries the template id
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(403, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    public static TheoryData<RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeError>>
        CreateModelUnitRejectedNoSseData
        => new()
        {
            // before the commodity was activated
            Snapshots.Deployments.CreateModelUnitNotActivatedNoSse,
            // after its activation and agreement, with the template id
            Snapshots.Deployments.CreateModelUnitTemplateIdNoSse
        };

    [Fact]
    public async Task CreateDeployment_Mu_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.CreateMuNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.CreateDeploymentAsync(testCase.RequestModel);

        // Assert
        // the deploy spec is what the live API accepts
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task GetDeployment_LoRaPending_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.GetLoRaPendingNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.GetDeploymentAsync(LoRaDeployment);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task DeleteDeployment_LoRa_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.DeleteLoRaNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.DeleteDeploymentAsync(LoRaDeployment);

        // Assert
        // the deletion is answered with the deployment in the deleting status
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task GetDeployment_Unknown_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.GetUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetDeploymentAsync(UnknownDeployment);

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
    public async Task ListCapacityInstances_Unknown_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.ListCapacityInstancesUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ListCapacityInstancesAsync(UnknownDeployment);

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
    public async Task GetCapacityOperation_Unknown_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.GetCapacityOperationUnknownNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetCapacityOperationAsync(UnknownDeployment, "1");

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
    public async Task StopDeployment_LoRa_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.StopLoRaNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.StopDeploymentAsync(LoRaDeployment);

        // Assert
        // only the model unit plan supports stopping
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(400, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        // the stop carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ScaleDeployment_LoRa_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.ScaleLoRaNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ScaleDeploymentAsync(LoRaDeployment, testCase.RequestModel);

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

    [Fact]
    public async Task UpdateDeployment_LoRa_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.UpdateLoRaNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.UpdateDeploymentAsync(LoRaDeployment, testCase.RequestModel);

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(500, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateDeploymentConfig_LoRa_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.UpdateConfigLoRaNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.UpdateDeploymentConfigAsync(LoRaDeployment, testCase.RequestModel);

        // Assert
        // the LoRA deployment answers an internal error on both rate limit routes; on a running
        // model unit deployment they work, see the model unit cases below
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(500, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(MuStatesNoSseData))]
    public async Task GetDeployment_MuStates_SuccessAsync(
        RequestSnapshot<DashScopeDeployment> testCase,
        string deployedModel)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.GetDeploymentAsync(deployedModel);

        // Assert
        // every change route answers the deployment like the lookup does
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    public static TheoryData<RequestSnapshot<DashScopeDeployment>, string> MuStatesNoSseData
        => new()
        {
            { Snapshots.Deployments.GetMuDeployingNoSse, MuDeployment },
            { Snapshots.Deployments.GetMuRunningNoSse, MuDeployment },
            { Snapshots.Deployments.GetMuStoppedNoSse, MuDeployment },
            { Snapshots.Deployments.GetMuRestartedNoSse, MuDeployment },
            // the deployment created through the API, scaled to two units
            { Snapshots.Deployments.GetMuScaledNoSse, ApiMuDeployment }
        };

    [Fact]
    public async Task ScaleDeployment_Mu_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.ScaleMuNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.ScaleDeploymentAsync(ApiMuDeployment, testCase.RequestModel);

        // Assert
        // the scaling is asynchronous: the target capacity is answered at once, the units follow
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task ListDeployments_Mu_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.MuNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var list = await client.ListDeploymentsAsync(pageNo: 1, pageSize: 20);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, list);
    }

    [Fact]
    public async Task UpdateDeployment_Mu_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.UpdateMuNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.UpdateDeploymentAsync(MuDeployment, testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task UpdateDeploymentConfig_Mu_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.UpdateConfigMuNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.UpdateDeploymentConfigAsync(MuDeployment, testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Theory]
    [MemberData(nameof(ScaleMuRejectedNoSseData))]
    public async Task ScaleDeployment_Mu_Rejected_ExceptionAsync(
        RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeError> testCase,
        int status)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ScaleDeploymentAsync(MuDeployment, testCase.RequestModel);

        // Assert
        // the region holds no spare unit, and a stopped deployment cannot be scaled at all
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

    public static TheoryData<RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeError>, int> ScaleMuRejectedNoSseData
        => new()
        {
            // a running deployment: the stock limit is answered with status 429
            { Snapshots.Deployments.ScaleMuStockLimitNoSse, 429 },
            { Snapshots.Deployments.ScaleMuStoppedNoSse, 400 }
        };

    [Theory]
    [MemberData(nameof(MuActionNoSseData))]
    public async Task DeploymentActions_Mu_SuccessAsync(
        RequestSnapshot<DashScopeDeployment> testCase,
        Func<IDashScopeClient, string, Task<DashScopeDeployment>> action)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await action(client, MuDeployment);

        // Assert
        // the stop, the start and the delete carry no payload and answer the deployment in the
        // status it goes through
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    public static TheoryData<RequestSnapshot<DashScopeDeployment>, Func<IDashScopeClient, string, Task<DashScopeDeployment>>>
        MuActionNoSseData
        => new()
        {
            { Snapshots.Deployments.StopMuNoSse, (client, code) => client.StopDeploymentAsync(code) },
            { Snapshots.Deployments.StartMuNoSse, (client, code) => client.StartDeploymentAsync(code) },
            { Snapshots.Deployments.DeleteMuNoSse, (client, code) => client.DeleteDeploymentAsync(code) }
        };

    [Fact]
    public async Task ListRoutingModelVersions_NoSse_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.RoutingModelVersionsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var versions = await client.ListRoutingModelVersionsAsync(pageNo: 1, pageSize: 50);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, versions);
    }

    [Fact]
    public async Task CreateDeployment_Mr_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.CreateMrNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.CreateDeploymentAsync(testCase.RequestModel);

        // Assert
        // the routing config is the only payload of the mr plan, and the deployment runs at once
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task GetDeployment_Mr_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.GetMrNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.GetDeploymentAsync(MrDeployment);

        // Assert
        // the lookup answers the offline models of the routing version in the config
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task ListDeployments_Mr_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.ListMrNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var list = await client.ListDeploymentsAsync(pageNo: 1, pageSize: 10, plan: "mr");

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, list);
    }

    [Fact]
    public async Task UpdateDeployment_Mr_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.UpdateMrNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.UpdateDeploymentAsync(MrDeployment, testCase.RequestModel);

        // Assert
        // the routing config replaces the saved one as a whole
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Fact]
    public async Task DeleteDeployment_Mr_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.Deployments.DeleteMrNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.DeleteDeploymentAsync(MrDeployment);

        // Assert
        // the routing service is deleted right from the running status
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }
}
