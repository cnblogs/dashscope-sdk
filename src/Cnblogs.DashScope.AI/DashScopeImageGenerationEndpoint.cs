using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.AI;

/// <summary>
/// The DashScope API an <see cref="DashScopeImageGenerator" /> calls. The generator picks it by the
/// model of the request, see <see cref="DashScopeImageGeneratorOptions.Endpoint" /> to fix it.
/// </summary>
public enum DashScopeImageGenerationEndpoint
{
    /// <summary>
    /// The synchronous multimodal generation API
    /// (<c>POST /api/v1/services/aigc/multimodal-generation/generation</c>,
    /// <see cref="IDashScopeClient.GetMultimodalGenerationAsync" />).
    /// One call answers the images, for text-to-image and for editing: the qwen-image models, the
    /// wan2.6 / wan2.7 image models and z-image are served here.
    /// </summary>
    MultimodalGeneration = 0,

    /// <summary>
    /// The asynchronous image generation API
    /// (<c>POST /api/v1/services/aigc/image-generation/generation</c> with
    /// <c>X-DashScope-Async: enable</c>, <see cref="IDashScopeClient.CreateImageGenerationTaskAsync" />).
    /// The generator queries the task (<see cref="IDashScopeClient.GetImageGenerationTaskAsync" />)
    /// until it ends. The kling and vidu image models are served here only.
    /// </summary>
    ImageGenerationTask = 1,

    /// <summary>
    /// The asynchronous text-to-image API (<c>POST /api/v1/services/aigc/text2image/image-synthesis</c>
    /// with <c>X-DashScope-Async: enable</c>,
    /// <see cref="IDashScopeClient.CreateImageSynthesisTaskAsync" />).
    /// The generator queries the task (<see cref="IDashScopeClient.GetImageSynthesisTaskAsync" />)
    /// until it ends. The wanx2.0 / wanx2.1 / wan2.2 / wan2.5 text-to-image models are served here only.
    /// </summary>
    ImageSynthesisTask = 2,

    /// <summary>
    /// The asynchronous image-to-image API (<c>POST /api/v1/services/aigc/image2image/image-synthesis</c>
    /// with <c>X-DashScope-Async: enable</c>,
    /// <see cref="IDashScopeClient.CreateImage2ImageSynthesisTaskAsync" />).
    /// The generator queries the task (<see cref="IDashScopeClient.GetImage2ImageSynthesisTaskAsync" />)
    /// until it ends. The edit models wan2.5-i2i-preview and wanx2.1-imageedit are served here only.
    /// </summary>
    Image2ImageSynthesisTask = 3
}
