namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents a socket-based TTS session.
/// </summary>
public sealed class SpeechSynthesizerSocketSession
    : IDisposable
{
    private readonly DashScopeClientWebSocketWrapper _socket;
    private readonly string _modelId;

    /// <summary>
    /// Represents a socket-based TTS session.
    /// </summary>
    /// <param name="socket">Underlying websocket.</param>
    /// <param name="modelId">Model name to use.</param>
    public SpeechSynthesizerSocketSession(DashScopeClientWebSocketWrapper socket, string modelId)
    {
        _socket = socket;
        _modelId = modelId;
    }

    /// <summary>
    /// Send a run-task command, use random GUID as taskId.
    /// </summary>
    /// <param name="parameters">Input parameters.</param>
    /// <param name="text">Input text.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The generated taskId.</returns>
    public Task<string> RunTaskAsync(
        SpeechSynthesizerParameters parameters,
        string? text = null,
        CancellationToken cancellationToken = default)
    {
        return RunTaskAsync(Guid.NewGuid().ToString(), parameters, text, cancellationToken);
    }

    /// <summary>
    /// Send a run-task command.
    /// </summary>
    /// <param name="taskId">Unique taskId.</param>
    /// <param name="parameters">Input parameters.</param>
    /// <param name="text">Input text.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns><paramref name="taskId"/>.</returns>
    /// <exception cref="DashScopeException">The connection was closed before the task-started event arrived.</exception>
    /// <exception cref="OperationCanceledException">The <paramref name="cancellationToken"/> was canceled while waiting for the task-started event.</exception>
    public async Task<string> RunTaskAsync(
        string taskId,
        SpeechSynthesizerParameters parameters,
        string? text = null,
        CancellationToken cancellationToken = default)
    {
        var command = new DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>
        {
            Header = new DashScopeWebSocketRequestHeader
            {
                Action = "run-task", TaskId = taskId,
            },
            Payload = new DashScopeWebSocketRequestPayload<SpeechSynthesizerInput, SpeechSynthesizerParameters>
            {
                Input = new SpeechSynthesizerInput { Text = text, },
                TaskGroup = "audio",
                Task = "tts",
                Function = "SpeechSynthesizer",
                Model = _modelId,
                Parameters = parameters
            }
        };

        _socket.ResetTask();
        await _socket.SendMessageAsync(command, cancellationToken);
        await _socket.TaskStarted.WaitAsync(cancellationToken);
        return taskId;
    }

    /// <summary>
    /// Send a run-task command with the whole text and streaming set to out, the one-shot calling
    /// mode of Sambert models (which do not support continue-task / finish-task). The audio and
    /// result-generated events (with word / phoneme timestamps) flow into the outputs of this
    /// session until the task-finished event.
    /// </summary>
    /// <param name="parameters">Input parameters.</param>
    /// <param name="text">Whole text to synthesize.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns>The generated taskId.</returns>
    public Task<string> SynthesizeAsync(
        SpeechSynthesizerParameters parameters,
        string text,
        CancellationToken cancellationToken = default)
        => SynthesizeAsync(Guid.NewGuid().ToString(), parameters, text, cancellationToken);

    /// <summary>
    /// Send a run-task command with the whole text and streaming set to out, the one-shot calling
    /// mode of Sambert models (which do not support continue-task / finish-task). The audio and
    /// result-generated events (with word / phoneme timestamps) flow into the outputs of this
    /// session until the task-finished event.
    /// </summary>
    /// <param name="taskId">Unique taskId.</param>
    /// <param name="parameters">Input parameters.</param>
    /// <param name="text">Whole text to synthesize.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    /// <returns><paramref name="taskId"/>.</returns>
    /// <exception cref="DashScopeException">The connection was closed before the task-started event arrived.</exception>
    /// <exception cref="OperationCanceledException">The <paramref name="cancellationToken"/> was canceled while waiting for the task-started event.</exception>
    public async Task<string> SynthesizeAsync(
        string taskId,
        SpeechSynthesizerParameters parameters,
        string text,
        CancellationToken cancellationToken = default)
    {
        var command = new DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>
        {
            Header = new DashScopeWebSocketRequestHeader
            {
                Action = "run-task",
                TaskId = taskId,
                Streaming = "out"
            },
            Payload = new DashScopeWebSocketRequestPayload<SpeechSynthesizerInput, SpeechSynthesizerParameters>
            {
                Input = new SpeechSynthesizerInput { Text = text },
                TaskGroup = "audio",
                Task = "tts",
                Function = "SpeechSynthesizer",
                Model = _modelId,
                Parameters = parameters
            }
        };

        _socket.ResetTask();
        await _socket.SendMessageAsync(command, cancellationToken);
        await _socket.TaskStarted.WaitAsync(cancellationToken);
        return taskId;
    }

    /// <summary>
    /// Append input text to task.
    /// </summary>
    /// <param name="taskId">TaskId to append.</param>
    /// <param name="input">Text to append.</param>
    /// <param name="cancellationToken">Cancellation token to use.</param>
    public async Task ContinueTaskAsync(string taskId, string input, CancellationToken cancellationToken = default)
    {
        var command = new DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>
        {
            Header = new DashScopeWebSocketRequestHeader
            {
                Action = "continue-task",
                TaskId = taskId,
                Streaming = null
            },
            Payload = new DashScopeWebSocketRequestPayload<SpeechSynthesizerInput, SpeechSynthesizerParameters>
            {
                Input = new SpeechSynthesizerInput { Text = input }
            }
        };
        await _socket.SendMessageAsync(command, cancellationToken);
    }

    /// <summary>
    /// Send finish-task command.
    /// </summary>
    /// <param name="taskId">Unique id of the task.</param>
    /// <param name="cancellationToken">Cancellation token to use.</param>
    public Task FinishTaskAsync(string taskId, CancellationToken cancellationToken = default)
        => SendFinishTaskAsync(taskId, null, cancellationToken);

    /// <summary>
    /// Send finish-task command with the cancel directive, which cancels the current round of synthesis.
    /// The server returns task-finished immediately and stops sending audio, a new run-task can then be
    /// sent on the same session without reconnecting. Only supported by CosyVoice v2 and above in the Beijing region.
    /// </summary>
    /// <param name="taskId">Unique id of the task.</param>
    /// <param name="cancellationToken">Cancellation token to use.</param>
    public Task CancelAsync(string taskId, CancellationToken cancellationToken = default)
        => SendFinishTaskAsync(taskId, "cancel", cancellationToken);

    private async Task SendFinishTaskAsync(string taskId, string? directive, CancellationToken cancellationToken)
    {
        var command = new DashScopeWebSocketRequest<SpeechSynthesizerInput, SpeechSynthesizerParameters>
        {
            Header = new DashScopeWebSocketRequestHeader
            {
                TaskId = taskId,
                Action = "finish-task",
                Streaming = null
            },
            Payload = new DashScopeWebSocketRequestPayload<SpeechSynthesizerInput, SpeechSynthesizerParameters>
            {
                Input = new SpeechSynthesizerInput { Directive = directive }
            }
        };
        await _socket.SendMessageAsync(command, cancellationToken);
    }

    /// <summary>
    /// Get the audio stream, one byte at a time. Like every stream of this session, it ends with
    /// the error that broke the connection, e.g. a <see cref="System.Text.Json.JsonException"/>
    /// for an event the SDK can not read, once what was received before was read.
    /// </summary>
    /// <returns></returns>
    public IAsyncEnumerable<byte> GetAudioAsync()
    {
        return _socket.BinaryOutput;
    }

    /// <summary>
    /// Get the audio in chunks, one chunk per part of a message read from the socket (at most
    /// 4096 bytes). The audio is the same as the one of <see cref="GetAudioAsync"/>, and so is
    /// the way it ends; every chunk has a buffer of its own and stays valid after the
    /// enumeration moves on.
    /// </summary>
    /// <returns></returns>
    public IAsyncEnumerable<ReadOnlyMemory<byte>> GetAudioChunksAsync()
    {
        return _socket.BinaryChunks;
    }

    /// <summary>
    /// Get the message stream. It ends with the error that broke the connection, e.g. a
    /// <see cref="System.Text.Json.JsonException"/> for an event the SDK can not read, once the
    /// events received before were yielded.
    /// </summary>
    /// <returns></returns>
    public async IAsyncEnumerable<DashScopeWebSocketResponse<SpeechSynthesizerOutput>> GetMessagesAsync()
    {
        await foreach (var response in _socket.JsonOutput)
        {
            yield return response.DeserializeOutput<SpeechSynthesizerOutput>();
        }
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            _socket.Dispose();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
    }
}
