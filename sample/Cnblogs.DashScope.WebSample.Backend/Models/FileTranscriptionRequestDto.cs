namespace Cnblogs.DashScope.WebSample.Backend.Models;

// {
//   "model": "qwen-audio-3.1-asr-flash-filetrans",
//   "fileUrl": "https://example.com/audio.mp3"?,
//   "audioBase64": "..."?, "audioFormat": "mp3"?
// }
// Either a public file url or an upload (sent as a base64 data uri, which the endpoint accepts).
internal sealed record FileTranscriptionRequestDto(
    string Model,
    string? FileUrl = null,
    string? AudioBase64 = null,
    string? AudioFormat = null);
