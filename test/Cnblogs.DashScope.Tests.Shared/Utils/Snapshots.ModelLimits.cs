using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class ModelLimits
    {
        private const string DefaultWorkspaceId = "llm-lposod7dkhzvfgmy";

        // the workspace of the update cases: the default workspace of an API key cannot be updated
        private const string SubWorkspaceId = "ws-ymg3jekq3fegyjk4";

        // The first page with a page size of two: the chat models carry usage limits only.
        public static readonly RequestSnapshot<DashScopeModelLimitList> FirstNoSse = new(
            "list-model-limits",
            new DashScopeModelLimitList(
                "939c7cb1-7812-9965-b7d0-31712915fd59",
                new DashScopeModelQuotaPage(
                    381,
                    1,
                    2,
                    new List<DashScopeModelQuota>
                    {
                        new DashScopeModelQuota(
                            "qwen4-max",
                            DefaultWorkspaceId,
                            new DashScopeRateLimit(null, null, 500000, "total_tokens", 6, null, null),
                            null),
                        new DashScopeModelQuota(
                            "qwen3.8-max",
                            DefaultWorkspaceId,
                            new DashScopeRateLimit(null, null, 500000, "total_tokens", 6, null, null),
                            null)
                    })));

        // The lookup of one model by id: the asynchronous video model carries request and
        // asynchronous task limits instead of a usage limit.
        public static readonly RequestSnapshot<DashScopeModelLimitList> ByModelNoSse = new(
            "list-model-limits-by-model",
            new DashScopeModelLimitList(
                "baf3cd25-be06-9e13-9e22-bf38f0b02904",
                new DashScopeModelQuotaPage(
                    1,
                    1,
                    20,
                    new List<DashScopeModelQuota>
                    {
                        new DashScopeModelQuota(
                            "wan2.6-i2v-flash",
                            DefaultWorkspaceId,
                            new DashScopeRateLimit(5, 1, null, null, null, 500, 5),
                            null)
                    })));

        // The fuzzy name search of the official docs example, two models per page.
        public static readonly RequestSnapshot<DashScopeModelLimitList> FilteredNoSse = new(
            "list-model-limits-filtered",
            new DashScopeModelLimitList(
                "92162f4e-2ddd-95ba-afd9-b0d567f0efa3",
                new DashScopeModelQuotaPage(
                    67,
                    1,
                    2,
                    new List<DashScopeModelQuota>
                    {
                        new DashScopeModelQuota(
                            "qwen3.8-flash",
                            DefaultWorkspaceId,
                            new DashScopeRateLimit(null, null, 500000, "total_tokens", 6, null, null),
                            null),
                        new DashScopeModelQuota(
                            "qwen3.8-omni-flash",
                            DefaultWorkspaceId,
                            new DashScopeRateLimit(null, null, 200000, "total_tokens", 6, null, null),
                            null)
                    })));

        // The lookup of a model with a workspace level limit, the overlay case below sets it right
        // before this capture. The service fills the usage limit field in.
        public static readonly RequestSnapshot<DashScopeModelLimitList> WithWorkspaceLimitNoSse = new(
            "list-model-limits-with-workspace-limit",
            new DashScopeModelLimitList(
                "6e1cd0e6-067d-9dec-85e0-df09052b4869",
                new DashScopeModelQuotaPage(
                    1,
                    1,
                    20,
                    new List<DashScopeModelQuota>
                    {
                        new DashScopeModelQuota(
                            "qwen-plus",
                            SubWorkspaceId,
                            new DashScopeRateLimit(15000, 30, 2500000, "total_tokens", 30, null, null),
                            new DashScopeRateLimit(60, 60, 100000, "total_tokens", 60, null, null))
                    })));

        // The overlay sets QPM and TPM of a model, the update answers the request id only.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeModelLimitsUpdateResult>
            UpdateOverlayNoSse = new(
                "update-model-limits",
                new List<DashScopeUpdateModelLimit>
                {
                    new DashScopeUpdateModelLimit(
                        "qwen-plus",
                        "OVERLAY",
                        60,
                        60,
                        100000,
                        60)
                },
                new DashScopeModelLimitsUpdateResult("b9713f57-824a-9b6e-87cc-7181784796d2"));

        // The deletion item carries the model and the operation only.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeModelLimitsUpdateResult>
            UpdateDeleteNoSse = new(
                "update-model-limits-delete",
                new List<DashScopeUpdateModelLimit> { new DashScopeUpdateModelLimit("qwen-plus", "DELETE") },
                new DashScopeModelLimitsUpdateResult("c84b2d9b-9c96-949e-b504-b4532713926d"));

        // Both rejections are answered with status 200 and success false, the client has to turn
        // them into an exception that keeps the error detail.

        // The default workspace of an API key cannot be updated, the service reports the workspace
        // as invalid.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeError>
            UpdateDefaultWorkspaceNoSse = new(
                "update-model-limits-default-workspace",
                new List<DashScopeUpdateModelLimit>
                {
                    new DashScopeUpdateModelLimit(
                        "qwen-plus",
                        "OVERLAY",
                        60,
                        60,
                        100000,
                        60)
                },
                new DashScopeError
                {
                    Code = "10110400",
                    Message = "Invalid request parameter: workspaceId",
                    RequestId = "92a085b4-27b1-9a92-a8c8-64bdfc0fea7c"
                });

        // The documented TPM exemption rule: a usage limit needs an existing request limit.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelLimit>, DashScopeError>
            UpdateUsageLimitOnlyNoSse = new(
                "update-model-limits-usage-limit-only",
                new List<DashScopeUpdateModelLimit>
                {
                    new DashScopeUpdateModelLimit("qwen-plus", "OVERLAY", null, null, 100000, 60)
                },
                new DashScopeError
                {
                    Code = "10110400",
                    Message =
                        "Current operation is denied: Cannot set TPM without QPM for model qwen-plus: "
                        + "no existing QPM limit, please set QPM first",
                    RequestId = "e37c30fa-b768-951c-813f-35ac01654363"
                });
    }
}
