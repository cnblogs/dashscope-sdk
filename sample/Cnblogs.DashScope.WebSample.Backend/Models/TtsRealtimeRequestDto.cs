namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen3-tts-flash-realtime",
//   "text": "你好，欢迎来到博客园！博客园成立于 2004 年，代码改变世界。",
//   "voice": "Cherry", "format": "pcm", "sampleRate": 24000
// }
internal sealed record TtsRealtimeRequestDto(
    string Model,
    string Text,
    string Voice,
    string Format = "pcm",
    int SampleRate = 24000);
