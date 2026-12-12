namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents the request payload for creating a deployment via
/// <see cref="IDashScopeClient.CreateDeploymentAsync"/>. One request type serves every plan, the
/// members a plan needs are optional and documented per plan.
/// </summary>
public class DashScopeCreateDeploymentRequest
{
    /// <summary>
    /// The model to deploy: a base model or a fine-tuned model, as
    /// <see cref="IDashScopeClient.ListDeployableModelsAsync"/> answers it. Required by every
    /// plan except <c>mr</c>, which takes none and is described by its
    /// <see cref="RoutingConfig"/> alone.
    /// </summary>
    public string? ModelName { get; set; }

    /// <summary>
    /// The plan, which decides the billing: <c>mu</c> (model units, by the hour they run),
    /// <c>lora</c> (a shared LoRA deployment, free, billed by the tokens), <c>ptu_v2</c> (preset
    /// throughput), <c>ptu</c> (a throughput reservation, the bought capacity is reached through
    /// its own model code), <c>dtu</c> (dedicated throughput, pre-paid only) or <c>mr</c> (model
    /// routing, post-paid only).
    /// </summary>
    public string Plan { get; set; } = string.Empty;

    /// <summary>
    /// The deployment template, e.g. <c>MU1</c>, the id <see cref="IDashScopeClient.ListDeployableModelsAsync"/>
    /// answers. Required by the <c>mu</c> plan according to the documentation, which marks
    /// <see cref="DeploySpec"/> as its deprecated predecessor. The live API refused every creation
    /// that carried it with a misleading <c>No access to model ... under plan 'mu'</c>: pass
    /// <see cref="DeploySpec"/> instead.
    /// </summary>
    public string? TemplateId { get; set; }

    /// <summary>
    /// The model unit spec of the <c>mu</c> plan, e.g. <c>MU5</c>, the
    /// <see cref="DashScopeDeploymentTemplate.DeploySpec"/> of the catalog entry (the same value
    /// as its <see cref="DashScopeDeploymentTemplate.TemplateId"/> for the templates named after a
    /// model unit type). The live API accepted the creation with it, with or without
    /// <see cref="ChargeType"/>.
    /// </summary>
    public string? DeploySpec { get; set; }

    /// <summary>
    /// The number of resource units, a multiple of the base capacity of the template. Required by
    /// the coupled (non PD separated) templates; a <c>lora</c> deployment takes 1 although the
    /// value has no effect.
    /// </summary>
    public int? Capacity { get; set; }

    /// <summary>
    /// The prefill capacity. Required by the PD separated templates.
    /// </summary>
    public int? PrefillCapacity { get; set; }

    /// <summary>
    /// The decode capacity. Required by the PD separated templates.
    /// </summary>
    public int? DecodeCapacity { get; set; }

    /// <summary>
    /// The name of the service as the console shows it. The model name is used when it is null.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The suffix of the model code the deployment gets, globally unique. A model may be deployed
    /// without a suffix the first time only.
    /// </summary>
    public string? Suffix { get; set; }

    /// <summary>
    /// How the deployment is paid: <c>post_paid</c> (the default) or <c>pre_paid</c>. The
    /// <c>dtu</c> plan and the standard tier of the throughput reservations are pre-paid only.
    /// </summary>
    public string? ChargeType { get; set; }

    /// <summary>
    /// The pre-paid purchase settings, required when <see cref="ChargeType"/> is
    /// <c>pre_paid</c>.
    /// </summary>
    public DashScopePrePaidInfo? PrePaidInfo { get; set; }

    /// <summary>
    /// Whether the model runs in the thinking mode, only some models support it.
    /// </summary>
    public bool? EnableThinking { get; set; }

    /// <summary>
    /// The maximum context length, only some models support it.
    /// </summary>
    public int? MaxContextLength { get; set; }

    /// <summary>
    /// The quantization precision of the deployment.
    /// </summary>
    public string? QuantizationPrecision { get; set; }

    /// <summary>
    /// The limit of requests a minute, only some models of the <c>mu</c> plan support it. The
    /// DTU rate limit configuration accepts <see cref="QpmLimit"/> as an alias.
    /// </summary>
    public long? RpmLimit { get; set; }

    /// <summary>
    /// The limit of requests a minute, an alias of <see cref="RpmLimit"/> for the DTU rate limit
    /// configuration. Pass one of the two.
    /// </summary>
    public long? QpmLimit { get; set; }

    /// <summary>
    /// The limit of tokens a minute, only some models support it.
    /// </summary>
    public long? TpmLimit { get; set; }

    /// <summary>
    /// The display name of the service, at most 50 characters. The <c>dtu</c> plan uses it, the
    /// other plans use <see cref="Name"/>.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// The stock keeping unit to buy, required by the <c>dtu</c> plan, answered by the DTU
    /// template of the model.
    /// </summary>
    public string? SkuCode { get; set; }

    /// <summary>
    /// The deployment template to buy, required by the <c>dtu</c> plan. It has to belong to the
    /// same template as <see cref="SkuCode"/>.
    /// </summary>
    public string? TemplateCode { get; set; }

    /// <summary>
    /// The throughput to buy, required by the <c>dtu</c> plan.
    /// </summary>
    public DashScopeDtuCapacity? DtuCapacity { get; set; }

    /// <summary>
    /// The throughput to buy, required by the <c>ptu</c> plan. The <c>ptu_v2</c> plan defaults to
    /// 10,000 input and 1,000 output tokens a minute when it is null.
    /// </summary>
    public DashScopePtuCapacity? PtuCapacity { get; set; }

    /// <summary>
    /// The tier of a throughput reservation: <c>ptu_fast</c> (the default, pre- and post-paid) or
    /// <c>ptu_default</c> (the standard tier, pre-paid only).
    /// </summary>
    public string? ServiceTier { get; set; }

    /// <summary>
    /// The generation configuration of a video generation model that was tuned with LoRA.
    /// </summary>
    public DashScopeDeploymentAigcConfig? AigcConfig { get; set; }

    /// <summary>
    /// The routing configuration of the <c>mr</c> plan (model routing): the routing model version
    /// with its strategy and its candidate models. Required by the <c>mr</c> plan, which takes no
    /// <see cref="ModelName"/> and answers none of the template, capacity, rate limit, display
    /// and suffix members: a created routing service runs at once and is called through the
    /// <c>auto-model-</c> prefixed code of its <see cref="DashScopeDeploymentOutput.DeployedModel"/>.
    /// </summary>
    public DashScopeRoutingConfig? RoutingConfig { get; set; }
}
