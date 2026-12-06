namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen-audio-3.1-realtime-plus",
//   "voice": "longanqian",
//   "instructions": "..."
// }
internal sealed record AudioChatRequestDto(
    string Model,
    string Voice = "longanqian",
    string? Instructions = null);
