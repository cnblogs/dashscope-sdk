namespace Cnblogs.DashScope.Core;

/// <summary>
/// The four video variants of a completed HappyOyster travel.
/// </summary>
/// <param name="Original">The raw recording.</param>
/// <param name="WithWatermark">The recording with the watermark only.</param>
/// <param name="WithInstruction">The recording with the instruction overlay only: the exploration
/// overlay of an Adventure travel, the subtitles of the text instructions otherwise.</param>
/// <param name="WithInstructionAndWatermark">The recording with the instruction overlay and the
/// watermark, the variant that is recommended for delivery.</param>
public record HappyOysterArtifactVideos(
    HappyOysterArtifactVideo Original,
    HappyOysterArtifactVideo WithWatermark,
    HappyOysterArtifactVideo WithInstruction,
    HappyOysterArtifactVideo WithInstructionAndWatermark);
