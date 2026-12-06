namespace Cnblogs.DashScope.WebSample.Backend.Models;

// { "model": "qwen-audio-3.1-asr-flash-streaming", "sampleRate": 16000 }
internal sealed record SpeechRecognitionRequestDto(string Model, int SampleRate = 16000);
