using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class Deployments
    {
        private const string LoRaModel = "qwen3-8b-ft-202611291620-3f11";
        private const string LoRaDeployment = "qwen3-8b-d387a33bff5c";
        private const string MuDeployment = "text-embedding-v4-068d46098c9b-1129";
        private const string UnknownDeployment = "nonexistent-deployment";
        private const string MrDeployment = "auto-model-3452d090";
        private const string RoutingVersion = "model-router-20261210";

        // The first page of the base model catalog with a page size of six: the two flagship
        // models are PTU v2 only, the third is a model unit model whose single template is
        // answered once per charge type it can be bought with.
        public static readonly RequestSnapshot<DashScopeDeployableModelList> ModelsNoSse = new(
            "list-deployable-models",
            new DashScopeDeployableModelList(
                "38ff585e-8e9e-93f0-9c02-32b5f65c5282",
                new DashScopeDeployableModelPage(
                    new List<DashScopeDeployableModel>
                    {
                        new("qwen4-max", new List<DashScopeDeploymentPlan> { new("ptu_v2", null) }),
                        new("deepseek-v4.1-flash", new List<DashScopeDeploymentPlan> { new("ptu_v2", null) }),
                        new(
                            "glm-4.7-flash",
                            new List<DashScopeDeploymentPlan>
                            {
                                new(
                                    "mu",
                                    new List<DashScopeDeploymentTemplate>
                                    {
                                        PdSeparatedMu3Template("pre_paid"),
                                        PdSeparatedMu3Template("post_paid")
                                    })
                            })
                    },
                    1,
                    6,
                    65)));

        // The custom models of the account, two models tuned from qwen3-8b: a full parameter
        // tuned one, served by a model unit deployment only, and a LoRA one, served by the
        // shared LoRA deployment too. Both are deployed on one MU5 by the same custom template,
        // which carries no initial capacity.
        public static readonly RequestSnapshot<DashScopeDeployableModelList> CustomModelsNoSse = new(
            "list-deployable-models-custom",
            new DashScopeDeployableModelList(
                "a09830c4-7569-9255-bc53-c5b1c719af78",
                new DashScopeDeployableModelPage(
                    new List<DashScopeDeployableModel>
                    {
                        new(
                            "qwen3-8b-sdkcnb-ft-202611291620-0c17",
                            new List<DashScopeDeploymentPlan> { CustomMuPlan() }),
                        new(
                            LoRaModel,
                            new List<DashScopeDeploymentPlan>
                            {
                                new("lora", null),
                                CustomMuPlan()
                            })
                    },
                    1,
                    100,
                    2)));

        // The DTU purchase templates of the first model: the stock keeping units and the
        // throughput they are bought in. There is no quota to buy (max is zero), and the
        // templates carry neither an id nor roles.
        public static readonly RequestSnapshot<DashScopeDeployableModelList> DtuModelsNoSse = new(
            "list-deployable-models-dtu",
            new DashScopeDeployableModelList(
                "6f9bf453-388e-9072-ae7e-5cbcbd55d61a",
                new DashScopeDeployableModelPage(
                    new List<DashScopeDeployableModel>
                    {
                        new(
                            "qwen3.8-flash",
                            new List<DashScopeDeploymentPlan>
                            {
                                new(
                                    "dtu",
                                    new List<DashScopeDeploymentTemplate>
                                    {
                                        DtuTemplate(
                                            "sku-qwen3.8-flash-custom",
                                            "tmpl-qwen3.8-flash-fwiem59d",
                                            "兼容后训练模型离线量化后部署",
                                            "[兼容后训练模型部署使用离线FP8量化,先使用百炼模型压缩功能][基模部署使用开源离线FP8量化模型资源][1M上下文]",
                                            1272000,
                                            152000,
                                            1272,
                                            152,
                                            3659),
                                        DtuTemplate(
                                            "sku-qwen3.8-flash-efficient",
                                            "tmpl-qwen3.8-flash-brftuojm",
                                            "轻量部署",
                                            "轻量部署配置，满足常规上下文支持与基本吞吐能力",
                                            580000,
                                            72000,
                                            580,
                                            72,
                                            2296)
                                    })
                            })
                    },
                    1,
                    1,
                    18)));

        // The account holds no deployment.
        public static readonly RequestSnapshot<DashScopeDeploymentList> EmptyNoSse = new(
            "list-deployments",
            new DashScopeDeploymentList(
                "e17137fb-4af4-902e-9b07-0de2125c2d6f",
                new DashScopeDeploymentPage(1, 10, 0, new List<DashScopeDeploymentOutput>())));

        // The plan filter of the throughput reservations, none exists.
        public static readonly RequestSnapshot<DashScopeDeploymentList> EmptyThroughputReservationsNoSse = new(
            "list-deployments-ptu",
            new DashScopeDeploymentList(
                "5873a6e7-4466-93bd-8aad-5cbe9bfab636",
                new DashScopeDeploymentPage(1, 10, 0, new List<DashScopeDeploymentOutput>())));

        // The LoRA model deployed with the lora plan: the deployment is free and billed by the
        // tokens it is called with. The model code is generated, the initial status is pending.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeDeployment>
            CreateLoRaNoSse = new(
                "create-deployment-lora",
                new DashScopeCreateDeploymentRequest
                {
                    ModelName = LoRaModel,
                    Plan = "lora",
                    Capacity = 1,
                    Name = "sdk-text-lora"
                },
                new DashScopeDeployment(
                    "2232ac3f-e2a1-9c98-9df2-2bfdf9f9d360",
                    LoRaDeploymentOutput("PENDING")));

        // The same deployment a moment later: the lookup rounds the times to seconds and
        // answers an empty throughput tier.
        public static readonly RequestSnapshot<DashScopeDeployment> GetLoRaPendingNoSse = new(
            "get-deployment-lora-pending",
            new DashScopeDeployment(
                "9099f46c-f2c4-9dbe-946a-68c059cff8d6",
                LoRaDeploymentOutput("PENDING") with
                {
                    GmtCreate = new DateTime(2026, 11, 29, 16, 57, 40),
                    GmtModified = new DateTime(2026, 11, 29, 16, 57, 40),
                    PtuServiceTier = string.Empty
                }));

        // Deleting the deployment, still pending almost three hours after its creation: the
        // deletion is accepted and answered with the deployment in the deleting status. The
        // modified time carries one fractional digit here, the lookup rounds to seconds.
        public static readonly RequestSnapshot<DashScopeDeployment> DeleteLoRaNoSse = new(
            "delete-deployment-lora",
            new DashScopeDeployment(
                "b99a51e6-ac68-99d7-8788-a79392fbe043",
                LoRaDeploymentOutput("DELETING") with
                {
                    GmtCreate = new DateTime(2026, 11, 29, 16, 57, 40),
                    GmtModified = new DateTime(2026, 11, 29, 19, 44, 3, 100),
                    PtuServiceTier = string.Empty
                }));

        // The model unit deployment of the captures: an embedding model on one MU5, created in
        // the console at 20:57. Two minutes later it is still deploying, nothing is ready.
        public static readonly RequestSnapshot<DashScopeDeployment> GetMuDeployingNoSse = new(
            "get-deployment-mu-deploying",
            new DashScopeDeployment(
                "7c4e140b-741c-96de-9ecb-cca32d6a29b7",
                MuDeploymentOutput("DEPLOYING") with { GmtModified = new DateTime(2026, 11, 29, 20, 57, 31) }));

        // Ten minutes after its creation the deployment runs: the unit is ready and the limits
        // of the template are answered.
        public static readonly RequestSnapshot<DashScopeDeployment> GetMuRunningNoSse = new(
            "get-deployment-mu-running",
            new DashScopeDeployment(
                "ad0c7874-ef25-97f5-9b49-61b633819ce6",
                MuDeploymentOutput("RUNNING") with { GmtModified = new DateTime(2026, 11, 29, 21, 7, 12) }));

        // The list while the deployment runs, answered with the same members as the lookup.
        public static readonly RequestSnapshot<DashScopeDeploymentList> MuNoSse = new(
            "list-deployments-mu",
            new DashScopeDeploymentList(
                "d001aa35-f912-9d1a-8732-1362592fd37e",
                new DashScopeDeploymentPage(
                    1,
                    20,
                    1,
                    new List<DashScopeDeploymentOutput>
                    {
                        MuDeploymentOutput("RUNNING") with { GmtModified = new DateTime(2026, 11, 29, 21, 7, 12) }
                    })));

        // Scaling a running deployment to two units: accepted and answered with the scaling
        // status, the capacity of two while one unit is ready. On another deployment the same
        // request was refused: the region held no spare unit then, the status is 429 like a
        // throttling and the code names the stock.
        public static readonly RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeDeployment>
            ScaleMuNoSse = new(
                "scale-deployment-mu",
                new DashScopeScaleDeploymentRequest { Capacity = 2 },
                new DashScopeDeployment(
                    "19a2d8a9-3770-99e4-9a7b-0b6acdcb0c63",
                    MuDeploymentOutput("SCALING", "text-embedding-v4-0491d1eaf799", "sdk-mu5", 2, 1) with
                    {
                        GmtCreate = new DateTime(2026, 11, 29, 21, 47, 10),
                        GmtModified = new DateTime(2026, 11, 29, 21, 57, 36)
                    }));

        // The same deployment nine minutes later, running with both units.
        public static readonly RequestSnapshot<DashScopeDeployment> GetMuScaledNoSse = new(
            "get-deployment-mu-scaled",
            new DashScopeDeployment(
                "03843782-e710-986a-a0af-032e6b137662",
                MuDeploymentOutput("RUNNING", "text-embedding-v4-0491d1eaf799", "sdk-mu5", 2) with
                {
                    GmtCreate = new DateTime(2026, 11, 29, 21, 47, 10),
                    GmtModified = new DateTime(2026, 11, 29, 22, 6, 22)
                }));

        public static readonly RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeError>
            ScaleMuStockLimitNoSse = new(
                "scale-deployment-mu-stock-limit",
                new DashScopeScaleDeploymentRequest { Capacity = 2 },
                new DashScopeError
                {
                    Code = "StockLimit",
                    Message = "Deployments insufficient resource",
                    RequestId = "a24fc0f4-26e6-941a-ae82-40d92e4d2a1a"
                });

        // The limits of the running deployment change at once: the update route takes the
        // request limit under its rpm name and answers it as qpm.
        public static readonly RequestSnapshot<DashScopeUpdateDeploymentRequest, DashScopeDeployment>
            UpdateMuNoSse = new(
                "update-deployment-mu",
                new DashScopeUpdateDeploymentRequest { RpmLimit = 6000, TpmLimit = 6000000 },
                new DashScopeDeployment(
                    "55221c3d-ffd9-9553-b6cb-bd4ae8edd722",
                    MuDeploymentOutput("RUNNING") with
                    {
                        QpmLimit = 6000,
                        TpmLimit = 6000000,
                        GmtModified = new DateTime(2026, 11, 29, 21, 8, 13)
                    }));

        // The config route changes the limits of a model unit deployment too, although the
        // documentation reserves it for the DTU deployments.
        public static readonly RequestSnapshot<DashScopeUpdateDeploymentConfigRequest, DashScopeDeployment>
            UpdateConfigMuNoSse = new(
                "update-deployment-config-mu",
                new DashScopeUpdateDeploymentConfigRequest { QpmLimit = 3000, TpmLimit = 3000000 },
                new DashScopeDeployment(
                    "116e7bc5-1119-9877-8c9a-d90f18d839b0",
                    MuDeploymentOutput("RUNNING") with
                    {
                        QpmLimit = 3000,
                        TpmLimit = 3000000,
                        GmtModified = new DateTime(2026, 11, 29, 21, 8, 18)
                    }));

        // The stop is accepted and answered with the stopping status; a minute and a half later
        // the deployment is stopped and holds no capacity any more.
        public static readonly RequestSnapshot<DashScopeDeployment> StopMuNoSse = new(
            "stop-deployment-mu",
            new DashScopeDeployment(
                "f2b22922-bb9a-959e-afa4-cc1211531856",
                MuDeploymentOutput("STOPPING") with
                {
                    QpmLimit = 3000,
                    TpmLimit = 3000000,
                    GmtModified = new DateTime(2026, 11, 29, 21, 8, 18)
                }));

        public static readonly RequestSnapshot<DashScopeDeployment> GetMuStoppedNoSse = new(
            "get-deployment-mu-stopped",
            new DashScopeDeployment(
                "ea4558bb-f684-9160-8545-25e65cd981a9",
                MuDeploymentOutput("STOPPED") with
                {
                    QpmLimit = 3000,
                    TpmLimit = 3000000,
                    GmtModified = new DateTime(2026, 11, 29, 21, 9, 53)
                }));

        // A stopped deployment cannot be scaled.
        public static readonly RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeError>
            ScaleMuStoppedNoSse = new(
                "scale-deployment-mu-stopped",
                new DashScopeScaleDeploymentRequest { Capacity = 2 },
                new DashScopeError
                {
                    Code = "UnsupportedOperation",
                    Message = "Service is not running, cannot scale",
                    RequestId = "4780137f-5f9c-9b11-8773-86c97e17000e"
                });

        // The start puts the capacity back before the unit is ready; four minutes later the
        // deployment runs again.
        public static readonly RequestSnapshot<DashScopeDeployment> StartMuNoSse = new(
            "start-deployment-mu",
            new DashScopeDeployment(
                "3c70038c-bcc7-9c94-ac60-6f636754b554",
                MuDeploymentOutput("STARTING") with
                {
                    QpmLimit = 3000,
                    TpmLimit = 3000000,
                    GmtModified = new DateTime(2026, 11, 29, 21, 9, 53)
                }));

        public static readonly RequestSnapshot<DashScopeDeployment> GetMuRestartedNoSse = new(
            "get-deployment-mu-restarted",
            new DashScopeDeployment(
                "ff976d1e-b900-9e4b-850e-0e090abdbbb6",
                MuDeploymentOutput("RUNNING") with
                {
                    QpmLimit = 3000,
                    TpmLimit = 3000000,
                    GmtModified = new DateTime(2026, 11, 29, 21, 14, 23)
                }));

        // Deleting the running deployment was accepted, although the documentation allows the
        // deletion of a stopped or failed one only. The modified time carries milliseconds here.
        public static readonly RequestSnapshot<DashScopeDeployment> DeleteMuNoSse = new(
            "delete-deployment-mu",
            new DashScopeDeployment(
                "b739d8d3-89b9-9977-a77c-00aaa406bdf1",
                MuDeploymentOutput("DELETING") with
                {
                    QpmLimit = 3000,
                    TpmLimit = 3000000,
                    GmtModified = new DateTime(2026, 11, 29, 21, 14, 41, 579)
                }));

        // An unknown model code: the deployment routes answer a generic not found, the capacity
        // routes of the throughput reservations name the model code.
        public static readonly RequestSnapshot<DashScopeError> GetUnknownNoSse = new(
            "get-deployment-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "Not found.",
                RequestId = "84497157-50f3-9353-bfd9-f58db52ddfe9"
            });

        public static readonly RequestSnapshot<DashScopeError> ListCapacityInstancesUnknownNoSse = new(
            "list-capacity-instances-unknown",
            new DashScopeError
            {
                Code = "MODEL_CODE_NOT_FOUND",
                Message = "Model Code does not exist or is not accessible",
                RequestId = "c42f1ee3-fe07-9e91-ad45-1d4c6bf620fd"
            });

        public static readonly RequestSnapshot<DashScopeError> GetCapacityOperationUnknownNoSse = new(
            "get-capacity-operation-unknown",
            new DashScopeError
            {
                Code = "MODEL_CODE_NOT_FOUND",
                Message = "Model Code does not exist or is not accessible",
                RequestId = "87abe516-cc05-9603-b759-a0eb19eb3915"
            });

        // The account did not activate the model unit commodity, so no model unit deployment can
        // be created at all.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeError>
            CreateModelUnitNotActivatedNoSse = new(
                "create-deployment-mu-not-activated",
                new DashScopeCreateDeploymentRequest
                {
                    ModelName = "qwen3-4b",
                    Plan = "mu",
                    TemplateId = "MU5",
                    Capacity = 1,
                    Name = "sdk-mu5"
                },
                new DashScopeError
                {
                    Code = "AccessDenied",
                    Message = "Commodity not opened: Service not activated : sfm_modelunits_public_cn",
                    RequestId = "fdb66d29-6851-9b12-a04d-5d1fce518710"
                });

        // The commodity activated and its agreement accepted, the creation was still refused as
        // long as it carried the template id the documentation recommends, with a message that
        // blames the model: the same answer came for every model tried, with and without the
        // charge type, the display name and the suffix, while the console created a deployment
        // of this very model. Pass the deploy spec instead, see CreateMuNoSse.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeError>
            CreateModelUnitTemplateIdNoSse = new(
                "create-deployment-mu-template-id",
                new DashScopeCreateDeploymentRequest
                {
                    ModelName = "text-embedding-v4",
                    Plan = "mu",
                    TemplateId = "MU5",
                    Capacity = 1,
                    Name = "sdk-mu5"
                },
                new DashScopeError
                {
                    Code = "AccessDenied",
                    Message = "No access to model &#39;text-embedding-v4&#39; under plan &#39;mu&#39;",
                    RequestId = "c464798a-441d-96c3-a6d3-42ab8d8985e0"
                });

        // The same creation with the deploy spec instead of the template id: accepted, the
        // deployment starts in the pending status. The charge type is optional, the creation
        // went through without it as well. The times carry milliseconds here, the lookup rounds
        // them to seconds; the empty throughput tier is not answered yet.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeDeployment>
            CreateMuNoSse = new(
                "create-deployment-mu",
                new DashScopeCreateDeploymentRequest
                {
                    ModelName = "text-embedding-v4",
                    Plan = "mu",
                    DeploySpec = "MU5",
                    Capacity = 1,
                    ChargeType = "post_paid",
                    Name = "sdk-mu5"
                },
                new DashScopeDeployment(
                    "2b448c33-93da-906c-80e6-5f918b9bee3e",
                    MuDeploymentOutput("PENDING", "text-embedding-v4-0491d1eaf799", "sdk-mu5") with
                    {
                        GmtCreate = new DateTime(2026, 11, 29, 21, 47, 10, 321),
                        GmtModified = new DateTime(2026, 11, 29, 21, 47, 10, 321),
                        PtuServiceTier = null
                    }));

        // The change routes of a LoRA deployment: stopping and scaling are not supported by the
        // plan, the rate limit routes fail with an internal error.
        public static readonly RequestSnapshot<DashScopeError> StopLoRaNoSse = new(
            "stop-deployment-lora",
            new DashScopeError
            {
                Code = "UnsupportedOperation",
                Message = "Current plan does not support stopping service",
                RequestId = "5cfe52b8-5058-99f9-8ab4-3337cb29d590"
            });

        public static readonly RequestSnapshot<DashScopeScaleDeploymentRequest, DashScopeError>
            ScaleLoRaNoSse = new(
                "scale-deployment-lora",
                new DashScopeScaleDeploymentRequest { Capacity = 2 },
                new DashScopeError
                {
                    Code = "UnsupportedOperation",
                    Message = "Unsupported operation",
                    RequestId = "d1a6aff7-7053-9dc4-b6e9-ee8d2eb85847"
                });

        public static readonly RequestSnapshot<DashScopeUpdateDeploymentRequest, DashScopeError>
            UpdateLoRaNoSse = new(
                "update-deployment-lora",
                new DashScopeUpdateDeploymentRequest { RpmLimit = 10, TpmLimit = 20 },
                new DashScopeError
                {
                    Code = "InternalError",
                    Message = "Internal server error",
                    RequestId = "3061f307-cc5e-9985-90c8-bebb93dae00a"
                });

        public static readonly RequestSnapshot<DashScopeUpdateDeploymentConfigRequest, DashScopeError>
            UpdateConfigLoRaNoSse = new(
                "update-deployment-config-lora",
                new DashScopeUpdateDeploymentConfigRequest { QpmLimit = 10, TpmLimit = 20 },
                new DashScopeError
                {
                    Code = "InternalError",
                    Message = "Internal server error",
                    RequestId = "c8c3de91-d51f-9ac1-a3c6-7c51e66f5376"
                });

        // The routing model versions the account may route with: the latest one and its
        // predecessor, both serving both strategies, none of their candidates offline.
        public static readonly RequestSnapshot<DashScopeRoutingModelVersionList> RoutingModelVersionsNoSse = new(
            "list-routing-model-versions",
            new DashScopeRoutingModelVersionList(
                "11e3ed9c-afc6-9036-b2d4-ee647c1e9eb0",
                new DashScopeRoutingModelVersionPage(
                    1,
                    50,
                    2,
                    1,
                    new List<DashScopeRoutingModelVersion>
                    {
                        new(
                            "model-router-20261210",
                            new List<string> { "EFFECT_FIRST", "COST_FIRST" },
                            new List<string>
                            {
                                "qwen4-max",
                                "qwen3.8-flash",
                                "deepseek-v4-pro-0813",
                                "deepseek-v4.1-flash-1017",
                                "glm-5.3",
                                "kimi-k3.1-pro"
                            },
                            new List<string>()),
                        new(
                            "model-router-20260908",
                            new List<string> { "EFFECT_FIRST", "COST_FIRST" },
                            new List<string>
                            {
                                "qwen3.8-max",
                                "qwen3.8-flash",
                                "qwen3.7-plus",
                                "qwen3.7-flash",
                                "qwen3.7-max",
                                "deepseek-v4-pro-0813",
                                "deepseek-v4-flash-0731",
                                "kimi-k3",
                                "glm-5.2"
                            },
                            new List<string>())
                    })));

        // The model routing service of the captures: two candidates on the latest routing model
        // version, post-paid. It runs at once, the times carry milliseconds here, the lookup
        // rounds them to seconds.
        public static readonly RequestSnapshot<DashScopeCreateDeploymentRequest, DashScopeDeployment>
            CreateMrNoSse = new(
                "create-deployment-mr",
                new DashScopeCreateDeploymentRequest
                {
                    Name = "sdk-model-router",
                    Plan = "mr",
                    ChargeType = "post_paid",
                    RoutingConfig = MrRoutingConfig("EFFECT_FIRST")
                },
                new DashScopeDeployment(
                    "95aa2e94-f07e-9255-ac0c-98c3cf675786",
                    MrDeploymentOutput(
                        "RUNNING",
                        "EFFECT_FIRST",
                        new DateTime(2026, 12, 12, 13, 35, 18, 907),
                        new DateTime(2026, 12, 12, 13, 35, 18, 907))));

        // The lookup of the routing service: the offline models of the routing version are
        // answered in the routing config, an empty list while there is none.
        public static readonly RequestSnapshot<DashScopeDeployment> GetMrNoSse = new(
            "get-deployment-mr",
            new DashScopeDeployment(
                "502f22d8-a87a-9752-9a70-72a9921be58e",
                MrDeploymentOutput(
                    "RUNNING",
                    "EFFECT_FIRST",
                    new DateTime(2026, 12, 12, 13, 35, 19),
                    new DateTime(2026, 12, 12, 13, 35, 19),
                    offline: true)));

        // The list filtered by the mr plan: the routing config comes without the offline models.
        public static readonly RequestSnapshot<DashScopeDeploymentList> ListMrNoSse = new(
            "list-deployments-mr",
            new DashScopeDeploymentList(
                "a73afd92-78c1-970b-93eb-625dccaecda8",
                new DashScopeDeploymentPage(
                    1,
                    10,
                    1,
                    new List<DashScopeDeploymentOutput>
                    {
                        MrDeploymentOutput(
                            "RUNNING",
                            "EFFECT_FIRST",
                            new DateTime(2026, 12, 12, 13, 35, 19),
                            new DateTime(2026, 12, 12, 13, 35, 19))
                    })));

        // The routing config is replaced as a whole: the strategy switched to cost first, the
        // answer is the deployment with the new config. The modified time stayed the same here.
        public static readonly RequestSnapshot<DashScopeUpdateDeploymentRequest, DashScopeDeployment>
            UpdateMrNoSse = new(
                "update-deployment-mr",
                new DashScopeUpdateDeploymentRequest { RoutingConfig = MrRoutingConfig("COST_FIRST") },
                new DashScopeDeployment(
                    "ea3d66a2-d90c-9e8b-884e-39cd69224b96",
                    MrDeploymentOutput(
                        "RUNNING",
                        "COST_FIRST",
                        new DateTime(2026, 12, 12, 13, 35, 19),
                        new DateTime(2026, 12, 12, 13, 35, 19))));

        // The routing service is deleted right from the running status, answered with the
        // deployment in the deleted status.
        public static readonly RequestSnapshot<DashScopeDeployment> DeleteMrNoSse = new(
            "delete-deployment-mr",
            new DashScopeDeployment(
                "ebb1b378-411c-9f3a-98b1-3e5e52817a99",
                MrDeploymentOutput(
                    "DELETED",
                    "COST_FIRST",
                    new DateTime(2026, 12, 12, 13, 35, 19),
                    new DateTime(2026, 12, 12, 13, 35, 50))));

        // A PD separated system template: eight resource units per instance on both nodes, named
        // by the date it was created instead of a model unit type.
        private static DashScopeDeploymentTemplate PdSeparatedMu3Template(string chargeType)
        {
            var node = new DashScopeDeploymentRole("MU3", 8, 8);
            return new DashScopeDeploymentTemplate
            {
                TemplateName = "单机部署",
                ChargeType = chargeType,
                Roles = new Dictionary<string, DashScopeDeploymentRole> { ["prefill"] = node, ["decode"] = node },
                TemplateSource = "SYSTEM",
                TemplateType = "SEPERATED",
                TemplateId = "dps-20260305095455-tt8xmq",
                TemplateDesc = "极致性能部署，专为超长上下文、高吞吐实时推理设计，具备顶级计算密度与内存带宽，适合对延迟和吞吐有严苛要求的生产环境。",
                DeploySpec = "dps-20260305095455-tt8xmq"
            };
        }

        // The model unit plan of a custom model: one coupled template, answered once per charge
        // type it can be bought with.
        private static DashScopeDeploymentPlan CustomMuPlan()
        {
            return new DashScopeDeploymentPlan(
                "mu",
                new List<DashScopeDeploymentTemplate>
                {
                    CoupledCustomMu5Template("pre_paid"),
                    CoupledCustomMu5Template("post_paid")
                });
        }

        // The coupled template of a custom model: one MU5 per instance, no initial capacity.
        private static DashScopeDeploymentTemplate CoupledCustomMu5Template(string chargeType)
        {
            return new DashScopeDeploymentTemplate
            {
                TemplateName = "单机部署",
                ChargeType = chargeType,
                Roles = new Dictionary<string, DashScopeDeploymentRole>
                {
                    ["unified"] = new DashScopeDeploymentRole("MU5", 1, null)
                },
                TemplateSource = "CUSTOM",
                TemplateType = "COUPLED",
                TemplateId = "dps-20260507152559-uwgszm",
                TemplateDesc = "高性价比部署方案，在保证合理推理性能的同时优化单位成本，适合预算敏感但需稳定服务的中低负载场景。",
                DeploySpec = "dps-20260507152559-uwgszm"
            };
        }

        // A DTU template. The standard workload differs in the time to the first token only
        // between the two templates of the capture.
        private static DashScopeDeploymentTemplate DtuTemplate(
            string skuCode,
            string templateCode,
            string name,
            string description,
            long inputTpm,
            long outputTpm,
            long inputTpmUnit,
            long outputTpmUnit,
            double timeToFirstToken)
        {
            var site = new DashScopeServiceSite("asia-pacific-china", "中国内地");
            return new DashScopeDeploymentTemplate
            {
                SupportedServiceSites = new List<DashScopeServiceSite> { site },
                DisplayMeta = new DashScopeDisplayMeta(name, description),
                ChargeType = "pre_paid",
                DefaultServiceSite = site,
                OutputTpmQuota = new DashScopeTpmQuota(outputTpm, 0, outputTpm),
                StandardWorkload = new DashScopeStandardWorkload(
                    new List<DashScopeWorkloadTier>
                    {
                        new(new List<DashScopeWorkloadSpec>
                        {
                            new("tokens", "输入长度", 16000, "input_length"),
                            new("tokens", "输出长度", 2000, "output_length"),
                            new("ms", "TTFT", timeToFirstToken, "ttft"),
                            new("ms", "TPOT", 19, "tpot"),
                            new("%", "Cache命中率", 0, "cache_hit_rate")
                        })
                    },
                    new DashScopeTpmUnit("kTPM/单元", inputTpmUnit),
                    new DashScopeTpmUnit("kTPM/单元", outputTpmUnit)),
                TemplateType = "LLM",
                InputTpmQuota = new DashScopeTpmQuota(inputTpm, 0, inputTpm),
                SkuCode = skuCode,
                TemplateCode = templateCode
            };
        }

        // The LoRA deployment of the capture.
        private static DashScopeDeploymentOutput LoRaDeploymentOutput(string status)
        {
            return new DashScopeDeploymentOutput
            {
                Name = "sdk-text-lora",
                DeployedModel = LoRaDeployment,
                GmtCreate = new DateTime(2026, 11, 29, 16, 57, 39, 508),
                GmtModified = new DateTime(2026, 11, 29, 16, 57, 39, 508),
                Status = status,
                ModelName = LoRaModel,
                BaseModel = "qwen3-8b",
                WorkspaceId = "llm-lposod7dkhzvfgmy",
                ChargeType = "post_paid",
                Creator = "1493478651020171",
                Modifier = "1493478651020171",
                Plan = "lora",
                MuCapacity = new Dictionary<string, DashScopeMuCapacityNode>()
            };
        }

        // The model unit deployment of the captures with the limits of its template. The capacity
        // is answered on the deployment and once more per node: nothing is ready until the
        // deployment runs, a stopped deployment holds no capacity at all; a scaling deployment
        // names the units it is ready for so far.
        private static DashScopeDeploymentOutput MuDeploymentOutput(
            string status,
            string deployedModel = MuDeployment,
            string name = "test",
            int units = 1,
            int? ready = null)
        {
            var running = status is "RUNNING" or "STOPPING" or "DELETING";
            var capacity = status == "STOPPED" ? 0 : units;
            var readyCapacity = ready ?? (running ? units : 0);
            return new DashScopeDeploymentOutput
            {
                Name = name,
                DeployedModel = deployedModel,
                ModelName = "text-embedding-v4",
                BaseModel = "text-embedding-v4",
                Status = status,
                Capacity = capacity,
                ReadyCapacity = readyCapacity,
                BaseCapacity = 1,
                WorkspaceId = "llm-lposod7dkhzvfgmy",
                ChargeType = "post_paid",
                Creator = "1493478651020171",
                Modifier = "1493478651020171",
                Plan = "mu",
                ModelUnitSpec = "MU5",
                PtuServiceTier = string.Empty,
                QpmLimit = 600000,
                TpmLimit = 100000000,
                MuCapacity = new Dictionary<string, DashScopeMuCapacityNode>
                {
                    ["unified"] = new DashScopeMuCapacityNode(1, "MU5", readyCapacity, capacity)
                },
                GmtCreate = new DateTime(2026, 11, 29, 20, 57, 12),
                GmtModified = new DateTime(2026, 11, 29, 20, 57, 12)
            };
        }

        // The routing config of the captures: the two candidate models of the created service on
        // the routing model version it was created with. The offline models are answered by the
        // lookup only.
        private static DashScopeRoutingConfig MrRoutingConfig(string strategy, bool offline = false)
        {
            return new DashScopeRoutingConfig
            {
                RouteModelVersion = RoutingVersion,
                Strategy = strategy,
                CandidateModelIds = new List<string> { "qwen3.8-flash", "glm-5.3" },
                OfflineModelIds = offline ? new List<string>() : null
            };
        }

        // The model routing service of the captures. It holds neither a model nor capacity or
        // limits: the model name is the fixed auto-model, the code is what is called. The
        // offline models are answered by the lookup only.
        private static DashScopeDeploymentOutput MrDeploymentOutput(
            string status,
            string strategy,
            DateTime gmtCreate,
            DateTime gmtModified,
            bool offline = false)
        {
            return new DashScopeDeploymentOutput
            {
                Name = "sdk-model-router",
                DeployedModel = MrDeployment,
                ModelName = "auto-model",
                Status = status,
                WorkspaceId = "llm-lposod7dkhzvfgmy",
                ChargeType = "post_paid",
                Creator = "1493478651020171",
                Modifier = "1493478651020171",
                Plan = "mr",
                RoutingConfig = MrRoutingConfig(strategy, offline),
                GmtCreate = gmtCreate,
                GmtModified = gmtModified
            };
        }
    }
}
