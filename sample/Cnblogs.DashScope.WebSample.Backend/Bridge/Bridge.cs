using System.Collections.Concurrent;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.WebSample.Backend;

// The JS-facing entry points of the sample backend. Payloads cross the interop boundary as JSON
// strings (camelCase, JsonSerializerDefaults.Web), so the Angular frontend needs no knowledge of
// C# types. Streaming examples push event envelopes through an Action<string> callback:
//   { "type": "delta", "content": ...?, "reasoning": ...? }   incremental output
//   { "type": "done",  ... }                                  final event of a stream
//   { "type": "error", "message": ..., "code": ...? }         replaces an exception
//   { "type": "cancelled" }                                   after Bridge.Cancel
// Non-streaming examples return the result JSON directly and report failures by throwing.
internal static partial class Bridge
{
    private static readonly Lock ConfigureLock = new();
    private static readonly ConcurrentDictionary<string, CancellationTokenSource> Operations = new();

    private static string? _apiKey;
    private static string? _workspaceId;
    private static volatile IDashScopeClient? _client;

    /// <summary>
    /// Set the DashScope credentials used by every example. Pass an empty api key to reset.
    /// </summary>
    [JSExport]
    internal static void Configure(string apiKey, string? workspaceId)
    {
        lock (ConfigureLock)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _apiKey = null;
                _workspaceId = null;
                _client = null;
                return;
            }

            _apiKey = apiKey;
            _workspaceId = string.IsNullOrWhiteSpace(workspaceId) ? null : workspaceId.Trim();
            _client = null;
        }
    }

    /// <summary>
    /// Abort a running operation started with the given id.
    /// </summary>
    [JSExport]
    internal static void Cancel(string operationId)
    {
        if (Operations.TryRemove(operationId, out var cts))
        {
            cts.Cancel();
        }
    }

    private static IDashScopeClient Client
    {
        get
        {
            var client = _client;
            if (client is not null)
            {
                return client;
            }

            var apiKey = _apiKey;
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("DashScope api key is not configured yet.");
            }

            lock (ConfigureLock)
            {
                client = _client;
                if (client is null)
                {
                    client = new DashScopeClient(apiKey, workspaceId: _workspaceId);
                    _client = client;
                }
            }

            return client;
        }
    }

    private static CancellationToken BeginOperation(string operationId)
    {
        var cts = new CancellationTokenSource();
        Operations[operationId] = cts;
        return cts.Token;
    }

    private static void EndOperation(string operationId)
    {
        if (Operations.TryRemove(operationId, out var cts))
        {
            cts.Dispose();
        }
    }

    // The reflection of System.Text.Json is safe under the trimming of the sample: the project
    // keeps it enabled and roots this assembly and the SDK ones (see the project file), and only
    // the DTOs and anonymous types of this assembly go through these two methods.
    internal static string Serialize<T>(T value) => JsonSerializer.Serialize(value, JsonOptions.Web);

    internal static T Deserialize<T>(string json)
        => JsonSerializer.Deserialize<T>(json, JsonOptions.Web)
           ?? throw new JsonException("The payload deserialized into null.");

    private static string Describe(Exception exception)
    {
        if (exception is DashScopeException dashScope)
        {
            return dashScope.Error is null
                ? $"{dashScope.Status}: {dashScope.Message}"
                : $"{dashScope.Error.Code}: {dashScope.Error.Message}";
        }

        return exception.Message;
    }
}
