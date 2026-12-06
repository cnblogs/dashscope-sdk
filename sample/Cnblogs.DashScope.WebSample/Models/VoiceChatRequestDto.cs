namespace Cnblogs.DashScope.WebSample.Models;

// {
//   "model": "qwen3.8-omni-flash-realtime",
//   "voice": "Tina",
//   "instructions": "..."
// }
internal sealed record VoiceChatRequestDto(
    string Model,
    string Voice = "Tina",
    string? Instructions = null);
