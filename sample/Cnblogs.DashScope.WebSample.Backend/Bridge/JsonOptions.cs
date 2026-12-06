using System.Text.Json;

namespace Cnblogs.DashScope.WebSample.Backend;

internal static class JsonOptions
{
    internal static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
}
