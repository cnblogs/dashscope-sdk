using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The page data of a <see cref="IDashScopeClient.GetFineTuneJobValidationDetailsAsync"/> response.
/// </summary>
/// <param name="PageNo">The page index, starting from 1.</param>
/// <param name="PageSize">The page size of the request.</param>
/// <param name="Total">The number of validation data of the job.</param>
/// <param name="Items">The previews of the page.</param>
public record DashScopeFineTuneValidationDetailPage(
    int PageNo,
    int PageSize,
    int Total,
    [property: JsonPropertyName("list")] List<DashScopeFineTuneValidationDetail> Items);
