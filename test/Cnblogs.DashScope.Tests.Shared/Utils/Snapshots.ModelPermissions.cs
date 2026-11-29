using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class ModelPermissions
    {
        // Both endpoints only accept a key of a sub workspace, every case was captured with one.
        // The update cases drive one ordered flow (see CONTRIBUTING): CLOSE turns the one click
        // authorization off, the per model changes only take effect then, OPEN turns it on again.

        // The first page with a page size of two, captured while the one click authorization is
        // on: the authorizable scope answers whether the workspace is authorized for the model.
        public static readonly RequestSnapshot<DashScopeModelPermissionList> FirstNoSse = new(
            "list-model-permissions",
            new DashScopeModelPermissionList(
                "cbba5789-389a-95de-9a69-bcffa6c43885",
                new DashScopeModelPermissionPage(
                    441,
                    1,
                    2,
                    new List<DashScopeModelPermission>
                    {
                        new DashScopeModelPermission(
                            "qwen4-max",
                            "Qwen4-Max",
                            new DashScopeModelPermissionDetail(true, null, null)),
                        new DashScopeModelPermission(
                            "qwen3.8-max",
                            "Qwen3.8-Max",
                            new DashScopeModelPermissionDetail(true, null, null))
                    })));

        // The fuzzy name search: one of the two models is authorized for inference, the other is not.
        public static readonly RequestSnapshot<DashScopeModelPermissionList> ByNameNoSse = new(
            "list-model-permissions-by-name",
            new DashScopeModelPermissionList(
                "828b349a-1ffe-9ae7-bfbb-1c68580215ab",
                new DashScopeModelPermissionPage(
                    2,
                    1,
                    20,
                    new List<DashScopeModelPermission>
                    {
                        new DashScopeModelPermission(
                            "deepseek-v4-flash-0731",
                            "DeepSeek-V4-Flash-0731",
                            new DashScopeModelPermissionDetail(true, null, null)),
                        new DashScopeModelPermission(
                            "deepseek-v4-flash",
                            "DeepSeek-V4-Flash",
                            new DashScopeModelPermissionDetail(false, null, null))
                    })));

        // The authorized scope of the official docs example, captured after the grant case below:
        // qwen-plus is the only authorized model of the workspace then.
        public static readonly RequestSnapshot<DashScopeModelPermissionList> AuthorizedNoSse = new(
            "list-model-permissions-authorized",
            new DashScopeModelPermissionList(
                "e844be37-19fb-997e-90b8-6077988ef9a7",
                new DashScopeModelPermissionPage(
                    1,
                    1,
                    20,
                    new List<DashScopeModelPermission>
                    {
                        new DashScopeModelPermission(
                            "qwen-plus",
                            "Qwen-Plus",
                            new DashScopeModelPermissionDetail(true, null, null))
                    })));

        // The lookup of the granted model after the fine tuning case below: the list answers the
        // permission as fine_tune.
        public static readonly RequestSnapshot<DashScopeModelPermissionList> GrantedFineTuneNoSse = new(
            "list-model-permissions-fine-tune",
            new DashScopeModelPermissionList(
                "a7365f5b-cd7d-9674-9fa1-c5a58067d883",
                new DashScopeModelPermissionPage(
                    1,
                    1,
                    20,
                    new List<DashScopeModelPermission>
                    {
                        new DashScopeModelPermission(
                            "qwen-plus",
                            "Qwen-Plus",
                            new DashScopeModelPermissionDetail(true, true, null))
                    })));

        // The authorized scope of the model after the revoke case below: an empty page.
        public static readonly RequestSnapshot<DashScopeModelPermissionList> NotAuthorizedNoSse = new(
            "list-model-permissions-not-authorized",
            new DashScopeModelPermissionList(
                "ccf7838c-badd-93ad-a9b7-da687817a0fd",
                new DashScopeModelPermissionPage(0, 1, 20, new List<DashScopeModelPermission>())));

        // The default workspace of an API key is rejected by the endpoint with status 200 and
        // success false, the client has to turn it into an exception that keeps the error detail.
        public static readonly RequestSnapshot<DashScopeError> DefaultWorkspaceNoSse = new(
            "list-model-permissions-default-workspace",
            new DashScopeError
            {
                Code = "10110400",
                Message = "Invalid request parameter: workspaceId",
                RequestId = "b4fb7595-7e33-9bf6-b209-b3834f3bb227"
            });

        // The flow starts with turning the one click authorization off, it clears every inference
        // authorization of the workspace. The one click cases carry the switch only.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult>
            CloseNoSse = new(
                "update-model-permissions-close",
                null,
                new DashScopeModelPermissionsUpdateResult("22be682d-d60b-9984-9ad9-e60d199c7996"));

        // The per model grant of the inference authorization, the inline example of the docs.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult>
            UpdateNoSse = new(
                "update-model-permissions",
                new List<DashScopeUpdateModelPermission>
                {
                    new DashScopeUpdateModelPermission("qwen-plus", Inference: true)
                },
                new DashScopeModelPermissionsUpdateResult("acbc27aa-36df-9302-8f61-a1b99bdd47f6"));

        // The wire name of the fine tuning authorization is finetune, the list answers fine_tune.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult>
            FineTuneNoSse = new(
                "update-model-permissions-fine-tune",
                new List<DashScopeUpdateModelPermission>
                {
                    new DashScopeUpdateModelPermission("qwen-plus", FineTune: true)
                },
                new DashScopeModelPermissionsUpdateResult("612247ad-7fd2-92dc-8e50-f4ca6a14498c"));

        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult>
            RevokeFineTuneNoSse = new(
                "update-model-permissions-revoke-fine-tune",
                new List<DashScopeUpdateModelPermission>
                {
                    new DashScopeUpdateModelPermission("qwen-plus", FineTune: false)
                },
                new DashScopeModelPermissionsUpdateResult("e1eff70e-37e8-99ff-a31d-b2d72b70bae6"));

        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult>
            RevokeNoSse = new(
                "update-model-permissions-revoke",
                new List<DashScopeUpdateModelPermission>
                {
                    new DashScopeUpdateModelPermission("qwen-plus", Inference: false)
                },
                new DashScopeModelPermissionsUpdateResult("eb9672d3-5768-913a-9ac0-6f485ef6e35b"));

        // The flow ends with turning the one click authorization on again.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeModelPermissionsUpdateResult>
            OpenNoSse = new(
                "update-model-permissions-open",
                null,
                new DashScopeModelPermissionsUpdateResult("28be180c-eb2c-9429-a855-db0e063b4f03"));

        // An unknown model is rejected with status 200 and success false, the client has to turn
        // it into an exception that keeps the error detail.
        public static readonly RequestSnapshot<IReadOnlyList<DashScopeUpdateModelPermission>?, DashScopeError>
            UnknownModelNoSse = new(
                "update-model-permissions-unknown-model",
                new List<DashScopeUpdateModelPermission>
                {
                    new DashScopeUpdateModelPermission("qwen-xxx", Inference: true)
                },
                new DashScopeError
                {
                    Code = "10110438",
                    Message = "Model is not authorized for this workspace: qwen-xxx",
                    RequestId = "82cbd485-4d06-9420-a6e6-0794cf97fd6d"
                });
    }
}
