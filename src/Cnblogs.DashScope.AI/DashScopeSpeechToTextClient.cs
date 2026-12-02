using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="ISpeechToTextClient" /> implemented with the real-time speech recognition websocket
/// API of DashScope, the one behind <see cref="IDashScopeClient.CreateSpeechRecognitionSocketSessionAsync" />.
/// </summary>
/// <remarks>
/// <para>
/// Every call runs a task of its own on a session rented from the socket pool of the client: the
/// parameters go into the run-task message, the audio follows in binary frames of 3200 bytes (100 ms
/// of 16 kHz 16-bit mono audio) as fast as the stream delivers it, and the task is finished once
/// the audio is over. The API serves the paraformer-realtime models, fun-asr-realtime and the
/// qwen-audio-*-asr-flash models.
/// </para>
/// <para>
/// <see cref="SpeechToTextOptions.ModelId" /> overrides the model of the constructor.
/// <see cref="SpeechToTextOptions.SpeechLanguage" /> is sent as the language hint with its primary
/// subtag (<c>en-US</c> becomes <c>en</c>), <see cref="SpeechToTextOptions.SpeechSampleRate" /> as
/// the sample rate. <see cref="SpeechToTextOptions.TextLanguage" /> has no mapping, the API
/// transcribes in the language of the audio and does not translate: a request that asks for the
/// text in another language throws a <see cref="NotSupportedException" />.
/// </para>
/// <para>
/// The options name neither the format of the audio nor its container, so the format is read from
/// the first bytes of the audio when the stream can rewind (a RIFF/WAVE header names <c>wav</c>
/// along with the sample rate of the file, an ID3 tag or an MPEG frame header <c>mp3</c>, an Ogg
/// page <c>opus</c>). Without such a header the format of the parameters applies, which is
/// <c>pcm</c> by default, and a stream that cannot rewind or does not start at its first byte is
/// sent as it is.
/// </para>
/// <para>
/// The settings the options don't expose (disfluency removal, punctuation, sentence splitting, hot
/// words, the sensitive word filter ...) go into a <see cref="SpeechRecognitionParameters" />
/// returned by <see cref="SpeechToTextOptions.RawRepresentationFactory" /> or passed as the
/// <c>raw</c> entry of <see cref="SpeechToTextOptions.AdditionalProperties" />, the conversation
/// context of the qwen-audio models into a <see cref="SpeechRecognitionInput" /> passed as the
/// <c>input</c> entry. The members the parameters leave unset are filled from the options above,
/// and the instances are never edited in place.
/// </para>
/// <para>
/// Every recognized sentence of the service is one update: an intermediate result (its text may
/// still be revised) of the kind <see cref="SpeechToTextResponseUpdateKind.TextUpdating" /> with the
/// text so far, the final result of the kind
/// <see cref="SpeechToTextResponseUpdateKind.TextUpdated" /> with the text, the start and the end
/// of the sentence. The message of the service is the <see cref="SpeechToTextResponseUpdate.RawRepresentation" />
/// of each. The updates are followed by one of the kind <see cref="SpeechToTextResponseUpdateKind.SessionClose" />
/// that carries the usage (the audio duration in seconds in <c>AdditionalCounts["Duration"]</c>
/// for the paraformer and fun-asr models, plus the token counts the qwen-audio-3.1 models report)
/// and the task-finished event. <see cref="GetTextAsync(Stream, SpeechToTextOptions?, CancellationToken)" />
/// answers the final sentences as one <see cref="TextContent" /> each, the start of the first and
/// the end of the last one as its times, the last usage the service reported as its usage, and the
/// messages of the task as its <see cref="SpeechToTextResponse.RawRepresentation" />. A task the
/// service fails (an unsupported format ...) answers a <see cref="DashScopeException" />, so does a
/// connection that goes away before the task finished.
/// </para>
/// </remarks>
[Experimental("MEAI001")]
public sealed class DashScopeSpeechToTextClient : ISpeechToTextClient
{
    /// <summary>
    /// The bytes read from the audio to tell its format: the header of a wav with a few chunks
    /// ahead of its format chunk fits in.
    /// </summary>
    private const int HeaderSize = 4096;

    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly SpeechToTextClientMetadata _metadata;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeSpeechToTextClient" />.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that opens the sessions.</param>
    /// <param name="modelId">The model to use, <see cref="SpeechToTextOptions.ModelId"/> overrides it when set.</param>
    public DashScopeSpeechToTextClient(IDashScopeClient dashScopeClient, string modelId)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _metadata = new SpeechToTextClientMetadata("dashscope", dashScopeClient.BaseAddress, modelId);
    }

    /// <inheritdoc />
    public async Task<SpeechToTextResponse> GetTextAsync(
        Stream audioSpeechStream,
        SpeechToTextOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audioSpeechStream);
        var modelId = options?.ModelId ?? _modelId;
        var (parameters, input) = await ToRequestAsync(options, audioSpeechStream, cancellationToken);
        var session = await _dashScopeClient.CreateSpeechRecognitionSocketSessionAsync(
            modelId,
            cancellationToken: cancellationToken);
        try
        {
            var taskId = await session.RunTaskAsync(parameters, input, cancellationToken);

            // the results pile up in the session while the audio flows, they are read once it is over
            await session.SendAudioAsync(audioSpeechStream, cancellationToken);
            await session.FinishTaskAsync(taskId, cancellationToken);
            return await ReadResponseAsync(session, modelId, taskId, cancellationToken);
        }
        finally
        {
            // the socket goes back to the pool once the task finished, otherwise it is closed
            session.Dispose();
        }
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<SpeechToTextResponseUpdate> GetStreamingTextAsync(
        Stream audioSpeechStream,
        SpeechToTextOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audioSpeechStream);
        var modelId = options?.ModelId ?? _modelId;
        var (parameters, input) = await ToRequestAsync(options, audioSpeechStream, cancellationToken);
        var session = await _dashScopeClient.CreateSpeechRecognitionSocketSessionAsync(
            modelId,
            cancellationToken: cancellationToken);
        CancellationTokenSource? stopping = null;
        var sender = Task.CompletedTask;
        try
        {
            var taskId = await session.RunTaskAsync(parameters, input, cancellationToken);

            // The audio flows from a task of its own, so the sentences are yielded while it is
            // still being sent: a live source blocks in its reads until there is more audio.
            stopping = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            sender = SendAsync(session, taskId, audioSpeechStream, stopping.Token);

            DashScopeWebSocketResponse<SpeechRecognitionOutput>? last = null;
            DashScopeWebSocketResponseUsage? usage = null;
            // the token travels in the parameter, the iterator links it with the one GetAsyncEnumerator takes
            await using var messages = ReadMessagesAsync(session, stopping.Token).GetAsyncEnumerator(CancellationToken.None);
            while (true)
            {
                // the messages are awaited one at a time, so the end of the audio (or its failure)
                // is noticed without waiting for a message that may never come
                var moving = messages.MoveNextAsync().AsTask();
                if (await Task.WhenAny(moving, sender) == sender)
                {
                    if (sender.IsCompletedSuccessfully == false)
                    {
                        // the audio failed: end the read that waits for a message that never
                        // comes before the outcome of the audio is raised
                        await stopping.CancelAsync();
                        await ObserveAsync(moving);
                    }

                    await sender;
                }

                if (await moving == false)
                {
                    break;
                }

                var message = messages.Current;
                ThrowIfFailed(message);
                last = message;

                // the usage comes with the final results and the task-finished event does not
                // always carry it, so the last one reported counts
                if (message.Payload.Usage is { } reported)
                {
                    usage = reported;
                }

                if (ToUpdate(message, modelId, taskId) is { } update)
                {
                    yield return update;
                }
            }

            var close = new SpeechToTextResponseUpdate
            {
                Kind = SpeechToTextResponseUpdateKind.SessionClose,
                ModelId = modelId,
                ResponseId = taskId,
                RawRepresentation = GetFinished(last)
            };
            if (ToUsageDetails(usage) is { } details)
            {
                close.Contents.Add(new UsageContent(details) { RawRepresentation = usage });
            }

            yield return close;
        }
        finally
        {
            if (stopping is not null)
            {
                // the sender must be over before the session goes away, and its outcome does not
                // matter anymore: the stream ended, failed or was left by the caller
                await stopping.CancelAsync();
                await ObserveAsync(sender);
                stopping.Dispose();
            }

            session.Dispose();
        }
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(SpeechToTextClientMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // Nothing to dispose. Implementation required for the ISpeechToTextClient interface.
    }

    /// <summary>
    /// Reads the results of a task whose audio was sent in full. The intermediate results may
    /// still be revised, only the final ones make up the text.
    /// </summary>
    /// <exception cref="DashScopeException">The task failed, or the connection was closed before
    /// the task finished.</exception>
    private static async Task<SpeechToTextResponse> ReadResponseAsync(
        SpeechRecognitionSocketSession session,
        string modelId,
        string taskId,
        CancellationToken cancellationToken)
    {
        var messages = new List<DashScopeWebSocketResponse<SpeechRecognitionOutput>>();
        var contents = new List<AIContent>();
        TimeSpan? startTime = null;
        TimeSpan? endTime = null;
        DashScopeWebSocketResponseUsage? usage = null;
        await foreach (var message in session.GetMessagesAsync().WithCancellation(cancellationToken))
        {
            messages.Add(message);
            ThrowIfFailed(message);

            var sentence = message.Payload.Output?.Sentence;
            if (sentence?.SentenceEnd == true && string.IsNullOrEmpty(sentence.Text) == false)
            {
                contents.Add(new TextContent(sentence.Text));
                startTime ??= ToTimeSpan(sentence.BeginTime);
                endTime = ToTimeSpan(sentence.EndTime) ?? endTime;
            }

            // the usage comes with the final results and the task-finished event does not
            // always carry it, so the last one reported counts
            if (message.Payload.Usage is { } reported)
            {
                usage = reported;
            }
        }

        GetFinished(messages.Count == 0 ? null : messages[^1]);
        return new SpeechToTextResponse(contents)
        {
            ModelId = modelId,
            ResponseId = taskId,
            StartTime = startTime,
            EndTime = endTime,
            Usage = ToUsageDetails(usage),
            RawRepresentation = messages
        };
    }

    /// <summary>
    /// Sends the audio and finishes the task.
    /// </summary>
    private static async Task SendAsync(
        SpeechRecognitionSocketSession session,
        string taskId,
        Stream audio,
        CancellationToken cancellationToken)
    {
        await session.SendAudioAsync(audio, cancellationToken);
        await session.FinishTaskAsync(taskId, cancellationToken);
    }

    /// <summary>
    /// The messages of the session one at a time, cancelable, behind an <see cref="IAsyncEnumerator{T}" />:
    /// <see cref="SpeechRecognitionSocketSession.GetMessagesAsync" /> takes no cancellation token,
    /// and the enumerable <c>WithCancellation</c> answers there is a struct whose
    /// <c>MoveNextAsync</c> answers no <see cref="Task" />, which the streaming client needs to
    /// notice the end of the audio.
    /// </summary>
    private static async IAsyncEnumerable<DashScopeWebSocketResponse<SpeechRecognitionOutput>> ReadMessagesAsync(
        SpeechRecognitionSocketSession session,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (var message in session.GetMessagesAsync().WithCancellation(cancellationToken))
        {
            yield return message;
        }
    }

    /// <summary>
    /// Maps the options onto the parameters and the input of the run-task message, and reads the
    /// format and the sample rate off the audio. The raw parameters are copied first: the options
    /// are filled into the copy, so an instance handed to several requests is never edited in place.
    /// </summary>
    /// <exception cref="NotSupportedException"><see cref="SpeechToTextOptions.TextLanguage" />
    /// asks for the text in another language than the one spoken.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="SpeechToTextOptions.SpeechSampleRate" />
    /// is not positive.</exception>
    private async Task<(SpeechRecognitionParameters Parameters, SpeechRecognitionInput Input)> ToRequestAsync(
        SpeechToTextOptions? options,
        Stream audioSpeechStream,
        CancellationToken cancellationToken)
    {
        if (options is not null
            && options.TextLanguage is { } textLanguage
            && ToLanguageCode(textLanguage) != ToLanguageCode(options.SpeechLanguage))
        {
            throw new NotSupportedException(
                "The real-time speech recognition API transcribes in the language of the audio and does not translate,"
                + " translate the text afterwards or use a live translation session (CreateLiveTranslateSocketSessionAsync).");
        }

        var raw = options?.RawRepresentationFactory?.Invoke(this) as SpeechRecognitionParameters
                  ?? options?.AdditionalProperties?.GetValueOrDefault("raw") as SpeechRecognitionParameters;
        var parameters = raw is null
            ? new SpeechRecognitionParameters()
            : JsonSerializer.Deserialize<SpeechRecognitionParameters>(
                  JsonSerializer.Serialize(raw, DashScopeDefaults.SerializationOptions),
                  DashScopeDefaults.SerializationOptions)
              ?? new SpeechRecognitionParameters();

        // the sample rate has no "unset" state in the parameters, so the option is the one that counts
        if (options?.SpeechSampleRate is { } sampleRate)
        {
            if (sampleRate <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(options),
                    sampleRate,
                    "The sample rate is a positive number of Hz.");
            }

            parameters.SampleRate = sampleRate;
        }

        parameters.LanguageHints ??= ToLanguageHints(options?.SpeechLanguage);
        await DescribeAudioAsync(
            audioSpeechStream,
            parameters,
            options?.SpeechSampleRate is not null,
            cancellationToken);
        var input = options?.AdditionalProperties?.GetValueOrDefault("input") as SpeechRecognitionInput
                    ?? new SpeechRecognitionInput();
        return (parameters, input);
    }

    /// <summary>
    /// Reads the format and, for a wav, the sample rate off the first bytes of the audio, provided
    /// the stream can rewind to where it was: the audio is sent from there as before.
    /// </summary>
    private static async Task DescribeAudioAsync(
        Stream audio,
        SpeechRecognitionParameters parameters,
        bool sampleRateFromOptions,
        CancellationToken cancellationToken)
    {
        if (audio.CanSeek == false || audio.Position != 0)
        {
            return;
        }

        var buffer = new byte[HeaderSize];
        var read = 0;
        while (read < buffer.Length)
        {
            var count = await audio.ReadAsync(buffer.AsMemory(read), cancellationToken);
            if (count <= 0)
            {
                break;
            }

            read += count;
        }

        audio.Position = 0;
        Describe(new ReadOnlyMemory<byte>(buffer, 0, read).Span, parameters, sampleRateFromOptions);
    }

    /// <summary>
    /// Tells the format from the head of the audio. A header names the format whatever the
    /// parameters say (the service would misread a RIFF header declared as pcm), the sample rate
    /// of a wav only fills in what the options left out.
    /// </summary>
    private static void Describe(
        ReadOnlySpan<byte> head,
        SpeechRecognitionParameters parameters,
        bool sampleRateFromOptions)
    {
        if (head.StartsWith("RIFF"u8) && head.Length >= 12 && head.Slice(8, 4).SequenceEqual("WAVE"u8))
        {
            parameters.Format = "wav";
            if (sampleRateFromOptions == false && TryReadWavSampleRate(head, out var sampleRate))
            {
                parameters.SampleRate = sampleRate;
            }
        }
        else if (head.StartsWith("OggS"u8))
        {
            parameters.Format = "opus";
        }
        else if (IsMp3(head))
        {
            parameters.Format = "mp3";
        }
    }

    /// <summary>
    /// The sample rate in the format chunk of a wav header. The chunks are walked from the start
    /// of the file: the format chunk need not be the first one.
    /// </summary>
    private static bool TryReadWavSampleRate(ReadOnlySpan<byte> header, out int sampleRate)
    {
        sampleRate = 0;

        // past the size of the RIFF chunk and the WAVE id
        var offset = 12;
        while (offset + 8 + 8 <= header.Length)
        {
            var size = BinaryPrimitives.ReadInt32LittleEndian(header.Slice(offset + 4, 4));
            if (size < 0)
            {
                return false;
            }

            // the sample rate follows the format tag and the channel count
            if (header.Slice(offset, 4).SequenceEqual("fmt "u8) && size >= 8)
            {
                sampleRate = BinaryPrimitives.ReadInt32LittleEndian(header.Slice(offset + 8 + 4, 4));
                return sampleRate > 0;
            }

            // a chunk is padded to an even size
            offset += 8 + size + (size & 1);
        }

        return false;
    }

    /// <summary>
    /// Whether the bytes start an mp3: an ID3 tag, or the header of an MPEG audio frame (the sync
    /// bits, then a version, a layer, a bitrate and a sample rate that exist).
    /// </summary>
    private static bool IsMp3(ReadOnlySpan<byte> header)
    {
        return header.StartsWith("ID3"u8)
               || (header.Length >= 4
                   && header[0] == 0xFF
                   && (header[1] & 0xE0) == 0xE0
                   && (header[1] & 0x18) != 0x08
                   && (header[1] & 0x06) != 0
                   && (header[2] & 0xF0) != 0xF0
                   && (header[2] & 0x0C) != 0x0C);
    }

    /// <summary>
    /// Maps a recognized sentence to an update. The heartbeat results and the events announcing a
    /// sentence carry no text.
    /// </summary>
    private static SpeechToTextResponseUpdate? ToUpdate(
        DashScopeWebSocketResponse<SpeechRecognitionOutput> message,
        string modelId,
        string taskId)
    {
        var sentence = message.Payload.Output?.Sentence;
        if (sentence is null || sentence.Heartbeat == true || string.IsNullOrEmpty(sentence.Text))
        {
            return null;
        }

        // an intermediate result has no end time yet
        var final = sentence.SentenceEnd == true;
        return new SpeechToTextResponseUpdate
        {
            Kind = final ? SpeechToTextResponseUpdateKind.TextUpdated : SpeechToTextResponseUpdateKind.TextUpdating,
            Contents = [new TextContent(sentence.Text)],
            StartTime = ToTimeSpan(sentence.BeginTime),
            EndTime = final ? ToTimeSpan(sentence.EndTime) : null,
            ModelId = modelId,
            ResponseId = taskId,
            RawRepresentation = message
        };
    }

    /// <summary>
    /// Throws the failure of a task the service gave up.
    /// </summary>
    /// <exception cref="DashScopeException">The message is the task-failed event.</exception>
    private static void ThrowIfFailed(DashScopeWebSocketResponse<SpeechRecognitionOutput> message)
    {
        if (message.Header.Event != "task-failed")
        {
            return;
        }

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

    /// <summary>
    /// The task-finished event the messages ended with.
    /// </summary>
    /// <exception cref="DashScopeException">The messages ended before the task finished, e.g. the
    /// connection was closed.</exception>
    private static DashScopeWebSocketResponse<SpeechRecognitionOutput> GetFinished(
        DashScopeWebSocketResponse<SpeechRecognitionOutput>? last)
    {
        if (last is null || last.Header.Event != "task-finished")
        {
            throw new DashScopeException(
                null,
                0,
                null,
                "The connection was closed before the speech recognition task finished.");
        }

        return last;
    }

    /// <summary>
    /// Waits for a task without letting its outcome through.
    /// </summary>
    private static async Task ObserveAsync(Task task)
    {
        try
        {
            await task;
        }
        catch
        {
            // observed on purpose, the outcome does not matter where this is awaited
        }
    }

    /// <summary>
    /// The primary subtag of a language tag, the form the language hints of the API take.
    /// </summary>
    private static List<string>? ToLanguageHints(string? language)
    {
        var code = ToLanguageCode(language);
        return code is null ? null : new List<string> { code };
    }

    private static string? ToLanguageCode(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return null;
        }

        return language.Trim().Split('-', '_')[0].ToLowerInvariant();
    }

    private static TimeSpan? ToTimeSpan(int? milliseconds)
        => milliseconds is { } value ? TimeSpan.FromMilliseconds(value) : null;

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

        // the paraformer and fun-asr models are billed by the audio duration and report no tokens
        if (usage.Duration is { } duration)
        {
            details.AdditionalCounts[nameof(DashScopeWebSocketResponseUsage.Duration)] = duration;
        }

        return details;
    }
}
