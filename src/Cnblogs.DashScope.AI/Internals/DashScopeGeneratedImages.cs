using Microsoft.Extensions.AI;

namespace Cnblogs.DashScope.AI.Internals;

/// <summary>
/// The images one call of <see cref="DashScopeImageGenerator" /> got from the service, before they
/// are turned into the contents of the response.
/// </summary>
/// <param name="Images">The urls of the generated images in the order of the service, each with the
/// object of the response that carried it.</param>
/// <param name="Usage">The usage the service reported, null when it reported none.</param>
/// <param name="RawResponse">The response of the service: the <c>ModelResponse</c> of the
/// synchronous call, or the last task query of an asynchronous one.</param>
internal sealed record DashScopeGeneratedImages(
    IReadOnlyList<(string Url, object Raw)> Images,
    UsageDetails? Usage,
    object RawResponse);
