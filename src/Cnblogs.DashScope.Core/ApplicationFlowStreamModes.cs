namespace Cnblogs.DashScope.Core;

/// <summary>
/// Available values for <see cref="ApplicationParameters.FlowStreamMode"/>, the streaming output mode of workflow applications.
/// </summary>
public static class ApplicationFlowStreamModes
{
    /// <summary>
    /// Enhanced message mode, recommended. Every node is streamed in <see cref="ApplicationOutput.WorkflowMessage"/>,
    /// including nodes inside the sub-canvases of loop and batch nodes, which carry their parent node id.
    /// </summary>
    public const string MessageFormatPlus = "message_format_plus";

    /// <summary>
    /// Message mode, recommended. Only the output node or the end node is streamed in <see cref="ApplicationOutput.WorkflowMessage"/>.
    /// </summary>
    public const string MessageFormat = "message_format";

    /// <summary>
    /// Full thoughts mode, this is the default value. Results of all nodes are output in <see cref="ApplicationOutput.Thoughts"/>,
    /// which requires <see cref="ApplicationParameters.HasThoughts"/> to be <c>true</c>. Not recommended for new applications.
    /// </summary>
    public const string FullThoughts = "full_thoughts";
}
