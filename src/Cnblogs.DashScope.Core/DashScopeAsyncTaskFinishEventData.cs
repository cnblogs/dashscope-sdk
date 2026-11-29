using System.Text.Json;
using System.Text.Json.Serialization;
using Cnblogs.DashScope.Core.Internals;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The <c>data</c> of a <see cref="DashScopeAsyncTaskFinishEvent"/>, the finished task it reports.
/// </summary>
public record DashScopeAsyncTaskFinishEventData
{
    /// <summary>
    /// The unique id of the task.
    /// </summary>
    [JsonPropertyName("task_id")]
    public string TaskId { get; set; } = string.Empty;

    /// <summary>
    /// The status of the task.
    /// </summary>
    [JsonPropertyName("task_status")]
    public DashScopeTaskStatus TaskStatus { get; set; }

    /// <summary>
    /// The request id the task was created by.
    /// </summary>
    [JsonPropertyName("request_id")]
    public string RequestId { get; set; } = string.Empty;

    /// <summary>
    /// The unique key of the model api the task was created with, in the form
    /// <c>apikey:version:group:task:function-call:model</c>.
    /// </summary>
    [JsonPropertyName("user_api_unique_key")]
    public string UserApiUniqueKey { get; set; } = string.Empty;

    /// <summary>
    /// The time the task started, as a Beijing time (UTC+8) without an offset.
    /// </summary>
    [JsonPropertyName("start_time")]
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? StartTime { get; set; }

    /// <summary>
    /// The time the task ended, as a Beijing time (UTC+8) without an offset.
    /// </summary>
    [JsonPropertyName("end_time")]
    [JsonConverter(typeof(DashScopeDateTimeConvertor))]
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// The region the task belongs to, e.g. <c>cn-beijing</c>.
    /// </summary>
    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;

    /// <summary>
    /// The id of the api key the task was created with.
    /// </summary>
    [JsonPropertyName("api_key_id")]
    public string ApiKeyId { get; set; } = string.Empty;

    /// <summary>
    /// Whether the event carries the result of the task in <see cref="OutputResult"/>. The events are
    /// pushed with their result, the documentation still shows events without one.
    /// </summary>
    [JsonPropertyName("contain_result")]
    public bool ContainResult { get; set; }

    /// <summary>
    /// The result of the task when <see cref="ContainResult"/> is true, null otherwise. It is the response
    /// of the task query without its request id (which is <see cref="RequestId"/>), i.e. the members
    /// <c>model</c>, <c>output</c> and <c>usage</c>. The shape of the output depends on the model api, so
    /// it is left as raw JSON: read it as the response type of the task, e.g.
    /// <see cref="ModelResponse{ImageGenerationOutput, MultimodalTokenUsage}"/>, with
    /// <see cref="DashScopeDefaults.SerializationOptions"/>. A failed task carries its error code and
    /// message in the output.
    /// </summary>
    [JsonPropertyName("output_result")]
    public JsonElement? OutputResult { get; set; }
}
