namespace Cnblogs.DashScope.Core;

/// <summary>
/// Represents one content of a <see cref="MultimodalMessage"/>.
/// </summary>
/// <param name="Image">Image url.</param>
/// <param name="Text">Text content.</param>
/// <param name="Audio">Audio url.</param>
/// <param name="Video">Video urls.</param>
/// <param name="MinPixels">For the OCR models only (qwen3.5-ocr). Minimal pixels for ocr task.</param>
/// <param name="MaxPixels">For the OCR models only (qwen3.5-ocr). Maximum pixels for ocr task.</param>
/// <param name="EnableRotate">For the OCR models only (qwen3.5-ocr). Rotate before ocr.</param>
/// <param name="Fps">For video content, model will read the video by 1/fps seconds; for frame sequence, indicate that the frame is captured by 1/fps seconds.</param>
/// <param name="TotalPixels">For video content or frame sequence, the maximum total pixels of all frames (pixels per frame * frame count). Frames are scaled down when the limit is exceeded, but the pixels of a single frame always stay within [min_pixels, max_pixels]. Defaults to 134217728 for qwen3-vl-plus series models.</param>
/// <param name="MaxFrames">For video content or frame sequence, the maximum number of frames to extract. When the frame count calculated by <c>fps</c> exceeds this limit, frames are evenly sampled within it. Defaults to 2000 for qwen3-vl-plus series models.</param>
/// <param name="OcrResult">Extra data from OCR task.</param>
/// <param name="ImageHw">Size of input images after resizing, in [height, width] pixels. Only present in the response when <see cref="IMultimodalParameters.VlEnableImageHwOutput"/> is set, one entry per input image.</param>
/// <param name="CacheControl">Mark an explicit cache breakpoint on this content block, the model caches the prefix from the messages array to this content block.</param>
/// <param name="Type">The type of a recorded speech recognition content (Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash
/// models): input_audio for the audio to recognize (user message), input_text for the recognized text of previous
/// turns or a domain word list (user message), text for the replies of the LLM in previous turns (assistant message).</param>
/// <param name="InputAudio">The audio input, required when <paramref name="Type"/> is input_audio.</param>
/// <param name="FileUrl">The url of a pdf document: a public http(s) url or a temporary <c>oss://</c> link of
/// <see cref="IDashScopeClient.UploadTemporaryFileAsync(string, Stream, string, CancellationToken)"/>. The models
/// qwen4-max, qwen3.8-max, qwen3.8-flash, qwen3.8-27b and kimi-k3.1-pro read it, in a user message only.</param>
/// <param name="FileData">A pdf document as a base64 data uri, <c>data:application/pdf;base64,...</c>, read by the
/// same models as <paramref name="FileUrl"/>.</param>
/// <param name="Filename">The name of the document of <paramref name="FileData"/>, the documentation of the service
/// requires it with a data uri. A file <c>fileid://</c> id is no <paramref name="FileUrl"/>: the service answers
/// <c>file_url must be a valid HTTP or HTTPS URL</c>.</param>
/// <param name="Detail">The precision the model processes the <paramref name="Image"/> with: <c>high</c> (the default) keeps the
/// original resolution, up to 16,777,216 pixels; <c>low</c> and <c>auto</c> cap it at 2,621,440 pixels, which costs fewer input
/// tokens. Read by the Max, Plus and Flash models since Qwen4. An explicit <paramref name="MaxPixels"/> takes precedence over
/// it.</param>
/// <param name="ImageType">The type of the <paramref name="Image"/> reference for the webpage skill of
/// kling-v4-long-image-generation: <c>style</c> (visual and layout style reference) or <c>subject</c> (keep the
/// subject of the image and design around it). Required for every reference image when the skill is webpage,
/// at most one image of each type; do not set it for the ecommerce skill nor for kling-v4-image-generation,
/// which answers <c>InvalidParameter</c> when it is present.</param>
/// <param name="WatermarkImage">The url of the watermarked version of <paramref name="Image"/>, only present
/// in the response of kling-v4 image and long image generation when the watermark was enabled and the
/// resource was generated.</param>
public record MultimodalMessageContent(
    string? Image = null,
    string? Text = null,
    string? Audio = null,
    MultimodalMessageVideoContent? Video = null,
    int? MinPixels = null,
    int? MaxPixels = null,
    bool? EnableRotate = null,
    float? Fps = null,
    int? TotalPixels = null,
    int? MaxFrames = null,
    MultimodalOcrResult? OcrResult = null,
    int[][]? ImageHw = null,
    CacheControlOptions? CacheControl = null,
    string? Type = null,
    MultimodalInputAudio? InputAudio = null,
    string? FileUrl = null,
    string? FileData = null,
    string? Filename = null,
    string? Detail = null,
    string? ImageType = null,
    string? WatermarkImage = null)
{
    private const string OssSchema = "oss://";

    /// <summary>
    /// Represents an image content.
    /// </summary>
    /// <param name="url">Image url.</param>
    /// <param name="minPixels">For the OCR models only (qwen3.5-ocr). Minimal pixels for ocr task.</param>
    /// <param name="maxPixels">For the OCR models only (qwen3.5-ocr). Maximum pixels for ocr task.</param>
    /// <param name="enableRotate">For OCR models only. Auto rotate images before OCR.</param>
    /// <param name="detail">The precision the model processes the image with, see <see cref="Detail"/>.</param>
    /// <param name="imageType">The reference type of the image for the webpage skill of
    /// kling-v4-long-image-generation, see <see cref="ImageType"/>.</param>
    /// <returns></returns>
    public static MultimodalMessageContent ImageContent(
        string url,
        int? minPixels = null,
        int? maxPixels = null,
        bool? enableRotate = null,
        string? detail = null,
        string? imageType = null)
    {
        return new MultimodalMessageContent(
            url,
            MinPixels: minPixels,
            MaxPixels: maxPixels,
            EnableRotate: enableRotate,
            Detail: detail,
            ImageType: imageType);
    }

    /// <summary>
    /// Represents an image content.
    /// </summary>
    /// <param name="bytes">Image binary to sent using base64 data uri.</param>
    /// <param name="mediaType">Image media type.</param>
    /// <param name="minPixels">For the OCR models only (qwen3.5-ocr). Minimal pixels for ocr task.</param>
    /// <param name="maxPixels">For the OCR models only (qwen3.5-ocr). Maximum pixels for ocr task.</param>
    /// <param name="enableRotate">For OCR models only. Auto rotate images before OCR.</param>
    /// <param name="detail">The precision the model processes the image with, see <see cref="Detail"/>.</param>
    /// <param name="imageType">The reference type of the image for the webpage skill of
    /// kling-v4-long-image-generation, see <see cref="ImageType"/>.</param>
    /// <returns></returns>
    public static MultimodalMessageContent ImageContent(
        ReadOnlySpan<byte> bytes,
        string mediaType,
        int? minPixels = null,
        int? maxPixels = null,
        bool? enableRotate = null,
        string? detail = null,
        string? imageType = null)
    {
        return ImageContent(
            $"data:{mediaType};base64,{Convert.ToBase64String(bytes)}",
            minPixels,
            maxPixels,
            enableRotate,
            detail,
            imageType);
    }

    /// <summary>
    /// Represents a text content.
    /// </summary>
    /// <param name="text">Text content.</param>
    /// <param name="cacheControl">Mark an explicit cache breakpoint on the text content.</param>
    /// <returns></returns>
    public static MultimodalMessageContent TextContent(string text, CacheControlOptions? cacheControl = null)
    {
        return new MultimodalMessageContent(Text: text, CacheControl: cacheControl);
    }

    /// <summary>
    /// Represents an audio content.
    /// </summary>
    /// <param name="audioUrl">The url of the audio, or a base64 data uri of a local file.</param>
    /// <returns></returns>
    public static MultimodalMessageContent AudioContent(string audioUrl)
    {
        return new MultimodalMessageContent(Audio: audioUrl);
    }

    /// <summary>
    /// Represents an audio content.
    /// </summary>
    /// <param name="bytes">The audio binary to send using a base64 data uri.</param>
    /// <param name="mediaType">The media type of the audio, e.g. audio/wav, audio/mpeg.</param>
    /// <returns></returns>
    public static MultimodalMessageContent AudioContent(ReadOnlySpan<byte> bytes, string mediaType)
    {
        return AudioContent($"data:{mediaType};base64,{Convert.ToBase64String(bytes)}");
    }

    /// <summary>
    /// Represents the audio to recognize in a recorded speech recognition request
    /// (Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash models).
    /// </summary>
    /// <param name="audioUrlOrDataUri">A publicly accessible audio url, or a base64 data uri.</param>
    /// <returns></returns>
    public static MultimodalMessageContent InputAudioContent(string audioUrlOrDataUri)
    {
        return new MultimodalMessageContent(Type: "input_audio", InputAudio: new MultimodalInputAudio(audioUrlOrDataUri));
    }

    /// <summary>
    /// Represents the audio to recognize in a recorded speech recognition request
    /// (Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash models).
    /// </summary>
    /// <param name="bytes">The audio binary to send using a base64 data uri.</param>
    /// <param name="mediaType">The media type of the audio, e.g. audio/wav, audio/mpeg.</param>
    /// <returns></returns>
    public static MultimodalMessageContent InputAudioContent(ReadOnlySpan<byte> bytes, string mediaType)
    {
        return InputAudioContent($"data:{mediaType};base64,{Convert.ToBase64String(bytes)}");
    }

    /// <summary>
    /// Represents the recognized text of the user's speech in previous turns, or a word list of the domain,
    /// used as the conversation context of a recorded speech recognition request
    /// (Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash models).
    /// </summary>
    /// <param name="text">The text content.</param>
    /// <returns></returns>
    public static MultimodalMessageContent InputTextContent(string text)
    {
        return new MultimodalMessageContent(Type: "input_text", Text: text);
    }

    /// <summary>
    /// Represents the reply of the LLM in previous turns, used as the conversation context of a recorded
    /// speech recognition request (Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash models).
    /// </summary>
    /// <param name="text">The text content.</param>
    /// <returns></returns>
    public static MultimodalMessageContent AssistantTextContent(string text)
    {
        return new MultimodalMessageContent(Type: "text", Text: text);
    }

    /// <summary>
    /// Represents video contents.
    /// </summary>
    /// <param name="frames">The urls of the frames.</param>
    /// <param name="fps">The fps of the frame</param>
    /// <returns></returns>
    public static MultimodalMessageContent VideoFrames(IEnumerable<string> frames, int? fps = null)
    {
        return new MultimodalMessageContent(Video: MultimodalMessageVideoContent.FrameSequence(frames), Fps: fps);
    }

    /// <summary>
    /// Represents a video content.
    /// </summary>
    /// <param name="url">The url of the video.</param>
    /// <param name="fps">The fps for modal to capture frames by.</param>
    /// <returns></returns>
    public static MultimodalMessageContent VideoContent(string url, int? fps = null)
    {
        return new MultimodalMessageContent(Video: MultimodalMessageVideoContent.Video(url), Fps: fps);
    }

    /// <summary>
    /// Represents a pdf document by its url, at most 150 MB and 256 pages. Every page is parsed
    /// and billed, and the parsed text and images count as input tokens.
    /// </summary>
    /// <param name="fileUrl">A public http(s) url of the pdf, or a temporary <c>oss://</c> link of
    /// <see cref="IDashScopeClient.UploadTemporaryFileAsync(string, Stream, string, CancellationToken)"/>.</param>
    /// <returns></returns>
    public static MultimodalMessageContent FileContent(string fileUrl)
    {
        return new MultimodalMessageContent(FileUrl: fileUrl);
    }

    /// <summary>
    /// Represents a pdf document from its bytes, sent as a base64 data uri (a third larger than
    /// the bytes) with its name, at most 150 MB and 256 pages. Every page is parsed and billed,
    /// and the parsed text and images count as input tokens.
    /// </summary>
    /// <param name="bytes">The pdf binary to send.</param>
    /// <param name="filename">The name of the document, the documentation of the service requires it with a data uri.</param>
    /// <returns></returns>
    public static MultimodalMessageContent FileContent(ReadOnlySpan<byte> bytes, string filename)
    {
        return new MultimodalMessageContent(
            FileData: $"data:application/pdf;base64,{Convert.ToBase64String(bytes)}",
            Filename: filename);
    }

    internal bool IsOss()
        => Image?.StartsWith(OssSchema) == true
           || Audio?.StartsWith(OssSchema) == true
           || InputAudio?.Data.StartsWith(OssSchema) == true
           || Video?.Urls.Any(v => v.StartsWith(OssSchema)) == true
           || FileUrl?.StartsWith(OssSchema) == true;
}
