namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of HappyOyster worlds, returned by <see cref="IDashScopeClient.HappyOysterListWorldsAsync"/>.
/// </summary>
/// <param name="Items">The worlds of the page, an empty list when there are none.</param>
/// <param name="Pagination">The applied page and the total number of worlds.</param>
public record HappyOysterWorldList(List<HappyOysterWorldListItem> Items, HappyOysterPagination Pagination);
