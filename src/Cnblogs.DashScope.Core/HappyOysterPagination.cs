namespace Cnblogs.DashScope.Core;

/// <summary>
/// The pagination of a HappyOyster list. The service clamps the page to 1 and the page size to
/// the range 1 to 100, read the applied values from here to turn the pages.
/// </summary>
/// <param name="Page">The page, counted from 1.</param>
/// <param name="PageSize">The page size the service applied.</param>
/// <param name="Total">The total number of items.</param>
/// <param name="HasMore">Whether a next page follows.</param>
public record HappyOysterPagination(int Page, int PageSize, int Total, bool HasMore);
