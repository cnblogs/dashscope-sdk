namespace Cnblogs.DashScope.Core;

/// <summary>
/// One page of HappyOyster travels, returned by <see cref="IDashScopeClient.HappyOysterListTravelsAsync"/>.
/// </summary>
/// <param name="Items">The travels of the page, an empty list when there are none.</param>
/// <param name="Pagination">The applied page and the total number of travels.</param>
public record HappyOysterTravelList(List<HappyOysterTravelListItem> Items, HappyOysterPagination Pagination);
