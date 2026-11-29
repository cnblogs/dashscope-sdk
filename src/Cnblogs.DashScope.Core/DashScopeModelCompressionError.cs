namespace Cnblogs.DashScope.Core;

/// <summary>
/// Why a model compression job failed, see
/// <see cref="DashScopeModelCompressionJobOutput.Error"/>.
/// </summary>
/// <param name="Code">The error code.</param>
/// <param name="Message">The error message.</param>
public record DashScopeModelCompressionError(string? Code, string? Message);
