using System.Runtime.InteropServices.JavaScript;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static partial class Bridge
{
    /// <summary>
    /// Exchange the configured permanent api key for a temporary one and return
    /// <c>{ token, expiresAt }</c>, throws on failure.
    /// </summary>
    [JSExport]
    internal static async Task<string> IssueTemporaryApiKeyAsync(string operationId, int expireSeconds)
    {
        var cancellationToken = BeginOperation(operationId);
        try
        {
            var key = await Client.CreateTemporaryApiKeyAsync(expireSeconds, cancellationToken);
            return Serialize(new { token = key.Token, expiresAt = key.ExpiresAt });
        }
        finally
        {
            EndOperation(operationId);
        }
    }
}
