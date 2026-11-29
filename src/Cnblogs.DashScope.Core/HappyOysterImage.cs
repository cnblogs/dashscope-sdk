namespace Cnblogs.DashScope.Core;

/// <summary>
/// An image reference of the HappyOyster Open API, e.g. the first frame of a world or the
/// reference image of a subject. Pass either <see cref="Url"/> or <see cref="Base64"/>, they are
/// mutually exclusive. JPG / JPEG / PNG / WebP, strictly smaller than 6 MB.
/// </summary>
public class HappyOysterImage
{
    /// <summary>
    /// The public url of the image, reachable by the service. Adventure and Directing require a
    /// landscape image (width / height between 1.5 and 2.0), Acting a portrait one for the 9:16
    /// aspect ratio (width / height between 0.5 and 0.667) or a landscape one for 16:9.
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// The base64 content of the image, preferably a complete data URI
    /// (<c>data:image/&lt;subtype&gt;;base64,&lt;payload&gt;</c>). The service never returns it.
    /// </summary>
    public string? Base64 { get; set; }

    /// <summary>
    /// The type of the reference image, <c>default</c> when it is not set.
    /// </summary>
    public string? ReferenceType { get; set; }

    /// <summary>
    /// The media id the service assigned to a stored image, e.g. the first frame of a world.
    /// Returned by the service only, it is not documented.
    /// </summary>
    public string? MediaId { get; set; }
}
