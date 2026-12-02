using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="ITextToSpeechClient" /> implemented with the speech synthesizer websocket API of
/// DashScope, the one behind <see cref="IDashScopeClient.CreateSpeechSynthesizerSocketSessionAsync" />.
/// </summary>
/// <remarks>
/// <para>
/// Every call runs a task of its own on a session rented from the socket pool of the client: the
/// parameters go into the run-task message, the text follows in continue-task messages (the
/// service takes 20000 characters per message and 200000 per task) and the task is finished at
/// once. The API serves the cosyvoice models and the qwen-audio-tts models; the Sambert models
/// synthesize with another calling mode and are not served here.
/// </para>
/// <para>
/// <see cref="TextToSpeechOptions.ModelId" /> overrides the model of the constructor.
/// <see cref="TextToSpeechOptions.VoiceId" /> is required, the API has no default voice.
/// <see cref="TextToSpeechOptions.AudioFormat" /> is sent as the format (<c>pcm</c>, <c>wav</c>,
/// <c>mp3</c> or <c>opus</c>, a media type such as <c>audio/mpeg</c> is accepted as well) and
/// names the media type of the audio; when it is left out the service picks the format, which is
/// pcm today, and the media type is read from the first bytes of the audio. <see cref="TextToSpeechOptions.Speed" />
/// and <see cref="TextToSpeechOptions.Pitch" /> are multipliers around 1.0 like the rate and the
/// pitch of the API, <see cref="TextToSpeechOptions.Volume" /> is the multiplier from 0.0 (silent)
/// to 1.0 (full volume) and maps to the volume of the API (0 to 100). <see cref="TextToSpeechOptions.Language" />
/// is sent as the first language hint, the API takes language codes (<c>zh</c>, <c>en</c> ...) so
/// only the primary subtag of a BCP 47 tag (<c>en-US</c>) is used.
/// </para>
/// <para>
/// The settings the options don't expose (sample rate, bit rate, seed, instruction, word
/// timestamps, SSML ...) go into a <see cref="SpeechSynthesizerParameters" /> returned by
/// <see cref="TextToSpeechOptions.RawRepresentationFactory" /> or passed as the <c>raw</c> entry
/// of <see cref="TextToSpeechOptions.AdditionalProperties" />. The members it leaves unset are
/// filled from the options above.
/// </para>
/// <para>
/// Every chunk of audio read from the socket (at most 4096 bytes) is an <see cref="TextToSpeechResponseUpdate" />
/// of the kind <see cref="TextToSpeechResponseUpdateKind.AudioUpdating" /> with one <see cref="DataContent" />.
/// The updates are followed by one of the kind <see cref="TextToSpeechResponseUpdateKind.SessionClose" />
/// that carries the usage (the characters and, for the qwen-audio-tts models, the tokens of the
/// task) and the task-finished event as its <see cref="TextToSpeechResponseUpdate.RawRepresentation" />.
/// A task the service fails answers a <see cref="DashScopeException" />.
/// </para>
/// </remarks>
[Experimental("MEAI001")]
public sealed class DashScopeTextToSpeechClient : ITextToSpeechClient
{
    /// <summary>
    /// The most characters the service takes in one continue-task message.
    /// </summary>
    private const int MaximumTextLength = 20000;

    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly TextToSpeechClientMetadata _metadata;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeTextToSpeechClient" />.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that opens the sessions.</param>
    /// <param name="modelId">The model to use, <see cref="TextToSpeechOptions.ModelId"/> overrides it when set.</param>
    public DashScopeTextToSpeechClient(IDashScopeClient dashScopeClient, string modelId)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _metadata = new TextToSpeechClientMetadata("dashscope", dashScopeClient.BaseAddress, modelId);
    }

    /// <inheritdoc />
    public async Task<TextToSpeechResponse> GetAudioAsync(
        string text,
        TextToSpeechOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        var modelId = options?.ModelId ?? _modelId;
        var parameters = ToParameters(options);
        var session = await _dashScopeClient.CreateSpeechSynthesizerSocketSessionAsync(
            modelId,
            cancellationToken: cancellationToken);
        try
        {
            var taskId = await StartTaskAsync(session, parameters, text, cancellationToken);
            using var audio = new MemoryStream();
            await foreach (var chunk in session.GetAudioChunksAsync().WithCancellation(cancellationToken))
            {
                await audio.WriteAsync(chunk, cancellationToken);
            }

            var (finished, usage) = await ReadEventsAsync(session, cancellationToken);
            return new TextToSpeechResponse(
            [
                new DataContent(
                    audio.ToArray(),
                    GetMediaType(parameters.Format, new ReadOnlyMemory<byte>(audio.GetBuffer(), 0, (int)audio.Length)))
            ])
            {
                ModelId = modelId,
                ResponseId = taskId,
                Usage = ToUsageDetails(usage),
                RawRepresentation = finished
            };
        }
        finally
        {
            // the socket goes back to the pool once the task finished, otherwise it is closed
            session.Dispose();
        }
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<TextToSpeechResponseUpdate> GetStreamingAudioAsync(
        string text,
        TextToSpeechOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        var modelId = options?.ModelId ?? _modelId;
        var parameters = ToParameters(options);
        var session = await _dashScopeClient.CreateSpeechSynthesizerSocketSessionAsync(
            modelId,
            cancellationToken: cancellationToken);
        try
        {
            var taskId = await StartTaskAsync(session, parameters, text, cancellationToken);
            string? mediaType = null;
            await foreach (var chunk in session.GetAudioChunksAsync().WithCancellation(cancellationToken))
            {
                mediaType ??= GetMediaType(parameters.Format, chunk);
                yield return new TextToSpeechResponseUpdate
                {
                    Kind = TextToSpeechResponseUpdateKind.AudioUpdating,
                    Contents = [new DataContent(chunk, mediaType)],
                    ModelId = modelId,
                    ResponseId = taskId
                };
            }

            var (finished, usage) = await ReadEventsAsync(session, cancellationToken);
            var close = new TextToSpeechResponseUpdate
            {
                Kind = TextToSpeechResponseUpdateKind.SessionClose,
                ModelId = modelId,
                ResponseId = taskId,
                RawRepresentation = finished
            };
            if (ToUsageDetails(usage) is { } details)
            {
                close.Contents.Add(new UsageContent(details) { RawRepresentation = usage });
            }

            yield return close;
        }
        finally
        {
            session.Dispose();
        }
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(TextToSpeechClientMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // Nothing to dispose. Implementation required for the ITextToSpeechClient interface.
    }

    /// <summary>
    /// Runs a task with the parameters and the whole text, and finishes it. The audio and the
    /// events of the task flow into the session afterwards.
    /// </summary>
    private static async Task<string> StartTaskAsync(
        SpeechSynthesizerSocketSession session,
        SpeechSynthesizerParameters parameters,
        string text,
        CancellationToken cancellationToken)
    {
        var taskId = await session.RunTaskAsync(parameters, cancellationToken: cancellationToken);

        // the service accepts a single continue-task in the SSML mode
        var step = parameters.EnableSsml == true ? int.MaxValue : MaximumTextLength;
        var offset = 0;
        while (offset < text.Length)
        {
            var length = Math.Min(step, text.Length - offset);
            // a surrogate pair belongs to one message
            if (offset + length < text.Length && char.IsLowSurrogate(text[offset + length]))
            {
                length--;
            }

            await session.ContinueTaskAsync(taskId, text.Substring(offset, length), cancellationToken);
            offset += length;
        }

        await session.FinishTaskAsync(taskId, cancellationToken);
        return taskId;
    }

    /// <summary>
    /// Reads the events of the finished task. They are read after the audio: the events are few
    /// and the channel of the session keeps them until then.
    /// </summary>
    /// <returns>The task-finished event and the last usage the task reported.</returns>
    /// <exception cref="DashScopeException">The task failed, or the connection was closed before
    /// the task finished.</exception>
    private static async Task<(DashScopeWebSocketResponse<SpeechSynthesizerOutput> Finished, DashScopeWebSocketResponseUsage? Usage)>
        ReadEventsAsync(SpeechSynthesizerSocketSession session, CancellationToken cancellationToken)
    {
        DashScopeWebSocketResponse<SpeechSynthesizerOutput>? last = null;
        DashScopeWebSocketResponseUsage? usage = null;
        await foreach (var message in session.GetMessagesAsync().WithCancellation(cancellationToken))
        {
            if (message.Header.Event == "task-failed")
            {
                // the service answers this event without the attributes the other events carry
                var header = message.Header;
                throw new DashScopeException(
                    null,
                    400,
                    new DashScopeError
                    {
                        Code = header.ErrorCode ?? string.Empty,
                        Message = header.ErrorMessage ?? string.Empty,
                        RequestId = header.Attributes?.RequestUuid ?? string.Empty
                    },
                    header.ErrorMessage ?? "The task failed.");
            }

            last = message;
            if (message.Payload.Usage is { } reported)
            {
                usage = reported;
            }
        }

        if (last is null || last.Header.Event != "task-finished")
        {
            throw new DashScopeException(
                null,
                0,
                null,
                "The connection was closed before the speech synthesis task finished.");
        }

        return (last, usage);
    }

    /// <summary>
    /// Maps the options onto the parameters of the run-task message. The raw parameters are
    /// copied first: the options are filled into the copy, so an instance handed to several
    /// requests is never edited in place.
    /// </summary>
    /// <exception cref="ArgumentException"><see cref="TextToSpeechOptions.VoiceId" /> and the
    /// voice of the raw parameters are both missing.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="TextToSpeechOptions.Volume" /> is
    /// outside 0.0 to 1.0.</exception>
    private SpeechSynthesizerParameters ToParameters(TextToSpeechOptions? options)
    {
        var raw = options?.RawRepresentationFactory?.Invoke(this) as SpeechSynthesizerParameters
                  ?? options?.AdditionalProperties?.GetValueOrDefault("raw") as SpeechSynthesizerParameters;
        var parameters = raw is null
            ? new SpeechSynthesizerParameters()
            : JsonSerializer.Deserialize<SpeechSynthesizerParameters>(
                JsonSerializer.Serialize(raw, DashScopeDefaults.SerializationOptions),
                DashScopeDefaults.SerializationOptions) ?? new SpeechSynthesizerParameters();

        parameters.Voice ??= options?.VoiceId;
        parameters.Format ??= ToFormat(options?.AudioFormat);
        parameters.Rate ??= options?.Speed;
        parameters.Pitch ??= options?.Pitch;
        parameters.LanguageHints ??= ToLanguageHints(options?.Language);
        if (parameters.Volume == null && options?.Volume is { } volume)
        {
            if (float.IsFinite(volume) == false || volume is < 0 or > 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(options), volume, "Volume is a multiplier from 0.0 (silent) to 1.0 (full volume).");
            }

            parameters.Volume = (int)Math.Round(volume * 100);
        }

        if (string.IsNullOrEmpty(parameters.Voice))
        {
            throw new ArgumentException(
                "The speech synthesis API requires a voice, set VoiceId or the voice of the raw parameters.",
                nameof(options));
        }

        return parameters;
    }

    /// <summary>
    /// Maps the audio format of the options, a media type or a format name of the API, to the
    /// format parameter. An unknown name is passed on for the service to judge.
    /// </summary>
    private static string? ToFormat(string? audioFormat)
    {
        if (string.IsNullOrWhiteSpace(audioFormat))
        {
            return null;
        }

        var format = audioFormat.Trim().ToLowerInvariant();
        if (format.StartsWith("audio/"))
        {
            format = format["audio/".Length..];
        }

        return format switch
        {
            "l16" => "pcm",
            "x-wav" => "wav",
            "mpeg" => "mp3",
            _ => format,
        };
    }

    private static List<string>? ToLanguageHints(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return null;
        }

        return new List<string> { language.Trim().Split('-', '_')[0].ToLowerInvariant() };
    }

    /// <summary>
    /// The media type of an audio in the given format. The service documents mp3 as its default
    /// format but answers pcm, so the media type of the default is read from the first bytes
    /// instead of being looked up.
    /// </summary>
    private static string GetMediaType(string? format, ReadOnlyMemory<byte> head)
    {
        return format?.ToLowerInvariant() switch
        {
            "pcm" => "audio/pcm",
            "wav" => "audio/wav",
            "mp3" => "audio/mpeg",
            "opus" => "audio/opus",
            null => SniffMediaType(head.Span),
            _ => "application/octet-stream",
        };
    }

    private static string SniffMediaType(ReadOnlySpan<byte> head)
    {
        if (head.StartsWith("RIFF"u8))
        {
            return "audio/wav";
        }

        if (head.StartsWith("OggS"u8))
        {
            return "audio/opus";
        }

        // an MP3 starts with an ID3 tag or with the sync bits of a frame
        if (head.StartsWith("ID3"u8) || (head.Length >= 2 && head[0] == 0xFF && (head[1] & 0xE0) == 0xE0))
        {
            return "audio/mpeg";
        }

        return "audio/pcm";
    }

    private static UsageDetails? ToUsageDetails(DashScopeWebSocketResponseUsage? usage)
    {
        if (usage is null)
        {
            return null;
        }

        var details = new UsageDetails
        {
            InputTokenCount = usage.InputTokens,
            OutputTokenCount = usage.OutputTokens,
            TotalTokenCount = usage.TotalTokens,
            AdditionalCounts = []
        };

        // the cosyvoice models are billed per character and report no tokens
        if (usage.Characters > 0)
        {
            details.AdditionalCounts[nameof(DashScopeWebSocketResponseUsage.Characters)] = usage.Characters;
        }

        return details;
    }
}
