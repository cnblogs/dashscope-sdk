using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class TemporaryApiKey
    {
        public static readonly RequestSnapshot<DashScopeTemporaryApiKey> CreateNoSse = new(
            "create-temporary-api-key",
            new DashScopeTemporaryApiKey("st-lt-v1.<redacted>", 1795878377));

        public static readonly RequestSnapshot<DashScopeTemporaryApiKey> CreateWithTtlNoSse = new(
            "create-temporary-api-key-ttl",
            new DashScopeTemporaryApiKey("st-lt-v1.<redacted>", 1795880117));
    }
}
