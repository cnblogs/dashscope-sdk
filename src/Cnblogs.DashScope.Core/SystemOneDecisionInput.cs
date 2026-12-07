namespace Cnblogs.DashScope.Core;

/// <summary>
/// The request of a decision model call (the System One protocol, models <c>decision-model</c>
/// and <c>decision-model-preview</c>). The model answers every question with a single forward
/// pass - a choice, a yes / no probability or a score, each with its probability distribution -
/// and generates no text.
/// </summary>
/// <example>
/// <code>
/// var input = new SystemOneDecisionInput
/// {
///     Model = "decision-model",
///     State = new { ticket_id = "T-1001", content = "The payment has not arrived 24 hours after the order." },
///     Questions = new Dictionary&lt;string, SystemOneQuestion&gt;
///     {
///         ["department"] = SystemOneQuestion.Choice("Which team should handle it?", new Dictionary&lt;string, string&gt;
///         {
///             ["billing"] = "Payment, refund and invoice issues",
///             ["technical"] = "Product failures and integration issues"
///         }),
///         ["escalate"] = SystemOneQuestion.Noul("Should the on-call engineer be notified right away?")
///     }
/// };
/// </code>
/// </example>
public class SystemOneDecisionInput
{
    /// <summary>
    /// The model to use, e.g. decision-model.
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// The business state to decide on: a text, a conversation or a structured object. An object
    /// is serialized and sent to the model as it is, pass an anonymous object, a dictionary or a
    /// list for the structured forms.
    /// </summary>
    public object State { get; set; } = string.Empty;

    /// <summary>
    /// The questions to answer, keyed by a caller defined question id that is used to look the
    /// answer up in <see cref="SystemOneDecision.Answers"/>. At most 16 questions, the latency
    /// grows with the question count.
    /// </summary>
    public Dictionary<string, SystemOneQuestion> Questions { get; set; } = new();

    /// <summary>
    /// A single image, visible to every question of the request. At most 4 images per question
    /// and 16 per request, JPEG / PNG / WebP. Only the formal decision-model accepts images.
    /// Mutually exclusive with <see cref="Images"/> and <see cref="Assets"/> - at most one of
    /// the three may be set, even an explicit null counts as set.
    /// </summary>
    public SystemOneImage? Image { get; set; }

    /// <summary>
    /// Multiple images, all of them visible to every question, there is no way to scope a single
    /// image to a single question. An empty list is rejected. Mutually exclusive with
    /// <see cref="Image"/> and <see cref="Assets"/>.
    /// </summary>
    public List<SystemOneImage>? Images { get; set; }

    /// <summary>
    /// Images keyed by a caller defined asset id, for per-question visibility: an image is only
    /// visible to the questions that reference its asset id - a reference is the asset id as a
    /// whole string value inside the <c>state</c> (shared by every question) or inside the
    /// <c>instructions</c> / <c>criteria</c> of the question. Every asset must be referenced at
    /// least once, otherwise the request is rejected with <c>ASSET_UNREFERENCED</c>. Mutually
    /// exclusive with <see cref="Image"/> and <see cref="Images"/>.
    /// </summary>
    public Dictionary<string, SystemOneImage>? Assets { get; set; }
}
