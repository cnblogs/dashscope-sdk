using System.Text.Json;

namespace Cnblogs.DashScope.WebSample;

internal static class JsonOptions
{
    internal static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
}
