namespace Cnblogs.DashScope.Core;

/// <summary>
/// A deployment template: the resources a deployment is created with. A model unit (<c>mu</c>)
/// template names the model unit type and its roles, a DTU template names the stock keeping unit
/// and the throughput that can be bought.
/// </summary>
public record DashScopeDeploymentTemplate
{
    /// <summary>
    /// The id of the template, e.g. <c>MU1</c>, pass it as the template id of a model unit
    /// deployment. The DTU templates have no id.
    /// </summary>
    public string? TemplateId { get; set; }

    /// <summary>
    /// The name of the template.
    /// </summary>
    public string? TemplateName { get; set; }

    /// <summary>
    /// The type of the template: <c>COUPLED</c> (not PD separated, scaled with the capacity),
    /// <c>SEPERATED</c> (prefill and decode are scaled on separate nodes) or <c>LLM</c> for the
    /// DTU templates.
    /// </summary>
    public string? TemplateType { get; set; }

    /// <summary>
    /// The version of the template.
    /// </summary>
    public string? TemplateVersion { get; set; }

    /// <summary>
    /// The description of the template.
    /// </summary>
    public string? TemplateDesc { get; set; }

    /// <summary>
    /// How the template is paid: <c>pre_paid</c> or <c>post_paid</c>. A model unit template that
    /// can be bought both ways is answered twice, once per charge type.
    /// </summary>
    public string? ChargeType { get; set; }

    /// <summary>
    /// Where the template comes from, e.g. <c>SYSTEM</c>.
    /// </summary>
    public string? TemplateSource { get; set; }

    /// <summary>
    /// The model unit type of the template, the same as <see cref="TemplateId"/> for the system
    /// templates.
    /// </summary>
    public string? DeploySpec { get; set; }

    /// <summary>
    /// The nodes of the deployment: <c>unified</c> for the coupled templates, <c>prefill</c> and
    /// <c>decode</c> for the PD separated ones.
    /// </summary>
    public Dictionary<string, DashScopeDeploymentRole>? Roles { get; set; }

    /// <summary>
    /// The stock keeping unit to buy, for the DTU templates.
    /// </summary>
    public string? SkuCode { get; set; }

    /// <summary>
    /// The template to buy, for the DTU templates. It belongs to the same template as
    /// <see cref="SkuCode"/>.
    /// </summary>
    public string? TemplateCode { get; set; }

    /// <summary>
    /// The input throughput that can be bought, in tokens a minute, for the DTU templates.
    /// </summary>
    public DashScopeTpmQuota? InputTpmQuota { get; set; }

    /// <summary>
    /// The output throughput that can be bought, in tokens a minute, for the DTU templates.
    /// </summary>
    public DashScopeTpmQuota? OutputTpmQuota { get; set; }

    /// <summary>
    /// The name and the description of the template as the console shows them.
    /// </summary>
    public DashScopeDisplayMeta? DisplayMeta { get; set; }

    /// <summary>
    /// The standard workload the template is sized for, for the DTU templates.
    /// </summary>
    public DashScopeStandardWorkload? StandardWorkload { get; set; }

    /// <summary>
    /// The service sites the template is available in.
    /// </summary>
    public List<DashScopeServiceSite>? SupportedServiceSites { get; set; }

    /// <summary>
    /// The service site that is used by default.
    /// </summary>
    public DashScopeServiceSite? DefaultServiceSite { get; set; }
}
