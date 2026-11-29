using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class ThroughputReservations
    {
        private const string Code = "qwen3.7-flash-2026-07-15-4e04bf3c9867";
        private const string InstanceId = "sfm_deployment_public_cn4e04bf3c9867";
        private static readonly DateTimeOffset Created = new(2026, 11, 29, 9, 25, 51, TimeSpan.Zero);

        // The capacity of the request is below what the service sells: it counts tokens a minute
        // in steps of 10,000, although the documentation calls the unit kTPM.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeError>
            CreateInvalidCapacityNoSse = new(
                "create-throughput-reservation-invalid-capacity",
                new DashScopeCreateDeploymentRequest
                {
                    ModelName = "qwen3.7-flash-2026-07-15",
                    Plan = "ptu",
                    ServiceTier = "ptu_fast",
                    ChargeType = "post_paid",
                    Name = "sdk-ptu",
                    PtuCapacity = new DashScopePtuCapacity(200, 20)
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Invalid capacity (200), capacity must be increased at a step size of 10000",
                    RequestId = "6c8beea0-0fc5-9de0-a92a-6d80fcbb1138"
                });

        // A post-paid throughput reservation at the minimum capacity, billed from its creation.
        // The creation answers the model code, the capacity instance and the id of the capacity
        // operation it started.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeDeployment>
            CreateNoSse = new(
                "create-throughput-reservation",
                new DashScopeCreateDeploymentRequest
                {
                    ModelName = "qwen3.7-flash-2026-07-15",
                    Plan = "ptu",
                    ServiceTier = "ptu_fast",
                    ChargeType = "post_paid",
                    Name = "sdk-ptu",
                    PtuCapacity = new DashScopePtuCapacity(200000, 20000)
                },
                new DashScopeDeployment(
                    "5c1b4721-7479-91ed-9a13-76169c257b17",
                    Reservation("PENDING") with
                    {
                        GmtCreate = new DateTime(2026, 11, 29, 17, 25, 51, 225),
                        GmtModified = new DateTime(2026, 11, 29, 17, 25, 51, 225),
                        InstanceId = InstanceId,
                        OperationId = "55898"
                    }));

        // The lookup while the reservation is still being created: the times are rounded to
        // seconds, and neither the instance nor the operation is answered.
        public static readonly RequestSnapshot<DashScopeDeployment> GetPendingNoSse = new(
            "get-throughput-reservation",
            new DashScopeDeployment(
                "39e73e06-0d55-9571-8683-a4df83ad7a77",
                Reservation("PENDING")));

        // The plan filter of the deployments list: the pending reservation of the account.
        public static readonly RequestSnapshot<DashScopeDeploymentList> ListPendingNoSse = new(
            "list-throughput-reservations",
            new DashScopeDeploymentList(
                "c8ab21bb-ec8e-9a35-97c1-2da950452b47",
                new DashScopeDeploymentPage(
                    1,
                    10,
                    1,
                    new List<DashScopeDeploymentOutput> { Reservation("PENDING") })));

        // The capacity instance right after the purchase: it is being created, nothing is
        // effective yet, and no operation is allowed on it.
        public static readonly RequestSnapshot<DashScopeCapacityInstanceList> ListInstancesCreatingNoSse = new(
            "list-capacity-instances",
            new DashScopeCapacityInstanceList(
                "80565eb9-7bb7-9521-bec2-bcf6c3d52710",
                new DashScopeCapacityInstancePage(
                    new List<DashScopeCapacityInstanceOutput> { CreatingInstance() },
                    1,
                    1,
                    20,
                    1)));

        public static readonly RequestSnapshot<DashScopeCapacityInstance> GetInstanceCreatingNoSse = new(
            "get-capacity-instance",
            new DashScopeCapacityInstance(
                "29fab1ab-6a88-9742-a310-1c821170c912",
                CreatingInstance()));

        // The creation operation while it processes: it carries the request id of the creation,
        // and its times are answered in UTC with an offset.
        public static readonly RequestSnapshot<DashScopeCapacityOperation> GetOperationProcessingNoSse = new(
            "get-capacity-operation",
            new DashScopeCapacityOperation(
                "64ce39cd-8698-941e-a6ed-22925409778d",
                new DashScopeCapacityOperationOutput
                {
                    OperationId = "55898",
                    RequestId = "5c1b4721-7479-91ed-9a13-76169c257b17",
                    OperationType = "CREATE",
                    OperationStatus = "PROCESSING",
                    ModelServiceId = Code,
                    InstanceId = InstanceId,
                    CurrentStatus = "WAIT_TO_DEPLOY",
                    GmtCreated = Created
                }));

        // The overflow strategy can only be changed once the reservation runs.
        public static readonly RequestSnapshot<DashScopeError> UpdateOverflowStrategyPendingNoSse = new(
            "update-throughput-overflow-strategy-pending",
            new DashScopeError
            {
                Code = "InvalidParameter",
                Message = "Only running deployments support overflow policy update",
                RequestId = "eb6a2457-35d7-9e18-8764-9771c5a973df"
            });

        // Thirteen minutes after its creation the reservation runs.
        public static readonly RequestSnapshot<DashScopeDeployment> GetRunningNoSse = new(
            "get-throughput-reservation-running",
            new DashScopeDeployment(
                "ff054464-e992-906b-9e49-9f8d74dbdd8c",
                Reservation("RUNNING") with { GmtModified = new DateTime(2026, 11, 29, 17, 38, 43) }));

        public static readonly RequestSnapshot<DashScopeCapacityOperation> GetOperationSucceededNoSse = new(
            "get-capacity-operation-succeeded",
            new DashScopeCapacityOperation(
                "659fc4d1-37e5-97de-a428-e4c9381b44ba",
                new DashScopeCapacityOperationOutput
                {
                    OperationId = "55898",
                    RequestId = "5c1b4721-7479-91ed-9a13-76169c257b17",
                    OperationType = "CREATE",
                    OperationStatus = "SUCCEEDED",
                    ModelServiceId = Code,
                    InstanceId = InstanceId,
                    CurrentStatus = "RUNNING",
                    GmtCreated = Created,
                    GmtFinished = new DateTimeOffset(2026, 11, 29, 9, 38, 42, TimeSpan.Zero)
                }));

        // The instance once it runs: the bought capacity is effective, the instance may be
        // scaled and released. A post-paid instance can never be renewed.
        public static readonly RequestSnapshot<DashScopeCapacityInstance> GetInstanceRunningNoSse = new(
            "get-capacity-instance-running",
            new DashScopeCapacityInstance(
                "055f5dbd-1cee-9f00-b5ea-5540334c2de1",
                RunningInstance()));

        public static readonly RequestSnapshot<DashScopeCapacityInstanceList> ListInstancesRunningNoSse = new(
            "list-capacity-instances-running",
            new DashScopeCapacityInstanceList(
                "a7feb61f-f1fd-9fb3-8b12-ed564acf6a95",
                new DashScopeCapacityInstancePage(
                    new List<DashScopeCapacityInstanceOutput> { RunningInstance() },
                    1,
                    1,
                    20,
                    1)));

        // Turning the overflow off while the reservation runs. The response differs from the
        // lookup: the plan is answered as ptu_v2 and the capacity under the member names of the
        // quota.
        public static readonly RequestSnapshot<DashScopeDeployment> UpdateOverflowStrategyNoSse = new(
            "update-throughput-overflow-strategy",
            new DashScopeDeployment(
                "79520917-38a3-948f-b1c6-3baa464fe1ac",
                Reservation("RUNNING") with
                {
                    GmtModified = new DateTime(2026, 11, 29, 17, 39, 14),
                    Plan = "ptu_v2",
                    PtuCapacity = new DashScopePtuCapacity(null, null)
                    {
                        InputTpmQuota = 200000,
                        OutputTpmQuota = 20000
                    },
                    OverflowStrategy = "disable"
                }));

        // Scaling and adding a capacity instance were rejected: the account may not buy more
        // capacity. Unlike the throttling of the routes this is a quota of the account.
        public static readonly RequestSnapshot<DashScopeScaleCapacityInstanceRequest, DashScopeError>
            ScaleInstanceNoSse = new(
                "scale-capacity-instance",
                new DashScopeScaleCapacityInstanceRequest
                {
                    PtuCapacity = new DashScopePtuCapacity(210000, 21000),
                    OrderType = "UPGRADE"
                },
                new DashScopeError
                {
                    Code = "QuotaLimit",
                    Message = "Deployments quota limit",
                    RequestId = "bcd3ad62-6584-9536-87be-5204d997aea9"
                });

        public static readonly RequestSnapshot<DashScopeScaleCapacityInstanceRequest, DashScopeError>
            ScaleInstanceRateLimitedNoSse = new(
                "scale-capacity-instance-rate-limited",
                new DashScopeScaleCapacityInstanceRequest
                {
                    PtuCapacity = new DashScopePtuCapacity(210000, 21000),
                    OrderType = "UPGRADE"
                },
                new DashScopeError
                {
                    Code = "QuotaLimit",
                    Message = "Deployments quota limit",
                    RequestId = "7fd67390-5c13-9b21-b44d-fb7087c5f3c3"
                });

        // A post-paid instance cannot be renewed, on the instance route and on the older route
        // of the reservation alike.
        public static readonly RequestSnapshot<DashScopeRenewCapacityInstanceRequest, DashScopeError>
            RenewInstanceNoSse = new(
                "renew-capacity-instance",
                new DashScopeRenewCapacityInstanceRequest
                {
                    PrePaidInfo = new DashScopePrePaidInfo { Duration = 30, AutoRenewal = false }
                },
                new DashScopeError
                {
                    Code = "CAPACITY_INSTANCE_OPERATION_UNSUPPORTED",
                    Message = "post-paid capacity does not support renewal",
                    RequestId = "bc0a2047-bb28-961a-a1ab-81894a40fb64"
                });

        public static readonly RequestSnapshot<DashScopeRenewCapacityInstanceRequest, DashScopeError>
            RenewReservationNoSse = new(
                "renew-throughput-reservation",
                new DashScopeRenewCapacityInstanceRequest
                {
                    PrePaidInfo = new DashScopePrePaidInfo { Duration = 30, AutoRenewal = false }
                },
                new DashScopeError
                {
                    Code = "CAPACITY_INSTANCE_OPERATION_UNSUPPORTED",
                    Message = "post-paid capacity does not support renewal",
                    RequestId = "cd4adc91-3984-9d64-89de-b02cc56e6833"
                });

        public static readonly RequestSnapshot<DashScopeAddCapacityInstanceRequest, DashScopeError>
            AddInstanceRateLimitedNoSse = new(
                "add-capacity-instance-rate-limited",
                new DashScopeAddCapacityInstanceRequest
                {
                    BillingMethod = "POST_PAY",
                    PtuCapacity = new DashScopePtuCapacity(200000, 20000)
                },
                new DashScopeError
                {
                    Code = "QuotaLimit",
                    Message = "Deployments quota limit",
                    RequestId = "b00e51b1-4db0-9903-b3ea-fb43709d0f02"
                });

        // Scaling below the minimum capacity through the older route of the reservation.
        public static readonly RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeError>
            ScaleReservationBelowMinimumNoSse = new(
                "scale-throughput-reservation-below-minimum",
                new DashScopeScaleDeploymentRequest
                {
                    PtuCapacity = new DashScopePtuCapacity(190000, 19000),
                    OrderType = "DOWNGRADE"
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Capacity instance target violates PTUv2 capacity constraints",
                    RequestId = "77838ce3-6fb3-92da-83b6-7fee138c781c"
                });

        // An operation id with letters in it is not rejected as unknown but fails inside the
        // service, as the documentation warns.
        public static readonly RequestSnapshot<DashScopeError> GetOperationInvalidIdNoSse = new(
            "get-capacity-operation-invalid-id",
            new DashScopeError
            {
                Code = "InternalError",
                Message = "Internal server error!",
                RequestId = "bd42ade4-e863-9bbb-abfd-e868ecf6c94f"
            });

        // Releasing the running instance: the operation succeeded at once, the instance stopped
        // and is no longer billed.
        public static readonly RequestSnapshot<DashScopeCapacityOperation> DeleteInstanceNoSse = new(
            "delete-capacity-instance",
            new DashScopeCapacityOperation(
                "e28e56aa-1bfd-9b0d-955a-15b6bbb30e2e",
                new DashScopeCapacityOperationOutput
                {
                    OperationId = "55908",
                    RequestId = "e28e56aa-1bfd-9b0d-955a-15b6bbb30e2e",
                    OperationType = "DELETE",
                    OperationStatus = "SUCCEEDED",
                    ModelServiceId = Code,
                    InstanceId = InstanceId,
                    FromStatus = "RUNNING",
                    CurrentStatus = "STOPPED",
                    GmtCreated = new DateTimeOffset(2026, 11, 29, 9, 41, 2, TimeSpan.Zero),
                    GmtFinished = new DateTimeOffset(2026, 11, 29, 9, 41, 1, TimeSpan.Zero)
                }));

        // The released instance stays readable: it is deleted and stopped, nothing is effective
        // or configured any more, and no operation is allowed on it.
        public static readonly RequestSnapshot<DashScopeCapacityInstance> GetInstanceReleasedNoSse = new(
            "get-capacity-instance-released",
            new DashScopeCapacityInstance(
                "c1fbc9b9-b6fe-9f1b-b6b0-92542041372d",
                ReleasedInstance()));

        public static readonly RequestSnapshot<DashScopeCapacityInstanceList> ListInstancesReleasedNoSse = new(
            "list-capacity-instances-released",
            new DashScopeCapacityInstanceList(
                "49565568-a7e9-9652-aae2-e5a3c01f69e6",
                new DashScopeCapacityInstancePage(
                    new List<DashScopeCapacityInstanceOutput> { ReleasedInstance() },
                    1,
                    1,
                    20,
                    1)));

        // The reservation once its last capacity instance was released: it is stopped, and it is
        // not deleted by that.
        public static readonly RequestSnapshot<DashScopeDeployment> GetStoppedNoSse = new(
            "get-throughput-reservation-stopped",
            new DashScopeDeployment(
                "0ef1e73e-1c4b-9a63-992b-c9cd662b1fdf",
                Reservation("STOPPED") with
                {
                    GmtModified = new DateTime(2026, 11, 29, 17, 41, 2),
                    PtuCapacity = new DashScopePtuCapacity(0, 0)
                }));

        public static readonly RequestSnapshot<DashScopeCapacityOperation> GetOperationDeleteNoSse = new(
            "get-capacity-operation-delete",
            new DashScopeCapacityOperation(
                "8e5cd1cf-0552-951f-af83-d230d195dbc0",
                new DashScopeCapacityOperationOutput
                {
                    OperationId = "55908",
                    RequestId = "e28e56aa-1bfd-9b0d-955a-15b6bbb30e2e",
                    OperationType = "DELETE",
                    OperationStatus = "SUCCEEDED",
                    ModelServiceId = Code,
                    InstanceId = InstanceId,
                    FromStatus = "RUNNING",
                    CurrentStatus = "STOPPED",
                    GmtCreated = new DateTimeOffset(2026, 11, 29, 9, 41, 2, TimeSpan.Zero),
                    GmtFinished = new DateTimeOffset(2026, 11, 29, 9, 41, 1, TimeSpan.Zero)
                }));

        // Deleting the stopped reservation is asynchronous: it is answered in the deleting status.
        public static readonly RequestSnapshot<DashScopeDeployment> DeleteReservationNoSse = new(
            "delete-throughput-reservation",
            new DashScopeDeployment(
                "346382cc-e358-9207-912b-018eebbe0566",
                Reservation("DELETING") with
                {
                    GmtModified = new DateTime(2026, 11, 29, 17, 41, 26, 294),
                    PtuCapacity = new DashScopePtuCapacity(0, 0)
                }));

        // The deletion did not finish: two minutes later the model code was running again with
        // no capacity left, and a second deletion is rejected until the code is stopped.
        public static readonly RequestSnapshot<DashScopeError> DeleteReservationRunningNoSse = new(
            "delete-throughput-reservation-running",
            new DashScopeError
            {
                Code = "CAPACITY_INSTANCE_OPERATION_UNSUPPORTED",
                Message = "Model Code must be STOPPED before deletion",
                RequestId = "41597c66-74e7-92a1-a477-6a322f24a00e"
            });

        // The deletion after the model code was stopped: three minutes later the lookup is a
        // not found.
        public static readonly RequestSnapshot<DashScopeError> GetDeletedNoSse = new(
            "get-throughput-reservation-deleted",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "Not found.",
                RequestId = "771eadc7-c616-91af-a876-8b2b076f0fcd"
            });

        // The reservation of the captures: the fast tier of qwen3.7-flash bought post-paid with
        // the minimum capacity. The times of the deployment are the local time of the service.
        private static DashScopeDeploymentOutput Reservation(string status)
        {
            return new DashScopeDeploymentOutput
            {
                Name = "sdk-ptu",
                DeployedModel = Code,
                GmtCreate = new DateTime(2026, 11, 29, 17, 25, 51),
                GmtModified = new DateTime(2026, 11, 29, 17, 25, 51),
                Status = status,
                ModelName = "qwen3.7-flash-2026-07-15",
                BaseModel = "qwen3.7-flash-2026-07-15",
                WorkspaceId = "llm-lposod7dkhzvfgmy",
                ChargeType = "post_paid",
                Creator = "1493478651020171",
                Modifier = "1493478651020171",
                Plan = "ptu",
                PtuCapacity = new DashScopePtuCapacity(200000, 20000),
                PtuServiceTier = "ptu_fast",
                OverflowStrategy = "enable"
            };
        }

        // The capacity instance while the purchase is being processed.
        private static DashScopeCapacityInstanceOutput CreatingInstance()
        {
            return new DashScopeCapacityInstanceOutput
            {
                Status = "WAIT_TO_DEPLOY",
                Deleted = false,
                ModelServiceId = Code,
                ChargeType = "post_paid",
                DisplayStatus = "CREATING",
                EffectiveCapacity = new DashScopePtuCapacity(0, 0),
                ConfiguredCapacity = new DashScopePtuCapacity(200000, 20000),
                TargetCapacity = new DashScopePtuCapacity(200000, 20000),
                InstanceId = InstanceId,
                CanScale = false,
                CanRenew = false,
                CanEnableAutoRenew = false,
                CanDisableAutoRenew = false,
                CanDelete = false,
                GmtCreated = Created,
                GmtEffective = Created,
                GmtModified = Created
            };
        }

        // The instance once it runs.
        private static DashScopeCapacityInstanceOutput RunningInstance()
        {
            return CreatingInstance() with
            {
                Status = "RUNNING",
                DisplayStatus = "RUNNING",
                EffectiveCapacity = new DashScopePtuCapacity(200000, 20000),
                TargetCapacity = null,
                CanScale = true,
                CanDelete = true,
                GmtModified = new DateTimeOffset(2026, 11, 29, 9, 38, 42, TimeSpan.Zero)
            };
        }

        // The instance after it was released.
        private static DashScopeCapacityInstanceOutput ReleasedInstance()
        {
            return CreatingInstance() with
            {
                Status = "STOPPED",
                Deleted = true,
                DisplayStatus = "RELEASED",
                EffectiveCapacity = new DashScopePtuCapacity(0, 0),
                ConfiguredCapacity = new DashScopePtuCapacity(0, 0),
                TargetCapacity = null,
                GmtModified = new DateTimeOffset(2026, 11, 29, 9, 41, 1, TimeSpan.Zero),
                GmtDeleted = new DateTimeOffset(2026, 11, 29, 9, 41, 2, TimeSpan.Zero)
            };
        }
    }
}
