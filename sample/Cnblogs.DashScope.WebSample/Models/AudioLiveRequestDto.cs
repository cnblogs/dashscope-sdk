namespace Cnblogs.DashScope.WebSample.Models;

// {
//   "model": "qwen-audio-4.0-realtime-preview",
//   "voice": "zhixia",
//   "delegation": "client",
//   "instructions": "..."
// }
internal sealed record AudioLiveRequestDto(
    string Model,
    string Voice = "zhixia",
    string Delegation = "client",
    string? Instructions = null);
