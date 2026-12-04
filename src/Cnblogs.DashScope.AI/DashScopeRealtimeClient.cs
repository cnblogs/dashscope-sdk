using System.Diagnostics.CodeAnalysis;
using Cnblogs.DashScope.Core;
using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// <see cref="IRealtimeClient" /> implemented with the omni realtime websocket API of DashScope,
/// the one behind <see cref="IDashScopeClient.CreateOmniRealtimeSocketSessionAsync" />.
/// </summary>
/// <remarks>
/// <para>
/// Every session runs over a websocket connection of its own to the qwen3.8-omni-flash-realtime,
/// qwen3.5-omni-plus-realtime or qwen3.5-omni-flash-realtime model: the connection is established
/// and the session.created event is awaited before the session is returned, the session ends when
/// it is disposed. See <see cref="DashScopeRealtimeClientSession" /> for the mapping of the
/// messages.
/// </para>
/// <para>
/// <see cref="RealtimeSessionOptions.Model" /> overrides the model of the constructor when the
/// session is created. A session keeps the model it was created with, the API has no way to
/// change it afterwards.
/// </para>
/// <para>
/// The API always converses, it has no transcription-only session: asking for
/// <see cref="RealtimeSessionKind.Transcription" /> (or any other session kind than
/// <see cref="RealtimeSessionKind.Conversation" />) throws a <see cref="NotSupportedException" />,
/// transcribe with an <see cref="ISpeechToTextClient" />
/// (<see cref="DashScopeClientExtensions.AsSpeechToTextClient" />) instead.
/// </para>
/// </remarks>
[Experimental("MEAI001")]
public sealed class DashScopeRealtimeClient : IRealtimeClient
{
    private readonly IDashScopeClient _dashScopeClient;
    private readonly string _modelId;
    private readonly ChatClientMetadata _metadata;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashScopeRealtimeClient" />.
    /// </summary>
    /// <param name="dashScopeClient">The DashScope client that opens the sessions.</param>
    /// <param name="modelId">The model to use, e.g. qwen3.8-omni-flash-realtime,
    /// <see cref="RealtimeSessionOptions.Model"/> overrides it when set.</param>
    public DashScopeRealtimeClient(IDashScopeClient dashScopeClient, string modelId)
    {
        ArgumentNullException.ThrowIfNull(dashScopeClient);
        ArgumentNullException.ThrowIfNull(modelId);

        _dashScopeClient = dashScopeClient;
        _modelId = modelId;
        _metadata = new ChatClientMetadata("dashscope", dashScopeClient.BaseAddress, modelId);
    }

    /// <inheritdoc />
    /// <exception cref="NotSupportedException"><paramref name="options" /> asks for a session that
    /// is no conversation, or for a tool choice.</exception>
    /// <exception cref="DashScopeException">The server rejected the configuration of
    /// <paramref name="options" />.</exception>
    public async Task<IRealtimeClientSession> CreateSessionAsync(
        RealtimeSessionOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (options is not null)
        {
            DashScopeRealtimeClientSession.Validate(options);
        }

        // the model names the model of the connection, which cannot change afterwards
        var modelId = options?.Model ?? _modelId;
        var session = await _dashScopeClient.CreateOmniRealtimeSocketSessionAsync(modelId, null, cancellationToken);
        var realtimeSession = new DashScopeRealtimeClientSession(
            session,
            new ChatClientMetadata("dashscope", _dashScopeClient.BaseAddress, modelId));
        try
        {
            if (options is not null)
            {
                await realtimeSession.SendAsync(new SessionUpdateRealtimeClientMessage(options), cancellationToken);
            }

            return realtimeSession;
        }
        catch
        {
            // the server closes the connection after it rejected the configuration, the session is of no use anymore
            await realtimeSession.DisposeAsync();
            throw;
        }
    }

    /// <inheritdoc />
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return
            serviceKey is not null ? null :
            serviceType == typeof(ChatClientMetadata) ? _metadata :
            serviceType == typeof(IDashScopeClient) ? _dashScopeClient :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // Nothing to dispose. Implementation required for the IRealtimeClient interface.
    }
}
