namespace Cnblogs.DashScope.Core;

/// <summary>
/// Mask configuration for vidu-i2.5 image editing tasks, which marks the region of the reference image to edit.
/// </summary>
public class MultimodalMaskOptions
{
    /// <summary>
    /// URL of the mask image that marks the region to edit.
    /// </summary>
    public string? Image { get; set; }
}
