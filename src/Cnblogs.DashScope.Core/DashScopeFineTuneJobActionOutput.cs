namespace Cnblogs.DashScope.Core;

/// <summary>
/// The outcome of cancelling or deleting a fine-tune job, the
/// <see cref="DashScopeFineTuneJobActionResult.Output"/> of the result.
/// </summary>
/// <param name="Status">The result of the operation, <c>success</c> when it was accepted.</param>
public record DashScopeFineTuneJobActionOutput(string Status);
