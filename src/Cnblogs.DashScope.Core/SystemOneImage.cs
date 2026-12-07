namespace Cnblogs.DashScope.Core;

/// <summary>
/// An image input of the decision model (the System One protocol). Pass either
/// <see cref="Url"/> or <see cref="DataBase64"/>, exactly one of them must be set. JPEG, PNG
/// and WebP.
/// </summary>
public class SystemOneImage
{
    /// <summary>
    /// The image source: a publicly reachable HTTP / HTTPS image url or a Base64 data url
    /// (<c>data:image/&lt;subtype&gt;;base64,&lt;payload&gt;</c>). The service downloads the
    /// image, every redirect hop is rechecked to stay on HTTP / HTTPS. Exactly one of
    /// <see cref="Url"/> and <see cref="DataBase64"/> must be set, otherwise the request is
    /// rejected with <c>IMAGE_SOURCE_INVALID</c>.
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// The pure Base64 of the image bytes, without the <c>data:image/...;base64,</c> prefix -
    /// a prefixed value is rejected with <c>IMAGE_BASE64_INVALID</c>, pass a data url through
    /// <see cref="Url"/> instead.
    /// </summary>
    public string? DataBase64 { get; set; }

    /// <summary>
    /// The type of the image, always <c>image</c>. Optional inside
    /// <see cref="SystemOneDecisionInput.Image"/> and <see cref="SystemOneDecisionInput.Images"/>,
    /// required inside <see cref="SystemOneDecisionInput.Assets"/> - a missing or non-image
    /// value is rejected with <c>IMAGE_TYPE_INVALID</c>.
    /// </summary>
    public string? Type { get; set; }
}
