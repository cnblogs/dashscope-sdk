using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The authorization update of one model, see
/// https://docs.bailian.console.aliyun.com/zh/model-studio/update-model-permissions. A member
/// that is null keeps the current authorization of the model.
/// </summary>
/// <param name="Model">The model id to update, e.g. <c>qwen-plus</c>. An unknown model is rejected.</param>
/// <param name="Inference"><c>true</c> authorizes the workspace to call the model, <c>false</c> revokes the authorization.</param>
/// <param name="FineTune"><c>true</c> authorizes the workspace to fine tune the model, <c>false</c> revokes the authorization.
/// Its wire name is <c>finetune</c> while the list answers it as <c>fine_tune</c>.</param>
/// <param name="Deploy"><c>true</c> authorizes the workspace to deploy the model, <c>false</c> revokes the authorization.</param>
public record DashScopeUpdateModelPermission(
    string Model,
    bool? Inference = null,
    [property: JsonPropertyName("finetune")] bool? FineTune = null,
    bool? Deploy = null);
