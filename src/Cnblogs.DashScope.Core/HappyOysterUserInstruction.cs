namespace Cnblogs.DashScope.Core;

/// <summary>
/// A text instruction that was sent to a HappyOyster travel, see
/// <see cref="HappyOysterTravelStatus.UserInstructions"/>.
/// </summary>
/// <param name="Instruction">The text of the instruction.</param>
/// <param name="RelativeStartTimeMs">The start of the instruction on the timeline, in milliseconds.</param>
/// <param name="RelativeEndTimeMs">The end of the instruction on the timeline, in milliseconds.</param>
/// <param name="StartTime">The start of the instruction on the timeline, in seconds.</param>
/// <param name="EndTime">The end of the instruction on the timeline, in seconds.</param>
/// <param name="Status">The execution status of the instruction, e.g. executed.</param>
public record HappyOysterUserInstruction(
    string Instruction,
    long? RelativeStartTimeMs = null,
    long? RelativeEndTimeMs = null,
    double? StartTime = null,
    double? EndTime = null,
    string? Status = null);
