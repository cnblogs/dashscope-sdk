using System.Text.Json;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class AsyncTaskFinishEventSerializationTests
{
    // the AsyncTaskFinish events EventBridge pushed for a wan2.6-t2i image generation task that
    // succeeded and for a wanx-style-repaint-v1 task that failed, both carrying the task result
    private const string SucceededCallbackBody = "RawHttpData/event-async-task-finish.json";
    private const string FailedCallbackBody = "RawHttpData/event-async-task-finish-failed.json";

    // the event shown by the documentation, a task whose result is not carried. Its time reads
    // 2023-1-25T01:45:16.969Z there, which DateTimeOffset does not parse (the events pushed by the
    // service carry two digit months), so it is written as 2023-10-25T01:45:16.969Z here
    private const string CallbackBodyWithoutResult =
        "{\"datacontenttype\":\"application/json;charset=utf-8\",\"aliyunaccountid\":\"xxxxx\","
        + "\"aliyunpublishtime\":\"2023-10-25T01:45:16.993Z\",\"data\":{\"start_time\":\"2023-10-25 09:45:09\","
        + "\"user_api_unique_key\":\"apikey:v1:audio:asr:transcription:paraformer-8k-v2\",\"task_status\":\"SUCCEEDED\","
        + "\"contain_result\":false,\"end_time\":\"2023-10-25 09:45:16\","
        + "\"task_id\":\"a154c328-xxxx-xxxx-xxxx-e52a9a7e9a35\",\"region\":\"cn-beijing\","
        + "\"request_id\":\"108f38f5-xxxx-xxxx-xxxx-6504db9080b3\",\"api_key_id\":\"1250\"},"
        + "\"aliyunoriginalaccountid\":\"xxxxxxxx\",\"specversion\":\"1.0\",\"aliyuneventbusname\":\"default\","
        + "\"id\":\"81765e5b-xxxx-xxxx-xxxx-bbad8dde2bd9\",\"source\":\"acs.dashscope\","
        + "\"time\":\"2023-10-25T01:45:16.969Z\",\"aliyunregionid\":\"cn-beijing\","
        + "\"type\":\"dashscope:System:AsyncTaskFinish\"}";

    private static readonly DashScopeAsyncTaskFinishEvent SucceededEvent = new()
    {
        Id = "91c1ef13-00db-496b-970a-e13b63a50f8d",
        Source = "acs.dashscope",
        Type = "dashscope:System:AsyncTaskFinish",
        SpecVersion = "1.0",
        Time = DateTimeOffset.Parse("2026-11-29T06:54:14.184Z"),
        DataContentType = "application/json;charset=utf-8",
        Data = new DashScopeAsyncTaskFinishEventData
        {
            TaskId = "221a1fcd-669c-4848-8798-cb20308e84f1",
            TaskStatus = DashScopeTaskStatus.Succeeded,
            RequestId = "504f5028-a500-9693-9199-6069c3b2f0e1",
            UserApiUniqueKey = "apikey:v1:aigc:image-generation:generation:wan2.6-t2i",
            StartTime = new DateTime(2026, 11, 29, 14, 54, 6),
            EndTime = new DateTime(2026, 11, 29, 14, 54, 14),
            Region = "cn-beijing",
            ApiKeyId = "67516",
            ContainResult = true,
            OutputResult = null // compared by its own, the equality of a JsonElement is bound to its document
        },
        AliyunAccountId = "xxxxx",
        AliyunOriginalAccountId = "xxxxx",
        AliyunPublishTime = DateTimeOffset.Parse("2026-11-29T06:54:14.223Z"),
        AliyunEventBusName = "default",
        AliyunRegionId = "cn-beijing"
    };

    private static readonly DashScopeAsyncTaskFinishEvent FailedEvent = new()
    {
        Id = "68483a16-9106-4358-b598-d9eb9e34d3d9",
        Source = "acs.dashscope",
        Type = "dashscope:System:AsyncTaskFinish",
        SpecVersion = "1.0",
        Time = DateTimeOffset.Parse("2026-11-29T06:55:51.717Z"),
        DataContentType = "application/json;charset=utf-8",
        Data = new DashScopeAsyncTaskFinishEventData
        {
            TaskId = "1a8956b4-29fd-4772-9152-68256b8099fe",
            TaskStatus = DashScopeTaskStatus.Failed,
            RequestId = "2c6fd0be-c619-92b5-bcfd-5f1a12aa8b7e",
            UserApiUniqueKey = "apikey:v1:aigc:image-generation:generation:wanx-style-repaint-v1",
            StartTime = new DateTime(2026, 11, 29, 14, 55, 51),
            EndTime = new DateTime(2026, 11, 29, 14, 55, 51),
            Region = "cn-beijing",
            ApiKeyId = "67516",
            ContainResult = true,
            OutputResult = null
        },
        AliyunAccountId = "xxxxx",
        AliyunOriginalAccountId = "xxxxx",
        AliyunPublishTime = DateTimeOffset.Parse("2026-11-29T06:55:51.756Z"),
        AliyunEventBusName = "default",
        AliyunRegionId = "cn-beijing"
    };

    private static readonly DashScopeAsyncTaskFinishEvent EventWithoutResult = new()
    {
        Id = "81765e5b-xxxx-xxxx-xxxx-bbad8dde2bd9",
        Source = "acs.dashscope",
        Type = "dashscope:System:AsyncTaskFinish",
        SpecVersion = "1.0",
        Time = DateTimeOffset.Parse("2023-10-25T01:45:16.969Z"),
        DataContentType = "application/json;charset=utf-8",
        Data = new DashScopeAsyncTaskFinishEventData
        {
            TaskId = "a154c328-xxxx-xxxx-xxxx-e52a9a7e9a35",
            TaskStatus = DashScopeTaskStatus.Succeeded,
            RequestId = "108f38f5-xxxx-xxxx-xxxx-6504db9080b3",
            UserApiUniqueKey = "apikey:v1:audio:asr:transcription:paraformer-8k-v2",
            StartTime = new DateTime(2023, 10, 25, 9, 45, 9),
            EndTime = new DateTime(2023, 10, 25, 9, 45, 16),
            Region = "cn-beijing",
            ApiKeyId = "1250",
            ContainResult = false,
            OutputResult = null
        },
        AliyunAccountId = "xxxxx",
        AliyunOriginalAccountId = "xxxxxxxx",
        AliyunPublishTime = DateTimeOffset.Parse("2023-10-25T01:45:16.993Z"),
        AliyunEventBusName = "default",
        AliyunRegionId = "cn-beijing"
    };

    [Fact]
    public void Deserialize_SucceededTask_DefaultOptions_Event()
    {
        // Arrange
        // Act
        var @event = Deserialize(SucceededCallbackBody, new JsonSerializerOptions());

        // Assert
        AssertEvent(SucceededEvent, @event);
    }

    [Fact]
    public void Deserialize_SucceededTask_WebDefaults_Event()
    {
        // Arrange
        // the options ASP.NET Core binds request bodies with
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        // Act
        var @event = Deserialize(SucceededCallbackBody, options);

        // Assert
        AssertEvent(SucceededEvent, @event);
    }

    [Fact]
    public void Deserialize_SucceededTask_SdkOptions_Event()
    {
        // Arrange
        // Act
        var @event = Deserialize(SucceededCallbackBody, DashScopeDefaults.SerializationOptions);

        // Assert
        AssertEvent(SucceededEvent, @event);
    }

    [Fact]
    public void Deserialize_FailedTask_DefaultOptions_Event()
    {
        // Arrange
        // Act
        var @event = Deserialize(FailedCallbackBody, new JsonSerializerOptions());

        // Assert
        AssertEvent(FailedEvent, @event);
    }

    [Fact]
    public void Deserialize_TaskWithoutResult_DefaultOptions_NoResult()
    {
        // Arrange
        // Act
        var @event = JsonSerializer.Deserialize<DashScopeAsyncTaskFinishEvent>(CallbackBodyWithoutResult)!;

        // Assert
        AssertEvent(EventWithoutResult, @event);
    }

    [Fact]
    public void OutputResult_SucceededTask_ResponseOfTheTaskQuery()
    {
        // Arrange
        var @event = Deserialize(SucceededCallbackBody, new JsonSerializerOptions());

        // Act
        var result = @event.Data.OutputResult!.Value
            .Deserialize<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>>(DashScopeDefaults.SerializationOptions)!;

        // Assert
        // the request id of the result is the one of the event
        Assert.Equal(string.Empty, result.RequestId);
        Assert.Equal("221a1fcd-669c-4848-8798-cb20308e84f1", result.Output.TaskId);
        Assert.Equal(DashScopeTaskStatus.Succeeded, result.Output.TaskStatus);
        Assert.Equal(new DateTime(2026, 11, 29, 14, 54, 6, 894), result.Output.SubmitTime);
        Assert.Equal(new DateTime(2026, 11, 29, 14, 54, 6, 972), result.Output.ScheduledTime);
        Assert.Equal(new DateTime(2026, 11, 29, 14, 54, 14, 161), result.Output.EndTime);
        Assert.Equal("stop", result.Output.Choices![0].FinishReason);
        Assert.Equal(
            "https://dashscope-a717.oss-accelerate.aliyuncs.com/1d/93/20261129/64cfb8a4/a374047aa6794660baefca91c4fb1e81-fm5VR8To_a2b2a2a9bb88.png?Expires=1796021653&OSSAccessKeyId=LTAI5tPxpiCM2hjmWrFXrym1&Signature=kxh%2FI3PKS6uHVFpaUG0jluusYp0%3D",
            result.Output.Choices[0].Message.Content[0].Image);
        Assert.Equal("1280*1280", result.Usage!.Size);
        Assert.Equal(1, result.Usage.ImageCount);
    }

    [Fact]
    public void OutputResult_FailedTask_ErrorOfTheTask()
    {
        // Arrange
        var @event = Deserialize(FailedCallbackBody, new JsonSerializerOptions());

        // Act
        var result = @event.Data.OutputResult!.Value
            .Deserialize<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>>(DashScopeDefaults.SerializationOptions)!;

        // Assert
        Assert.Equal(DashScopeTaskStatus.Failed, result.Output.TaskStatus);
        Assert.Equal("InvalidURL", result.Output.Code);
        Assert.Equal(
            "The request URL is invalid, make sure the url is correct and is an image",
            result.Output.Message);
    }

    [Fact]
    public void RoundTrip_DefaultOptions_SameEvent()
    {
        // Arrange
        // a constructed event (e.g. a fake callback posted to the endpoint in a test) is written
        // with the wire names too, so it is read back by the same binding
        var json = JsonSerializer.Serialize(SucceededEvent);

        // Act
        var @event = JsonSerializer.Deserialize<DashScopeAsyncTaskFinishEvent>(json)!;

        // Assert
        Assert.Equivalent(SucceededEvent, @event);
    }

    private static DashScopeAsyncTaskFinishEvent Deserialize(string callbackBody, JsonSerializerOptions options)
        => JsonSerializer.Deserialize<DashScopeAsyncTaskFinishEvent>(File.ReadAllText(callbackBody), options)!;

    // the equality of a JsonElement is bound to the document it was read from, so the raw result
    // takes no part in the record comparison (OutputResult_* read it typed instead)
    private static void AssertEvent(DashScopeAsyncTaskFinishEvent expected, DashScopeAsyncTaskFinishEvent actual)
    {
        Assert.Equivalent(expected, actual with { Data = actual.Data with { OutputResult = null } });
        Assert.Equal(expected.Data.ContainResult, actual.Data.OutputResult.HasValue);
    }
}
