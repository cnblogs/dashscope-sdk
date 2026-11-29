using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class ThroughputReservationSerializationTests
{
    private const string Code = "qwen3.7-flash-2026-07-15-4e04bf3c9867";
    private const string InstanceId = "sfm_deployment_public_cn4e04bf3c9867";

    [Fact]
    public async Task CreateDeployment_ThroughputReservationBelowMinimum_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.CreateInvalidCapacityNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.CreateDeploymentAsync(testCase.RequestModel);

        // Assert
        // the service counts tokens a minute, the documentation calls the unit kTPM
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
    public async Task CreateDeployment_ThroughputReservationMinimum_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.CreateNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.CreateDeploymentAsync(testCase.RequestModel);

        // Assert
        // the plan is the same route as the model deployments, the request carries the tier and
        // the capacity instead of a template
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && Checkers.IsJsonEquivalent(r.Content!, testCase.GetRequestJson(sse))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    [Theory]
    [MemberData(nameof(GetNoSseData))]
    public async Task GetDeployment_ThroughputReservation_SuccessAsync(RequestSnapshot<DashScopeDeployment> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.GetDeploymentAsync(Code);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }

    public static TheoryData<RequestSnapshot<DashScopeDeployment>> GetNoSseData
        => new()
        {
            // while the purchase is being processed
            Snapshots.ThroughputReservations.GetPendingNoSse,
            // thirteen minutes after the creation
            Snapshots.ThroughputReservations.GetRunningNoSse,
            // once the capacity instance was released
            Snapshots.ThroughputReservations.GetStoppedNoSse
        };

    [Fact]
    public async Task ListDeployments_ThroughputReservations_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.ListPendingNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var page = await client.ListDeploymentsAsync(new DeploymentsQuery { PageNo = 1, PageSize = 10, Plan = "ptu" });

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, page);
    }

    [Theory]
    [MemberData(nameof(ListInstancesNoSseData))]
    public async Task ListCapacityInstances_NoSse_SuccessAsync(RequestSnapshot<DashScopeCapacityInstanceList> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var page = await client.ListCapacityInstancesAsync(Code, new CapacityInstancesQuery { PageNo = 1, PageSize = 20 });

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, page);
    }

    public static TheoryData<RequestSnapshot<DashScopeCapacityInstanceList>> ListInstancesNoSseData
        => new()
        {
            Snapshots.ThroughputReservations.ListInstancesCreatingNoSse,
            Snapshots.ThroughputReservations.ListInstancesRunningNoSse,
            Snapshots.ThroughputReservations.ListInstancesReleasedNoSse
        };

    [Theory]
    [MemberData(nameof(GetInstanceNoSseData))]
    public async Task GetCapacityInstance_NoSse_SuccessAsync(RequestSnapshot<DashScopeCapacityInstance> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var instance = await client.GetCapacityInstanceAsync(Code, InstanceId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, instance);
    }

    public static TheoryData<RequestSnapshot<DashScopeCapacityInstance>> GetInstanceNoSseData
        => new()
        {
            Snapshots.ThroughputReservations.GetInstanceCreatingNoSse,
            Snapshots.ThroughputReservations.GetInstanceRunningNoSse,
            Snapshots.ThroughputReservations.GetInstanceReleasedNoSse
        };

    [Theory]
    [MemberData(nameof(GetOperationNoSseData))]
    public async Task GetCapacityOperation_NoSse_SuccessAsync(RequestSnapshot<DashScopeCapacityOperation> testCase)
    {
        // Arrange
        const bool sse = false;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var operation = await client.GetCapacityOperationAsync(
            Code,
            testCase.ResponseModel.Output.OperationId!);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, operation);
    }

    public static TheoryData<RequestSnapshot<DashScopeCapacityOperation>> GetOperationNoSseData
        => new()
        {
            Snapshots.ThroughputReservations.GetOperationProcessingNoSse,
            Snapshots.ThroughputReservations.GetOperationSucceededNoSse,
            Snapshots.ThroughputReservations.GetOperationDeleteNoSse
        };

    [Fact]
    public async Task UpdateThroughputReservationOverflowStrategy_Running_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.UpdateOverflowStrategyNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.UpdateOverflowStrategyAsync(Code, "disable");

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
    public async Task UpdateThroughputReservationOverflowStrategy_Pending_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.UpdateOverflowStrategyPendingNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.UpdateOverflowStrategyAsync(Code, "disable");

        // Assert
        // the strategy may only be changed once the reservation runs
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
    public async Task ScaleCapacityInstance_Quota_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.ScaleInstanceNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ScaleCapacityInstanceAsync(Code, InstanceId, testCase.RequestModel);

        // Assert
        // the account may not buy more capacity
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
    public async Task RenewCapacityInstance_PostPaid_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.RenewInstanceNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.RenewCapacityInstanceAsync(Code, InstanceId, testCase.RequestModel);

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
    public async Task AddCapacityInstance_Quota_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.AddInstanceRateLimitedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.AddCapacityInstanceAsync(Code, testCase.RequestModel);

        // Assert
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
    public async Task RenewThroughputReservation_PostPaid_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.RenewReservationNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.RenewThroughputReservationAsync(Code, testCase.RequestModel);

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
    public async Task ScaleDeployment_ThroughputReservationBelowMinimum_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.ScaleReservationBelowMinimumNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.ScaleDeploymentAsync(Code, testCase.RequestModel);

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
    public async Task GetCapacityOperation_InvalidId_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.GetOperationInvalidIdNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetCapacityOperationAsync(Code, "abc");

        // Assert
        // an id with letters in it fails inside the service instead of being rejected as unknown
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
    public async Task DeleteCapacityInstance_Running_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.DeleteInstanceNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var operation = await client.DeleteCapacityInstanceAsync(Code, InstanceId, "sdk-test");

        // Assert
        // the reason goes to the query string, the release carries no payload
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, operation);
    }

    [Fact]
    public async Task DeleteDeployment_RunningThroughputReservation_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.DeleteReservationRunningNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.DeleteDeploymentAsync(Code);

        // Assert
        // a model code may only be deleted once it is stopped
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
    public async Task GetDeployment_DeletedThroughputReservation_ExceptionAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.GetDeletedNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var act = async () => await client.GetDeploymentAsync(Code);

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
    public async Task DeleteDeployment_StoppedThroughputReservation_SuccessAsync()
    {
        // Arrange
        const bool sse = false;
        var testCase = Snapshots.ThroughputReservations.DeleteReservationNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(sse, testCase);

        // Act
        var deployment = await client.DeleteDeploymentAsync(Code);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(r
                => r.Method == testCase.GetRequestMethod(sse)
                   && ("/api/v1" + r.RequestUri!.PathAndQuery) == testCase.GetRequestPathAndQuery(sse)
                   && r.Content == null),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, deployment);
    }
}
