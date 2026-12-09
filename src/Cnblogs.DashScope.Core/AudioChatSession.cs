using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The session configuration of an audio chat request (qwen-audio-3.x-realtime models), sent
/// via session.update and echoed by session.created / session.updated. Only include the members
/// to change - omitted ones keep their current value; Id / Object / Model are server echoes.
/// </summary>
public class AudioChatSession
{
    /// <summary>
    /// The id of the session. Server echo.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// Always realtime.session. Server echo.
    /// </summary>
    public string? Object { get; set; }

    /// <summary>
    /// The model of the session. Server echo.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// The output modalities: ["text"] or ["audio", "text"] (default).
    /// </summary>
    public List<string>? Modalities { get; set; }

    /// <summary>
    /// The voice of the synthesized audio: a system voice or the voice id of a cloned voice.
    /// Defaults to longanqian_v3.1 (3.1 Plus) or longanqian (3.0 Plus / Flash). Only the first
    /// session.update takes effect.
    /// </summary>
    public string? Voice { get; set; }

    /// <summary>
    /// The speech rate of the synthesized audio, range [0.5, 2.0], defaults to 1.0. Lower values
    /// slow the speech down, higher values speed it up.
    /// </summary>
    public float? SpeechRate { get; set; }

    /// <summary>
    /// Whether to enhance the emotion of the synthesized audio, defaults to true.
    /// </summary>
    public bool? EnableSpeechEmotion { get; set; }

    /// <summary>
    /// The system instructions of the session: the role, style and behavior preferences of
    /// the assistant.
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// The format of the input audio, pcm (16kHz 16bit mono) only. Modifiable only before the
    /// first audio is sent.
    /// </summary>
    public string? InputAudioFormat { get; set; }

    /// <summary>
    /// The format of the output audio, pcm (24kHz 16bit mono) only.
    /// </summary>
    public string? OutputAudioFormat { get; set; }

    /// <summary>
    /// The input audio transcription configuration: the hotwords of
    /// <see cref="AudioChatTranscription.Corpus"/> apply to the qwen-audio-3.x-realtime models,
    /// <see cref="AudioChatTranscription.Language"/> to the 3.1 ones.
    /// </summary>
    public AudioChatTranscription? InputAudioTranscription { get; set; }

    /// <summary>
    /// The output audio configuration. qwen-audio-3.1-realtime-plus / flash only.
    /// </summary>
    public AudioChatOutputAudio? OutputAudio { get; set; }

    /// <summary>
    /// The maximal count of history QA turns kept in the context, range [1, 50], defaults
    /// to 20.
    /// </summary>
    public int? MaxHistoryTurns { get; set; }

    /// <summary>
    /// Whether to enable web search, defaults to false. Can be enabled together with
    /// <see cref="Tools"/>.
    /// </summary>
    public bool? EnableSearch { get; set; }

    /// <summary>
    /// The web search options, only effective when <see cref="EnableSearch"/> is true.
    /// </summary>
    public AudioChatSearchOptions? SearchOptions { get; set; }

    /// <summary>
    /// The function calling tools the model may call. Can be enabled together with
    /// <see cref="EnableSearch"/>.
    /// </summary>
    public List<ToolDefinition>? Tools { get; set; }

    /// <summary>
    /// The turn detection configuration, modifiable only before the first audio is sent. Defaults
    /// to <see cref="AudioChatTurnDetection.Omit"/>: the member is left out and the server keeps
    /// the turn detection (server_vad) it starts a session with. A configuration enables
    /// server_vad, smart_turn or smart_turn_v2 with the given settings; null is sent as an explicit
    /// <c>turn_detection</c> null and switches to the push-to-talk mode, where the client submits
    /// the audio (input_audio_buffer.commit) and triggers the inference (response.create)
    /// manually. Null in the sessions of the server events as well, which lack the member when
    /// the turn detection is off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public AudioChatTurnDetection? TurnDetection { get; set; } = AudioChatTurnDetection.Omit;
}
