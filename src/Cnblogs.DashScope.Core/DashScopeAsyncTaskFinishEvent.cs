using System.Text.Json.Serialization;

namespace Cnblogs.DashScope.Core;

/// <summary>
/// The <c>dashscope:System:AsyncTaskFinish</c> event, the body EventBridge posts to the HTTP callback url
/// (or pushes to the message queue) configured for the asynchronous tasks of Bailian once a task finished.
/// The event names the finished task in <see cref="Data"/> and, as the events are pushed now, carries its
/// result in <see cref="DashScopeAsyncTaskFinishEventData.OutputResult"/> already; without a result query
/// the task once by <see cref="DashScopeAsyncTaskFinishEventData.TaskId"/> instead of polling it.
/// </summary>
/// <remarks>
/// The event is deserialized by the application receiving the callback, so every member carries its wire
/// name explicitly and it binds with the default <see cref="System.Text.Json.JsonSerializerOptions"/> of
/// ASP.NET Core, as well as with <see cref="DashScopeDefaults.SerializationOptions"/>.
/// </remarks>
public record DashScopeAsyncTaskFinishEvent
{
    /// <summary>
    /// The unique id of the event.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The event source, <c>acs.dashscope</c>.
    /// </summary>
    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// The event type, <c>dashscope:System:AsyncTaskFinish</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// The version of the CloudEvents specification, <c>1.0</c>.
    /// </summary>
    [JsonPropertyName("specversion")]
    public string SpecVersion { get; set; } = string.Empty;

    /// <summary>
    /// The time the event happened, i.e. the task finished.
    /// </summary>
    [JsonPropertyName("time")]
    public DateTimeOffset? Time { get; set; }

    /// <summary>
    /// The content type of <see cref="Data"/>, <c>application/json;charset=utf-8</c>.
    /// </summary>
    [JsonPropertyName("datacontenttype")]
    public string DataContentType { get; set; } = string.Empty;

    /// <summary>
    /// The task the event reports.
    /// </summary>
    [JsonPropertyName("data")]
    public DashScopeAsyncTaskFinishEventData Data { get; set; } = new();

    /// <summary>
    /// The id of the Aliyun account the task belongs to.
    /// </summary>
    [JsonPropertyName("aliyunaccountid")]
    public string AliyunAccountId { get; set; } = string.Empty;

    /// <summary>
    /// The id of the Aliyun account the event originates from.
    /// </summary>
    [JsonPropertyName("aliyunoriginalaccountid")]
    public string AliyunOriginalAccountId { get; set; } = string.Empty;

    /// <summary>
    /// The time EventBridge received the event.
    /// </summary>
    [JsonPropertyName("aliyunpublishtime")]
    public DateTimeOffset? AliyunPublishTime { get; set; }

    /// <summary>
    /// The name of the event bus that received the event, <c>default</c>.
    /// </summary>
    [JsonPropertyName("aliyuneventbusname")]
    public string AliyunEventBusName { get; set; } = string.Empty;

    /// <summary>
    /// The region of the event bus, e.g. <c>cn-beijing</c>.
    /// </summary>
    [JsonPropertyName("aliyunregionid")]
    public string AliyunRegionId { get; set; } = string.Empty;
}
