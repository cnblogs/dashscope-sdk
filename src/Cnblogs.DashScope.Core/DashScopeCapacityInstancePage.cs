using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of capacity instances, returned by
/// <see cref="IDashScopeClient.ListCapacityInstancesAsync"/>. Unlike the other pages the service
/// names the members in camelCase.
/// </summary>
/// <param name="Records">The instances of the page.</param>
/// <param name="Items">The number of instances matching the filter.</param>
/// <param name="Page">The page index, starting from 1.</param>
/// <param name="ItemsPerPage">The page size of the request. Its wire name is camelCase unlike
/// every other member.</param>
/// <param name="PageCount">The number of pages. Its wire name is camelCase as well.</param>
public record DashScopeCapacityInstancePage(
    List<DashScopeCapacityInstanceOutput> Records,
    int Items,
    int Page,
    [property: JsonPropertyName("itemsPerPage")] int ItemsPerPage,
    [property: JsonPropertyName("pageCount")] int PageCount);
