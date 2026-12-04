using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="IRealtimeClientSession" /> over an <see cref="OmniRealtimeSocketSession" />, created
/// by <see cref="DashScopeRealtimeClient" />.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="SendAsync" /> maps the client messages onto the client events of the API one by one,
/// and <see cref="GetStreamingResponseAsync" /> the server events onto the server messages, the
/// <see cref="OmniRealtimeServerEvent" /> of each being the
/// <see cref="RealtimeServerMessage.RawRepresentation" /> of its message. A session update waits
/// for the session.updated confirmation - the configuration the server applied becomes
/// <see cref="Options" />, a configuration it rejects throws a <see cref="DashScopeException" />
/// and ends the session - while the other messages are sent without waiting: their confirmation,
/// the response events and an error arrive on the stream.
/// </para>
/// <para>
/// The options of a session update map onto a session.update event:
/// <see cref="RealtimeSessionOptions.InputAudioFormat" /> and
/// <see cref="RealtimeSessionOptions.OutputAudioFormat" /> become the format of the audio
/// configuration along with the sample rate (<c>audio/pcm</c> and <c>audio/wav</c> are the ones
/// the API takes), <see cref="RealtimeSessionOptions.TranscriptionOptions" /> turns the input audio
/// transcription on with <see cref="TranscriptionOptions.ModelId" /> (the model is fixed to
/// qwen3-asr-flash-realtime, <see cref="TranscriptionOptions.SpeechLanguage" /> and
/// <see cref="TranscriptionOptions.Prompt" /> have no counterpart),
/// <see cref="RealtimeSessionOptions.Voice" /> becomes the voice,
/// <see cref="RealtimeSessionOptions.Instructions" /> the instructions,
/// <see cref="RealtimeSessionOptions.MaxOutputTokens" /> the maximal token count of a response,
/// <see cref="RealtimeSessionOptions.OutputModalities" /> the modalities and
/// <see cref="RealtimeSessionOptions.Tools" /> the tools: an <see cref="AIFunctionDeclaration" />
/// becomes a function tool the client executes, a <see cref="HostedMcpServerTool" /> a remote MCP
/// server the server executes (its Authorization header becomes the authorization of the server,
/// its description and an approval mode for specific tools have no counterpart).
/// <see cref="VoiceActivityDetectionOptions.Enabled" /> false switches to the manual mode, where
/// the client commits the audio and triggers the response itself; true keeps the turn detection of
/// the raw session and enables the server VAD otherwise. <see cref="VoiceActivityDetectionOptions.AllowInterruption" />
/// has no counterpart. <see cref="RealtimeSessionOptions.Model" /> names the model of the session
/// to create only, the API cannot change it afterwards.
/// </para>
/// <para>
/// The API has no tool choice and no session that is no conversation:
/// <see cref="RealtimeSessionOptions.ToolMode" /> is limited to <see cref="ChatToolMode.Auto" />,
/// <see cref="RealtimeSessionOptions.SessionKind" /> to <see cref="RealtimeSessionKind.Conversation" />,
/// anything else throws a <see cref="NotSupportedException" />.
/// </para>
/// <para>
/// The settings the options don't expose (the type of the turn detection and its thresholds, the
/// web search, the video input, the sampling parameters, the multichannel input ...) go into an
/// <see cref="OmniRealtimeSession" /> returned by
/// <see cref="RealtimeSessionOptions.RawRepresentationFactory" />. The options that are set
/// replace the members of it, the instance itself is never edited in place.
/// </para>
/// <para>
/// A <see cref="CreateResponseRealtimeClientMessage" /> creates its
/// <see cref="CreateResponseRealtimeClientMessage.Items" /> and triggers the response; the
/// per-response overrides of the message (instructions, tools, voice ...) have no counterpart and
/// are ignored. A <see cref="CreateConversationItemRealtimeClientMessage" /> takes a text message,
/// a <see cref="FunctionResultContent" />, a <see cref="FunctionCallContent" /> or a
/// <see cref="ToolApprovalResponseContent" />, other content has no counterpart and throws a
/// <see cref="NotSupportedException" />, so does an <see cref="InputAudioBufferAppendRealtimeClientMessage" />
/// whose content calls itself another media type than an audio one. The client events the
/// abstraction has no message for (a video frame, cancelling the response, clearing the buffer ...)
/// go through the <see cref="RealtimeClientMessage.RawRepresentation" /> of a
/// <see cref="RealtimeClientMessage" /> - the JSON of the event, a string or a <see cref="JsonNode" />,
/// the <see cref="RealtimeClientMessage.MessageId" /> becoming its event id - or through the
/// <see cref="OmniRealtimeSocketSession" /> itself, available from <see cref="GetService" />.
/// </para>
/// <para>
/// Of the server events: response.created / response.done become
/// <see cref="RealtimeServerMessageType.ResponseCreated" /> / <see cref="RealtimeServerMessageType.ResponseDone" />
/// with the status, the output items and the usage of the response; response.output_item.added /
/// .done become <see cref="RealtimeServerMessageType.ResponseOutputItemAdded" /> /
/// <see cref="RealtimeServerMessageType.ResponseOutputItemDone" /> with the item, a function_call
/// item with the <see cref="FunctionCallContent" /> the
/// <c>FunctionInvokingRealtimeClient</c> invokes, an mcp_call item with the
/// <see cref="McpServerToolCallContent" /> and its <see cref="McpServerToolResultContent" />;
/// conversation.item.created becomes <see cref="RealtimeServerMessageType.ConversationItemAdded" />,
/// an mcp_approval_request item with the <see cref="ToolApprovalRequestContent" /> to answer. The
/// text, transcript and audio deltas and the input transcription map onto their message types
/// (the transcription of a delta is the confirmed text followed by the tentative one), an error
/// event onto <see cref="RealtimeServerMessageType.Error" />. The MCP status events become
/// <see cref="ResponseOutputItemRealtimeServerMessage" />s of the types McpCallInProgress,
/// McpCallCompleted, McpCallFailed, McpListToolsInProgress, McpListToolsCompleted and
/// McpListToolsFailed, the way the OpenAI client of Microsoft.Extensions.AI names them. Every
/// other event (speech started / stopped, a content part, function call argument deltas ...) is
/// <see cref="RealtimeServerMessageType.RawContentOnly" />, the session.created / session.updated
/// events as well - they update <see cref="Options" />.
/// </para>
/// <para>
/// The session delivers every event once: enumerate <see cref="GetStreamingResponseAsync" /> from
/// one place at a time.
/// </para>
/// </remarks>
[Experimental("MEAI001")]
public sealed class DashScopeRealtimeClientSession : IRealtimeClientSession
{
    /// <summary>
    /// The sample rate of the input audio the service applies when the session names none, in Hz.
    /// </summary>
    private const int DefaultInputSampleRate = 16000;

    /// <summary>
    /// The sample rate of the output audio the service applies when the session names none, in Hz.
    /// </summary>
    private const int DefaultOutputSampleRate = 24000;

    /// <summary>
    /// The model of the input audio transcription, the only one it takes.
    /// </summary>
    private const string TranscriptionModelId = "qwen3-asr-flash-realtime";

    /// <summary>
    /// The JSON of the arguments of a function call: the options of the abstraction, without
    /// their indentation.
    /// </summary>
    private static readonly JsonSerializerOptions CompactJsonOptions = new(AIJsonUtilities.DefaultOptions) { WriteIndented = false };

    private readonly OmniRealtimeSocketSession _session;
    private readonly ChatClientMetadata _metadata;

    /// <summary>
    /// The underlying websocket takes one send at a time, and the messages come from several
    /// sides: the caller streams its audio while the function invocation of a pipeline writes its
    /// results back.
    /// </summary>
    // never disposed on purpose: a disposed semaphore does not wake the senders waiting for it,
    // and one may still be queued when the session goes away
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "A disposed semaphore leaves the senders waiting for it waiting forever.")]
    private readonly SemaphoreSlim _sendLock = new(1, 1);

    /// <summary>
    /// The options of the last session update of the client. They carry the tools, which the
    /// server echoes without the parts it cannot round-trip.
    /// </summary>
    private RealtimeSessionOptions? _requested;

    private int _streaming;
    private int _disposed;

    internal DashScopeRealtimeClientSession(OmniRealtimeSocketSession session, ChatClientMetadata metadata)
    {
        _session = session;
        _metadata = metadata;
    }

    /// <inheritdoc />
    public RealtimeSessionOptions? Options { get; private set; }

    /// <summary>
    /// Throws when the options ask for something the API cannot do: a session that is no
    /// conversation, or a tool choice.
    /// </summary>
    /// <param name="options">The session options to check.</param>
    /// <exception cref="NotSupportedException"><see cref="RealtimeSessionOptions.SessionKind" />
    /// is not <see cref="RealtimeSessionKind.Conversation" />, or
    /// <see cref="RealtimeSessionOptions.ToolMode" /> is not <see cref="ChatToolMode.Auto" />.</exception>
    internal static void Validate(RealtimeSessionOptions options)
    {
        if (options.SessionKind != RealtimeSessionKind.Conversation)
        {
            throw new NotSupportedException(
                $"The omni realtime API always converses, it has no {options.SessionKind} session:"
                + " transcribe with an ISpeechToTextClient instead.");
        }

        // the API has no tool choice, the model decides on its own whether to call a tool
        if (options.ToolMode is not null and not AutoChatToolMode)
        {
            throw new NotSupportedException(
                "The omni realtime API has no tool choice, the model decides whether to call a tool:"
                + " ToolMode is limited to ChatToolMode.Auto.");
        }
    }

    /// <inheritdoc />
    /// <exception cref="NotSupportedException">The message asks for something the API cannot do,
    /// see the remarks of the class.</exception>
    /// <exception cref="DashScopeException">The server rejected a session update, or the session
    /// ended before it was confirmed.</exception>
    public async Task SendAsync(RealtimeClientMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (_disposed != 0)
        {
            throw new ObjectDisposedException(nameof(DashScopeRealtimeClientSession));
        }

        await _sendLock.WaitAsync(cancellationToken);
        try
        {
            switch (message)
            {
                case SessionUpdateRealtimeClientMessage sessionUpdate:
                    await UpdateSessionAsync(sessionUpdate.Options, cancellationToken);
                    break;

                case CreateResponseRealtimeClientMessage responseCreate:
                    // the items are the input of the response, they go in before it is triggered
                    // with event ids of their own: the id of the message names the response.create
                    foreach (var item in responseCreate.Items ?? [])
                    {
                        await CreateItemAsync(item, null, cancellationToken);
                    }

                    await _session.SendEventAsync(new { event_id = NewEventId(message), type = "response.create" }, cancellationToken);
                    break;

                case CreateConversationItemRealtimeClientMessage itemCreate:
                    await CreateItemAsync(itemCreate.Item, itemCreate.MessageId, cancellationToken);
                    break;

                case InputAudioBufferAppendRealtimeClientMessage audioAppend:
                    await AppendAudioAsync(audioAppend.Content, message, cancellationToken);
                    break;

                case InputAudioBufferCommitRealtimeClientMessage:
                    await _session.SendEventAsync(
                        new { event_id = NewEventId(message), type = "input_audio_buffer.commit" },
                        cancellationToken);
                    break;

                default:
                    await SendRawEventAsync(message, cancellationToken);
                    break;
            }
        }
        finally
        {
            _sendLock.Release();
        }
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<RealtimeServerMessage> GetStreamingResponseAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // the session delivers every event once, two enumerations would split them between each other
        if (Interlocked.CompareExchange(ref _streaming, 1, 0) != 0)
        {
            throw new InvalidOperationException("The messages of the session are being enumerated already, read them from one place.");
        }

        try
        {
            await foreach (var serverEvent in _session.GetEventsAsync().WithCancellation(cancellationToken))
            {
                if (serverEvent.Type is "session.created" or "session.updated")
                {
                    Options = ToOptions(serverEvent.Session, _requested) ?? Options;
                }

                yield return MapServerEvent(serverEvent);
            }
        }
        finally
        {
            Interlocked.Exchange(ref _streaming, 0);
        }
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(ChatClientMetadata) ? _metadata :
            serviceType.IsInstanceOfType(this) ? this :
            serviceType.IsInstanceOfType(_session) ? _session :
            null;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        // not behind the send lock: an update waiting for its confirmation gives up on its own when the session ends
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            _session.Dispose();
        }

        return default;
    }

    /// <summary>
    /// Sends the session.update event and waits for the confirmation.
    /// </summary>
    private async Task UpdateSessionAsync(RealtimeSessionOptions options, CancellationToken cancellationToken)
    {
        Validate(options);
        var session = ToSession(options);

        // set before the update goes out: the enumeration reads them when the confirmation comes by
        _requested = options;
        var applied = await _session.UpdateSessionAsync(session, cancellationToken);
        Options = ToOptions(applied, options) ?? Options;
    }

    /// <summary>
    /// Maps the options onto the session of the session.update event. The raw session is the base
    /// of it, the options that are set replace its members; the instance itself is never edited
    /// in place.
    /// </summary>
    private static OmniRealtimeSession ToSession(RealtimeSessionOptions options)
    {
        var session = CopySession(options.RawRepresentationFactory?.Invoke() as OmniRealtimeSession);
        if (options.InputAudioFormat is { } inputFormat)
        {
            session.Audio = WithInputFormat(session.Audio, ToAudioFormat(session.Audio?.Input?.Format, inputFormat));
        }

        if (options.TranscriptionOptions is not null)
        {
            // the model is fixed, the language and the prompt have no counterpart
            session.InputAudioTranscription = new OmniRealtimeTranscription(
                options.TranscriptionOptions.ModelId ?? TranscriptionModelId);
        }

        if (options.OutputAudioFormat is { } outputFormat)
        {
            session.Audio = WithOutputFormat(session.Audio, ToAudioFormat(session.Audio?.Output?.Format, outputFormat));
        }

        if (options.Voice is { } voice)
        {
            session.Voice = voice;

            // qwen3.8-omni-flash-realtime prefers the voice of the audio configuration over the legacy member
            if (session.Audio?.Output?.Voice != null)
            {
                session.Audio = session.Audio with { Output = session.Audio.Output with { Voice = voice } };
            }
        }

        session.Instructions = options.Instructions ?? session.Instructions;
        session.MaxTokens = options.MaxOutputTokens ?? session.MaxTokens;
        session.Modalities = options.OutputModalities?.ToList() ?? session.Modalities;
        session.Tools = options.Tools?.Select(ToTool).ToList() ?? session.Tools;
        if (options.VoiceActivityDetection is { } vad)
        {
            // null switches to the manual mode; a configuration keeps the one of the raw session
            // and enables the server VAD otherwise, with the settings the server applies by itself
            session.TurnDetection = vad.Enabled == false
                ? null
                : session.TurnDetection is { } turnDetection
                  && ReferenceEquals(turnDetection, OmniRealtimeTurnDetection.Omit) == false
                    ? turnDetection
                    : new OmniRealtimeTurnDetection { Type = "server_vad" };
        }

        return session;
    }

    /// <summary>
    /// A copy of a raw session, an empty one when there is none.
    /// </summary>
    private static OmniRealtimeSession CopySession(OmniRealtimeSession? raw)
    {
        if (raw is null)
        {
            return new OmniRealtimeSession();
        }

        var session = JsonSerializer.Deserialize<OmniRealtimeSession>(
            JsonSerializer.Serialize(raw, DashScopeDefaults.SerializationOptions),
            DashScopeDefaults.SerializationOptions) ?? new OmniRealtimeSession();

        // the Omit sentinels are recognized by reference, a copy through json loses them
        if (ReferenceEquals(raw.TurnDetection, OmniRealtimeTurnDetection.Omit))
        {
            session.TurnDetection = OmniRealtimeTurnDetection.Omit;
        }

        if (ReferenceEquals(raw.InputAudioTranscription, OmniRealtimeTranscription.Omit))
        {
            session.InputAudioTranscription = OmniRealtimeTranscription.Omit;
        }

        return session;
    }

    /// <summary>
    /// The audio configuration with the format of its input replaced.
    /// </summary>
    private static OmniRealtimeAudio WithInputFormat(OmniRealtimeAudio? audio, OmniRealtimeAudioFormat format)
        => (audio ?? new OmniRealtimeAudio()) with
        {
            Input = new OmniRealtimeAudioInput(Format: format)
        };

    /// <summary>
    /// The audio configuration with the format of its output replaced.
    /// </summary>
    private static OmniRealtimeAudio WithOutputFormat(OmniRealtimeAudio? audio, OmniRealtimeAudioFormat format)
        => (audio ?? new OmniRealtimeAudio()) with
        {
            Output = (audio?.Output ?? new OmniRealtimeAudioOutput()) with { Format = format }
        };

    /// <summary>
    /// The format of the options on top of an existing one: the members the options don't name
    /// (the channels of a multichannel input ...) stay.
    /// </summary>
    private static OmniRealtimeAudioFormat ToAudioFormat(OmniRealtimeAudioFormat? existing, RealtimeAudioFormat format)
        => (existing ?? new OmniRealtimeAudioFormat()) with { Type = ToAudioType(format.MediaType), SampleRate = format.SampleRate };

    /// <summary>
    /// Maps a media type or a format name of the API to the format. The parameters of a media type
    /// (<c>audio/L16;rate=8000</c>) do not concern the format, the options name the sample rate
    /// themselves. An unknown name is passed on for the server to judge.
    /// </summary>
    private static string ToAudioType(string mediaType)
    {
        var format = mediaType.Split(';')[0].Trim().ToLowerInvariant();
        if (format.StartsWith("audio/"))
        {
            format = format["audio/".Length..];
        }

        return format switch
        {
            "l16" => "pcm",
            "x-wav" => "wav",
            _ => format,
        };
    }

    /// <summary>
    /// Maps a tool onto an entry of the tools of the session.
    /// </summary>
    /// <exception cref="NotSupportedException">The tool is neither a function nor a remote MCP
    /// server, or the address of the MCP server is no URL.</exception>
    private static OmniRealtimeTool ToTool(AITool tool) => tool switch
    {
        AIFunctionDeclaration function => new OmniRealtimeTool(
            Type: "function",
            Function: new OmniRealtimeFunction(function.Name, function.Description, function.JsonSchema)),
        HostedMcpServerTool mcp => ToMcpTool(mcp),
        _ => throw new NotSupportedException(
            $"The omni realtime API takes functions and remote MCP servers as tools, {tool.GetType().Name} has no counterpart here."),
    };

    /// <summary>
    /// Maps a remote MCP server. The API takes the Authorization header apart from the other
    /// headers; an approval mode for specific tools has no counterpart, the server then applies
    /// its default and asks before every call.
    /// </summary>
    /// <exception cref="NotSupportedException"><see cref="HostedMcpServerTool.ServerAddress" />
    /// is no absolute URL, the API connects to public https servers only.</exception>
    private static OmniRealtimeTool ToMcpTool(HostedMcpServerTool mcp)
    {
        if (Uri.TryCreate(mcp.ServerAddress, UriKind.Absolute, out _) == false)
        {
            throw new NotSupportedException(
                $"The omni realtime API connects to a remote MCP server by its https url, \"{mcp.ServerAddress}\" is no URL.");
        }

        Dictionary<string, string>? headers = null;
        string? authorization = null;
        if (mcp.Headers is { } source)
        {
            foreach (var (name, value) in source)
            {
                if (string.Equals(name, "Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    authorization = value;
                }
                else
                {
                    (headers ??= [])[name] = value;
                }
            }
        }

        return new OmniRealtimeTool
        {
            Type = "mcp",
            ServerLabel = mcp.ServerName,
            ServerUrl = mcp.ServerAddress,
            Authorization = authorization,
            Headers = headers,
            AllowedTools = mcp.AllowedTools?.ToList(),
            RequireApproval = mcp.ApprovalMode switch
            {
                HostedMcpServerToolAlwaysRequireApprovalMode => "always",
                HostedMcpServerToolNeverRequireApprovalMode => "never",
                _ => null,
            },
        };
    }

    /// <summary>
    /// Creates a conversation item. An empty item sends nothing.
    /// </summary>
    /// <param name="item">The item to create.</param>
    /// <param name="messageId">The id of the message the item goes out for, <see langword="null" />
    /// to generate the id of the event.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    private async Task CreateItemAsync(
        RealtimeConversationItem? item,
        string? messageId,
        CancellationToken cancellationToken)
    {
        if (item?.Contents is not { Count: > 0 } contents)
        {
            return;
        }

        var created = contents[0] switch
        {
            FunctionResultContent result => new OmniRealtimeItem
            {
                Type = "function_call_output",
                CallId = result.CallId,
                Output = ToOutput(result.Result)
            },
            FunctionCallContent call => new OmniRealtimeItem
            {
                Type = "function_call",
                CallId = call.CallId,
                Name = call.Name,
                Arguments = call.Arguments is null ? "{}" : JsonSerializer.Serialize(call.Arguments, CompactJsonOptions)
            },

            // the server confirms no approval, the call goes on in the response.mcp_call.* events
            ToolApprovalResponseContent approval => new OmniRealtimeItem
            {
                Type = "mcp_approval_response",
                ApprovalRequestId = approval.RequestId,
                Approve = approval.Approved
            },
            _ => ToMessageItem(item)
        };
        await _session.SendEventAsync(
            new { event_id = messageId ?? Guid.NewGuid().ToString(), type = "conversation.item.create", item = created },
            cancellationToken);
    }

    /// <summary>
    /// The output of a function call: the result serialized with the defaults of
    /// Microsoft.Extensions.AI, the way the OpenAI provider does it. A string - and the
    /// <see cref="JsonElement" /> an <see cref="AIFunction" /> returns for one - goes out as a JSON
    /// string, no result as an empty output.
    /// </summary>
    private static string ToOutput(object? result)
        => result is null ? string.Empty : JsonSerializer.Serialize(result, AIJsonUtilities.DefaultOptions);

    /// <summary>
    /// A message item: the API takes text in it, the audio goes in through the input audio buffer
    /// and the images through the image buffer.
    /// </summary>
    /// <exception cref="NotSupportedException">The item carries content other than text.</exception>
    private static OmniRealtimeItem ToMessageItem(RealtimeConversationItem item)
    {
        var parts = new List<OmniRealtimeItemContent>();
        foreach (var content in item.Contents)
        {
            if (content is not TextContent text)
            {
                throw new NotSupportedException(
                    $"A conversation item of the omni realtime API takes text only, {content.GetType().Name} has no counterpart here:"
                    + " send audio with an InputAudioBufferAppendRealtimeClientMessage and images with the image buffer of the session.");
            }

            parts.Add(new OmniRealtimeItemContent(Type: "input_text", Text: text.Text ?? string.Empty));
        }

        return new OmniRealtimeItem
        {
            Id = item.Id,
            Type = "message",
            Role = item.Role == ChatRole.Assistant ? "assistant" : item.Role == ChatRole.System ? "system" : "user",
            Content = parts
        };
    }

    /// <summary>
    /// Appends the bytes to the input audio buffer. The API declares no media type - the session
    /// configuration names the format of the input audio - so anything that calls itself
    /// something else than audio is refused here.
    /// </summary>
    /// <exception cref="NotSupportedException"><see cref="DataContent.MediaType" /> is not an
    /// audio type.</exception>
    private Task AppendAudioAsync(DataContent content, RealtimeClientMessage message, CancellationToken cancellationToken)
    {
        if (content.HasTopLevelMediaType("audio") == false)
        {
            throw new NotSupportedException($"The input audio buffer of the omni realtime API takes audio, not {content.MediaType}.");
        }

        return _session.SendEventAsync(
            new { event_id = NewEventId(message), type = "input_audio_buffer.append", audio = Convert.ToBase64String(content.Data.Span) },
            cancellationToken);
    }

    /// <summary>
    /// Sends the client event the abstraction has no message for, as the JSON of its raw
    /// representation, and puts the id of the message in when it has one.
    /// </summary>
    /// <exception cref="NotSupportedException">The raw representation is neither the JSON of a
    /// client event (a string) nor a <see cref="JsonNode" />.</exception>
    private async Task SendRawEventAsync(RealtimeClientMessage message, CancellationToken cancellationToken)
    {
        var clientEvent = message.RawRepresentation switch
        {
            string json => JsonNode.Parse(json),
            JsonNode node => node,
            _ => null
        };
        if (clientEvent is null)
        {
            throw new NotSupportedException(
                $"The omni realtime API has no counterpart for a {message.GetType().Name},"
                + " and it takes a raw representation as the JSON of a client event only (a string or a JsonNode).");
        }

        if (message.MessageId is { } messageId
            && clientEvent is JsonObject clientObject
            && clientObject.ContainsKey("event_id") == false)
        {
            clientObject["event_id"] = messageId;
        }

        await _session.SendEventAsync(clientEvent.ToJsonString(), cancellationToken);
    }

    /// <summary>
    /// The id of a client event: the id of the message, or a generated one.
    /// </summary>
    private static string NewEventId(RealtimeClientMessage message) => message.MessageId ?? Guid.NewGuid().ToString();

    /// <summary>
    /// Maps a server event onto a server message.
    /// </summary>
    private static RealtimeServerMessage MapServerEvent(OmniRealtimeServerEvent serverEvent)
    {
        switch (serverEvent.Type)
        {
            case "error":
                return new ErrorRealtimeServerMessage
                {
                    MessageId = serverEvent.EventId,
                    Error = ToErrorContent(serverEvent.Error),
                    RawRepresentation = serverEvent
                };

            case "conversation.item.input_audio_transcription.delta":
                return new InputAudioTranscriptionRealtimeServerMessage(RealtimeServerMessageType.InputAudioTranscriptionDelta)
                {
                    MessageId = serverEvent.EventId,
                    ItemId = serverEvent.ItemId,
                    ContentIndex = serverEvent.ContentIndex,

                    // the sentence so far: the confirmed text followed by the tentative one
                    Transcription = serverEvent.Text + serverEvent.Stash,
                    RawRepresentation = serverEvent
                };

            case "conversation.item.input_audio_transcription.completed":
                return new InputAudioTranscriptionRealtimeServerMessage(
                    RealtimeServerMessageType.InputAudioTranscriptionCompleted)
                {
                    MessageId = serverEvent.EventId,
                    ItemId = serverEvent.ItemId,
                    ContentIndex = serverEvent.ContentIndex,
                    Transcription = serverEvent.Transcript,
                    RawRepresentation = serverEvent
                };

            case "conversation.item.input_audio_transcription.failed":
                return new InputAudioTranscriptionRealtimeServerMessage(RealtimeServerMessageType.InputAudioTranscriptionFailed)
                {
                    MessageId = serverEvent.EventId,
                    ItemId = serverEvent.ItemId,
                    ContentIndex = serverEvent.ContentIndex,
                    Error = ToErrorContent(serverEvent.Error),
                    RawRepresentation = serverEvent
                };

            case "response.created":
                return ToResponseMessage(RealtimeServerMessageType.ResponseCreated, serverEvent);

            case "response.done":
                return ToResponseMessage(RealtimeServerMessageType.ResponseDone, serverEvent);

            case "response.output_item.added":
                return ToOutputItemMessage(RealtimeServerMessageType.ResponseOutputItemAdded, serverEvent);

            case "response.output_item.done":
                return ToOutputItemMessage(RealtimeServerMessageType.ResponseOutputItemDone, serverEvent);

            case "conversation.item.created":
                return ToOutputItemMessage(RealtimeServerMessageType.ConversationItemAdded, serverEvent);

            case "response.text.delta":
                return ToOutputMessage(RealtimeServerMessageType.OutputTextDelta, serverEvent, serverEvent.Delta);

            case "response.text.done":
                return ToOutputMessage(RealtimeServerMessageType.OutputTextDone, serverEvent, serverEvent.Text);

            case "response.audio_transcript.delta":
                return ToOutputMessage(RealtimeServerMessageType.OutputAudioTranscriptionDelta, serverEvent, serverEvent.Delta);

            case "response.audio_transcript.done":
                return ToOutputMessage(RealtimeServerMessageType.OutputAudioTranscriptionDone, serverEvent, serverEvent.Transcript);

            case "response.audio.delta":
                return ToOutputMessage(RealtimeServerMessageType.OutputAudioDelta, serverEvent, null, serverEvent.Delta);

            case "response.audio.done":
                return ToOutputMessage(RealtimeServerMessageType.OutputAudioDone, serverEvent, null);

            case "response.mcp_call.in_progress":
                return ToMcpMessage("McpCallInProgress", serverEvent);

            case "response.mcp_call.completed":
                return ToMcpMessage("McpCallCompleted", serverEvent);

            case "response.mcp_call.failed":
                return ToMcpMessage("McpCallFailed", serverEvent);

            case "mcp_list_tools.in_progress":
                return ToMcpMessage("McpListToolsInProgress", serverEvent);

            case "mcp_list_tools.completed":
                return ToMcpMessage("McpListToolsCompleted", serverEvent);

            case "mcp_list_tools.failed":
                return ToMcpMessage("McpListToolsFailed", serverEvent);

            default:
                return new RealtimeServerMessage { Type = RealtimeServerMessageType.RawContentOnly, RawRepresentation = serverEvent };
        }
    }

    /// <summary>
    /// The error of an error event, of a failed transcription, of a failed MCP call or tool
    /// discovery. Not every error carries a code, the type stands in for it then.
    /// </summary>
    private static ErrorContent ToErrorContent(OmniRealtimeError? error)
        => new(error?.Message) { ErrorCode = error?.Code ?? error?.Type, Details = error?.Param };

    /// <summary>
    /// A text, transcript or audio delta / done event.
    /// </summary>
    private static OutputTextAudioRealtimeServerMessage ToOutputMessage(
        RealtimeServerMessageType type,
        OmniRealtimeServerEvent serverEvent,
        string? text,
        string? audio = null)
        => new(type)
        {
            MessageId = serverEvent.EventId,
            ResponseId = serverEvent.ResponseId,
            ItemId = serverEvent.ItemId,
            OutputIndex = serverEvent.OutputIndex,
            ContentIndex = serverEvent.ContentIndex,
            Text = text,
            Audio = audio,
            RawRepresentation = serverEvent
        };

    /// <summary>
    /// A response.created / response.done event: the response with its status, its output items
    /// and its usage.
    /// </summary>
    private static ResponseCreatedRealtimeServerMessage ToResponseMessage(
        RealtimeServerMessageType type,
        OmniRealtimeServerEvent serverEvent)
    {
        var message = new ResponseCreatedRealtimeServerMessage(type)
        {
            MessageId = serverEvent.EventId,
            RawRepresentation = serverEvent
        };
        if (serverEvent.Response is not { } response)
        {
            return message;
        }

        message.ResponseId = response.Id;
        message.Status = response.Status;
        message.OutputAudioOptions = ToRealtimeAudioFormat(response.OutputAudioFormat, DefaultOutputSampleRate);
        message.OutputVoice = response.Voice;
        message.OutputModalities = response.Modalities;
        message.Usage = ToUsageDetails(response.Usage);
        if (response.Output is { Count: > 0 } output)
        {
            message.Items = output.Select(ToItem).OfType<RealtimeConversationItem>().ToList();
        }

        // the details of a cancelled response name the cancellation only, a failed one its reason
        if (response.Status == "failed")
        {
            message.Error = new ErrorContent(response.StatusDetails?.Reason) { ErrorCode = response.StatusDetails?.Type };
        }

        return message;
    }

    /// <summary>
    /// A response.output_item.added / .done event, or a conversation.item.created event: the item
    /// of the event.
    /// </summary>
    private static ResponseOutputItemRealtimeServerMessage ToOutputItemMessage(
        RealtimeServerMessageType type,
        OmniRealtimeServerEvent serverEvent)
        => new(type)
        {
            MessageId = serverEvent.EventId,
            ResponseId = serverEvent.ResponseId,
            OutputIndex = serverEvent.OutputIndex,
            Item = ToItem(serverEvent.Item),
            RawRepresentation = serverEvent
        };

    /// <summary>
    /// An MCP status event: it names the item of the call or of the tool list by its id only.
    /// </summary>
    private static ResponseOutputItemRealtimeServerMessage ToMcpMessage(string type, OmniRealtimeServerEvent serverEvent)
        => new(new RealtimeServerMessageType(type))
        {
            MessageId = serverEvent.EventId,
            ResponseId = serverEvent.ResponseId,
            OutputIndex = serverEvent.OutputIndex,
            Item = new RealtimeConversationItem([], serverEvent.ItemId),
            RawRepresentation = serverEvent
        };

    /// <summary>
    /// Maps an item of the API onto a conversation item.
    /// </summary>
    private static RealtimeConversationItem? ToItem(OmniRealtimeItem? item)
    {
        if (item is null)
        {
            return null;
        }

        List<AIContent> contents;
        switch (item.Type)
        {
            case "message":
                contents = item.Content?.SelectMany(ToContents).ToList() ?? [];
                break;
            case "function_call":
                contents = [ToFunctionCallContent(item.CallId ?? string.Empty, item.Name ?? string.Empty, item.Arguments)];
                break;
            case "function_call_output":
                contents = [new FunctionResultContent(item.CallId ?? string.Empty, item.Output)];
                break;
            case "mcp_call":
                contents = ToMcpCallContents(item);
                break;
            case "mcp_approval_request":
                contents = [new ToolApprovalRequestContent(item.Id ?? string.Empty, ToMcpToolCall(item)) { RawRepresentation = item }];
                break;
            case "mcp_list_tools" when item.Error is { } error:
                // a discovery that failed names its error, the status event follows
                contents = [ToErrorContent(error)];
                break;
            default:
                contents = [];
                break;
        }

        return new RealtimeConversationItem(contents, item.Id, ToRole(item.Role)) { RawRepresentation = item };
    }

    /// <summary>
    /// The contents of a message item. The server echoes the user audio items with the type of
    /// the part only, the subtitle of an audio part is its transcript.
    /// </summary>
    private static IEnumerable<AIContent> ToContents(OmniRealtimeItemContent part)
    {
        if (part.Type == "audio" && string.IsNullOrEmpty(part.Transcript) == false)
        {
            yield return new TextContent(part.Transcript);
        }
        else if (part.Type is "text" or "input_text")
        {
            yield return new TextContent(part.Text);
        }
    }

    /// <summary>
    /// The role of a message item; the API names them the way the abstraction does.
    /// </summary>
    private static ChatRole? ToRole(string? role)
        => role?.ToLowerInvariant() switch
        {
            "assistant" => ChatRole.Assistant,
            "system" => ChatRole.System,
            "user" => ChatRole.User,
            "tool" => ChatRole.Tool,
            null => null,
            { } other => new ChatRole(other),
        };

    /// <summary>
    /// The contents of an mcp_call item: the call, and its result once the call is over.
    /// </summary>
    private static List<AIContent> ToMcpCallContents(OmniRealtimeItem item)
    {
        var contents = new List<AIContent> { ToMcpToolCall(item) };
        if (item.Output is null && item.Error is null)
        {
            return contents;
        }

        // the output is the result of the MCP server as the realtime service received it, a JSON string
        AIContent output = item.Error is { } error ? ToErrorContent(error) : new TextContent(item.Output);
        contents.Add(
            new McpServerToolResultContent(item.CallId ?? item.Id ?? string.Empty)
            {
                Outputs = [output],
                RawRepresentation = item
            });
        return contents;
    }

    /// <summary>
    /// The call an mcp_call or an mcp_approval_request item describes. The id of the call is the
    /// call_id, the id of the item stands in when it lacks one.
    /// </summary>
    private static McpServerToolCallContent ToMcpToolCall(OmniRealtimeItem item)
        => new(item.CallId ?? item.Id ?? string.Empty, item.Name ?? string.Empty, item.ServerLabel)
        {
            Arguments = ToArguments(item.Arguments),
            RawRepresentation = item
        };

    /// <summary>
    /// The usage of a response: the token counts, the video tokens and the web searches in the
    /// additional counts.
    /// </summary>
    private static UsageDetails? ToUsageDetails(OmniRealtimeUsage? usage)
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
            InputTextTokenCount = usage.InputTokensDetails?.TextTokens,
            InputAudioTokenCount = usage.InputTokensDetails?.AudioTokens,
            OutputTextTokenCount = usage.OutputTokensDetails?.TextTokens,
            OutputAudioTokenCount = usage.OutputTokensDetails?.AudioTokens,
            AdditionalCounts = []
        };

        // the video tokens are billed like the audio ones but have no count of their own here
        if (usage.InputTokensDetails?.VideoTokens is { } videoTokens)
        {
            details.AdditionalCounts.Add(nameof(OmniRealtimeTokenDetails.VideoTokens), videoTokens);
        }

        if (usage.Plugins?.Search?.Count is { } searches)
        {
            details.AdditionalCounts.Add("Plugins.Search.Count", searches);
        }

        return details;
    }

    /// <summary>
    /// Parses the arguments of an MCP call. Blank arguments belong to a tool without parameters,
    /// unparsable ones do not fail the stream: the call comes back without them, the raw
    /// arguments stay in the <see cref="AIContent.RawRepresentation" /> of the call.
    /// </summary>
    private static IDictionary<string, object?>? ToArguments(string? json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<IDictionary<string, object?>>(json, AIJsonUtilities.DefaultOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Parses the arguments of a function call the way the chat client does it: blank arguments
    /// belong to a function without parameters, unparsable ones come back as the
    /// <see cref="FunctionCallContent.Exception" /> of the call instead of failing the stream.
    /// </summary>
    private static FunctionCallContent ToFunctionCallContent(string callId, string name, string? arguments)
        => string.IsNullOrEmpty(arguments)
            ? new FunctionCallContent(callId, name)
            : FunctionCallContent.CreateFromParsedArguments(
                arguments,
                callId,
                name,
                static json => JsonSerializer.Deserialize<IDictionary<string, object?>>(json, AIJsonUtilities.DefaultOptions));

    /// <summary>
    /// The session of a session.created / session.updated event as options.
    /// </summary>
    private static RealtimeSessionOptions? ToOptions(OmniRealtimeSession? session, RealtimeSessionOptions? requested)
    {
        if (session is null)
        {
            return null;
        }

        var input = session.Audio?.Input?.Format;
        var output = session.Audio?.Output?.Format;
        return new RealtimeSessionOptions
        {
            Model = session.Model,
            Instructions = session.Instructions,
            MaxOutputTokens = session.MaxTokens,
            OutputModalities = session.Modalities,
            InputAudioFormat = ToRealtimeAudioFormat(input?.Type ?? session.InputAudioFormat, input?.SampleRate ?? DefaultInputSampleRate),
            TranscriptionOptions = session.InputAudioTranscription is { } transcription
                ? new TranscriptionOptions { ModelId = transcription.Model }
                : null,
            OutputAudioFormat = ToRealtimeAudioFormat(
                output?.Type ?? session.OutputAudioFormat,
                output?.SampleRate ?? DefaultOutputSampleRate),

            // qwen3.8-omni-flash-realtime prefers the voice of the audio configuration over the legacy member
            Voice = session.Audio?.Output?.Voice ?? session.Voice,

            // the server leaves the member out when the turn detection is off, which reads as a null
            VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = session.TurnDetection is not null },

            // the server echoes the tools without the parts it cannot round-trip - the functions
            // without their AIFunction instances, the MCP servers without their credentials - the
            // requested options carry them
            Tools = requested?.Tools,
            ToolMode = requested?.ToolMode
        };
    }

    /// <summary>
    /// The format of the API as a media type with its sample rate; the default sample rate of the
    /// service when the session names none.
    /// </summary>
    private static RealtimeAudioFormat ToRealtimeAudioFormat(string? type, int sampleRate)
        => new(
            type?.ToLowerInvariant() switch
            {
                "pcm" or null => "audio/pcm",
                "wav" => "audio/wav",
                { } other => $"audio/{other}",
            },
            sampleRate);
}
