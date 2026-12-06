namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3.7-plus",
//   "prompt": "用一句话介绍博客园。",
//   "voice": "Tina"?   (set for the omni models: they answer with text and audio)
// }
internal sealed record OpenAiChatRequestDto(string Model, string Prompt, string? Voice = null);
