namespace Cnblogs.DashScope.WebSample.Backend.Models;

// { "name": "qwen"?, "capability": "TG"?, "pageNo": 1, "pageSize": 20 }
internal sealed record ModelCatalogQueryDto(string? Name = null, string? Capability = null, int PageNo = 1, int PageSize = 20);
