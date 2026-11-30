namespace Cnblogs.DashScope.Core;

/// <summary>
/// Parameters for application call.
/// </summary>
public class ApplicationParameters : IIncrementalOutputParameter, ISeedParameter, IProbabilityParameter
{
    /// <inheritdoc />
    public bool? IncrementalOutput { get; set; }

    /// <summary>
    /// Streaming output mode of workflow applications, one of the <see cref="ApplicationFlowStreamModes"/>.
    /// Defaults to <see cref="ApplicationFlowStreamModes.FullThoughts"/>.
    /// </summary>
    public string? FlowStreamMode { get; set; }

    /// <summary>
    /// Options for RAG applications.
    /// </summary>
    public ApplicationRagOptions? RagOptions { get; set; }

    /// <inheritdoc />
    public ulong? Seed { get; set; }

    /// <inheritdoc />
    public float? TopP { get; set; }

    /// <inheritdoc />
    public int? TopK { get; set; }

    /// <inheritdoc />
    public float? Temperature { get; set; }

    /// <summary>
    /// Name of the model used by this call, it takes precedence over the model configured in the console.
    /// Only supported by agent applications.
    /// </summary>
    public string? ModelId { get; set; }

    /// <summary>
    /// Whether the model fetches the current time (Beijing time) automatically. Defaults to <c>true</c>.
    /// Only supported by agent applications.
    /// </summary>
    public bool? EnableSystemTime { get; set; }

    /// <summary>
    /// Whether the model uses web search results as a reference. Defaults to <c>false</c>.
    /// Only supported by agent applications.
    /// </summary>
    public bool? EnableWebSearch { get; set; }

    /// <summary>
    /// Max rounds of dialog history carried by this call, it takes precedence over the value configured in the console.
    /// Only supported by agent applications.
    /// </summary>
    public int? DialogRound { get; set; }

    /// <summary>
    /// Switch between the thinking and non-thinking mode of deep thinking models. Defaults to <c>false</c>.
    /// Only supported by agent applications, workflow applications configure it on each LLM node instead.
    /// </summary>
    public bool? EnableThinking { get; set; }

    /// <summary>
    /// Controls whether output contains think block.
    /// </summary>
    public bool? HasThoughts { get; set; }
}
