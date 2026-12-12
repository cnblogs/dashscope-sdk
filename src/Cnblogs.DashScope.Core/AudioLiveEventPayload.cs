using System.Text.Json.Nodes;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The inner event of a Qwen-Audio-Live server event, the Event of a session.event or a
/// response.event event. A session.event carries the frontend function call in
/// <see cref="Item"/> (with <see cref="OutputIndex"/> and <see cref="ResponseId"/>), a
/// response.event forwards one streaming event of the backend Responses model: read
/// <see cref="Type"/> and the raw <see cref="Response"/> object - a type of response.completed
/// means the backend generation has finished, its response carries the token usage. The other
/// members of the raw response objects follow the Responses API.
/// </summary>
public class AudioLiveEventPayload
{
    /// <summary>
    /// The type of the inner event, e.g. response.output_item.added (session.event) or
    /// response.completed (response.event).
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The function call item of the inner event. session.event events.
    /// </summary>
    public AudioLiveFunctionCallItem? Item { get; set; }

    /// <summary>
    /// The index of the item within the output. session.event events.
    /// </summary>
    public double? OutputIndex { get; set; }

    /// <summary>
    /// The id of the frontend response. session.event events.
    /// </summary>
    public string? ResponseId { get; set; }

    /// <summary>
    /// The response object of the inner event, e.g. the id and the token usage of a
    /// response.completed. response.event events, the fields follow the Responses API.
    /// </summary>
    public JsonNode? Response { get; set; }
}
