namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "cosyvoice-v3-flash",
//   "text": "博客园成立于2004年，代码改变世界。",
//   "voice": "longwan", "format": "mp3"
// }
internal sealed record SpeechSynthesisRequestDto(
    string Model,
    string Text,
    string? Voice = null,
    string? Format = null);
