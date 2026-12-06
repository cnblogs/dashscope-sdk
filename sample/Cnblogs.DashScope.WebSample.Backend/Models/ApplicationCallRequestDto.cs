namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "appId": "010aa085-...",
//   "prompt": "...",
//   "modelId": "qwen3.7-plus"?,          // agent applications only
//   "enableThinking": false?,         // agent applications only
//   "hasThoughts": false?,            // agent applications only
//   "enableWebSearch": false?,        // agent applications only
//   "flowStreamMode": "message_format_plus"? // workflow applications only
// }
internal sealed record ApplicationCallRequestDto(
    string AppId,
    string Prompt,
    string? ModelId = null,
    bool? EnableThinking = null,
    bool? HasThoughts = null,
    bool? EnableWebSearch = null,
    string? FlowStreamMode = null);
