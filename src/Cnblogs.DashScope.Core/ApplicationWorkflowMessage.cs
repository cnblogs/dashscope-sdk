namespace Cnblogs.DashScope.Core;

/// <summary>
/// The execution status and message of a workflow node, see <see cref="ApplicationOutput.WorkflowMessage"/>.
/// </summary>
/// <param name="NodeStatus">Execution status of the node, e.g. <c>executing</c>, <c>success</c>.</param>
/// <param name="NodeType">Type of the node, e.g. <c>Start</c>, <c>LLM</c>, <c>End</c>.</param>
/// <param name="NodeMsgSeqId">Sequence number of the message within the node, starting from 1.</param>
/// <param name="NodeName">Name of the node.</param>
/// <param name="Message">The message of the node.</param>
/// <param name="NodeIsCompleted">Whether the node has finished execution.</param>
/// <param name="NodeId">Unique id of the node.</param>
/// <param name="ParentNodeId">Id of the loop or batch node that owns the sub-canvas the node is in, <c>null</c> for
/// nodes on the main canvas.</param>
/// <remarks>
/// How <see cref="ApplicationMessage.Content"/> grows depends on the node. Text nodes stream it as deltas to concatenate.
/// For LLM nodes the service answered a JSON envelope (like <c>{"result":"","reasoningContent":"..."}</c>) carrying deltas
/// when the node is on the main canvas, and one complete snapshot per loop iteration when the node is inside a sub-canvas.
/// </remarks>
public record ApplicationWorkflowMessage(
    string NodeStatus,
    string NodeType,
    int NodeMsgSeqId,
    string NodeName,
    ApplicationMessage Message,
    bool NodeIsCompleted,
    string NodeId,
    string? ParentNodeId = null);
