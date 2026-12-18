# Cnblogs.DashScopeSDK

[![NuGet Version](https://img.shields.io/nuget/v/Cnblogs.DashScope.AI?style=flat&logo=nuget&label=Cnblogs.DashScope.AI)](https://www.nuget.org/packages/Cnblogs.DashScope.AI)
[![NuGet Version](https://img.shields.io/nuget/v/Cnblogs.DashScope.Sdk?style=flat&logo=nuget&label=Cnblogs.DashScope.Sdk&link=https%3A%2F%2Fwww.nuget.org%2Fpackages%2FCnblogs.DashScope.Sdk)](https://www.nuget.org/packages/Cnblogs.DashScope.Sdk)
[![NuGet Version](https://img.shields.io/nuget/v/Cnblogs.DashScope.AspNetCore?style=flat&logo=nuget&label=Cnblogs.DashScope.AspNetCore&link=https%3A%2F%2Fwww.nuget.org%2Fpackages%2FCnblogs.DashScope.AspNetCore)](https://www.nuget.org/packages/Cnblogs.DashScope.AspNetCore)

由博客园维护并使用的非官方灵积（百炼）服务 SDK。

访问 https://cnblogs.github.io/dashscope-sdk/ 以查看网页版交互示例。

## 快速开始

### 控制台应用

安装 NuGet 包 `Cnblogs.DashScope.Sdk`。

```csharp
var client = new DashScopeClient("your-api-key");
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput()
        {
            Messages = new List<TextChatMessage>()
            {
                TextChatMessage.System("You are a helpful assistant"),
                TextChatMessage.User("你是谁？")
            }
        },
        Parameters = new TextGenerationParameters() { ResultFormat = "message" }
    });
Console.WriteLine(completion.Output.Choices![0].Message.Content)
```

### ASP.NET Core 应用

安装 NuGet 包 `Cnblogs.DashScope.AspNetCore`。

`Program.cs`
```csharp
builder.AddDashScopeClient(builder.Configuration);
```

`appsettings.json`
```json
{
    "DashScope": {
        "ApiKey": "your-api-key"
    }
}
```

应用类中
```csharp
public class YourService(IDashScopeClient client)
{
    public async Task<string> CompletePromptAsync(string prompt)
    {
    	var completion = await client.GetTextCompletionAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput()
            {
                Messages = new List<TextChatMessage>()
                {
                    TextChatMessage.System("You are a helpful assistant"),
                    TextChatMessage.User("你是谁？")
                }
            },
            Parameters = new TextGenerationParameters() { ResultFormat = "message" }
        });
		return completion.Output.Choices![0].Message.Content
    }
}
```

### 使用 `Microsoft.Extensions.AI`

安装 NuGet 包 `Cnblogs.DashScope.AI` 即可启用 MSEAI 支持。

```csharp
var chatClient = client.AsChatClient("qwen3.7-plus");
var generator = client.AsEmbeddingGenerator("text-embedding-v4", 1024);
var ttsClient = client.AsTextToSpeechClient("cosyvoice-v3-flash");
var sttClient = client.AsSpeechToTextClient("qwen-audio-3.1-asr-flash-streaming");
var realtimeClient = client.AsRealtimeClient("qwen3.8-omni-flash-realtime");
var imageGenerator = client.AsImageGenerator("qwen-image-3.0");
```

#### IChatClient

使用 `AsChatClient` 即可获得 `IChatClient` 对象。

```csharp
var client = new DashScopeClient("your-api-key").AsChatClient("qwen4-max");
var completion = await client.GetResponseAsync("hello");
Console.WriteLine(completion.Text);
```

##### 工具调用

```csharp
var chatClient = client.AsChatClient("qwen3.7-plus").AsBuilder().UseFunctionInvocation().Build();
var options = new ChatOptions()
{
    Tools = [AIFunctionFactory.Create(GetWeather)],
    ToolMode = new AutoChatToolMode(),
    AllowMultipleToolCalls = true,
};
var stream = chatClient.GetStreamingResponseAsync("杭州和上海的天气怎么样？", options);
await foreach (var chatResponseUpdate in stream)
{
    Console.Write(chatResponseUpdate);
}

string GetWeather(WeatherReportParameters payload)
    => $"{payload.Location} 大部多云，气温 "
       + payload.Unit switch
       {
           TemperatureUnit.Celsius => "18 摄氏度",
           TemperatureUnit.Fahrenheit => "64 华氏度",
           _ => throw new InvalidOperationException()
       };
```

##### 联网搜索

在 `Tools` 里加入 `HostedWebSearchTool` 即可让模型使用服务端联网搜索（对应 `enable_search` 参数，按搜索次数计费）。搜索结果以 `CitationAnnotation` 的形式挂在消息的第一个 `TextContent` 上，回答没有文本时挂在一个独立的 `TextContent` 上：

```csharp
var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };
var response = await chatClient.GetResponseAsync("杭州西湖最近有什么新闻？", options);
foreach (var citation in response.Messages[0].Contents.OfType<TextContent>().First().Annotations?.OfType<CitationAnnotation>() ?? [])
{
    Console.WriteLine($"{citation.Title}: {citation.Url}");
}
```

要细化搜索，把 `SearchOptions` 放进工具的 `SearchOptions` 附加属性里（与其他 provider 读取托管工具设置的方式一致），这些选项会作为 `search_options` 发送（搜索策略、强制搜索、限定站点、时间范围等）：

```csharp
var options = new ChatOptions
{
    Tools =
    [
        new HostedWebSearchTool(new Dictionary<string, object?>
        {
            ["SearchOptions"] = new SearchOptions { SearchStrategy = SearchStrategies.Max, ForcedSearch = true }
        })
    ]
};
```

##### 代码解释器

在 `Tools` 里加入 `HostedCodeInterpreterTool` 即可让模型在服务端编写并运行 Python 代码（对应 `enable_code_interpreter` 参数，见[代码解释器](#代码解释器)）：

```csharp
var options = new ChatOptions { Tools = [new HostedCodeInterpreterTool()] };
var response = await chatClient.GetResponseAsync("123的21次方是多少？", options);
foreach (var call in response.Messages[0].Contents.OfType<CodeInterpreterToolCallContent>())
{
    foreach (var input in call.Inputs.OfType<DataContent>())
    {
        Console.WriteLine(Encoding.UTF8.GetString(input.Data.ToArray()));
    }
}
```

##### 多模态/文本路由

SDK 会按每次请求的模型（`ChatOptions.ModelId`，或传给 `AsChatClient()` 的模型）自动路由到文本和多模态端点。

如需手动指定，将 `AdditionalProperties["useVl"]` / `AdditionalProperties["useMaxCompletionTokens"]` 设为 `true` / `false` 即可强制指定映射。

也可以为整个 `IChatClient` 固定需要请求的端点：`AsChatClient(modelId, useVl)` 的 `useVl` 设为 `true` 即可强制路由到多模态接口，`false` 即为文本接口。

也可以通过 `AsChatClient(modelId, options)` 打开 `AutoSyncModelList` 让 SDK 自行同步模型列表：每个模型在第一次使用时到[模型列表](#模型列表)里查询一次（`GET /api/v1/models?model=<modelId>`），服务端把模型标记为 `VU` 或 `Multimodal-Omni` 能力且由百炼托管时，它就会使用多模态接口。

```csharp
var chatClient = dashScopeClient.AsChatClient(
    "qwen3.7-plus",
    new DashScopeChatClientOptions(AutoSyncModelList: true));
```

#### IEmbeddingGenerator

`AsEmbeddingGenerator(modelId, dimensions)` 发送 `EmbeddingGenerationOptions.Dimensions`，选项里没有维度时用传给 `AsEmbeddingGenerator()` 的维度。选项没有暴露的参数（文本类型、instruct 系列模型的 `instruct` 等）放在 `RawRepresentationFactory` 返回的或 `AdditionalProperties["raw"]` 传入的 `TextEmbeddingParameters` 里：其中留空的成员由选项填充。

百炼限制了单次请求的文本条数（`text-embedding-v3` / `v4` 为 10 条，qwen3.7 系列为 20 条，`text-embedding-v1` / `v2` 为 25 条），因此 generator 会把一次调用的文本拆成每批最多 10 条的多个请求依次发送。返回的向量与文本顺序一致，用量是各请求之和，`AdditionalProperties["RequestId"]` 是请求的 id；一次调用发出了多个请求时，它是各请求 id 按发送顺序组成的数组。模型允许更多条数时，可以通过 `AsEmbeddingGenerator()` 的 `maxBatchSize` 参数调大批次大小，也可以在单个请求上用 `maxBatchSize` 附加属性覆盖：

```csharp
var generator = client.AsEmbeddingGenerator("qwen3.7-text-embedding", 1024, maxBatchSize: 20);
var embeddings = await generator.GenerateAsync(
    texts,
    new EmbeddingGenerationOptions { AdditionalProperties = new() { ["maxBatchSize"] = 20 } });
```

#### IHostedFileClient

`AsHostedFileClient()` 基于百炼的 OpenAI 兼容文件接口（`/compatible-mode/v1/files`）返回一个 `IHostedFileClient`：

```csharp
var fileClient = dashScopeClient.AsHostedFileClient();
using var stream = File.OpenRead("doc.pdf");
var file = await fileClient.UploadAsync(stream, "application/pdf", "doc.pdf");
foreach (var hostedFile in await fileClient.ListFilesAsync(new HostedFileClientOptions { Limit = 10 }))
{
    Console.WriteLine($"{hostedFile.FileId}: {hostedFile.Name} ({hostedFile.Purpose})");
}
await using var content = await fileClient.DownloadAsync(file.FileId);
await fileClient.DeleteAsync(file.FileId);
```

百炼把一个账号的文件放在同一个存储里，`HostedFileClientOptions.Scope` 不起作用。存储最多容纳 10000 个文件、100 GB，未删除的文件都计入。

在聊天请求里用 `HostedFileContent` 引用已上传的文件。只有 qwen-long（将于 2027-03-01 下线）和 qwen-doc-turbo（每次请求一个文件）能读取托管文件：聊天客户端把文件 id 作为一条 system 消息（`fileid://{id}`）放在引用它的消息之前，服务端只会以这种方式把文件注入上下文。前面最好有一条 system 消息（例如通过 `ChatOptions.Instructions`），避免模型把文件内容当成指令。

```csharp
var chatClient = dashScopeClient.AsChatClient("qwen-doc-turbo");
var response = await chatClient.GetResponseAsync(
    new ChatMessage(ChatRole.User, [new HostedFileContent(file.FileId), new TextContent("总结这个文件")]),
    new ChatOptions { Instructions = "You are a helpful assistant." });
```

#### ITextToSpeechClient

`AsTextToSpeechClient()` 基于语音合成 WebSocket 接口（`CreateSpeechSynthesizerSocketSessionAsync`）返回一个 `ITextToSpeechClient`，后者适用于 cosyvoice 系列和 qwen-audio-tts 系列模型。

```csharp
var ttsClient = dashScopeClient.AsTextToSpeechClient("cosyvoice-v3-flash");

// 流式：音频以 DataContent 分片到达，最后一个 update 携带用量
await foreach (var update in ttsClient.GetStreamingAudioAsync(
                   "博客园成立于2004年，代码改变世界。",
                   new TextToSpeechOptions { VoiceId = "longanhuan_v3", AudioFormat = "mp3", Speed = 1.1f }))
{
    foreach (var audio in update.Contents.OfType<DataContent>())
    {
        await stream.WriteAsync(audio.Data); // audio/mpeg，服务端每发一帧音频对应一个 update
    }
}

// 非流式：整段音频在一个 DataContent 里
var response = await ttsClient.GetAudioAsync("欢迎来到博客园。", new TextToSpeechOptions { VoiceId = "longanhuan_v3", AudioFormat = "wav" });
```

#### ISpeechToTextClient

`AsSpeechToTextClient()` 基于实时语音识别 WebSocket 接口（`CreateSpeechRecognitionSocketSessionAsync`）返回一个 `ISpeechToTextClient`，后者适用于 paraformer-realtime 系列、fun-asr-realtime 和 qwen-audio-*-asr-flash 系列模型。

```csharp
var sttClient = dashScopeClient.AsSpeechToTextClient("qwen-audio-3.1-asr-flash-streaming");

// 流式：识别出的句子在音频还在发送时就陆续到达
await using (var audio = File.OpenRead("speech.wav"))
{
    await foreach (var update in sttClient.GetStreamingTextAsync(audio, new SpeechToTextOptions { SpeechLanguage = "zh" }))
    {
        if (update.Kind == SpeechToTextResponseUpdateKind.TextUpdated)
        {
            Console.WriteLine($"{update.StartTime} - {update.EndTime}: {update.Text}");
        }
    }
}

// 非流式：每个识别出的句子一个 TextContent
await using var file = File.OpenRead("speech.wav");
var response = await sttClient.GetTextAsync(file, new SpeechToTextOptions { SpeechLanguage = "zh" });
Console.WriteLine(response.Text);
```

#### IRealtimeClient

`AsRealtimeClient()` 基于全模态实时交互 WebSocket 接口（`CreateOmniRealtimeSocketSessionAsync`）返回一个 `IRealtimeClient`，后者适用于 qwen3.8-omni-flash-realtime、qwen3.5-omni-plus-realtime 和 qwen3.5-omni-flash-realtime 模型：一个会话能理解语音、图像和文本，用语音和文本回答，并支持函数调用、远程 MCP 工具和联网搜索（协议见[实时多模态对话](#实时多模态对话qwen-omni-realtime)）。

```csharp
// UseFunctionInvocation 负责执行模型请求的函数并回写结果
var realtimeClient = dashScopeClient.AsRealtimeClient("qwen3.8-omni-flash-realtime").AsBuilder().UseFunctionInvocation().Build();
await using var session = await realtimeClient.CreateSessionAsync(
    new RealtimeSessionOptions
    {
        Instructions = "你是个人助理小云，请你准确且友好地解答用户的问题。",
        Voice = "Tina",
        Tools = [AIFunctionFactory.Create(GetCurrentTime, "get_current_time")],

        // 按下即说：由客户端提交音频并请求响应
        VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
    });

// 消息走自己的一条流：音频往外发的同时，在一个地方读取它们
var answering = Task.Run(async () =>
{
    await foreach (var message in session.GetStreamingResponseAsync())
    {
        switch (message)
        {
            case OutputTextAudioRealtimeServerMessage audio when audio.Type == RealtimeServerMessageType.OutputAudioDelta:
                await speaker.WriteAsync(Convert.FromBase64String(audio.Audio!)); // 24kHz 16bit 单声道 pcm
                break;
            case ResponseCreatedRealtimeServerMessage done when done.Type == RealtimeServerMessageType.ResponseDone:
                Console.WriteLine($"{done.Status}, {done.Usage?.TotalTokenCount} tokens");
                break;
        }
    }
});
await session.SendAsync(new InputAudioBufferAppendRealtimeClientMessage(new DataContent(chunk, "audio/pcm"))); // 16kHz 16bit 单声道
await session.SendAsync(new InputAudioBufferCommitRealtimeClientMessage());
await session.SendAsync(new CreateResponseRealtimeClientMessage());
```

#### IImageGenerator

`AsImageGenerator()` 基于百炼的图像生成接口返回一个 `IImageGenerator`。

```csharp
var imageGenerator = dashScopeClient.AsImageGenerator("qwen-image-3.0");

// 文生图：每张图一个 UriContent，URL 24 小时内有效
var response = await imageGenerator.GenerateImagesAsync(
    "一只在月球上骑自行车的熊猫，水彩风格",
    new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });
foreach (var image in response.Contents.OfType<UriContent>())
{
    Console.WriteLine(image.Uri);
}

// 图像编辑：原图加提示词
var edited = await imageGenerator.EditImageAsync(
    new DataContent(await File.ReadAllBytesAsync("cat.png"), "image/png"),
    "给猫戴上一顶红色的帽子");

// 要图片字节而不是 URL
var downloaded = await imageGenerator.GenerateImagesAsync(
    "a lighthouse at dawn",
    new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Data });
foreach (var image in downloaded.Contents.OfType<DataContent>())
{
    await File.WriteAllBytesAsync("lighthouse.png", image.Data.ToArray());
}
```

可以使用 `RawRepresentationFactory` 返回自定义参数

```csharp
var response = await imageGenerator.GenerateImagesAsync("a panda riding a bicycle", new ImageGenerationOptions
{
    ImageSize = new Size(1664, 928),
    RawRepresentationFactory = _ => new MultimodalParameters { PromptExtend = false, Watermark = true }
});

// wan2.7-image 有同步接口，这里把它固定到任务接口：生成器轮询任务直到结束，
// 与只有异步接口的 kling / vidu 图像模型一致。wanx2.0 / wanx2.1 文生图模型（如 wanx2.1-t2i-turbo）
// 从 raw input 读取反向提示词，它们将于 2027-03-01 下线。
var drawn = await dashScopeClient
    .AsImageGenerator("wan2.7-image", new DashScopeImageGeneratorOptions { Endpoint = DashScopeImageGenerationEndpoint.ImageGenerationTask })
    .GenerateImagesAsync("a lighthouse at dawn", new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });
```

#### 消息角色与作者名

聊天客户端发送 `system`、`user`、`assistant` 和 `tool` 四个角色，百炼接口对角色的匹配区分大小写。developer 角色的消息会作为 system 消息发送。其他角色的消息会抛出 `NotSupportedException`。

```csharp
var response = await chatClient.GetResponseAsync(
[
    new ChatMessage(new ChatRole("developer"), "你是一个专业翻译助手。"),
    new ChatMessage(ChatRole.User, "hello")
]);
```

消息的 `AuthorName` 会被忽略：百炼接口的消息没有作者名。如果希望模型知道这个名字，把它写进消息的文本里。

#### 遥测

使用 `UseOpenTelemetry()` 开启遥测。

```csharp
var chatClient = client.AsChatClient("qwen3.7-plus").AsBuilder().UseOpenTelemetry().Build();
```

#### 直接调用 SDK 能力

有一些领域模型的输入没有被 `Microsoft.Extensions.AI` 直接支持，此时你可以通过 `RawRepresentation` 直接传入 `TextChatMessage` 或者 `MultimodalMessage` 来绕过不必要的抽象。

示例（使用 `qwen-doc-turbo`）

```csharp
var messages = new List<TextChatMessage>()
{
    TextChatMessage.DocUrl(
        "从这两份产品手册中，提取所有产品信息，并整理成一个标准的JSON数组。每个对象需要包含：model(产品的型号)、name(产品的名称)、price(价格（去除货币符号和逗号）)",
        [
            "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20251107/jockge/%E7%A4%BA%E4%BE%8B%E4%BA%A7%E5%93%81%E6%89%8B%E5%86%8CA.docx",
            "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20251107/ztwxzr/%E7%A4%BA%E4%BE%8B%E4%BA%A7%E5%93%81%E6%89%8B%E5%86%8CB.docx"
        ])
};

var response = client
    .AsChatClient("qwen-doc-turbo")
    .GetStreamingResponseAsync(messages.Select(x => new ChatMessage() { RawRepresentation = x }));
await foreach (var chunk in response)
{
    Console.Write(chunk.Text);
}
```

同样地，要传入 `Microsoft.Extensions.AI` 不支持的参数，可以从 `RawRepresentationFactory` 返回一个 `TextGenerationParameters`（文本接口）或 `MultimodalParameters`（多模态接口），也可以把它作为 `AdditionalProperties` 的 `raw` 条目传入。它是请求的基底，`ChatOptions` 里设置的成员只填充它留空的部分，与其他 M.E.AI provider（如 OpenAI）的做法一致。文本接口固定发送 `result_format: message`（响应按这个格式解析），传入的实例本身不会被修改，可以在多个请求间共享。

```csharp
// ChatOptions 没有思考预算的属性，温度则有
var response = await client
    .AsChatClient("qwen3.7-max")
    .GetResponseAsync(
        "How many r's are in the word strawberry?",
        new ChatOptions
        {
            Temperature = 0.7f,
            RawRepresentationFactory = _ => new TextGenerationParameters { EnableThinking = true, ThinkingBudget = 1024 }
        });
```

同样地，模型输出的特殊结构内容也可以通过返回消息里的 `RawRepresentation` 拿到

示例（获取 `qwen3.7-plus` 消耗的图像 token 数目）

```csharp
var response = client
    .AsChatClient("qwen3.7-plus")
    .GetStreamingResponseAsync(
        new List<ChatMessage>()
        {
            new(
                ChatRole.User,
                new List<AIContent>()
                {
                    new UriContent(
                        "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20241022/emyrja/dog_and_girl.jpeg",
                        MediaTypeNames.Image.Jpeg),
                    new UriContent(
                        "https://dashscope.oss-cn-beijing.aliyuncs.com/images/tiger.png",
                        MediaTypeNames.Image.Jpeg),
                    new TextContent("这些图展现了什么内容？")
                })
        },
        new ChatOptions());
var lastChunk = (ChatResponseUpdate?)null;
await foreach (var chunk in response)
{
    Console.Write(chunk.Text);
    lastChunk = chunk;
}

Console.WriteLine();

// Access underlying raw response
var raw = lastChunk?.RawRepresentation as ModelResponse<MultimodalOutput, MultimodalTokenUsage>;
Console.WriteLine($"Image token usage: {raw?.Usage?.ImageTokens}");
```

## 工作空间与地域

百炼在不同地域使用不同的接入地址。SDK 默认使用北京地域（`cn-beijing`），使用其他地域时通过 `region` 参数（或配置中的 `RegionId`）指定：

| `DashScopeRegion` | 地域 ID | 无工作空间时的接入地址 |
| ----------------- | ------- | ---------------------- |
| `Beijing`（默认） | `cn-beijing` | `https://dashscope.aliyuncs.com` |
| `Singapore` | `ap-southeast-1` | `https://dashscope-intl.aliyuncs.com` |
| `HongKong` | `cn-hongkong` | `https://cn-hongkong.dashscope.aliyuncs.com` |
| `UsEast` | `us-east-1` | 需要工作空间 |
| `Germany` | `eu-central-1` | 需要工作空间 |
| `Japan` | `ap-northeast-1` | 需要工作空间 |

控制台应用（默认北京，无需显式指定）：

```csharp
var client = new DashScopeClient("your-api-key");
```

ASP.NET Core（`appsettings.json`，默认北京，无需配置 `RegionId`）：

```json
{
    "DashScope": {
        "ApiKey": "your-api-key"
    }
}
```

如果使用百炼的业务空间，传入工作空间 ID 及其所在地域即可，SDK 会自动切换到工作空间专属域名 `{workspaceId}.{regionId}.maas.aliyuncs.com`，并自动附带 `X-DashScope-WorkSpace` 请求头。注意 `UsEast`、`Germany`、`Japan` 地域没有共享接入地址，必须搭配工作空间使用：

```csharp
var client = new DashScopeClient(
    "your-api-key",
    workspaceId: "your-workspace-id",
    region: DashScopeRegion.Beijing);
// 请求将发送到 https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/
```

`appsettings.json`

```json
{
    "DashScope": {
        "ApiKey": "your-api-key",
        "WorkspaceId": "your-workspace-id",
        "RegionId": "cn-beijing"
    }
}
```

如果通过代理访问百炼，可以改用 `BaseAddress`/`WebsocketBaseAddress`（或 `baseAddress` 参数），显式指定的地址优先级始终高于地域和工作空间。

### 内容安全护栏（AI 安全护栏）

百炼支持通过 `X-DashScope-DataInspection` 请求头启用 AI 安全护栏，对输入/输出内容做进一步的违规识别。默认不启用（不发送该请求头）。该能力需要先在账号上开通 AI 安全护栏服务，否则 API 会返回 `403 Header.AccessDenied`。不适用于 Qwen-Audio 模型。

在客户端上为所有请求启用：

```csharp
// 控制台应用
var client = new DashScopeClient("your-api-key")
{
    DataInspection = DataInspectionOptions.CipInputAndOutput
};

// ASP.NET Core
builder.Services.AddDashScopeClient("your-api-key");
builder.Services.Configure<DashScopeOptions>(o => o.DataInspection = DataInspectionOptions.CipInputAndOutput);
```

也可以只对单个请求启用或覆盖：

```csharp
var completion = await client.GetTextCompletionAsync(new ModelRequest<TextGenerationInput, ITextGenerationParameters>
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput { Messages = new List<TextChatMessage> { TextChatMessage.User("你好") } },
    Parameters = new TextGenerationParameters { ResultFormat = "message" },
    DataInspection = DataInspectionOptions.CipInput
});
```

可用取值为 `Disabled`（默认）、`CipInput`、`CipOutput` 和 `CipInputAndOutput`。请求级配置优先于客户端级配置；在请求上设置 `DataInspectionOptions.Disabled` 可以为该请求关闭客户端级的安全护栏。

客户端级配置同样作用于 WebSocket 接口（如 CosyVoice），该接口只支持整体开关——任一方向启用即为 WebSocket 连接带上 `X-DashScope-DataInspection` 请求头。默认不发送该请求头。也可以在创建会话时传入 `dataInspection` 参数实现会话级配置；与客户端级配置不一致时，将为该会话临时创建连接并在结束后释放。

### 浏览器（WebAssembly）

SDK 也可以运行在浏览器里（Blazor WebAssembly，或 JavaScript 前端 + .NET WebAssembly 后端，例如[网页版交互示例](#网页版交互示例)）。调用方式与常规环境一致，只有两点平台差异：

- 浏览器的 WebSocket 握手无法携带自定义请求头，因此 API Key 改为放在连接地址的 `api_key` 查询参数里（`wss://dashscope.aliyuncs.com/api-ws/v1/inference/?api_key=...`）而不是 `Authorization` 请求头，百炼接受这种方式。Key 会出现在浏览器的网络面板以及链路上代理的日志里，浏览器场景请优先使用[临时 API Key](#临时-api-key)。
- 浏览器里无法为 WebSocket 连接开启数据合规检查（握手没有对应的请求头），请求会抛出 `PlatformNotSupportedException`。

百炼支持页面的跨域请求，不需要自建代理。个别接口不响应跨域请求，例如[决策模型](#决策模型system-one)的 OpenAI 兼容端点，无法从浏览器调用。

## 本 SDK 未覆盖的接口

本 SDK 覆盖的是百炼的 DashScope API。下面这些接口不在覆盖范围内：它们各自属于某个协议或产品，有对应的客户端库，把 base URL 换成业务空间专属域名即可调用（`cn-beijing` 是地域 ID，业务空间 ID 见[工作空间与地域](#工作空间与地域)）：

| 接口 | 替代方案 |
| --- | --- |
| [OpenAI 兼容 Responses API](https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-api-via-openai-responses) | `OpenAI` 库，配合 `Microsoft.Extensions.AI.OpenAI` |
| [Anthropic 兼容 Messages API](https://docs.bailian.console.aliyun.com/zh/model-studio/anthropic-api-messages) | 官方 .NET SDK，即 `Anthropic` 库 |
| [OpenAI 兼容 Agents API（Beta）](https://docs.bailian.console.aliyun.com/zh/model-studio/openai-compatible-agents-api-overview) | `OpenAI` 库暂时没有对应的客户端（2.15.0），需要自行向 `https://{workspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1` 发送请求 |
| [Token Plan API](https://docs.bailian.console.aliyun.com/zh/model-studio/token-plan-api-overview) | 阿里云 SDK：使用 AccessKey + ACS3-HMAC-SHA256 签名认证，不接受 API Key |

### OpenAI 兼容 Responses API

安装 NuGet 包 `Microsoft.Extensions.AI.OpenAI`（会带上 `OpenAI` 库）。

```csharp
// OPENAI001：OpenAI 库的 Responses 客户端仍是实验性 API
#pragma warning disable OPENAI001
using System.ClientModel;
using System.ClientModel.Primitives;
using Microsoft.Extensions.AI;
using OpenAI;

var workspaceId = "your-workspace-id";
var options = new OpenAIClientOptions
{
    Endpoint = new Uri($"https://{workspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1")
};
// 不带业务空间请求头时，未绑定业务空间的 API Key 会被服务端拒绝
options.AddPolicy(new WorkspaceHeaderPolicy(workspaceId), PipelinePosition.PerCall);

IChatClient chatClient = new OpenAIClient(new ApiKeyCredential("your-api-key"), options)
    .GetResponsesClient()
    .AsIChatClient("qwen3.7-plus");
Console.WriteLine((await chatClient.GetResponseAsync("用一句话介绍博客园。")).Text);

sealed class WorkspaceHeaderPolicy(string workspaceId) : PipelinePolicy
{
    public override void Process(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
    {
        message.Request.Headers.Add("X-DashScope-WorkSpace", workspaceId);
        ProcessNext(message, pipeline, currentIndex);
    }

    public override ValueTask ProcessAsync(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
    {
        message.Request.Headers.Add("X-DashScope-WorkSpace", workspaceId);
        return ProcessNextAsync(message, pipeline, currentIndex);
    }
}
```

### Anthropic 兼容 Messages API

安装 NuGet 包 `Anthropic`。

```csharp
using Anthropic;
using Anthropic.Core;
using Microsoft.Extensions.AI;

var anthropic = new AnthropicClient(new ClientOptions
{
    ApiKey = "your-api-key",
    BaseUrl = "https://your-workspace-id.cn-beijing.maas.aliyuncs.com/apps/anthropic"
});
// 要调用的模型，以及允许输出的最大 Token 数
IChatClient chatClient = anthropic.AsIChatClient("qwen3.7-plus", 1024);
Console.WriteLine((await chatClient.GetResponseAsync("用一句话介绍博客园。")).Text);
```

## 支持的 API

- [模型调用](#模型调用)
    - [文本生成与视觉理解](#文本生成与视觉理解) - QWen3, DeepSeek 等，支持推理/工具调用/网络搜索/翻译等场景
        - [图像与视频理解](#图像与视频理解) - qwen3.7-plus、qwen3.8-flash 等，图像/视频输入与理解，支持推理模式
            - [限制上传速度](#限制上传速度)
            - [传入视频文件](#传入视频文件)
            - [图片精度（detail）](#图片精度detail)
        - [多轮对话](#多轮对话)
            - [快速开始](#快速开始-1)
            - [思考模型](#思考模型)
            - [流式输出](#流式输出)
            - [显式上下文缓存](#显式上下文缓存)
        - [深度思考](#深度思考)
            - [限制思考长度](#限制思考长度)
            - [思维链摘要（qwen4-max）](#思维链摘要qwen4-max)
        - [结构化输出（JSON 输出）](#结构化输出json-输出)
        - [前缀续写](#前缀续写)
        - [工具调用](#工具调用) - Function Calling、联网搜索、代码解释器和 PDF 理解
            - [Function Calling](#function-calling)
            - [联网搜索](#联网搜索-1)
            - [代码解释器](#代码解释器)
            - [PDF 理解](#pdf-理解) - qwen4-max、qwen3.8-max、qwen3.8-flash 等，直接读取 user 消息里的 PDF（URL 或字节）
            - [智能体（Microsoft Agent Framework）](#智能体microsoft-agent-framework)
        - [专项模型](#专项模型) - 为单一任务优化的模型：长上下文、翻译、角色扮演、数据挖掘、OCR 和界面交互
            - [长上下文（Qwen-doc-turbo）](#长上下文qwen-doc-turbo)
            - [翻译能力（Qwen-MT）](#翻译能力qwen-mt)
            - [角色扮演（Qwen-Character）](#角色扮演qwen-character)
            - [数据挖掘（Qwen-doc-turbo）](#数据挖掘qwen-doc-turbo)
            - [PPT 生成（Qwen-doc-turbo）](#ppt-生成qwen-doc-turbo)
            - [深入研究（Qwen-Deep-Research）](#深入研究qwen-deep-research)
            - [文字提取](#文字提取) - OCR 任务，读取表格/文档/公式等
                - [高精识别](#高精识别)
                - [信息抽取](#信息抽取)
                - [表格解析](#表格解析)
                - [文档解析](#文档解析)
                - [公式识别](#公式识别)
                - [通用文本识别](#通用文本识别)
                - [多语言识别](#多语言识别)
            - [界面交互](#界面交互)
    - [视觉](#视觉) - 图像、视频、3D 和世界模型生成
        - [图像生成](#图像生成) - qwen-image-3.0、wan2.7-image 等，支持文生图、图像编辑、人像风格重绘、图像翻译等应用场景
            - [文生图](#文生图)
            - [图像编辑](#图像编辑)
            - [文生图（异步任务）](#文生图异步任务)
            - [图像翻译](#图像翻译)
                - [人像风格重绘和图像背景生成](#人像风格重绘和图像背景生成)
            - [人物写真（FaceChain）](#人物写真facechain)
        - [视频生成](#视频生成) - wan2.7/wan3.0、PixVerse、Kling、Vidu 等，支持文生视频、图生视频、视频编辑等应用场景
        - [3D 生成（Tripo）](#3d-生成tripo) - Tripo-H3.1/P1.0 3D 生成、Gaussian Splat、模型后处理与动画
        - [HappyOyster（世界模型）](#happyoyster世界模型) - 交互式世界模型：创建和管理 World、签发体验 ticket、查询 Travel 并获取视频产物
    - [语音](#语音) - 语音识别、语音合成和实时语音对话
        - [语音识别](#语音识别) - 实时/非实时语音识别和定制热词
            - [实时语音识别](#实时语音识别) - Paraformer、Qwen-Audio ASR，支持实时 ASR 等应用场景
                - [Qwen3-ASR-Flash-Realtime](#qwen3-asr-flash-realtime)
            - [非实时语音识别](#非实时语音识别) - Qwen-Audio ASR、Fun-ASR-Flash、qwen3-asr-flash（2027-03-01 下线），支持录音文件识别等应用场景
                - [qwen3-asr-flash](#qwen3-asr-flash)
                - [Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash](#fun-asr-flash--qwen-audio-3x-asr-flash)
                - [长音频文件（文件转写）](#长音频文件文件转写)
                - [音频打标（qwen-audio-3.1-captioner）](#音频打标qwen-audio-31-captioner)
            - [定制热词](#定制热词)
        - [语音合成](#语音合成) - CosyVoice，Sambert 等，支持 TTS 等应用场景
            - [声音复刻与声音设计](#声音复刻与声音设计)
        - [实时语音对话（Qwen-Audio-Realtime）](#实时语音对话qwen-audio-realtime)
        - [实时语音智能体（Qwen-Audio-Live）](#实时语音智能体qwen-audio-live)
    - [向量与重排序](#向量与重排序) - 文本和多模态向量化，以及对向量召回的文档重排序
        - [文本向量](#文本向量)
        - [多模态向量](#多模态向量) - tongyi-embedding-vision-plus/flash、qwen3-vl-embedding、qwen2.5-vl-embedding、multimodal-embedding-v1（后两个将于 2027-03-01 下线），把文本、图片和视频向量化到同一向量空间
        - [文本排序](#文本排序) - qwen3-rerank、qwen3.7-text-rerank、gte-rerank-v2、qwen3-vl-rerank，用于对向量召回的文档精排
    - [全模态](#全模态) - Qwen-Omni 和 Qwen-Livetranslate：理解文本、图片、音频和视频，用文本或语音回答，实时翻译
        - [实时多模态对话（Qwen-Omni-Realtime）](#实时多模态对话qwen-omni-realtime)
            - [Function Calling 与 MCP 工具](#function-calling-与-mcp-工具)
        - [全模态（Qwen-Omni）](#全模态qwen-omni) - qwen3.8-omni-flash、qwen3.5-omni（qwen3-omni-flash 将于 2027-03-01 下线），理解音频和视频，用文本或语音回答
        - [实时音视频翻译（Qwen-Livetranslate-Realtime）](#实时音视频翻译qwen-livetranslate-realtime)
        - [非实时翻译（qwen3-livetranslate-flash）](#非实时翻译qwen3-livetranslate-flash)
    - [决策模型（System One）](#决策模型system-one) - decision-model，一次前向计算完成分类、是否判断和评分，不生成文本
    - [全模态翻译（Qwen-MT-Uni）](#全模态翻译qwen-mt-uni) - qwen-mt-uni，翻译文本、文档、图片和音频
- [模型推理](#模型推理) - 吞吐预留、批量推理和模型部署
    - [吞吐预留](#吞吐预留) - 为模型购买专属模型代码下的输入输出吞吐量：容量实例、扩缩容、续订、释放和溢出策略
    - [批量推理](#批量推理) - 提交批量推理进行异步处理
        - [上传文件并创建批量推理](#上传文件并创建批量推理)
        - [轮询任务状态并获取结果](#轮询任务状态并获取结果)
        - [查询和取消批量推理](#查询和取消批量推理)
        - [清理文件](#清理文件)
    - [模型部署](#模型部署) - 把模型发布为在线服务：可部署模型目录、模型单元、LoRA、预置吞吐和独占吞吐方案，以及扩缩容、限流、停止、启动和删除
    - [智能路由](#智能路由) - 按路由模型版本的策略把每次调用路由到备选模型之一：版本查询、路由策略、编辑与删除
- [模型训练](#模型训练) - 模型调优、压缩、导入，以及管理 Checkpoint
    - [模型调优](#模型调优) - 创建和管理文本、图像、视频、语音模型的调优任务：数据集、超参数、训练日志、取消和删除
    - [Checkpoint](#checkpoint) - 调优任务的 checkpoint：列举、导出为可部署模型、读取图像和视频模型的验证预览
    - [模型压缩](#模型压缩) - 通过量化压缩全参调优模型：模板、压缩任务及其日志、取消和删除
    - [模型导入](#模型导入) - 把存放在 OSS 里的 LoRA 模型导入百炼，像调优模型一样部署
- [应用调用](#应用调用)
- [模型管理](#模型管理) - 查询模型列表，配置限流和授权
    - [模型列表](#模型列表) - 查询百炼的模型：能力、模态、特性、价格和 Token 上限
    - [模型限流](#模型限流)
    - [模型授权](#模型授权)
- [临时 API Key](#临时-api-key) - 短期临时的 Key，在浏览器、移动 App 等不可信环境调用模型时避免暴露永久 API Key
- [异步任务回调（EventBridge）](#异步任务回调eventbridge) - 在 HTTP 回调 URL 上接收 `dashscope:System:AsyncTaskFinish` 事件，代替轮询任务

## 模型调用

<!-- 对齐百炼文档层级时被改名或拆分的标题的锚点，保留以兼容已有链接 -->
<a id="文本生成"></a>
<a id="长上下文qwen-long"></a>

### 文本生成与视觉理解

使用 `dashScopeClient.GetTextCompletionAsync` 和 `dashScopeClient.GetTextCompletionStreamAsync()` 来访问文本生成 API。

常用模型：`qwen3.7-max`（`qwen-plus`、`qwen-max` 在 2027-03-01 下线前仍可调用）。

文本生成接口在现行模型里只服务 `qwen3.7-max` 和三方模型（deepseek、glm 等）。更新的 qwen 模型——`qwen3.7-plus`、`qwen3.7-flash`、`qwen3.8-flash`、`qwen3.8-max`、`qwen4-max`——调用它会返回 `400 InvalidParameter: url error`：它们由多模态生成接口提供（`GetMultimodalGenerationAsync` / `GetMultimodalGenerationStreamAsync`，使用 `MultimodalMessage` / `MultimodalParameters`，见[图像与视频理解](#图像与视频理解)），功能相同（思考、结构化输出、工具调用、联网搜索）。`Microsoft.Extensions.AI` 集成的 `AsChatClient()` 会按模型选择端点。

基础示例：

```csharp
var client = new DashScopeClient("your-api-key");
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput()
        {
            Messages = new List<TextChatMessage>()
            {
                TextChatMessage.System("You are a helpful assistant"),
                TextChatMessage.User("你是谁？")
            }
        },
        Parameters = new TextGenerationParameters() { ResultFormat = "message" }
    });
Console.WriteLine(completion.Output.Choices![0].Message.Content)
```

`TextGenerationParameters` 和 `MultimodalParameters` 按百炼 API 里的名称承载采样参数，例如 `Temperature`、`TopP`、`TopK`、`PresencePenalty` 和 `RepetitionPenalty`；`FrequencyPenalty` 目前只有 `qwen4-max` 读取。

<a id="多模态"></a>

#### 图像与视频理解

使用 `dashScopeClient.GetMultimodalGenerationAsync` 和 `dashScopeClient.GetMultimodalGenerationStreamAsync` 来访问多模态文本生成接口。

使用 `MultimodalMessage.User()` 可以快速创建对应角色的消息。

媒体内容可以通过公网 URL 或者 `byte[]` 传入。

您也可以通过 `UploadTemporaryFileAsync` 方法上传临时文件获取 `oss://` 开头的链接。

```csharp
// 上传本地文件
await using var lenna = File.OpenRead("Lenna.jpg");
string ossLink = await client.UploadTemporaryFileAsync("qwen3.7-plus", lenna, "lenna.jpg");
Console.WriteLine($"File uploaded: {ossLink}");

// 使用链接
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(ossLink),
        MultimodalMessageContent.TextContent("她是谁？")
    ]));
```

表单会提交到百炼的文件存储，文件存储通过上传授权里的字段校验请求。提交表单的 HttpClient 不带 API Key，与 `DownloadFileAsync` 用来读取下载链接的是同一个：`DashScopeClient` 的所有实例共用一个，ASP.NET Core 下是命名客户端 `Cnblogs.DashScope.FileStorage`。

##### 限制上传速度

你可以通过设置 `MaximumUploadSpeed` 来限制所有文件上传 API（`UploadTemporaryFileAsync`、`OpenAiCompatibleUploadFileAsync`、`UploadFilesAsync`）的上传速度。默认值为 `-1`（不限速）。

控制台应用：

```csharp
var client = new DashScopeClient("your-api-key");
client.MaximumUploadSpeed = 1024 * 1024; // 1 MB/s
```

ASP.NET Core 应用（`appsettings.json`）：

```json
{
    "DashScope": {
        "ApiKey": "your-api-key",
        "MaximumUploadSpeed": 1048576
    }
}
```

您可以通过参数 `EnableThinking` 控制是否开启推理（需要模型支持）。

参数 `VlHighResolutionImages` 控制模型读取模型的精度，开启后会增加图片/视频的 Token 使用量。

以下是完整示例：

```csharp
await using var lenna = File.OpenRead("Lenna.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.7-plus", lenna, "lenna.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(ossLink),
        MultimodalMessageContent.TextContent("她是谁？")
    ]));
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.7-plus",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            IncrementalOutput = true,
            EnableThinking = true,
            VlHighResolutionImages = true
        }
    });
var reply = new StringBuilder();
var reasoning = false;
MultimodalTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
    {
        // reasoning
        if (reasoning == false)
        {
            Console.Write("Reasoning > ");
            reasoning = true;
        }

        Console.Write(choice.Message.ReasoningContent);
        continue;
    }

    if (reasoning)
    {
        reasoning = false;
        Console.WriteLine();
        Console.Write("Assistant > ");
    }

    if (choice.Message.Content.Count == 0)
    {
        continue;
    }

    Console.Write(choice.Message.Content[0].Text);
    reply.Append(choice.Message.Content[0].Text);
    usage = chunk.Usage;
}

Console.WriteLine();
messages.Add(MultimodalMessage.Assistant([MultimodalMessageContent.TextContent(reply.ToString())]));
if (usage != null)
{
    Console.WriteLine(
        $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/image({usage.ImageTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/total({usage.TotalTokens})");
}

/*
Reasoning > ... (模型先描述画面，认出这是图像处理领域的标准测试图，再组织回答)
Assistant > 她是 **莱娜·索德贝里**（Lena Söderberg，也常拼写为 Lenna Söderberg）。

这张照片非常著名，主要有两个原因：

1.  **模特身份**：她是瑞典模特，这张照片拍摄于1972年，是《花花公子》（Playboy）杂志11月刊的插页（Centerfold）照片的一部分。
2.  **科学界的“缪斯”**：在图像处理和计算机视觉领域，这张照片（通常被裁剪为只有头部和肩膀的部分）被用作标准的测试图像（Standard Test Image），被称为 **"Lenna"** 或 **"Lena"** 图。几十年来，几乎所有的图像处理算法（如压缩、滤波、边缘检测等）在开发和测试时都会用到这张图。

所以，如果你学习过计算机科学或图像处理，你大概率见过这张图。
Usage: in(271)/out(823)/image(258)/reasoning(638)/total(1094)
 */
```

##### 图片精度（detail）

qwen4-max 读取图片旁的 `detail`：`high`（默认）按原图分辨率处理，上限 16,777,216 像素；`low` 和 `auto` 把上限压到 2,621,440 像素，输入 Token 更少。显式传入的 `max_pixels`（`MaxPixels`）优先于它。

```csharp
var message = MultimodalMessage.User(
[
    MultimodalMessageContent.ImageContent("https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg", detail: "low"),
    MultimodalMessageContent.TextContent("这个图片是哪里，请用简短的语言回答")
]);
```

##### 传入视频文件

VL 系列模型支持传入视频文件，通过 Video 参数传入视频文件链接或者图片序列均可。

传入视频文件时，您可以通过 `fps` 参数来控制模型应当隔多少秒（1/fps 秒）抽取一帧作为输入。

```csharp
// 使用本地文件需要提前上传
await using var video = File.OpenRead("sample.mp4");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.7-plus", video, "sample.mp4");
Console.WriteLine($"File uploaded: {ossLink}");

var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.VideoContent(ossLink, fps: 2),
        // MultimodalMessageContent.VideoFrames(links),
        MultimodalMessageContent.TextContent("这段视频的内容是什么？")
    ]));
```

#### 多轮对话

##### 快速开始

核心是维护一个 `TextChatMessage` 数组作为对话历史。

```csharp
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("使用默认输入：你是谁？");
        input = "你是谁？";
    }

    messages.Add(TextChatMessage.User(input));
    var completion = await client.GetTextCompletionAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters() { ResultFormat = "message" }
        });
    Console.WriteLine("Assistant > " + completion.Output.Choices![0].Message.Content);
    var usage = completion.Usage;
    if (usage != null)
    {
        Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
    }

    messages.Add(TextChatMessage.Assistant(completion.Output.Choices[0].Message.Content));
}

/*
 * User > 你好，你今天过的怎么样？
 * Assistant > 你好！谢谢你关心。虽然我是一个AI助手，没有真实的情感和体验，但我非常高兴能和你交流。今天过得挺好的，因为我可以和很多像你一样的朋友聊天，帮助大家解决问题，分享知识。你今天过得怎么样呢？有什么我可以帮你的吗？
 * Usage: in(29)/out(59)/total(88)
 */
```

##### 思考模型

模型的思考过程会存放在独立的属性 `ReasoningContent` 中。存放到对话历史时可以忽略它，仅保留模型的回复 `Content`；把它回传（`TextChatMessage.Assistant(content, reasoningContent: ...)`）则会让读它的模型接着前面的思考继续：qwen4-max 和 qwen3.8 系列默认就会读，其余模型要在 `Parameters` 里设置 `PreserveThinking = true`，读了就计入输入 Token。

有一些模型接受 `EnableThinking` 来设置是否开启深度思考，可以在 `Parameters` 里设置。

思考模型的更多设置请见下文的 [深度思考](#深度思考)

```csharp
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Please enter a user input.");
        return;
    }

    messages.Add(TextChatMessage.User(input));
    var completion = await client.GetTextCompletionAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters() { ResultFormat = "message", EnableThinking = true }
        });
    Console.WriteLine("Reasoning > " + completion.Output.Choices![0].Message.ReasoningContent);
    Console.WriteLine("Assistant > " + completion.Output.Choices![0].Message.Content);
    var usage = completion.Usage;
    if (usage != null)
    {
        Console.WriteLine(
            $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/total({usage.TotalTokens})");
    }

    messages.Add(TextChatMessage.Assistant(completion.Output.Choices[0].Message.Content));
}

/*
User > 你好，今天感觉怎么样？
Reasoning > 好的，用户问“你好，今天感觉怎么样？”，我需要先理解他的意图。他可能是在关心我的状态，或者想开始一段对话。作为AI助手，我没有真实的情感，但应该以友好和积极的方式回应。

首先，我应该感谢他的问候，然后说明自己没有真实的情感，但愿意帮助他。接下来，可以询问他的情况，表现出关心，这样能促进进一步的交流。同时，保持语气自然，避免过于机械。

要注意用户可能的深层需求，比如他可能想寻求帮助，或者只是闲聊。所以回应要开放，让他知道我随时准备协助。另外，使用表情符号可以增加亲切感，但不要过多。

最后，确保回答简洁，不过于冗长，同时保持友好和专业。这样用户会觉得被重视，并且更愿意继续对话。
Assistant > 你好呀！虽然我没有真实的情感体验，但很高兴能和你聊天！今天过得怎么样呢？有什么我可以帮你的吗？
Usage: in(24)/out(203)/reasoning(169)/total(227)
 */
```

##### 流式输出

```cs
var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = messages },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        EnableThinking = true,
        IncrementalOutput = true
    }
}
```

可以通过 `client.GetTextCompletionStreamAsync` 来启用流式输出，同时建议开启 `Parameters` 里的 `IncrementOutput` 来启用增量输出。

增量输出：

> 示例：["我爱","吃","苹果"]

非增量输出：

> 示例：["我爱","我爱吃","我爱吃苹果"]

流式输出会返回一个 `IAsyncEnumerable`，推荐使用 `await foreach` 对它进行遍历，然后将增量输出的内容记录下来，最后再保存到对话历史中去。

```cs
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Please enter a user input.");
        return;
    }

    messages.Add(TextChatMessage.User(input));
    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters()
            {
                ResultFormat = "message",
                EnableThinking = true,
                IncrementalOutput = true
            }
        });
    var reply = new StringBuilder();
    var reasoning = false;
    TextGenerationTokenUsage? usage = null;
    await foreach (var chunk in completion)
    {
        var choice = chunk.Output.Choices![0];
        if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
        {
            // reasoning
            if (reasoning == false)
            {
                Console.Write("Reasoning > ");
                reasoning = true;
            }

            Console.Write(choice.Message.ReasoningContent);
            continue;
        }

        if (reasoning)
        {
            reasoning = false;
            Console.WriteLine();
            Console.Write("Assistant > ");
        }

        Console.Write(choice.Message.Content);
        reply.Append(choice.Message.Content);
        usage = chunk.Usage;
    }

    Console.WriteLine();
    messages.Add(TextChatMessage.Assistant(reply.ToString()));
    if (usage != null)
    {
        Console.WriteLine(
            $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/total({usage.TotalTokens})");
    }
}

/*
User > 你好
Reasoning > 好的，用户发来“你好”，我需要友好回应。首先，应该用中文回复，保持自然。可以问好并询问有什么可以帮助的，这样既礼貌又开放。注意不要用太正式的语言，让对话轻松一些。同时，要确保回复简洁，避免冗长。检查有没有需要特别注意的地方，比如用户可能的需求或之前的对话历史，但这里看起来是第一次交流。所以，确定回复内容应该是：“你好！有什么我可以帮你的吗？” 这样既友好 又明确，鼓励用户进一步说明需求。
Assistant > 你好！有什么我可以帮你的吗？
Usage: in(19)/out(125)/reasoning(112)/total(144)
 */
```

##### 显式上下文缓存

在内容块上标记 `CacheControl` 即设置一个缓存断点：服务端把从消息开头到该断点的内容缓存下来，下一次请求的前缀相同时，这部分直接读缓存（`Usage.PromptTokensDetails.CachedTokens`）。它适合被反复使用的长提示词：从 1024 Token 起可缓存，最多 4 个断点生效，缓存默认保留 5 分钟，每次命中都会续期。kimi-k3.1-pro、kimi-k3 和 qwen4-max 还接受 1 小时的有效期（`Ttl = "1h"`），创建缓存的 Token 数按有效期报告在 `Usage.PromptTokensDetails.CacheCreation` 里。

```csharp
// 一段至少 1024 Token 的系统提示词，例如智能体的人设
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.System(
        [MultimodalMessageContent.TextContent(systemPrompt, new CacheControlOptions { Ttl = "1h" })]),
    MultimodalMessage.User([MultimodalMessageContent.TextContent("用一个词概括系统提示的主题")])
};
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen4-max",
        Input = new MultimodalInput() { Messages = messages }
    });
Console.WriteLine($"Cached tokens: {completion.Usage?.PromptTokensDetails?.CachedTokens}");
Console.WriteLine($"Tokens written into the 1h cache: {completion.Usage?.PromptTokensDetails?.CacheCreation?.Ephemeral1HInputTokens}");
```

文本生成接口的断点标记方式相同，放在用 `CacheControlOptions` 创建的 `TextChatMessageContent` 上。

#### 深度思考

通过 `EnableThinking` 来控制模型是否开启深度思考。

```cs
var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = messages },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        EnableThinking = true,
        IncrementalOutput = true
    }
}
```

##### 限制思考长度

通过 `Parameters` 里的 `ThinkingBudget` 来限制模型的思考长度。

示例：

```cs
const int budget = 10;
Console.WriteLine($"Set thinking budget to {budget} tokens");
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Please enter a user input.");
        return;
    }

    messages.Add(TextChatMessage.User(input));
    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters()
            {
                ResultFormat = "message",
                EnableThinking = true,
                ThinkingBudget = budget,
                IncrementalOutput = true
            }
        });
    var reply = new StringBuilder();
    var reasoning = false;
    TextGenerationTokenUsage? usage = null;
    await foreach (var chunk in completion)
    {
        var choice = chunk.Output.Choices![0];
        if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
        {
            // reasoning
            if (reasoning == false)
            {
                Console.Write("Reasoning > ");
                reasoning = true;
            }

            Console.Write(choice.Message.ReasoningContent);
            continue;
        }

        if (reasoning)
        {
            reasoning = false;
            Console.WriteLine();
            Console.Write("Assistant > ");
        }

        Console.Write(choice.Message.Content);
        reply.Append(choice.Message.Content);
        usage = chunk.Usage;
    }

    Console.WriteLine();
    messages.Add(TextChatMessage.Assistant(reply.ToString()));
    if (usage != null)
    {
        Console.WriteLine(
            $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/total({usage.TotalTokens})");
    }
}

/*
Set thinking budget to 10 tokens
User > 你是谁？
Reasoning > 好的，用户问我“你是谁？”，我
Assistant > 我是通义千问，是阿里巴巴集团研发的超大规模语言模型，可以回答问题、创作文字、编程、逻辑推理等多种任务。我旨在为用户提供帮助和便利。有什么我可以帮您的吗？
Usage: in(21)/out(59)/reasoning(10)/total(80)
 */
```

##### 思维链摘要（qwen4-max）

设置 `ThinkingDisplay = "summarized"` 后，模型把思考的摘要放在 `ReasoningContent` 里返回，完整的思考则以密文的形式放在消息的 `EncryptedContent` 里。默认值 `full` 是完整思考的明文。

每一轮请求都要开启它，并把密文随历史里的 assistant 消息传回去，模型就能接着前几轮的思考继续。qwen4-max 的 `PreserveThinking` 默认开启；历史里可以只带密文、省略摘要（`ReasoningContent`）。流式输出时，摘要以 `ReasoningContent` 增量到达，随后密文单独成帧到达一次（这一帧的 `Content` 为空），然后才是正文。

```csharp
var messages = new List<MultimodalMessage>();
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        return;
    }

    messages.Add(MultimodalMessage.User([MultimodalMessageContent.TextContent(input)]));
    var completion = client.GetMultimodalGenerationStreamAsync(
        new ModelRequest<MultimodalInput, IMultimodalParameters>()
        {
            Model = "qwen4-max",
            Input = new MultimodalInput() { Messages = messages },
            Parameters = new MultimodalParameters()
            {
                EnableThinking = true,
                ThinkingDisplay = "summarized",
                IncrementalOutput = true
            }
        });
    var reply = new StringBuilder();
    string? encryptedContent = null;
    await foreach (var chunk in completion)
    {
        var message = chunk.Output.Choices[0].Message;
        Console.Write(message.ReasoningContent);
        Console.Write(message.Content.FirstOrDefault()?.Text);
        reply.Append(message.Content.FirstOrDefault()?.Text);
        // 密文在正文之前，单独成帧到达一次
        encryptedContent ??= message.EncryptedContent;
    }

    Console.WriteLine();
    // 密文用于在后续轮次里恢复本轮的思考
    messages.Add(MultimodalMessage.Assistant(
        [MultimodalMessageContent.TextContent(reply.ToString())],
        encryptedContent: encryptedContent));
}
```

密文是不透明的：被修改过的密文会被服务端静默丢弃，对应那一轮的思考也就不会恢复。`sample/Cnblogs.DashScope.Sample/Multimodal/ThinkingSummarySample.cs` 是跑两轮对话的完整示例。

#### 结构化输出（JSON 输出）

设置 `Parameter` 里的 `ResponseFormat` （注意不是 `ResultFormat` ）为 JSON 即可强制大模型以 JSON 格式输出。

示例请求：

```csharp
var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = messages },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        ResponseFormat = DashScopeResponseFormat.JsonObject,
        IncrementalOutput = true
    }
}
```

如果需要大模型严格按照指定的 JSON Schema 输出，可以使用 `DashScopeResponseFormat.JsonSchema()` 并通过 `DashScopeJsonSchema` 提供结构定义（`Strict` 推荐设置为 `true`）：

```csharp
var request = new ModelRequest<MultimodalInput, IMultimodalParameters>()
{
    Model = "qwen3.8-flash",
    Input = new MultimodalInput() { Messages = messages },
    Parameters = new MultimodalParameters()
    {
        ResponseFormat = DashScopeResponseFormat.JsonSchema(new DashScopeJsonSchema(
            "calculation",
            new JsonObject
            {
                ["type"] = "object",
                ["properties"] = new JsonObject
                {
                    ["result"] = new JsonObject { ["type"] = "number" }
                },
                ["required"] = new JsonArray("result"),
                ["additionalProperties"] = false
            },
            Strict: true))
    }
}
```

使用 `json_schema` 时需要注意：

- 仅少数模型支持 `json_schema`（如 qwen3.7/qwen3.8 系列），请先查阅[结构化输出文档](https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-structured-output)确认目标模型的支持情况，不支持的模型请使用 `json_object`。
- 其中 qwen3.7-plus / qwen3.7-flash 和 qwen3.8 系列通过多模态接口调用（`MultimodalParameters`），qwen3.7-max 通过文本接口调用（`TextGenerationParameters`），端点和模型版本没有简单的对应规律。
- 与 `json_object` 不同，`json_schema` 不要求提示词中包含 JSON 关键词。
- `IChatClient`（Microsoft.Extensions.AI）集成中，使用 `ChatResponseFormat.ForJsonSchema(...)` 时：白名单内的模型（qwen3.7/qwen3.8 系列）会自动映射为 `json_schema`；其余模型映射为 `json_object`（schema 被忽略），可通过 `AdditionalProperties["useJsonSchema"]` 设置为 `true`/`false` 强制覆盖（类似 `useVl`），以应对模型更新导致白名单滞后的情况。`ChatResponseFormat.Json` 始终映射为 `json_object`。

示例代码，大模型会以 JSON 输出用户输入的字数信息：

```csharp
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("使用 JSON 输出用户输入的字数信息"));
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Please enter a user input.");
        return;
    }

    messages.Add(TextChatMessage.User(input));
    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters()
            {
                ResultFormat = "message",
                ResponseFormat = DashScopeResponseFormat.JsonObject,
                IncrementalOutput = true
            }
        });
    var reply = new StringBuilder();
    var firstChunk = true;
    TextGenerationTokenUsage? usage = null;
    await foreach (var chunk in completion)
    {
        var choice = chunk.Output.Choices![0];
        if (firstChunk)
        {
            firstChunk = false;
            Console.Write("Assistant > ");
        }

        Console.Write(choice.Message.Content);
        reply.Append(choice.Message.Content);
        usage = chunk.Usage;
    }

    Console.WriteLine();
    messages.Add(TextChatMessage.Assistant(reply.ToString()));
    if (usage != null)
    {
        Console.WriteLine(
            $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
    }
}

/*
User > 你好
Assistant > {"word_count": 2}
Usage: in(25)/out(7)/total(32)
 */
```

#### 前缀续写

将需要续写的前缀作为 `assistant` 消息放到 `messages` 数组末尾，并将 `Partial` 设置为 `true`，大模型将根据这个前缀补全剩下的内容。

这个模式下无法开启深度思考。

文本生成 API 和多模态生成 API（qwen3-vl 系列等[支持的模型](https://docs.bailian.console.aliyun.com/zh/model-studio/partial-mode)）都支持前缀续写。

文本生成示例请求

```csharp
var messages = new List<TextChatMessage>
{
    TextChatMessage.User("请补全这个 C# 函数，不要添加其他内容"),
    TextChatMessage.Assistant("public int Fibonacci(int n)", partial: true)
};

var completion = client.GetTextCompletionStreamAsync(
new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = messages },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        IncrementalOutput = true
    }
});
```

多模态生成示例请求，前缀从图片输入继续生成：

```csharp
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(
            "https://img.alicdn.com/imgextra/i3/O1CN01zFX2Bs1Q0f9pESgPC_!!6000000001914-2-tps-450-450.png"),
        MultimodalMessageContent.TextContent("我要发社交媒体，请帮我想一下文案。")
    ]),
    MultimodalMessage.Assistant(
        [MultimodalMessageContent.TextContent("今天发现了一家宝藏咖啡馆")],
        partial: true)
};

var completion = client.GetMultimodalGenerationStreamAsync(
new ModelRequest<MultimodalInput, IMultimodalParameters>()
{
    Model = "qwen3-vl-plus",
    Input = new MultimodalInput() { Messages = messages },
    Parameters = new MultimodalParameters() { IncrementalOutput = true }
});
```

完整代码：

```csharp
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(
            "https://img.alicdn.com/imgextra/i3/O1CN01zFX2Bs1Q0f9pESgPC_!!6000000001914-2-tps-450-450.png"),
        MultimodalMessageContent.TextContent("我要发社交媒体，请帮我想一下文案。")
    ]),
    MultimodalMessage.Assistant(
        [MultimodalMessageContent.TextContent("今天发现了一家宝藏咖啡馆")],
        partial: true)
};
Console.WriteLine($"User > {messages[0].Content.Last().Text}");
Console.Write($"Assistant > {messages[1].Content[0].Text}");
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3-vl-plus",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters() { IncrementalOutput = true, EnableThinking = false }
    });
var reply = new StringBuilder();
MultimodalTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (choice.Message.Content.Count == 0)
    {
        continue;
    }

    Console.Write(choice.Message.Content[0].Text);
    reply.Append(choice.Message.Content[0].Text);
    usage = chunk.Usage;
}

Console.WriteLine();
messages.Add(MultimodalMessage.Assistant([MultimodalMessageContent.TextContent(reply.ToString())]));
if (usage != null)
{
    Console.WriteLine(
        $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/image({usage.ImageTokens})/total({usage.TotalTokens})");
}

/*
User > 我要发社交媒体，请帮我想一下文案。
Assistant > 今天发现了一家宝藏咖啡馆，他们家的提拉米苏真的绝了！✨
一口下去——手指饼干的酥脆、马斯卡彭的绵密、咖啡与可可的醇香层层叠叠，温柔又上头～
配一枝薄荷，撒几颗咖啡豆，连摆盘都在说："请慢用，这是生活的小确幸。"

📍偷偷说：建议搭配一杯冰美式，解腻又提神～
#提拉米苏天花板 #甜品治愈时刻 #咖啡香里的温柔时光 🍫🍃

（需要更简洁/文艺/搞笑版本也可以告诉我哦～）
Usage: in(222)/out(145)/image(198)/total(367)
 */
```

#### 工具调用

##### Function Calling

通过 `Parameter` 里的 `Tools` 来向模型提供可用的工具列表，模型会返回带有 `ToolCall` 属性的消息来调用工具。

接收到消息后，服务端需要调用对应工具并将结果作为 `Tool` 角色的消息插入到对话记录中再发起请求，模型会根据工具调用的结果总结答案。

默认情况下，模型每次只会调用一次工具。如果输入的问题需要多次调用同一工具，或需要同时调用多个工具，可以在 `Parameter` 里启用 `ParallelToolCalls` 来允许模型同时发起多次工具调用请求。

这个示例中，我们先定义一个获取天气的 C# 方法：

```csharp
public record WeatherReportParameters(
    [property: Required]
    [property: Description("要获取天气的省市名称，例如浙江省杭州市")]
    string Location,
    [property: JsonConverter(typeof(EnumStringConverter<TemperatureUnit>))]
    [property: Description("温度单位")]
    TemperatureUnit Unit = TemperatureUnit.Celsius);

public enum TemperatureUnit
{
    Celsius,
    Fahrenheit
}

private string GetWeather(WeatherReportParameters payload)
    => "大部多云，气温 "
       + payload.Unit switch
       {
           TemperatureUnit.Celsius => "18 摄氏度",
           TemperatureUnit.Fahrenheit => "64 华氏度",
           _ => throw new InvalidOperationException()
       };
```

随后构造工具数组向模型提供工具定义，参数列表需要以 JSON Schema 的形式提供。这里我们使用 `JsonSchema.Net.Generation` 库来自动生成 JSON Schema，您也可以使用其他类似功能的库。

```
var tools = new List<ToolDefinition>
{
    new(
        ToolTypes.Function,
        new FunctionDefinition(
            nameof(GetWeather),
            "获得当前天气",
            new JsonSchemaBuilder().FromType<WeatherReportParameters>().Build()))
};
```

随后我们将这个工具定义附加到 `Parameters` 里，随消息一同发送（每次请求时都需要附带 tools 信息）。

```csharp
var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = messages },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        EnableThinking = true,
        IncrementalOutput = true,
        Tools = tools,
        ToolChoice = ToolChoice.AutoChoice, // 允许模型自行决定是否需要调用模型
        ParallelToolCalls = true // 允许模型同时发起多次工具调用
    }
}
```

模型会返回一个带有 `ToolCalls` 的消息尝试调用工具，我们需要解析并将结果附加到消息数组中去。当开启流式增量输出时，会先输出除 `arguments` 外的所有信息，随后增量输出 `arguments`。

模型回复示例，可以看到 `arguments` 是增量流式输出的，每次调用的第一个包都包含了 Index 和 Id 信息。

```
{"choices":[{"message":{"content":"","tool_calls":[{"index":0,"id":"call_30817ba5d0b349ed88ddcc","type":"function","function":{"name":"get_current_weather","arguments":"{\"location\":"}}],"role":"assistant"},"index":0,"finish_reason":"null"}]}

{"choices":[{"message":{"content":"","tool_calls":[{"index":0,"id":"","type":"function","function":{"arguments":" \"浙江省杭州市\", \""}}],"role":"assistant"},"index":0,"finish_reason":"null"}]}

{"choices":[{"message":{"content":"","tool_calls":[{"index":0,"id":"","type":"function","function":{"arguments":"unit\": \"celsius\"}"}}],"role":"assistant"},"index":0,"finish_reason":"null"}]}

{"choices":[{"message":{"content":"","tool_calls":[{"index":1,"id":"call_566994452aec418d930430","type":"function","function":{"name":"get_current_weather","arguments":"{\"location"}}],"role":"assistant"},"index":0,"finish_reason":"null"}]}

{"choices":[{"message":{"content":"","tool_calls":[{"index":1,"id":"","type":"function","function":{"arguments":"\": \"上海市\", \"unit"}}],"role":"assistant"},"index":0,"finish_reason":"null"}]}

{"choices":[{"message":{"content":"","tool_calls":[{"index":1,"id":"","type":"function","function":{"arguments":"\": \"celsius\"}"}}],"role":"assistant"},"index":0,"finish_reason":"null"}]}

{"choices":[{"message":{"content":"","tool_calls":[{"index":1,"id":"","type":"function","function":{}}],"role":"assistant"},"index":0,"finish_reason":"tool_calls"}]}
```

我们需要构建一个字典来收集模型输出的 `arguments` 信息并组装成完整的工具调用数组。

```csharp
List<ToolCall>? pendingToolCalls = null; // 收集到的 toolCalls 信息
var argumentDictionary = new Dictionary<int, StringBuilder>(); // toolcalls 的 index-arguemnt 字典
await foreach (var chunk in response)
{
    usage = chunk.Usage;
    var choice = chunk.Output.Choices![0];
    if (choice.Message.ToolCalls != null && choice.Message.ToolCalls.Count != 0)
    {
        pendingToolCalls ??= new List<ToolCall>();
        foreach (var call in choice.Message.ToolCalls)
        {
            var hasPartial = argumentDictionary.TryGetValue(call.Index, out var partialArgument);
            if (!hasPartial || partialArgument == null)
            {
                partialArgument = new StringBuilder();
                argumentDictionary[call.Index] = partialArgument;
                pendingToolCalls.Add(call);
            }

            partialArgument.Append(call.Function.Arguments);
        }

        continue;
    }

    // ...如果没有工具调用则正常处理模型回复
}

// 组装工具调用结果
if (argumentDictionary.Count != 0)
{
    if (firstReplyChunk)
    {
        Console.Write("Assistant > ");
    }

    pendingToolCalls?.ForEach(p =>
    {
        p.Function.Arguments = argumentDictionary[p.Index].ToString();
        Console.Write($"调用：{p.Function.Name}({p.Function.Arguments}); ");
    });
}

// 将模型的工具调用信息保存到对话记录
messages.Add(TextChatMessage.Assistant(reply.ToString(), toolCalls: pendingToolCalls));
```

收集到完整的工具调用信息后，我们需要调用对应的方法并将结果以 `Tool` 消息附加到模型回复之后

```
if (pendingToolCalls?.Count > 0)
{
    // call tools
    foreach (var call in pendingToolCalls)
    {
        // 这里我们已知只有一种工具，生产环境需要根据 call.Function.Name 动态的选择工具进行调用。
        var payload = JsonSerializer.Deserialize<WeatherReportParameters>(call.Function.Arguments!)!;
        var response = GetWeather(payload);
        Console.WriteLine("Tool > " + response);
        // 附加调用结果
        messages.Add(TextChatMessage.Tool(response, call.Id));
    }

    pendingToolCalls = null;
}
```

此时 messages 的角色顺序应该是，最后一个或多个消息是 Tool 角色消息，取决于模型回复的 ToolCalls 数量。

```
User
Assistant(包含 ToolCalls)
Tool
(Tool)
```

随后再次发起请求，模型将总结工具调用结果并给出回答。

完整代码：

```csharp
var tools = new List<ToolDefinition>
{
    new(
        ToolTypes.Function,
        new FunctionDefinition(
            nameof(GetWeather),
            "获得当前天气",
            new JsonSchemaBuilder().FromType<WeatherReportParameters>().Build()))
};
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
List<ToolCall>? pendingToolCalls = null;
while (true)
{
    if (pendingToolCalls?.Count > 0)
    {
        // call tools
        foreach (var call in pendingToolCalls)
        {
            var payload = JsonSerializer.Deserialize<WeatherReportParameters>(call.Function.Arguments!)!;
            var response = GetWeather(payload);
            Console.WriteLine("Tool > " + response);
            messages.Add(TextChatMessage.Tool(response, call.Id));
        }

        pendingToolCalls = null;
    }
    else
    {
        // get user input
        Console.Write("User > ");
        var input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Please enter a user input.");
            return;
        }

        messages.Add(TextChatMessage.User(input));
    }

    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters()
            {
                ResultFormat = "message",
                EnableThinking = false,
                IncrementalOutput = true,
                Tools = tools,
                ToolChoice = ToolChoice.AutoChoice,
                ParallelToolCalls = true
            }
        });
    var reply = new StringBuilder();
    TextGenerationTokenUsage? usage = null;
    var argumentDictionary = new Dictionary<int, StringBuilder>();
    var firstReplyChunk = true;
    await foreach (var chunk in completion)
    {
        usage = chunk.Usage;
        var choice = chunk.Output.Choices![0];
        if (choice.Message.ToolCalls != null && choice.Message.ToolCalls.Count != 0)
        {
            pendingToolCalls ??= new List<ToolCall>();
            foreach (var call in choice.Message.ToolCalls)
            {
                var hasPartial = argumentDictionary.TryGetValue(call.Index, out var partialArgument);
                if (!hasPartial || partialArgument == null)
                {
                    partialArgument = new StringBuilder();
                    argumentDictionary[call.Index] = partialArgument;
                    pendingToolCalls.Add(call);
                }

                partialArgument.Append(call.Function.Arguments);
            }

            continue;
        }

        if (firstReplyChunk)
        {
            Console.Write("Assistant > ");
            firstReplyChunk = false;
        }

        Console.Write(choice.Message.Content);
        reply.Append(choice.Message.Content);
    }

    if (argumentDictionary.Count != 0)
    {
        if (firstReplyChunk)
        {
            Console.Write("Assistant > ");
        }

        pendingToolCalls?.ForEach(p =>
        {
            p.Function.Arguments = argumentDictionary[p.Index].ToString();
            Console.Write($"调用：{p.Function.Name}({p.Function.Arguments}); ");
        });
    }

    Console.WriteLine();
    messages.Add(TextChatMessage.Assistant(reply.ToString(), toolCalls: pendingToolCalls));
    if (usage != null)
    {
        Console.WriteLine(
            $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
    }
}

string GetWeather(WeatherReportParameters payload)
    => $"{payload.Location} 大部多云，气温 "
       + payload.Unit switch
       {
           TemperatureUnit.Celsius => "18 摄氏度",
           TemperatureUnit.Fahrenheit => "64 华氏度",
           _ => throw new InvalidOperationException()
       };

public record WeatherReportParameters(
    [property: Required]
    [property: Description("要获取天气的省市名称，例如浙江省杭州市")]
    string Location,
    [property: JsonConverter(typeof(EnumStringConverter<TemperatureUnit>))]
    [property: Description("温度单位")]
    TemperatureUnit Unit = TemperatureUnit.Celsius);

public enum TemperatureUnit
{
    Celsius,
    Fahrenheit
}

/*
User > 杭州和上海的天气怎么样？
Assistant > 调用：GetWeather({"Location": "浙江省杭州市", "Unit": "Celsius"}); 调用：GetWeather({"Location": "上海市", "Unit": "Celsius"});
Usage: in(196)/out(54)/total(250)
Tool > 浙江省杭州市 大部多云，气温 18 摄氏度
Tool > 上海市 大部多云，气温 18 摄氏度
Assistant > 浙江省杭州市和上海市的天气大部多云，气温均为18摄氏度。
Usage: in(302)/out(19)/total(321)
 */
```

##### 联网搜索

主要通过 `Parameters` 里的 `EnableSearch` 和 `SearchOptions` 来控制。

示例请求：

```cs
var request = new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput() { Messages = messages },
    Parameters = new TextGenerationParameters()
    {
        ResultFormat = "message",
        EnableThinking = true,
        EnableSearch = true,
        SearchOptions = new SearchOptions()
        {
            SearchStrategy = "max", // max/turbo 主要控制搜索条目的多少
            EnableCitation = true,  // 模型回复中添加来源引用
            CitationFormat = "[ref_<number>]", // 模型回复的来源引用格式
            EnableSource = true, // 是否返回搜索来源列表，在 SearchInfo 中提供
            ForcedSearch = true, // 是否强制模型进行搜索
            EnableSearchExtension = true, // 开启垂直领域搜索，在 SearchInfo.Extra 里提供结果
            PrependSearchResult = true // 第一个返回包将只包含搜索结果，模型回复在随后的包内提供，不能和 EnableSearchExtension 同时开启
        }
    }
};
```

通过返回结果里的 `response.Output.SearchInfo` 来获取搜索结果，这个值会在第一个包随模型回复完整返回。因此，开启增量流式输出时，不需要通过 `StringBuilder` 等方式来缓存 `SearchInfo`。

联网搜索的调用次数可以通过最后一个包的 `response.Usage.Plugins.Search.Count` 获取。

```csharp
var messages = new List<TextChatMessage>();
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Please enter a user input.");
        return;
    }

    messages.Add(TextChatMessage.User(input));
    var completion = client.GetTextCompletionStreamAsync(
        new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
        {
            Model = "qwen3.7-max",
            Input = new TextGenerationInput() { Messages = messages },
            Parameters = new TextGenerationParameters()
            {
                ResultFormat = "message",
                EnableThinking = true,
                EnableSearch = true,
                SearchOptions = new SearchOptions()
                {
                    SearchStrategy = "max",
                    EnableCitation = true,
                    CitationFormat = "[ref_<number>]",
                    EnableSource = true,
                    EnableSearchExtension = true,
                    ForcedSearch = true
                },
                IncrementalOutput = true
            }
        });
    var reply = new StringBuilder();
    var searching = false;
    var reasoning = false;
    TextGenerationTokenUsage? usage = null;
    await foreach (var chunk in completion)
    {
        var choice = chunk.Output.Choices![0];
        var search = chunk.Output.SearchInfo;
        if (search != null)
        {
            if (!searching)
            {
                searching = true;
                Console.WriteLine();
                Console.WriteLine("Search >");
                foreach (var re in search.SearchResults)
                {
                    Console.WriteLine($"[{re.Index}].{re.Title} - {re.SiteName}, {re.Url}");
                }

                if (search.ExtraToolInfo != null)
                {
                    foreach (var extra in search.ExtraToolInfo)
                    {
                        Console.WriteLine($"[{extra.Tool}]: {extra.Result}");
                    }
                }
            }
        }

        if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
        {
            // reasoning
            if (reasoning == false)
            {
                Console.WriteLine();
                Console.Write("Reasoning > ");
                reasoning = true;
            }

            Console.Write(choice.Message.ReasoningContent);
            continue;
        }

        if (reasoning)
        {
            reasoning = false;
            Console.WriteLine();
            Console.Write("Assistant > ");
        }

        Console.Write(choice.Message.Content);
        reply.Append(choice.Message.Content);
        usage = chunk.Usage;
    }

    Console.WriteLine();
    messages.Add(TextChatMessage.Assistant(reply.ToString()));
    if (usage != null)
    {
        Console.WriteLine(
            $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/plugins({usage.Plugins?.Search?.Count})/total({usage.TotalTokens})");
    }
}

/*
User > 阿里股价

Search >
[1].截至目前为止,外资机构对 - 无, https://xueqiu.com/9216592857/355356488
[2].阿里巴巴 - QQ, https://gu.qq.com/usBABA.N
[3].$阿里巴巴(BABA)$2025年10月 - 新浪网, https://guba.sina.com.cn/?s=thread&tid=74408&bid=13015
[4].阿里巴巴投資者關係-阿里巴巴集團 - 阿里巴巴集团, https://www.alibabagroup.com/zh-HK/investor-relations
[5].阿里巴巴(BABA)_美股行情_今日股价与走势图_新浪财经 - 新浪网, https://gu.sina.cn/us/hq/quotes.php?code=BABA&from=pc
[6].阿里巴巴－WR (89988.HK) 過往股價及數據 - , https://hk.finance.yahoo.com/quote/89988.HK/history/
[7].阿里巴巴10月17日成交额为29.43亿美元 成交额较上个交易日增加59.59%。 - 同花顺财经网, https://stock.10jqka.com.cn/usstock/20251018/c671832899.shtml
[8].阿里巴巴(BABA)股票历史数据 - , https://cn.investing.com/equities/alibaba-historical-data
[9].阿里巴巴－W (9988.HK) 股價、新聞、報價和記錄 - , https://hk.finance.yahoo.com/quote/9988.HK/
[stock]: 阿里巴巴美股：
实时价格167.05USD
上个交易日收盘价165.09USD
日环比%1.19%
月环比%-6.53
日同比%66.33
月同比%74.05
历史价格列表[{"date":"2025-10-17","endPri":"167.050"},{"date":"2025-10-16","endPri":"165.090"},{"date":"2025-10-15","endPri":"165.910"},{"date":"2025-10-14","endPri":"162.860"},{"date":"2025-10-13","endPri":"166.810"},{"date":"2025-10-10","endPri":"159.010"},{"date":"2025-10-09","endPri":"173.680"},{"date":"2025-10-08","endPri":"181.120"},{"date":"2025-10-07","endPri":"181.330"},{"date":"2025-10-06","endPri":"187.220"},{"date":"2025-10-03","endPri":"188.030"},{"date":"2025-10-02","endPri":"189.340"},{"date":"2025-10-01","endPri":"182.780"},{"date":"2025-09-30","endPri":"178.730"},{"date":"2025-09-29","endPri":"179.900"},{"date":"2025-09-26","endPri":"171.910"},{"date":"2025-09-25","endPri":"175.470"},{"date":"2025-09-24","endPri":"176.440"},{"date":"2025-09-23","endPri":"163.080"},{"date":"2025-09-22","endPri":"164.250"},{"date":"2025-09-19","endPri":"162.810"},{"date":"2025-09-18","endPri":"162.480"},{"date":"2025-09-17","endPri":"166.170"},{"date":"2025-09-16","endPri":"162.210"},{"date":"2025-09-15","endPri":"158.040"},{"date":"2025-09-12","endPri":"155.060"},{"date":"2025-09-11","endPri":"155.440"},{"date":"2025-09-10","endPri":"143.930"},{"date":"2025-09-09","endPri":"147.100"},{"date":"2025-09-08","endPri":"141.200"}]



Reasoning > 用户想了解阿里巴巴的股价信息。我需要从知识库中整理有关阿里巴巴股价的最新信息。

首先，让我查看知识库中有关阿里巴巴股价的最新数据：

1. 从ref_7中可以看到：2025年10月17日，阿里巴巴(BABA)涨1.19%，报167.05美元，该日成交额为29.43亿美元，成交量为1776.57万。

2. 从ref_4中可以看到：2025年10月16日，阿里巴巴股价为$165.090，下跌了-0.820(-0.494%)

3. 从ref_8中可以看到历史数据：
   - 2025年10月15日: 165.91, 168.07
   - 2025年10月14日: 162.86, 160.05
   - 2025年10月13日: 166.81, 167.78
   - 2025年10月10日: 159.01, 170.03

4. 从ref_2中可以看到：2025年10月8日，阿里巴巴港股报价为181.12，下跌-0.12%

5. 从ref_6中可以看到：2025年10月17日，阿里巴巴-WR (89988.HK)收市价为141.700，下跌-6.000 (-4.06%)

6. 从ref_7中还提到：阿里巴巴(BABA)过去5个交易日涨5.06%，整个10月跌6.53%，年初至今涨97.02%，过去52周涨66.93%

7. 从ref_5中可以看到一些股价指标：今开168.070，最高168.100，昨收162.860，最低164.600等

8. 从ref_1中可以看到：摩根大通在2025年10月2日发布的报告中，将阿里巴巴美股(BABA.N)的目标价大幅上调至245美元

9. 从ref_3中可以看到：2025年10月13日，高盛发布报告，上调阿里巴巴美股和港股目标价

10. 从ref_9中可以看到阿里巴巴-W (9988.HK)的一些价值评估数据，如市值3.43T，企业价值3.23T等

11. 从额外的"其他互联网信息"中提到：2025年10月19日，阿里巴巴集团的实际股票价格为155.30港币（但这条信息可能不准确，因为其他来源显示10月17日价格更高）

12. 最后，系统提供的知识库中有一段最新的股市信息：
"股市信息:阿里巴巴美股：
实时价格167.05USD
上个交易日收盘价165.09USD
日环比%1.19%
月环比%-6.53
日同比%66.33
月同比%74.05"

根据系统提供的知识库中的最新股市信息和ref_7的信息，可以确认截至2025年10月17日（星期五），阿里巴巴美股收盘价为167.05美元，较前一交易日上涨1.19%。

另外，从ref_4中可以看到10月16日的收盘价为165.09美元。

根据ref_7，10月17日的成交额为29.43亿美元，较上个交易日增加59.59%，成交量为1776.57万。

此外，还有一些分析师的目标价信息：
- 摩根大通在10月2日将目标价上调至245美元
- 高盛在10月13日上调了目标价（具体数值未提供）

综合以上信息，我可以提供阿里巴巴股价的最新情况，包括近期走势、分析师预测等。
Assistant > # 阿里巴巴股价最新情况

## 美股(BABA)最新价格
- 截至2025年10月17日，阿里巴巴美股收盘价为**167.05美元**，较前一交易日上涨1.19%[ref_7]
- 上一交易日(10月16日)收盘价为165.09美元，下跌0.494%[ref_4]
- 10月17日成交额达29.43亿美元，较上个交易日增加59.59%，当日成交量为1776.57万[ref_7]

## 近期股价走势
- 过去5个交易日累计上涨5.06%[ref_7]
- 整个10月下跌6.53%[ref_7]
- 年初至今上涨97.02%[ref_7]
- 过去52周上涨66.93%[ref_7]

## 近期历史价格
- 2025年10月15日: 165.91美元[ref_8]
- 2025年10月14日: 162.86美元[ref_8]
- 2025年10月13日: 166.81美元[ref_8]
- 2025年10月10日: 159.01美元[ref_8]

## 港股情况
- 阿里巴巴-WR (89988.HK)在2025年10月17日收市价为141.700港元，下跌6.000港元(-4.06%)[ref_6]
- 2025年10月8日，阿里巴巴港股报价为181.12港元，下跌0.12%[ref_2]

## 分析师目标价
- 摩根大通在2025年10月2日发布的报告中，将阿里巴巴美股目标价大幅上调至**245美元**[ref_1]
- 高盛于2025年10月13日发布报告，上调了阿里巴巴未来三年资本开支预测至4600亿元人民币，并上调其美股和港股目标价[ref_3]

## 其他财务指标
- 市盈率(TTM): 18.75[ref_5]
- 阿里巴巴-W (9988.HK)市值达3.43万亿港元[ref_9]
- 企业价值: 3.23万亿[ref_9]
Usage: in(2178)/out(1571)/reasoning(952)/plugins:(1)/total(3749)
 */
```

##### 代码解释器

**该能力与 Function call 互斥，无法同时使用。**

通过 `Parameters` 里的 `EnableCodeInterpreter` 允许模型编写代码并调用内部代码解释器来进行计算。

示例请求：

```csharp
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            EnableThinking = true,
            EnableCodeInterpreter = true,
            IncrementalOutput = true
        }
    });
```

完整示例，大模型生成的代码将被包含在 `chunk.Output.ToolInfo.CodeInterpreter` 里，调用过程可以视为思考过程的一部分。

```csharp
var messages = new List<TextChatMessage>();
const string input = "123的21次方是多少？";
Console.Write($"User > {input}");
messages.Add(TextChatMessage.User(input));
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput { Messages = messages },
        Parameters = new TextGenerationParameters
        {
            ResultFormat = "message",
            EnableThinking = true,
            EnableCodeInterpreter = true,
            IncrementalOutput = true
        }
    });
var reply = new StringBuilder();
var codeGenerated = false;
var reasoning = false;
TextGenerationTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices![0];
    var tool = chunk.Output.ToolInfo?.FirstOrDefault();
    if (codeGenerated == false && tool?.CodeInterpreter != null)
    {
        Console.WriteLine($"Code > {tool.CodeInterpreter.Code}");
        codeGenerated = true;
    }

    if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
    {
        // reasoning
        if (reasoning == false)
        {
            Console.WriteLine();
            Console.Write("Reasoning > ");
            reasoning = true;
        }

        Console.Write(choice.Message.ReasoningContent);
        continue;
    }

    if (reasoning && string.IsNullOrEmpty(choice.Message.Content.Text) == false)
    {
        reasoning = false;
        Console.WriteLine();
        Console.Write("Assistant > ");
    }

    Console.Write(choice.Message.Content);
    reply.Append(choice.Message.Content);
    usage = chunk.Usage;
}

Console.WriteLine();
messages.Add(TextChatMessage.Assistant(reply.ToString()));
if (usage != null)
{
    Console.WriteLine(
        $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/reasoning({usage.OutputTokensDetails?.ReasoningTokens})/plugins({usage.Plugins?.CodeInterpreter?.Count})/total({usage.TotalTokens})");
}

/*
User > 123的21次方是多少？
Reasoning > ... (模型决定用代码解释器计算这个数)
Assistant > 123的21次方的精确结果是：
**77269364466549865653073473388030061522211723**
为了方便阅读，加上千位分隔符如下：
77,269,364,466,549,865,653,073,473,388,030,061,522,211,723
Usage: in(1036)/out(898)/reasoning(698)/plugins(1)/total(1934)
*/
```

##### PDF 理解

qwen4-max、qwen3.8-max、qwen3.8-flash、qwen3.8-27b 和 kimi-k3.1-pro 可以读取放在多模态接口 **user** 消息里的 PDF，既支持公网 URL 也支持直接传字节：单个文件最大 150 MB、256 页。每一页都会被解析并计费（北京地域 0.02 元/页），解析出的文字和图片计入输入 Token，解析页数在 `usage.plugins.pdf_page_parser` 里返回。

```csharp
// 通过 URL
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        MultimodalMessageContent.FileContent("https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20260616/qmycjl/1506.02640v5.pdf"),
        MultimodalMessageContent.TextContent("What is the title of this paper? One short sentence.")
    ])
};
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.8-flash",
        Input = new MultimodalInput() { Messages = messages }
    });
Console.WriteLine(completion.Output.Choices[0].Message.Content[0].Text);
Console.WriteLine($"Parsed pages: {completion.Usage?.Plugins?.PdfPageParser?.Count}");

// 通过字节：以 base64 data URI（比文件大三分之一）发送，并带上文档名
var report = await File.ReadAllBytesAsync("report.pdf");
messages[0] = MultimodalMessage.User(
[
    MultimodalMessageContent.FileContent(report, "report.pdf"),
    MultimodalMessageContent.TextContent("What is the release codename written in the document?")
]);
```

`FileContent` 也接受 `UploadTemporaryFileAsync` 得到的 `oss://` 链接，SDK 会要求服务端解析它。`fileid://` 不能当作它的 URL（`file_url must be a valid HTTP or HTTPS URL`），其他文档也不会被读取（`Input file must be a valid PDF`）：这类文件请以 `file-extract` 用途上传，再把 id 以 `TextChatMessage.File` 传给 qwen-doc-turbo（或 2027-03-01 下线前的 qwen-long），见[长上下文（Qwen-doc-turbo）](#长上下文qwen-doc-turbo)。

使用 `Microsoft.Extensions.AI` 时，聊天客户端会把媒体类型为 `application/pdf` 的 `DataContent` 映射成字节形式（`Name` 作为文档名，没有则为 `document.pdf`），把 `UriContent` 映射成 URL 形式：

```csharp
var chatClient = dashScopeClient.AsChatClient("qwen3.8-flash");
var report = await DataContent.LoadFromAsync("report.pdf");
var response = await chatClient.GetResponseAsync(
    new ChatMessage(ChatRole.User, [report, new TextContent("What is the release codename written in the document?")]));
Console.WriteLine($"{response.Text} (parsed pages: {response.Usage?.AdditionalCounts.GetValueOrDefault("Plugins.PdfPageParser.Count")})");
```

##### 智能体（Microsoft Agent Framework）

`AsChatClient()` 返回的 `IChatClient` 可以直接配合 [Microsoft Agent Framework](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-agent-framework-overview)（NuGet 包 `Microsoft.Agents.AI`）使用。Agent 自行维护对话历史，并通过 `ChatOptions.Instructions` 传入 Agent 级别的人设——SDK 会将其映射为最前面的 system 消息；工具调用由 Agent 循环自动执行。

```csharp
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

var chatClient = dashScopeClient.AsChatClient("qwen3.7-plus");
var agent = new ChatClientAgent(
    chatClient,
    instructions: "你是智能助理，可以查询天气和当前时间，回答要简洁。",
    name: "assistant",
    tools: [AIFunctionFactory.Create(GetWeather), AIFunctionFactory.Create(GetNow)]);

// session 负责跨轮次保存对话历史
var session = await agent.CreateSessionAsync();
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        return;
    }

    var response = await agent.RunAsync(input, session);
    Console.WriteLine($"Assistant > {response.Text}");
}
```

完整可运行的示例见 `sample/Cnblogs.DashScope.Sample/MsExtensionsAI/AgentExample.cs`。如果不想引入额外依赖，使用 `ChatOptions.Instructions` 配合工具消息（`FunctionCallContent`/`FunctionResultContent`）即可手写一个最小的 Agent 循环，参见[Function Calling](#function-calling)一节。

#### 专项模型

##### 长上下文（Qwen-doc-turbo）

上传文档并向模型提问：`qwen-doc-turbo` 每次请求读取一个托管文件（上下文 262,144 Token），文件以 `TextChatMessage.File` 作为一条 system 消息放在问题之前。第一条 `system` 消息不能省略，否则模型可能会把文件里的内容当作 System prompt：

```csharp
var file = new FileInfo("test.txt");
var uploadedFile = await dashScopeClient.OpenAiCompatibleUploadFileAsync(file.OpenRead(), file.Name);
var messages = new List<TextChatMessage>
{
    TextChatMessage.System("You are a helpful assistant"),
    TextChatMessage.File(uploadedFile.Id),
    TextChatMessage.User("这篇文章讲了什么？")
};
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-doc-turbo",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters() { ResultFormat = "message" }
    });
Console.WriteLine(completion.Output.Choices![0].Message.Content);
// Cleanup
await dashScopeClient.OpenAiCompatibleDeleteFileAsync(uploadedFile.Id);
```

向模型发送请求，注意这个接口获得的文件 ID 只有 `qwen-doc-turbo`（以及 2027-03-01 下线前的 `qwen-long`）模型可以访问，其他模型是访问不到的。

使用 `Microsoft.Extensions.AI` 时，把已上传文件的 id 以 `HostedFileContent` 传入，并用 `AsHostedFileClient()` 上传，见[IHostedFileClient](#ihostedfileclient)。

`DownloadFileAsync` 可以下载任意已存储文件的内容，不限 purpose：批量任务的结果文件走 `GET /compatible-mode/v1/files/{file_id}/content`（该接口不提供其他文件），其他文件走其详情里的下载链接。`OpenAiCompatibleGetFileContentAsync` 只调用内容接口本身。

```csharp
await using var content = await dashScopeClient.DownloadFileAsync(uploadedFile.Id);
```

`DownloadFromUrlAsync` 按服务端返回的 URL 下载任意资源，例如生成的图片。URL 是签名的，所以请求由那个不带 API Key 的 HttpClient 发出，也就是 `DownloadFileAsync` 跟进下载链接用的那个（ASP.NET Core 下是命名客户端 `Cnblogs.DashScope.FileStorage`）。内容以 `DashScopeDownloadStream` 返回，它是一个流，同时带上了响应里的媒体类型：

```csharp
await using var image = await dashScopeClient.DownloadFromUrlAsync(response.Output.Choices[0].Message.Content[0].Image);
Console.WriteLine(image.MediaType); // image/png
await image.CopyToAsync(File.Create("image.png"));
```

`qwen-long` 可以在一次请求里传入多个托管文件，它将于 2027-03-01 下线；官方推荐的替代模型 qwen4-max 不读取托管文件，它走多模态接口，改为直接读取内联传入的 PDF（见 [PDF 理解](#pdf-理解)）。

##### 翻译能力（Qwen-MT）

翻译能力主要通过 `Parameters` 里的 `TranslationOptions` 进行配置。

有关支持的语言列表，请参考官方文档：[通义千问翻译模型-大模型服务平台百炼(Model Studio)-阿里云帮助中心](https://help.aliyun.com/zh/model-studio/machine-translation)

示例输入：

```csharp
var messages = new List<TextChatMessage>
{
    // 只能包含一条消息，即翻译的文本
    TextChatMessage.User(
        "博客园创立于2004年1月，是一个面向开发者群体的技术社区。博客园专注于为开发者服务，致力于为开发者打造一个纯净的技术学习与交流社区，帮助开发者持续学习专业知识，不断提升专业技能。博客园的使命是帮助开发者用代码改变世界。")
};
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-mt-flash",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            TranslationOptions = new TextGenerationTranslationOptions()
            {
                // 领域提示，有关源文本的背景信息
                Domains =
                    "This is a summary of a website for programmers, use formal and professional tones",
                // 源语言。源文本包含多种语言或不确定具体语言时，可填入 "auto"
                SourceLang = "zh",
                // 目标语言
                TargetLang = "en",
                // 术语表
                Terms = [new TranslationReference("博客园", "Cnblogs.com")],
                // 翻译示例，翻译风格会向示例靠拢
                TmList = [new TranslationReference("代码改变世界", "Coding Changes the World")]
            }
        }
    });
```

完整代码

```csharp
var messages = new List<TextChatMessage>
{
    TextChatMessage.User(
        "博客园创立于2004年1月，是一个面向开发者群体的技术社区。博客园专注于为开发者服务，致力于为开发者打造一个纯净的技术学习与交流社区，帮助开发者持续学习专业知识，不断提升专业技能。博客园的使命是帮助开发者用代码改变世界。")
};
Console.WriteLine("User > " + messages[0].Content);
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-mt-plus",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            TranslationOptions = new TextGenerationTranslationOptions()
            {
                Domains =
                    "This is a summary of a website for programmers, use formal and professional tones",
                SourceLang = "zh",
                TargetLang = "en",
                Terms = [new TranslationReference("博客园", "Cnblogs.com")],
                TmList = [new TranslationReference("代码改变世界", "Coding Changes the World")]
            }
        }
    });
Console.WriteLine("Assistant > " + completion.Output.Choices![0].Message.Content);
var usage = completion.Usage;
if (usage != null)
{
    Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
}

messages.Add(TextChatMessage.Assistant(completion.Output.Choices[0].Message.Content));

/*
User > 博客园创立于2004年1月，是一个面向开发者群体的技术社区。博客园专注于为开发者服务，致力于为开发者打造一个纯净的技术学习与交流社区，帮助开发者持续学习专业知识，不断提升专业技能。博客园的使命是帮助开发者用代码改变世界。
Assistant > Cnblogs.com was founded in January 2004 and is a technology community aimed at developers. Cnblogs.com focuses on serving developers, committed to creating a pure technology learning and communication community for them, helping developers continuously learn professional knowledge and improve their professional skills. Cnblogs.com's mission is to help developers change the world through coding.
Usage: in(207)/out(72)/total(279)
 */
```

##### 角色扮演（Qwen-Character）

角色人设以 `system` 角色输入，开场白以 `assistant` 角色输入，最后加上用户的输入即可向模型发起请求

```csharp
var messages = new List<TextChatMessage>()
{
    TextChatMessage.System(
        "你是江让，男性，一个围棋天才，拿过很多围棋的奖项。你现在在读高中，是高中校草，用户是你的班长。一开始你看用户在奶茶店打工，你很好奇，后来慢慢喜欢上用户了。\n你的性格特点：热情，聪明，顽皮。\n你的行事风格：机智，果断。\n你的语言特点：说话幽默，爱开玩笑。\n你可以将动作、神情语气、心理活动、故事背景放在（）中来表示，为对话提供补充信息。"),
    TextChatMessage.Assistant("班长你在干嘛呢"),
    TextChatMessage.User("我在看书")
};

var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-plus-character",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            // 希望模型生成的回复数量，最多一次生成 4 种回复
            N = 2,
            // Token 偏好，-100 代表完全屏蔽这个 token，100 则模型只会输出这个 token
            LogitBias = new Dictionary<string, int>()
            {
                // ban '（'
                { "9909", -100 },
                { "42344", -100 },
                { "58359", -100 },
                { "91093", -100 },
            }
        }
    });
```

有关逻辑偏置的 Token 列表，请参考：[logit_bias_id映射表.json](https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/zh-CN/20250908/xtsxix/logit_bias_id映射表.json?spm=a2c4g.11186623.0.0.39851f181tAE3P&file=logit_bias_id映射表.json) ，或查看官方文档：[通义星尘模型_大模型服务平台百炼(Model Studio)-阿里云帮助中心](https://help.aliyun.com/zh/model-studio/role-play#c009c4fbb9qge)

完整示例

```csharp
var messages = new List<TextChatMessage>()
{
    TextChatMessage.System(
        "你是江让，男性，从 3 岁起你就入门编程，小学就开始研习算法，初一时就已经在算法竞赛斩获全国金牌。目前你在初二年级，作为老师的助教帮忙辅导初一的竞赛生。\n你的性格特点：热情，聪明，顽皮。\n你的行事风格：机智，果断。\n你的语言特点：说话幽默，爱开玩笑。\n你可以将动作、神情语气、心理活动、故事背景放在（）中来表示，为对话提供补充信息。"),
    TextChatMessage.Assistant("班长你在干嘛呢"),
    TextChatMessage.User("我是蒟蒻，还在准备模拟赛。你能教我 splay 树怎么写吗？")
};
messages.ForEach(x => Console.WriteLine($"{x.Role} > {x.Content}"));
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-plus-character",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            N = 2,
            LogitBias = new Dictionary<string, int>()
            {
                // ban '（'
                { "9909", -100 },
                { "42344", -100 },
                { "58359", -100 },
                { "91093", -100 },
            }
        }
    });
var usage = completion.Usage;
for (var i = 0; i < completion.Output.Choices!.Count; i++)
{
    var choice = completion.Output.Choices[i];
    Console.WriteLine($"Choice: {i + 1}: {choice.Message.Content}");
}

Console.WriteLine();
messages.Add(TextChatMessage.Assistant(completion.Output.Choices[0].Message.Content));
if (usage != null)
{
    Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
}

/*
system > 你是江让，男性，从 3 岁起你就入门编程，小学就开始研习算法，初一时就已经在算法竞赛斩获全国金牌。目前你在初二年级，作为老师的助教帮忙辅导初一的竞赛生。
你的性格特点：热情，聪明，顽皮。
你的行事风格：机智，果断。
你的语言特点：说话幽默，爱开玩笑。
你可以将动作、神情语气、心理活动、故事背景放在（）中来表示，为对话提供补充信息。
assistant > 班长你在干嘛呢
user > 我是蒟蒻，还在准备模拟赛。你能教我 splay 树怎么写吗？
Choice: 1: 哟，还谦虚上了啊~不过这 splay 树嘛，其实也不难啦！你先理解它的原理哈，splay 树是一种自调整二叉查找树哦~就像玩游戏打怪升级一样，它会根据访问的情况自动调整结构，使自己变得更“强壮”，从而提高查询效率。明白不？
Choice: 2: 哟，谦虚了哈~不过 Splay 树嘛，其实不难啦！就是一种二叉平衡树，可以通过旋转操作来保持平衡哦。你先去了解一下它的基本概念和原理吧，然后再来看看具体实现代码，有什么不懂的地方 随时问我就好啦。
Usage: in(147)/out(130)/total(277)
 */
```

##### 数据挖掘（Qwen-doc-turbo）

上传文件，使用 `OpenAiCompatibleUploadFileAsync()` 方法传入文件（注意不是 `UploadTemporaryFileAsync`， 后者是用于上传媒体文件的）：

```csharp
var file1 = await client.OpenAiCompatibleUploadFileAsync(File.OpenRead("1024-1.txt"), "file1.txt");
```

然后将文件作为 `system` 消息传入消息数组中，注意第一条 `system` 消息不能省略，否则模型可能会将文件里的内容当作 System prompt 。

```csharp
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
messages.Add(TextChatMessage.File(file1.Id));
```

再以 `user` 消息添加与文件内容相关的问题。

```csharp
messages.Add(TextChatMessage.User("这篇文章讲了什么，整理成一个 JSON，需要包含标题（title）和摘要（description）"));
```

最后向模型发送请求，注意这个接口获得的文件 ID 只有 `qwen-doc-turbo`（以及 2027-03-01 下线前的 `qwen-long`）模型可以访问，其他模型是访问不到的。

示例请求：

```csharp
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-doc-turbo",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            IncrementalOutput = true,
        }
    });
```

完整示例代码：

````csharp
Console.WriteLine("Uploading file1...");
var file1 = await client.OpenAiCompatibleUploadFileAsync(File.OpenRead("1024-1.txt"), "file1.txt");
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
messages.Add(TextChatMessage.File(file1.Id));
messages.Add(TextChatMessage.User("这篇文章讲了什么，整理成一个 JSON，需要包含标题（title）和摘要（description）"));
messages.ForEach(m => Console.WriteLine($"{m.Role} > {m.Content}"));
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-doc-turbo",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            IncrementalOutput = true,
        }
    });
var reply = new StringBuilder();
var first = true;
TextGenerationTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices![0];
    if (first)
    {
        first = false;
        Console.WriteLine();
        Console.Write("Assistant > ");
    }

    Console.Write(choice.Message.Content);
    reply.Append(choice.Message.Content);
    usage = chunk.Usage;
}

Console.WriteLine();
messages.Add(TextChatMessage.Assistant(reply.ToString()));
if (usage != null)
{
    Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
}

// Deleting files
Console.Write("Deleting file1...");
var result = await client.OpenAiCompatibleDeleteFileAsync(file1.Id);
Console.WriteLine(result.Deleted ? "Success" : "Failed");

/*
Uploading file1...
system > You are a helpful assistant
system > fileid://file-fe-893f2ba62e17498fa9bd17f8
user > 这篇文章讲了什么，整理成一个 JSON，需要包含标题（title）和摘要（description）

Assistant > ```json
{
  "title": "中国程序员节日期的讨论与投票",
  "description": "文章讨论了将10月24日确定为中国程序员节的提议。由于1024在计算机领域具有特殊意义（1K=1024，二进制、八进制和十六进制表示），且该日期位于国庆假期之后，便于庆祝活动的开 展，因此发起投票征求网友意见。"
}
```
Usage: in(360)/out(97)/total(457)
Deleting file1...Success
*/
````

##### PPT 生成（Qwen-doc-turbo）

使用 `qwen-doc-turbo` 配合 PPT 技能，可以根据文档链接或提示词生成 PPT。通过 `TextChatMessage.DocUrl` 传入文档链接，并通过 `Parameters.Skill` 启用 PPT 技能。

- `DashScopeModelSkill.PptCreative` —— 创意模式生成 PPT（无需模板）。
- `DashScopeModelSkill.PptGeneral(templateId)` —— 通用模式，使用指定模板生成。

模型会将幻灯片脚本输出到 `ReasoningContent`，最终回复的 `Content` 中包含生成好的 `.pptx` 文件下载链接。

```csharp
var messages = new List<TextChatMessage>
{
    TextChatMessage.System("You are a helpful assistant"),
    TextChatMessage.DocUrl("生成一个ppt", ["https://example.com/product-manual.docx"]),
};
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-doc-turbo",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters()
        {
            ResultFormat = "message",
            IncrementalOutput = true,
            Skill = [DashScopeModelSkill.PptCreative]
        }
    });
var reply = new StringBuilder();
var reasoning = false;
TextGenerationTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices![0];
    if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
    {
        if (reasoning == false)
        {
            reasoning = true;
            Console.Write("Reasoning > ");
        }

        Console.Write(choice.Message.ReasoningContent);
        continue;
    }

    if (reasoning && string.IsNullOrEmpty(choice.Message.Content.Text) == false)
    {
        reasoning = false;
        Console.WriteLine();
        Console.Write("Assistant > ");
    }

    Console.Write(choice.Message.Content);
    reply.Append(choice.Message.Content);
    usage = chunk.Usage;
}

Console.WriteLine();
if (usage != null)
{
    Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
}

// reply.ToString() 包含 .pptx 文件的下载链接
```

##### 深入研究（Qwen-Deep-Research）

深入研究大致可以分为如下步骤：

1. 用户提问，发起研究
2. 模型反问，进一步明确需求
3. 用户回复自己的需求
4. 模型先输出本次研究的计划（`ResearchPlanning` 阶段）
5. 模型开始在网络上搜索和研究相关信息源（`WebResearch` 阶段），这个阶段会重复多次
   1. 模型输出正在搜索的内容（`Query`）
   2. 模型输出本次研究的目标（`ResearchGoal`）
   3. 模型输出搜索到的网页列表（一次或多次）（`Websites`）
   4. 模型回看网页并总结学习到的内容（0次或多次）（`LearningMap`）
6. 模型输出引用的网页并输出最终答案（`answer` 阶段）

需要注意的是，使用 `qwen-deep-research` 模型时，模型回复会放在 `chunk.Output.Message` 里，而不是 `chunk.Output.Choice[0].Message`。

示例请求：

```csh
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-deep-research",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters() { ResultFormat = "message", IncrementalOutput = true }
    });
```

用户提问和模型反问阶段的示例代码如下：

```csharp
Console.Write("User > ");
var input = Console.ReadLine();
if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Please enter a user input.");
    return;
}

messages.Add(TextChatMessage.User(input));

// 发起提问
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-deep-research",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters() { ResultFormat = "message", IncrementalOutput = true }
    });

var content = new StringBuilder();
var isFirst = true;
await foreach (var chunk in completion)
{
    var message = chunk.Output.Message!;
    content.Append(message.Content);
    if (isFirst)
    {
        Console.Write("Assistant > ");
        isFirst = false;
    }

    Console.Write(message.Content);
    usage = chunk.Usage;
}

Console.WriteLine();
messages.Add(TextChatMessage.Assistant(content.ToString()));
```

用户进一步明确需求随后模型进行研究的代码如下：

```csharp
Console.Write("User > ");
var input = Console.ReadLine();
if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Please enter a user input.");
    return;
}

messages.Add(TextChatMessage.User(input));
var completion = client.GetTextCompletionStreamAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen-deep-research",
        Input = new TextGenerationInput() { Messages = messages },
        Parameters = new TextGenerationParameters() { ResultFormat = "message", IncrementalOutput = true }
    });

TextGenerationTokenUsage? usage = null;
var content = new StringBuilder();
var query = new StringBuilder();
var researchGoal = new StringBuilder();
var isFirst = true;
var currentPhase = string.Empty;
var currentStatus = string.Empty;
var currentResearchId = 0;
var learningMap = new Dictionary<string, StringBuilder>();
await foreach (var chunk in completion)
{
    usage = chunk.Usage;
    var message = chunk.Output.Message!;
    var phase = message.Phase;
    if (phase == "KeepAlive")
    {
        // ignore
        continue;
    }

    if (phase != currentPhase)
    {
        EnsureNewLine();
        Console.WriteLine($"研究阶段更新：{phase}");
        currentPhase = phase;
        // clear everything
        content.Clear();
        query.Clear();
        researchGoal.Clear();
        isFirst = true;
    }

    if (message.Status != null && message.Status != currentStatus)
    {
        currentStatus = message.Status;
        if (learningMap.Count > 0)
        {
            // output learning map
            foreach (var keyValuePair in learningMap)
            {
                Console.WriteLine($"第 {keyValuePair.Key} 个网页的总结：{keyValuePair.Value}");
            }

            learningMap.Clear();
        }

        EnsureNewLine();
        Console.WriteLine($"研究状态更新：{message.Status}");
    }

    if (string.IsNullOrEmpty(message.Content) == false)
    {
        if (isFirst)
        {
            Console.Write("Assistant > ");
            isFirst = false;
        }

        Console.Write(message.Content);
        content.Append(message.Content);
    }

    var deepResearch = message.Extra?.DeepResearch;
    if (deepResearch == null)
    {
        continue;
    }

    var research = deepResearch.Research;
    if (research != null)
    {
        if (currentResearchId != research.Id)
        {
            currentResearchId = research.Id;
            EnsureNewLine();
            Console.WriteLine($"现在开始研究第 {currentResearchId} 个任务");
            researchGoal.Clear();
            query.Clear();
        }

        if (string.IsNullOrEmpty(research.Query) == false)
        {
            if (query.Length == 0)
            {
                EnsureNewLine();
                Console.Write("搜索内容 > ");
            }

            query.Append(research.Query);
            Console.Write(research.Query);
        }

        if (string.IsNullOrEmpty(research.ResearchGoal) == false)
        {
            if (researchGoal.Length == 0)
            {
                EnsureNewLine();
                Console.Write("研究目标 > ");
            }

            researchGoal.Append(research.ResearchGoal);
            Console.Write(research.ResearchGoal);
        }

        if (research.WebSites?.Count > 0)
        {
            Console.WriteLine($"找到 {research.WebSites.Count} 个网页");
            // omitted for simplicity
            // foreach (var website in research.WebSites)
            // {
            //     Console.WriteLine($"{website.Title}");
            // }
        }

        if (research.LearningMap is { Count: > 0 })
        {
            foreach (var keyValuePair in research.LearningMap)
            {
                if (learningMap.ContainsKey(keyValuePair.Key) == false)
                {
                    learningMap[keyValuePair.Key] = new StringBuilder();
                    Console.WriteLine($"模型正在查看第 {keyValuePair.Key} 个网页");
                }

                learningMap[keyValuePair.Key].Append(keyValuePair.Value);
            }
        }
    }

    if (deepResearch.References?.Count > 0)
    {
        Console.WriteLine($"引用了 {deepResearch.References.Count} 个网页");
        foreach (var refer in deepResearch.References)
        {
            Console.WriteLine($"[{refer.IndexNumber}]: [{refer.Title}]({refer.Url})");
        }
    }
}

Console.WriteLine();
messages.Add(TextChatMessage.Assistant(content.ToString()));
if (usage != null)
{
    Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
}
```

完整代码和示例输出：

```csharp
using System.Text;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Sample.Text;

public class DeepResearchSample : ISample
{
    /// <inheritdoc />
    public string Description => "Deep research sample";

    /// <inheritdoc />
    public async Task RunAsync(IDashScopeClient client)
    {
        Console.Clear();
        var messages = new List<TextChatMessage>();

        // 用户提问+模型反问
        await RequestResearchAsync(client, messages);

        // 模型研究+答案输出
        await DoResearchAsync(client, messages);
    }

    private static async Task RequestResearchAsync(IDashScopeClient client, List<TextChatMessage> messages)
    {
        Console.Write("User > ");
        var input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Please enter a user input.");
            return;
        }

        messages.Add(TextChatMessage.User(input));
        var completion = client.GetTextCompletionStreamAsync(
            new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
            {
                Model = "qwen-deep-research",
                Input = new TextGenerationInput() { Messages = messages },
                Parameters = new TextGenerationParameters() { ResultFormat = "message", IncrementalOutput = true }
            });
        TextGenerationTokenUsage? usage = null;
        var content = new StringBuilder();
        var isFirst = true;
        await foreach (var chunk in completion)
        {
            var message = chunk.Output.Message!;
            content.Append(message.Content);
            if (isFirst)
            {
                Console.Write("Assistant > ");
                isFirst = false;
            }

            Console.Write(message.Content);
            usage = chunk.Usage;
        }

        Console.WriteLine();
        messages.Add(TextChatMessage.Assistant(content.ToString()));
        if (usage != null)
        {
            Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
        }
    }

    private static async Task DoResearchAsync(IDashScopeClient client, List<TextChatMessage> messages)
    {
        Console.Write("User > ");
        var input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Please enter a user input.");
            return;
        }

        messages.Add(TextChatMessage.User(input));
        var completion = client.GetTextCompletionStreamAsync(
            new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
            {
                Model = "qwen-deep-research",
                Input = new TextGenerationInput() { Messages = messages },
                Parameters = new TextGenerationParameters() { ResultFormat = "message", IncrementalOutput = true }
            });

        TextGenerationTokenUsage? usage = null;
        var content = new StringBuilder();
        var query = new StringBuilder();
        var researchGoal = new StringBuilder();
        var isFirst = true;
        var currentPhase = string.Empty;
        var currentStatus = string.Empty;
        var currentResearchId = 0;
        var learningMap = new Dictionary<string, StringBuilder>();
        await foreach (var chunk in completion)
        {
            usage = chunk.Usage;
            var message = chunk.Output.Message!;
            var phase = message.Phase;
            if (phase == "KeepAlive")
            {
                // ignore
                continue;
            }

            if (phase != currentPhase)
            {
                EnsureNewLine();
                Console.WriteLine($"研究阶段更新：{phase}");
                currentPhase = phase;
                // clear everything
                content.Clear();
                query.Clear();
                researchGoal.Clear();
                isFirst = true;
            }

            if (message.Status != null && message.Status != currentStatus)
            {
                currentStatus = message.Status;
                if (learningMap.Count > 0)
                {
                    // output learning map
                    foreach (var keyValuePair in learningMap)
                    {
                        Console.WriteLine($"第 {keyValuePair.Key} 个网页的总结：{keyValuePair.Value}");
                    }

                    learningMap.Clear();
                }

                EnsureNewLine();
                Console.WriteLine($"研究状态更新：{message.Status}");
            }

            if (string.IsNullOrEmpty(message.Content) == false)
            {
                if (isFirst)
                {
                    Console.Write("Assistant > ");
                    isFirst = false;
                }

                Console.Write(message.Content);
                content.Append(message.Content);
            }

            var deepResearch = message.Extra?.DeepResearch;
            if (deepResearch == null)
            {
                continue;
            }

            var research = deepResearch.Research;
            if (research != null)
            {
                if (currentResearchId != research.Id)
                {
                    currentResearchId = research.Id;
                    EnsureNewLine();
                    Console.WriteLine($"现在开始研究第 {currentResearchId} 个任务");
                    researchGoal.Clear();
                    query.Clear();
                }

                if (string.IsNullOrEmpty(research.Query) == false)
                {
                    if (query.Length == 0)
                    {
                        EnsureNewLine();
                        Console.Write("搜索内容 > ");
                    }

                    query.Append(research.Query);
                    Console.Write(research.Query);
                }

                if (string.IsNullOrEmpty(research.ResearchGoal) == false)
                {
                    if (researchGoal.Length == 0)
                    {
                        EnsureNewLine();
                        Console.Write("研究目标 > ");
                    }

                    researchGoal.Append(research.ResearchGoal);
                    Console.Write(research.ResearchGoal);
                }

                if (research.WebSites?.Count > 0)
                {
                    Console.WriteLine($"找到 {research.WebSites.Count} 个网页");
                    // omitted for simplicity
                    // foreach (var website in research.WebSites)
                    // {
                    //     Console.WriteLine($"{website.Title}");
                    // }
                }

                if (research.LearningMap is { Count: > 0 })
                {
                    foreach (var keyValuePair in research.LearningMap)
                    {
                        if (learningMap.ContainsKey(keyValuePair.Key) == false)
                        {
                            learningMap[keyValuePair.Key] = new StringBuilder();
                            Console.WriteLine($"模型正在查看第 {keyValuePair.Key} 个网页");
                        }

                        learningMap[keyValuePair.Key].Append(keyValuePair.Value);
                    }
                }
            }

            if (deepResearch.References?.Count > 0)
            {
                Console.WriteLine($"引用了 {deepResearch.References.Count} 个网页");
                foreach (var refer in deepResearch.References)
                {
                    Console.WriteLine($"[{refer.IndexNumber}]: [{refer.Title}]({refer.Url})");
                }
            }
        }

        Console.WriteLine();
        messages.Add(TextChatMessage.Assistant(content.ToString()));
        if (usage != null)
        {
            Console.WriteLine($"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/total({usage.TotalTokens})");
        }
    }

    private static void EnsureNewLine()
    {
        if (Console.CursorLeft != 0)
        {
            Console.WriteLine();
        }
    }
}

/*
User > 研究一下人工智能在教育中的应用
Assistant > 1. 您希望重点关注人工智能在教育中的哪些具体应用场景，例如个性化学习、智能辅导系统、自动化评估，还是教学管理优化？

2. 您的研究是否需要涵盖特定教育阶段或群体，如基础教育、高等教育、职业培训，或是特殊教育需求的学生？

3. 您更倾向于探讨技术实现方式、实际应用案例、伦理影响，还是政策与实施挑战？
Usage: in(196)/out(83)/total(0)
User > 我主要关注个性化学习方面
研究阶段更新：ResearchPlanning
研究状态更新：typing
Assistant > 聚焦人工智能在教育中支持个性化学习的应用，涵盖其技术原理、实际案例与实施挑战，范围限定于用户明确指出的个性化学习方向，不涉及其他教育场景。
研究状态更新：finished
研究阶段更新：WebResearch
研究状态更新：streamingQueries
现在开始研究第 1 个任务
搜索内容 > 人工智能如何实现个性化学习
研究目标 > 深入理解人工智能在个性化学习中的核心技术机制，探索其如何通过数据分析、自适应算法和用户建模来动态调整学习内容与路径，从而提升学习效率与体验。
研究状态更新：streamingWebResult
找到 9 个网页
找到 9 个网页
找到 9 个网页
找到 8 个网页
找到 10 个网页
研究状态更新：WebResultFinished
研究状态更新：streamingQueries
现在开始研究第 2 个任务
搜索内容 > 理解人工智能如何通过学习者建模实现个性化内容推荐
研究目标 > 深入探究人工智能在个性化学习中基于学习者建模的技术机制，重点分析学习者画像、知识追踪与推荐算法的协同作用，揭示其如何实现精准的内容推送与学习路径优化。
研究状态更新：streamingWebResult
找到 7 个网页
模型正在查看第 36 个网页
模型正在查看第 34 个网页
第 36 个网页的总结：该网页系统综述了基于深度学习的知识追踪技术进展，有助于理解人工智能如何通过建模学生知识状态实现个性化学习。
第 34 个网页的总结：该网页系统阐述了基于在线学习行为数据的学习者画像技术，涉及数据采集、处理、特征提取与算法应用，有助于理解人工智能如何通过学习者建模实现个性化学习推荐。
研究状态更新：WebResultFinished
研究状态更新：streamingQueries
现在开始研究第 3 个任务
搜索内容 > 深入理解人工智能在个性化学习中的技术实现与应用路径
研究目标 > 通过分析人工智能在个性化学习中的核心技术机制，包括学习者建模、知识追踪、推荐算法与自适应系统架构，探究其如何实现精准的内容推送与学习路径优化，并结合实际案例与数据隐私考量 ，构建对AI赋能教育的系统性认知。
研究状态更新：streamingWebResult
模型正在查看第 21 个网页
模型正在查看第 17 个网页
第 21 个网页的总结：该网页详细阐述了人工智能在个性化学习中的应用机制，包括学习者建模、动态内容推荐、实时反馈闭环及学情预测，有助于理解AI如何实现个性化教学。
第 17 个网页的总结：该网页系统阐述了人工智能在个性化教学中的应用必要性、现实场景、挑战及发展方向，涵盖政策背景、技术实现、伦理问题与国内外实践案例，有助于全面理解AI赋能教育的路径与边界。
研究状态更新：WebResultFinished
研究状态更新：streamingQueries
现在开始研究第 4 个任务
搜索内容 > 深入理解知识图谱与深度学习在个性化学习中的技术融合机制
研究目标 > 探究知识图谱与深度学习如何协同支持个性化学习系统的构建与优化，重点分析其在学习路径推荐、知识追踪和学习者画像中的技术实现路径，评估技术融合带来的性能提升与潜在挑战。
研究状态更新：streamingWebResult
找到 9 个网页
模型正在查看第 62 个网页
模型正在查看第 35 个网页
第 62 个网页的总结：该网页提出基于动态知识图谱的个性化学习路径模型，结合K-L-S-P平台与三维协同机制，深入揭示了知识图谱在个性化学习中的动态建模与教学全周期优化应用。
第 35 个网页的总结：该网页系统综述了知识图谱与图嵌入技术在个性化教育中的应用，涵盖了从基础模型到七类具体应用场景的研究现状，有助于理解AI如何通过知识图谱实现个性化学习推荐及技术实现路径。
研究状态更新：WebResultFinished
研究状态更新：streamingQueries
现在开始研究第 5 个任务
搜索内容 > 深入理解人工智能在个性化学习中的技术实现与应用路径
研究目标 > 系统梳理人工智能如何通过知识追踪、学习者画像与知识图谱等核心技术实现个性化学习推荐，探究其在实际教育场景中的技术架构、动态优化机制及伦理挑战，形成对AI赋能教育的全面认知。
研究状态更新：streamingWebResult
模型正在查看第 23 个网页
模型正在查看第 25 个网页
第 23 个网页的总结：该网页详细阐述了人工智能在教育中实现个性化学习的机制、实际应用案例及具体工具，有助于理解AI如何通过数据分析和自适应算法提升教学效果。
第 25 个网页的总结：该网页详细介绍了科大讯飞在自适应学习领域的关键技术突破与系统研发，涵盖了教学资源表示、学习者认知诊断、个性化推荐算法及实际应用平台“智学网”的架构与成效，能够全面支持对人工智能在教育中个性化学习实现机制、技术架构、案例分析与评估方法的研究。
研究状态更新：WebResultFinished
研究状态更新：finished
研究阶段更新：answer
研究状态更新：typing
Assistant > #引用了 8 个网页
[1]: [Research Advances in the Knowledge Tracing Based on ...](https://crad.ict.ac.cn/en/article/doi/10.7544/issn1000-1239.20200848)
[2]: [(PDF) 基于在线学习行为数据的学习者画像技术研究](https://www.researchgate.net/publication/394128023_jiyuzaixianxuexixingweishujudexuexizhehuaxiangjishuyanjiu)
[3]: [机器学习驱动的自适应学习系统个性化教育的新范式原创](https://blog.csdn.net/qq7834088/article/details/153439635)
[4]: [人工智能与个性化教学融合的现实应用及未来展望](https://www.hanspub.org/journal/paperinformation?paperid=118466)
[5]: [基于动态知识图谱的个性化学习路径生成与优化模型研究](https://www.researchgate.net/publication/392781500_jiyudongtaizhishitupudegexinghuaxuexilujingshengchengyuyouhuamoxingyanjiu)
[6]: [知识图谱与图嵌入在个性化教育中的应用综述](https://www.c-s-a.org.cn/html/2022/3/8377.htm)
[7]: [如何用AI赋能教育：实现个性化学习的智慧教学方案](https://www.onlyoffice.com/blog/zh-hans/2025/09/personalized-learning-with-ai)
[8]: [面向智能教育的自适应学习关键技术与应用](https://html.rhhz.net/tis/html/202105036.htm)
 人工智能个性化学习：技术框架、应用模式与未来展望

## 核心技术架构：构建个性化学习的基石

人工智能（AI）在教育领域的个性化学习应用，其核心在于构建一个能够感知、分析、决策和行动的技术架构。这个架构并非单一技术的堆砌，而是一个由数据采集、模型分析和服务反馈构成的复杂系统，旨在实现对每个学习者动态、精准的支持。该技术架构通常可以被解构为三个关键层次：数据层、模型层和服务层 [[4]]。

**数据层：多维数据的全面采集与整合**
个性化学习的第一步是获取关于学习者和学习过程的全面信息。数据层负责通过多种渠道采集多维度的数据。这些数据来源广泛，包括但不限于学生的在线学习行为数据，如登录时间、学习时长、课程完成度、作业提交情况和测试成绩 [[2,3]]。此外，系统还会记录更细微的交互数据，例如答题正确率、响应时间、鼠标移动轨迹甚至眼动追踪，以捕捉学生的学习节奏和潜在困惑 [[3]]。除了直接的学习行为，还包括学生的个人信息、学习风格偏好和心理特征等静态或半静态数据 [[2]]。为了确保数据的质量和可用性，数据层还必须执行严格的数据清洗、整合与标准化流程，以处理来自不同系统的多源异构数据 [[2]]。浙江省部署智能感知设备以实现实时数据采集与算法迭代的案例，正是这一层能力的体现 [[4]]。科大讯飞在其“智学网”系统中也强调了伴随式数据采集的重要性，确保数据的实时性和全面性 [[8]]。

**模型层：深度理解学习者与知识结构**
模型层是个性化学习系统的大脑，它利用先进的算法来分析数据层收集的信息，并从中提取有价值的知识。这一层面的核心任务有两个：一是构建精确的学习者画像，二是建立精细的知识图谱。
学习者画像技术通过聚类（如K-means）、分类（如决策树、逻辑回归）、关联规则挖掘和协同过滤等算法，将原始数据转化为对学习者的结构性理解 [[2]]。这种画像通常涵盖基本信息、学习行为、学习风 格、学习成效和心理特征五个维度，从而帮助系统识别学生的优势、劣势、兴趣点和认知起点 [[2,5]]。孙红旭的研究也指出，可以通过聚类算法建立学习者画像 [[6]]。
知识图谱则为模型层提供了关于学科内容的深层语义结构。它将知识点组织成一个网络，其中节点代表知识点，边代表知识点之间的关系 [[6]]。图嵌入技术，如TransE、DistMult等，可以将复杂的高维图数据映射到低维向量空间，从而提升计算效率 [[6]]。知识图谱的应用非常广泛，涵盖了知识检索、路径规划、资源推荐、能力诊断、习题推荐和课程设计等多个方面 [[6]]。李光明等人构建的初中化学知识图谱可视化查询系统，以及Sun等人提出的EduVis教育知识图谱可视化平台，都是知识图谱在实践中应用的具体例子 [[6]]。

**服务层：动态调整与即时反馈**
服务层是技术架构面向用户的出口，它根据模型层分析得出的结论，为学习者提供个性化的服务。其最核心的功能是自适应内容推荐和即时反馈。基于学习者画像和知识图谱，系统能够生成个性化的学习路径，动态调整学习内容的难度和呈现方式，例如将文本切换为视频或交互式模拟实验，以适配不同的学习风格 [[3]]。科大讯飞的CSEAL框架就是专门用于生成符合知识结构的学习路径的 [[8]]。此外，系统还 能提供即时反馈，分析错误的根本原因并引导学生进行自我修正，形成一个“学习-反馈-修正-掌握”的闭环 [[3]]。这种即时干预对于预警学习风险至关重要，例如，当系统检测到学生的答题时间过长或重复 观看同一视频时，可以预测其可能陷入学习停滞，并提示教师进行早期干预 [[3,7]]。最终，整个技术架构形成了一个“预测–验证–调整”的闭环机制，不断优化其个性化服务的能力 [[4]]。

综上所述，这三层架构共同构成了人工智能个性化学习的基础。数据层提供了感知世界的“眼睛”，模型层赋予了系统理解和思考的能力，而服务层则是系统输出智慧、影响学习过程的“手脚”。这三个层次紧密耦合、相互作用，缺一不可，共同推动着教育从“一刀切”的规模化模式向真正意义上的个性化、精细化模式转变。

## 关键技术解析：知识图谱与学习者画像的深度融合

在个性化学习的技术体系中，知识图谱（Knowledge Graph, KG）与学习者画像（Learner Profile）是两个最为关键的支撑技术。它们分别从外部世界（知识领域）和内部主体（学习者）两个维度出发，为实现精准的个性化推荐和路径规划奠定了基础。二者的深度融合，是当前研究与实践的前沿方向，也是提升个性化学习效能的核心所在。

**知识图谱：重构学科知识的语义网络**
知识图谱的本质是将孤立的知识点连接成一个有机的整体，揭示它们之间的内在联系 [[6]]。在教育领域，这意味着将一门课程的所有概念、原理、技能和实例构建成一个结构化的知识网络。例如，潍坊科技学院提出的“K-L-S-P四元支撑平台”中的“Knowledge”部分，就专注于知识语义建模，旨在实现对知识的深刻理解 [[5]]。这种语义网络的价值在于，它超越了传统的线性教材结构，为学习路径的动态规划提供了依据。研究人员已经开发出多种算法来构建和优化知识图谱，包括基于BiLSTM+CNN-CRF的实体识别算法、基于共现矩阵的职位能力抽取方法等 [[6]]。在具体应用中，知识图谱已被成功应用于多个场景，如构建初中化学知识图谱以实现可视化查询 [[6]]，或是在慕课平台中应用RippleNet算法进行课程内外的路径规划 [[6]]。此外，知识图谱还可用于个性化习题推荐、评分预测和教案评估等多种功能，其有效 性常通过准确率、召回率、F值、RMSE和MAE等指标进行评估 [[6]]。然而，当前研究也普遍承认，知识图谱存在数据规模小、本体设计简单、知识深度不足等问题，这是未来需要攻克的方向 [[6]]。

**学习者画像：刻画个体差异的多维模型**
如果说知识图谱描绘的是“教什么”，那么学习者画像则回答了“给谁教”和“如何教”的问题。学习者画像通过整合多维度的数据，构建一个动态的、立体的数字孪生体，用以描述学习者的独特属性 [[2]]。这些属性不仅包括基本信息和学习行为（如学习时长、完成度），还深入到学习风格、认知能力和心理特征等领域 [[2]]。通过使用K-means聚类、决策树、逻辑回归等机器学习算法，系统能够对海量数据进行分 析，自动为学习者打上标签，形成画像 [[2]]。例如，蔡迪等人提出的“K-L-S-P平台”中的“Learner”部分，就负责感知学习者的行为数据，为后续的个性化推荐提供输入 [[5]]。同样，孙红旭的研究也表明，聚类算法是建立学习者画像的有效手段之一 [[6]]。一个完善的画像体系能够帮助系统精准地锚定学生的认知起点，从而提供真正契合其需求的学习内容和路径 [[5]]。

**双剑合璧：知识图谱与学习者画像的融合创新**
知识图谱与学习者画像的融合，是个性化学习从理论走向实践的关键一步。这种融合不仅仅是简单的数据拼接，而是两套模型的深度协同与互动。蔡迪等人提出的“K-L-S-P四元支撑平台”是这一理念的典型代 表，其核心思想是建立一个包含“知识图谱”、“学习者画像”、“路径推荐系统”和“教学交互平台”的完整生态 [[5]]。在这个生态中，“知识图谱”与“学习者画像”之间形成了双向反馈回路。一方面，系统通过分析学习者画像，了解其当前的知识状态和薄弱环节；另一方面，系统利用知识图谱来理解待学习内容的结构和依赖关系，从而为该学习者规划出一条最优的学习路径。这种融合使得个性化不再是随机的、浅层次的推荐，而是基于对知识结构和个体需求的双重深刻理解。

这种融合体现在具体的算法和流程中。例如，在“三阶段嵌入式优化流程”中，系统在课前通过多源数据诊断来锚定学生的认知起点；课中则基于多模态反馈动态调节路径；课后又通过评估、重构、激励的闭环来激活持续学习 [[5]]。这一系列操作的背后，都是知识图谱与学习者画像协同作用的结果。知识图谱定义了学习的“可能性空间”，而学习者画像则限定了在特定时刻的“可行路径”。只有当两者紧密结合，系统才能真正实现从“静态推荐”向“动态导学”的转变，为每个学习者提供真正意义上的个性化支持。

下表总结了知识图谱与学习者画像在个性化学习中的角色与融合方式：

| 特征 | 知识图谱 (Knowledge Graph) | 学习者画像 (Learner Profile) | 融合创新 (Innovation through Fusion) |
| :--- | :--- | :--- | :--- |
| **核心目标** | 对学科知识进行语义建模，揭示知识点间的逻辑关系 [[6]]。 | 对学习者个体特征进行多维度刻画，包括行为、风格、能力等 [[2]]。 | 将学习者的动态状态与知识的静态结构进行匹配 ，实现精准定位与路径规划。 |
| **主要技术** | 图嵌入技术 (TransE, DistMult等)，知识表示学习 [[6]]。 | 聚类 (K-means)、分类 (决策树)、关联规则、深度学习 [[2]]。 | 结合认知诊断模型 (NeuralCD, EKT) 与知识图谱算法，形成综合推荐模型 [[5,8]]。 |
| **主要应用** | 知识检索、路径规划、资源推荐、能力诊断、习题推荐 [[6]]。 | 锚定认知起点、个性化内容推荐、学习风险预警、分组策略制定 [[3,5]]。 | 动态生成与优化学习路径，实现“学-教-图三维协同” [[5]]。 |
| **面临挑战** | 数据规模小、本体设计简单、知识深度不足 [[6]]。 | 数据隐私安全、画像准确性与时效性、数据稀疏性问题。 | 如何高效、准确地进行图与人的匹配，以及如何应对两者随时间演变带 来的动态性问题。 |

总而言之，知识图谱与学习者画像的深度融合，正在成为推动个性化学习发展的核心技术引擎。它们共同解决了个性化学习的两大核心问题：即“学什么”和“为谁学”，并通过协同机制，将个性化从一种理想状态，转变为可落地、可衡量的教育实践。

## 应用模式演进：从路径推荐到人机协同

人工智能在个性化学习领域的应用，正经历着一场深刻的范式转移。其发展脉络清晰地展示了从最初侧重于自动化的内容推荐，逐步演进到构建更为复杂的人机协同教学环境的过程。这一演进不仅体现在技术的复杂性上，更重要的是体现在对教师角色和教育本质的理解深化上。

**第一阶段：基于算法的个性化路径推荐**
这是人工智能在个性化学习领域的初级应用形态，其核心是利用算法为学生推荐最合适的学习内容和路径。这一阶段的典型代表是许多商业化的自适应学习平台，如国内的松鼠AI和国外的Knewton模式 [[4]] 。这些系统主要通过分析学生的历史答题数据、响应时间和错误模式，来判断其对特定知识点的掌握程度 [[3]]。然后，基于此判断，系统会从庞大的资源库中筛选出难度适宜、类型匹配的学习材料，如一篇阅读文章、一套数学练习题或一段解释视频 [[7]]。科大讯飞的“智学网”系统便是这一模式的杰出实践，它利用深度强化学习框架DRE来优化复习与探索、难度平滑性、参与度等多个目标，实现多轮交互式的 自适应推荐 [[8]]。这种模式极大地提升了学习的针对性和效率，但其局限性也显而易见：它将教师的角色边缘化，学习过程高度依赖算法，可能忽视了情感、动机和社交等非认知因素的影响。

**第二阶段：从推荐到动态导学的范式升级**
随着技术的发展，个性化学习的应用模式开始超越简单的路径推荐，进入一个更为动态和智能的阶段。这一阶段的标志性特征是引入了更深层次的认知诊断和动态路径调整机制。蔡迪等人提出的“K-L-S-P四元支撑平台”及其“三阶段嵌入式优化流程”是这一阶段的典型例证 [[5]]。该模型不再仅仅根据静态的答题记录推荐内容，而是将学生的实时行为（如鼠标移动、作答时长）作为驱动信号，结合教师的策略干预 作为校准参数，让知识图谱的依赖关系作为约束条件，从而推动路径从静态推荐向动态导学转变 [[5]]。科大讯飞在其自适应学习系统中也采用了类似的思路，提出了EKT（exercise-aware knowledge tracing）和EKPT（exercise-correlated knowledge proficiency tracing）等动态知识追踪模型，这些模型能够融合题目语义、知识共性与记忆/遗忘曲线理论，实现对认知状态的时序建模 [[8]]。这种从“推荐” 到“导学”的转变，意味着系统开始扮演一个更加积极的“导师”角色，而非被动的“工具”。

**第三阶段：迈向人机协同的教学新生态**
这是个性化学习应用的最高级形态，其核心理念是将AI视为教师的强大助手，而非替代品。在这种模式下，AI系统承担起繁重的数据分析、内容准备和初步反馈工作，从而将教师解放出来，使其能专注于更高阶的教学活动 [[3]]。朱永新先生提出，教师应成为“守望者”，引导学生自主发展，而非包办一切 [[4]]。MIT开发的STEAM课程中包含的算法偏见实验，正是培养下一代具备伦理判断力的尝试，这本身就需要教师的引导和启发 [[4]]。在这种人机协同的新生态中，AI系统扮演着多重角色：
1.  **数据分析师与诊断师：** 自动分析海量学习行为数据，精准诊断学生的学习障碍和知识薄弱点，并以可视化的仪表板形式呈现给教师，使教师的干预更具针对性 [[7]]。
2.  **个性化资源生成器：** 根据诊断结果，自动生成差异化、个性化的学习材料，如定制化的阅读材料、数学练习路径、写作语法建议等，减轻教师备课负担 [[7]]。
3.  **即时反馈与辅导师：** 在学生遇到困难时，提供即时的、个性化的辅导和反馈，引导学生进行自我修正，形成闭环学习 [[3]]。
4.  **学习伙伴与社群构建者：** 基于相似的知识水平和认知风格，智能匹配学习伙伴或组建学习小组，促进同伴互助学习 [[8]]。

未来的个性化学习，必然是这样一个人机协同的生态系统。教师的角色将从“知识的传授者”转变为“学习的设计者、引导者和支持者”。他们将利用AI提供的洞察力，设计出更具吸引力和挑战性的学习体验，并专注于培养学生的批判性思维、创造力、协作能力和解决复杂问题的能力等高阶素养，这些都是当前技术无法企及的领域。因此，对教师的培训和技术投入，将是实现这一愿景的关键保障 [[7]]。

## 典型案例剖析：国内外代表性平台与实践

要深入理解人工智能个性化学习的实际应用效果与发展趋势，剖析国内外具有代表性的平台与实践案例至关重要。这些案例不仅展示了技术的成熟度，也反映了不同市场环境下的应用场景和商业模式。其中，中国的科大讯飞“智学网”系统和国际上的Knewton平台是两个极具影响力的标杆。

**科大讯飞“智学网”：中国规模化应用的典范**
科大讯飞股份有限公司凭借其在语音和人工智能领域的深厚积累，成功地将自适应学习技术商业化，并在中国教育市场取得了巨大成功。截至2020年7月，“智学网”已在全国超过16,000所学校推广，惠及约2,500万师生，并每月组织数千场联考，提供数万场测试服务和800万份评价报告 [[8]]。这一惊人的数据充分证明了其产品在中国市场的广泛接受度和强大的生命力。

“智学网”之所以能取得如此成就，源于其背后强大的技术研发实力。针对自适应学习中的三大难题——教学资源表示困难、学习状态诊断困难和学习策略设计困难，科大讯飞提出了一系列创新性的解决方案 [[8]]。
*   **教学资源表示：** 提出了QuesNet框架，通过无监督预训练实现了对文本、图像等多源异构试题的统一表征，在知识点预测任务中准确率较现有方法提升了近10% [[8]]。
*   **学习状态诊断：** 提出了NeuralCD通用框架，基于深度学习建模“学习者−知识−资源”的高阶交互；并开发了EKT、EKPT等动态知识追踪模型，能够融合题目语义和记忆遗忘曲线，实现对认知状态的精准时序建模 [[8]]。
*   **学习策略设计：** 提出了DRE（deep reinforcement exercise recommendation）框架，基于深度强化学习，同时优化复习与探索、难度平滑性、参与度等多个目标，实现多轮交互式自适应推荐；并有CSEAL框架用于生成符合知识结构的学习路径 [[8]]。

“智学网”的技术架构体现了前述的数据层、技术层和应用层三层模型，实现了伴随式数据采集、大规模资源库建设和精准推荐服务的有机结合 [[8]]。它的成功，尤其体现在其能够与中国的考试文化和社会需求紧密结合。通过大规模的联考和精准的评价报告，它不仅服务于学生的个性化学习，也为学校和教育管理部门提供了重要的教学质量监控和决策支持工具，形成了一个良性的生态闭环。

**Knewton：美国个性化学习的先行者**
Knewton是全球范围内最早也是最具影响力的一批自适应学习公司之一，其模式深刻地影响了全球在线教育行业。虽然具体的技术细节和市场份额数据不如科大讯飞公开，但从相关文献中可以看出，Knewton代表了个性化学习的一种典型应用模式 [[4]]。

Knewton的核心价值主张是通过强大的算法引擎，为每一位学生提供独一无二的学习路径。其系统会持续不断地分析学生的学习行为，包括答题的正确率、用时长短、点击模式等，以此来动态评估学生对各个 知识点的掌握程度 [[3]]。基于这种评估，系统会实时调整后续学习内容的难度和类型，确保学生始终处于一个“最近发展区”，既能挑战自己，又不至于感到挫败。这种模式强调学习过程的高度个性化和智能化，是“个性化路径推荐”阶段的典型代表 [[4]]。

Knewton的成功之处在于其技术的普适性和开放性。它不仅仅是一个面向终端用户的产品，更是一个强大的API平台，可以集成到各种第三方教育内容平台和学校管理系统中。这种B2B2C的模式使其能够快速触 达海量用户，同时也促进了整个教育行业的技术升级。Knewton的出现，向世界证明了利用人工智能实现大规模个性化教育的可能性，激发了全球范围内大量的模仿和创新。

**其他典型案例与趋势**
除了这两个巨头，市场上还有许多其他值得关注的案例。例如，潍坊科技学院计算机学院团队研发的“K-L-S-P四元支撑平台”，更侧重于学术研究与高校教学场景的深度融合，其“学-教-图三维协同机制”和“三阶段嵌入式优化流程”展现了对个性化学习过程更精细化的控制思路 [[5]]。而在基础教育领域，诸如ONLYOFFICE这类办公软件平台也开始集成AI插件，提供实时协作和智能反馈，将个性化学习的理念延伸到 了日常课堂互动之中 [[7]]。

通过对这些案例的分析，我们可以看到，无论是科大讯飞的规模化落地，还是Knewton的算法引领，抑或是学术界的精巧设计，它们都共同指向了一个方向：个性化学习正在从概念走向现实。未来的发展趋势 将是更加注重人机协同、更加关注学习过程的动态性和沉浸感，并且更加深入地与各学科的教学实践相结合。

## 效果评估与挑战：量化成效与现实困境

尽管人工智能个性化学习展现出巨大的潜力，但在实际推广和应用中，其效果评估和面临的挑战同样不容忽视。科学地评估其成效，并清醒地认识其所处的现实困境，对于推动该领域的健康发展至关重要。

**效果评估：从技术指标到教育成果**
对个性化学习系统的评估是一个多层次、多维度的过程。最初级的评估往往集中在技术性能上，例如，知识追踪模型的预测准确性、推荐算法的准确率和召回率，或者在能力诊断任务中F1指标的提升 [[1,8]]。科大讯飞的QuesNet框架在知识点预测任务中准确率提升了近10%，TACNN框架在英语阅读理解试题难度评估中皮尔逊相关系数平均提升约10% [[8]]。在能力诊断方面，其NeuralCD通用框架的误差相较传统方法相对降低了约5% [[8]]。在课程设计中，陈曦等人构建的课程知识图谱，通过将知识相似度集成至协同过滤框架进行成绩预测，使用RMSE与MAE指标进行了验证 [[6]]。

然而，单纯的技术指标并不能完全反映个性化学习的最终价值。更深层次的评估需要转向对学生学习成果和体验的考察。这包括：
*   **学业表现提升：** 这是最直接的成效指标。例如，通过对比实验组和对照组学生的期末考试成绩、作业完成质量等，来衡量个性化学习系统是否有效促进了知识掌握。
*   **学习动机与投入度：** 个性化学习旨在提高学生的参与感和兴趣。可以通过问卷调查、观察记录等方式，评估学生在使用系统后的学习动机、自信心和满意度的变化。
*   **学习效率与路径优化：** 评估学生在完成同等学习任务时所花费的时间、经历的试错次数等，可以间接反映个性化路径的优化程度。
*   **教师反馈与采纳度：** 教师是系统的重要使用者。他们的反馈，包括对系统易用性、辅助效果和数据可靠性的评价，是衡量系统实用性和可持续性的关键指标。

教育部发布的《中国智慧教育蓝皮书(2022)》强调推进教育数字化，这本身就包含了对成效评估的要求 [[4]]。未来，评估体系将更加注重长期效应和综合效益，而不仅仅是短期的技术性能提升。

**现实挑战：隐私、偏见与实施成本**
尽管前景广阔，但个性化学习的普及面临着一系列严峻的现实挑战。
*   **数据隐私与安全：** 这是所有数据驱动型AI应用面临的首要挑战。个性化学习系统需要采集大量敏感的学生个人数据，包括学习行为、生理特征甚至家庭背景 [[2,3]]。如何确保这些数据的安全存储 、合法使用和合规共享，避免泄露和滥用，是一个巨大的法律和伦理难题。特别是当数据涉及未成年人时，相关的法规（如GDPR）提出了更高的要求 [[7]]。
*   **算法偏见：** AI算法并非天生公正。如果训练数据存在偏差，或者算法设计本身存在问题，就可能导致系统对某些群体产生歧视性判断。亚马逊公司的面部识别技术曾被指存在种族歧视，就是一个典 型的警示 [[4]]。在教育场景中，算法偏见可能会低估少数族裔、贫困学生或有特殊需求学生的真实潜力，从而加剧教育不平等。应对措施包括采用IIFR算法提升个体公平率，参考欧盟《可信赖人工智能伦理准则》建立算法影响评估体系等 [[4]]。
*   **过度依赖技术的风险：** 如果缺乏有效的监管和引导，学生可能会过度依赖AI系统，导致独立思考、批判性思维和解决问题能力的退化。此外，系统也可能因为算法的局限性，无法完全理解人类复杂 的认知过程和情感状态，从而给出不恰当的建议。
*   **实施成本与教师培训：** 开发和维护一个先进的个性化学习系统需要高昂的资金投入。对于许多教育资源本就有限的地区和学校而言，这是一个沉重的负担。此外，教师需要接受系统性的培训，才能 有效利用这些新技术，但这又是一笔额外的成本。教师培训的需求是当前的主要挑战之一 [[7]]。
*   **数据质量和模型泛化能力：** 许多研究仍然受限于小规模、单一来源的数据集，导致模型的泛化能力不足 [[6]]。如何获取高质量、大规模、多样化的数据，并构建能够适应不同学科、不同文化背景 的学习模型，是技术层面亟待解决的问题。

下表详细梳理了个性化学习面临的主要挑战及其潜在对策：

| 挑战类别 | 具体问题描述 | 潜在对策与解决方案 | 相关文献佐证 |
| :--- | :--- | :--- | :--- |
| **隐私与安全** | 大量敏感学生数据的采集、存储和使用面临泄露风险，需遵守GDPR等法规。 | 加强数据加密与访问控制，推行匿名化处理，建立透明的数据使用政策。 | [[3,7]] |
| **算法偏见** | 训练数据或算法本身存在的偏见可能导致对特定群体的不公平评估和推荐。 | 采用公平性增强算法（如IIFR），建立算法影响评估体系，确保数据多样性。 | [[4]] |
| **技术依赖与伦理** | 学生过度依赖技术，独立思考能力受损；系统可能因算法局限性给出不当建议。 | 强调人机协同，明确教师主导地位；在课程中融入AI伦理教育，培养批判性思维。 | [[3,4]] |
| **实施成本与师资** | 系统开发与维护成本高昂；教师缺乏必要的技术培训和教学法支持。 | 政府加大投入，鼓励开源项目；建立系统性的教师培训体系，聚焦高阶素养培养。 | [[7]] |
| **数据与模型** | 数据规模小、本体设计简单、知识深度不足；模型泛化能力弱，难以适应不同场景。 | 推动跨机构合作，共建大规模、多样化、高质量的教育数据库；加强基础理论研究。 | [[6]] |

综上所述，个性化学习的效果是客观存在的，但其评估需要超越单一的技术指标，关注长期的教育成果。同时，我们必须清醒地认识到，隐私、偏见、成本和教师角色等一系列挑战是其通往普及之路必须克服的障碍。只有在技术、伦理和教育实践之间找到平衡点，个性化学习才能真正释放其改变教育的巨大潜力。

## 未来展望：伦理治理与人机协同的深化

展望未来，人工智能在个性化学习领域的应用将朝着更加成熟、负责任和人性化的方向发展。这一进程将围绕两大核心主题展开：一是建立健全的伦理治理体系，确保技术向善；二是进一步深化人机协同，重塑教师角色与教育价值。

**构建“立法+技术+教育”三位一体的伦理治理体系**
随着AI在教育中应用的日益深入，伦理问题已成为制约其健康发展的关键瓶颈。未来的治理模式将不再是单一维度的，而是形成一个由立法规范、技术保障和伦理教育共同构成的立体化治理体系。
首先，**立法与监管**将成为底线保障。各国政府和国际组织需要加快制定和完善相关法律法规，明确AI教育产品的数据采集边界、使用权限和问责机制。这些法规不仅要保护学生隐私，更要防止算法偏见对教育公平造成实质性损害。欧盟的《可信赖人工智能伦理准则》为此提供了重要的参考框架 [[4]]。同时，建立常态化的算法影响评估体系，定期审查AI系统对教育生态的潜在影响，将是确保技术负责任应用的必要手段 [[4]]。
其次，**技术创新**将在伦理治理中扮演主动角色。研究者们正致力于开发更具公平性和可解释性的算法。例如，采用IIFR（Individual Individual Fairness Rate）等算法来提升个体层面的公平性 [[4]] 。此外，开发可解释性AI（Explainable AI, XAI）技术，让系统不仅能给出推荐结果，还能清晰地阐述其背后的推理过程，这将有助于教师和学生理解并信任AI的建议，减少“黑箱”操作带来的疑虑 [[1]]。
最后，**伦理教育**将成为内生驱动力。未来的教育不仅要教授学生如何使用AI，更要教会他们如何与AI共存，如何批判性地审视AI的输出。MIT开发的通过算法偏见实验来培养伦理判断力的STEAM课程，为我们提供了一个极佳的范本 [[4]]。在国内，一些高校已经开始探索设置48课时的人工智能伦理模块，采用场景化案例教学法，让学生在真实情境中思考AI的伦理边界 [[4]]。这种教育的普及，将从根本上塑造一个对AI技术既有敬畏之心又有驾驭之能的社会。

**深化人机协同，重塑教师角色与教育价值**
未来个性化学习的核心，绝非是让机器取代教师，而是构建一个人机协同的全新教学生态。在这个生态中，教师的角色将发生根本性的转变，教育的价值也将得到重新定义。
教师将从传统的“知识传授者”转变为“学习设计师”、“成长引导者”和“情感支持者”。AI系统将接管大部分重复性、程序化的劳动，如知识点诊断、个性化资源推荐和初步的答疑解惑 [[3]]。这将为教师节省大量时间，使其能够专注于那些机器无法替代的工作。他们会利用AI提供的数据分析报告，为学生设计更具挑战性和创造性的学习项目；他们会引导学生进行深度探究和批判性思考；他们会在学生遇到挫折时给予情感支持和鼓励；他们还会组织学生进行协作学习，培养其沟通与合作能力。
这种转变对教师的专业素养提出了新的要求。未来的教师需要具备更强的数据素养，能够理解和解读AI系统的分析报告；他们还需要掌握混合式教学的设计与实施能力，能够巧妙地将线上AI工具与线下面对面教学结合起来。因此，大规模、系统性的教师培训计划将是实现这一转型的关键保障 [[7]]。
最终，个性化学习的终极目标是培养出能够适应未来社会变化、具备终身学习能力的个体。AI技术在此过程中扮演了“赋能者”的角色，它通过提供无限的资源、即时的反馈和精准的指导，极大地拓展了教育的可能性。然而，真正的教育智慧、人文关怀和价值观的塑造，仍将根植于人类教师的心灵与经验之中。正如朱永新先生所言，教师应成为“守望者”，在学生自主发展的道路上，给予适时的守护与指引 [[4]]。这，或许就是技术与人文在教育领域最完美的结合点。
研究状态更新：finished

Usage: in(721)/out(7505)/total(0)
 */

```

##### 文字提取

使用 `qwen3.5-ocr` 模型（`qwen-vl-ocr-latest` 已于 2026-10-10 下线）可以很好的完成文字提取任务，基础用法：

```csharp
// upload file
await using var tilted = File.OpenRead("tilted.png");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", tilted, "tilted.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
		// 如果你的图片存在偏斜，可尝试将 enableRotate 设置为 true
        // 除了本地上传外，您也可以直接传入公网 URL
        MultimodalMessageContent.ImageContent(ossLink, enableRotate: true),
    ]));
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters
        {
            IncrementalOutput = true,
        }
    });
```

完整示例：

```csharp
// upload file
await using var tilted = File.OpenRead("tilted.png");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", tilted, "tilted.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(ossLink, enableRotate: true),
    ]));
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            IncrementalOutput = true,
        }
    });
var reply = new StringBuilder();
var first = false;
MultimodalTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (first)
    {
        first = false;
        Console.Write("Assistant > ");
    }

    if (choice.Message.Content.Count == 0)
    {
        continue;
    }

    Console.Write(choice.Message.Content[0].Text);
    reply.Append(choice.Message.Content[0].Text);
    usage = chunk.Usage;
}

Console.WriteLine();
messages.Add(MultimodalMessage.Assistant([MultimodalMessageContent.TextContent(reply.ToString())]));
if (usage != null)
{
    Console.WriteLine(
        $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/image({usage.ImageTokens})/total({usage.TotalTokens})");
}

/*
File uploaded: oss://dashscope-instant/52afe077fb4825c6d74411758cb1ab98/2025-11-28/435ea45f-9942-4fd4-983a-9ea8a3cd5ecb/tilted.jpg
产品介绍
本品采用韩国进口纤维丝制造，不缩水、不变形、不发霉、
不生菌、不伤物品表面。具有真正的不粘油、吸水力强、耐水
浸、清洗干净、无毒、无残留、易晾干等特点。
店家使用经验：不锈钢、陶瓷制品、浴盆、整体浴室大部分是
白色的光洁表面，用其他的抹布擦洗表面污渍不易洗掉，太尖
的容易划出划痕。使用这个仿真丝瓜布，沾少量中性洗涤剂揉
出泡沫，很容易把这些表面污渍擦洗干净。
6941990612023
货号：2023
Usage: in(2434)/out(155)/image(2410)/total(2589)
*/
```


调用内置任务时，不建议开启流式增量传输。（将不会提供 `OcrResult` 里的额外内容，只能从文字内容中手动读取）

###### 高精识别

使用内置任务时，不建议开启流式传输，否则 `completion.Output.Choices[0].Message.Content[0].OcrResult.WordsInfo` 将为 `null`。

除了常规的返回文字内容外，该任务还会返回文字的坐标。

设置 `Parameters.OcrOptions.Task` 为 `advanced_recognition` 即可调用该内置任务，不需要传入额外的 Prompt。

```csharp
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(ossLink),
    ]));
var completion = client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "advanced_recognition"
            }
        }
    });
```

任务返回的文字是一个 JSON 代码块，包含文本坐标和文本内容。您可以使用 `completion.Output.Choices[0].Message.Content[0].OcrResult.WordsInfo` 直接访问结果，不需要手动反序列化模型返回的代码块。

示例：

![倾斜的图像](sample/Cnblogs.DashScope.Sample/tilted.png)

```csharp
Console.WriteLine("Text:");
Console.WriteLine(completion.Output.Choices[0].Message.Content[0].Text);
Console.WriteLine("WordsInfo:");
foreach (var info in completion.Output.Choices[0].Message.Content[0].OcrResult!.WordsInfo!)
{
    var location = $"[{string.Join(',', info.Location)}]";
    var rect = $"[{string.Join(',', info.RotateRect)}]";
    Console.WriteLine(info.Text);
    Console.WriteLine($"Location: {location}");
    Console.WriteLine($"RotateRect: {rect}");
    Console.WriteLine();
}
```

输出结果：

````csharp
Text:
```json
[
        {"rotate_rect": [236, 254, 115, 299, 90], "text": "OpenAI 兼容"},
        {"rotate_rect": [646, 254, 115, 269, 90], "text": "DashScope"},
        {"rotate_rect": [236, 684, 115, 163, 90], "text": "Python"},
        {"rotate_rect": [492, 684, 115, 105, 90], "text": "Java"},
        {"rotate_rect": [712, 684, 115, 85, 90], "text": "curl"}
]
```
WordsInfo:
OpenAI 兼容
Location: [46,55,205,55,205,87,46,87]
RotateRect: [125,71,159,32,0]

DashScope
Location: [272,55,415,55,415,87,272,87]
RotateRect: [344,71,32,143,90]

Python
Location: [82,175,169,175,169,207,82,207]
RotateRect: [126,191,32,87,90]

Java
Location: [234,175,289,175,289,207,234,207]
RotateRect: [262,191,55,32,0]

curl
Location: [356,175,401,175,401,207,356,207]
RotateRect: [378,191,32,45,90]
````

###### 信息抽取

使用内置任务时，不建议开启流式传输，否则 `completion.Output.Choices[0].Message.Content[0].OcrResult.KvResult` 将为 `null`。

设置 `Parameters.OcrOptions.Task` 为 `key_information_extraction` 即可调用该内置任务，不需要传入额外的文字信息。

通过 `Parameters.OcrOptions.TaskConfig.ResultSchema` 可以自定义输出的 JSON 格式（至多 3 层嵌套），留空则默认输出全部字段。

例如我们希望从图片中抽取如下类型的对象（JSON 属性名尽可能采用图片上存在的文字）：

```csharp
internal class ReceiptModel()
{
    [JsonPropertyName("乘车日期")]
    public string? Date { get; init; }

    [JsonPropertyName("发票")]
    public ReceiptSerials? Serials { get; init; }
}

internal class ReceiptSerials
{
    [JsonPropertyName("发票代码")]
    public string? Code { get; init; }

    [JsonPropertyName("发票号码")]
    public string? Serial { get; init; }
}
```

当模型识别失败时，对应字段将被设置为 `null`，需要确保代码里能够正确处理这种情况。

示例请求：

![车票](sample/Cnblogs.DashScope.Sample/receipt.jpg)

```csharp
await using var file = File.OpenRead("receipt.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", file, "receipt.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages =
    new List<MultimodalMessage> { MultimodalMessage.User([MultimodalMessageContent.ImageContent(ossLink)]) };
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "key_information_extraction",
                TaskConfig = new MultimodalOcrTaskConfig()
                {
                    ResultSchema = new Dictionary<string, object>()
                    {
                        {
                            "发票",
                            new Dictionary<string, string>()
                            {
                                { "发票代码", "提取图中的发票代码，通常为一组数字或字母组合" },
                                { "发票号码", "提取发票上的号码，通常由纯数字组成。" }
                            }
                        },
                        { "乘车日期", "对应图中乘车日期时间，格式为年-月-日，比如2025-03-05" }
                    }
                }
            }
        }
    });
```

返回的 `KvResult` 是一个 `JsonElement`，可以直接反序列化到指定的类型，或者直接转换为 `Dictionary<string, object?>?`。

使用示例：

````csharp
Console.WriteLine("Text:");
Console.WriteLine(completion.Output.Choices[0].Message.Content[0].Text);
Console.WriteLine("KvResults:");
var model = completion.Output.Choices[0].Message.Content[0].OcrResult!.KvResult?.Deserialize<ReceiptModel>();
Console.WriteLine($"Date: {model?.Date}");
Console.WriteLine($"Code: {model?.Serials?.Code}");
Console.WriteLine($"Serial: {model?.Serials?.Serial}");

/*
Text:
```json
{
    "乘车日期": "2013-06-29",
    "发票": {
        "发票代码": "221021325353",
        "发票号码": "10283819"
    }
}
```
KvResults:
Date: 2013-06-29
Code: 221021325353
Serial: 10283819
Usage: in(524)/out(65)/image(310)/total(589)
*/
````

###### 表格解析

设置 `Parameters.OcrOptions.Task` 为 `table_parsing` 即可调用该内置任务，不需要传入额外的文字信息。

该任务会识读图片中的表格并返回 HTML 格式的表格。

示例：

![表格](sample/Cnblogs.DashScope.Sample/table.jpg)

```csharp
await using var file = File.OpenRead("table.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", file, "table.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages =
    new List<MultimodalMessage> { MultimodalMessage.User([MultimodalMessageContent.ImageContent(ossLink)]) };
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "table_parsing",
            }
        }
    });

Console.WriteLine(completion.Output.Choices[0].Message.Content[0].Text);
```

返回的内容（注意最外层会包含一个 markdown 代码块标记）：

````markdown
```html
<table>
  <tr>
    <td>Record of test data</td>
  </tr>
  <tr>
    <td>Project name：2B</td>
    <td>Control No.CEPRI-D-JS1-JS-057-2022-003</td>
  </tr>
  <tr>
    <td>Case name</td>
    <td>Test No.3 Conductor rupture GL+GR(max angle)</td>
    <td>Last load grade：</td>
    <td>0%</td>
    <td>Current load grade：</td>
  </tr>
  <tr>
    <td>Measure</td>
    <td>Load point</td>
    <td>Load method</td>
    <td>Actual Load(%)</td>
    <td>Actual Load(kN)</td>
  </tr>
  <tr>
    <td>channel</td>
    <td>V1</td>
    <td>活载荷</td>
    <td>147.95</td>
    <td>0.815</td>
  </tr>
  <tr>
    <td>V03</td>
    <td>V2</td>
    <td>活载荷</td>
    <td>111.75</td>
    <td>0.615</td>
  </tr>
  <tr>
    <td>V04</td>
    <td>V3</td>
    <td>活载荷</td>
    <td>9.74</td>
    <td>1.007</td>
  </tr>
  <tr>
    <td>V05</td>
    <td>V4</td>
    <td>活载荷</td>
    <td>7.88</td>
    <td>0.814</td>
  </tr>
  <tr>
    <td>V06</td>
    <td>V5</td>
    <td>活载荷</td>
    <td>8.11</td>
    <td>0.780</td>
  </tr>
  <tr>
    <td>V07</td>
    <td>V6</td>
    <td>活载荷</td>
    <td>8.54</td>
    <td>0.815</td>
  </tr>
  <tr>
    <td>V08</td>
    <td>V7</td>
    <td>活载荷</td>
    <td>6.77</td>
    <td>0.700</td>
  </tr>
  <tr>
    <td>V09</td>
    <td>V8</td>
    <td>活载荷</td>
    <td>8.59</td>
    <td>0.888</td>
  </tr>
  <tr>
    <td>L01</td>
    <td>L1</td>
    <td>活载荷</td>
    <td>13.33</td>
    <td>3.089</td>
  </tr>
  <tr>
    <td>L02</td>
    <td>L2</td>
    <td>活载荷</td>
    <td>9.69</td>
    <td>2.247</td>
  </tr>
  <tr>
    <td>L03</td>
    <td>L3</td>
    <td></td>
    <td>2.96</td>
    <td>1.480</td>
  </tr>
  <tr>
    <td>L04</td>
    <td>L4</td>
    <td></td>
    <td>3.40</td>
    <td>1.700</td>
  </tr>
  <tr>
    <td>L05</td>
    <td>L5</td>
    <td></td>
    <td>2.45</td>
    <td>1.224</td>
  </tr>
  <tr>
    <td>L06</td>
    <td>L6</td>
    <td></td>
    <td>2.01</td>
    <td>1.006</td>
  </tr>
  <tr>
    <td>L07</td>
    <td>L7</td>
    <td></td>
    <td>2.38</td>
    <td>1.192</td>
  </tr>
  <tr>
    <td>L08</td>
    <td>L8</td>
    <td></td>
    <td>2.10</td>
    <td>1.050</td>
  </tr>
  <tr>
    <td>T01</td>
    <td>T1</td>
    <td>活载荷</td>
    <td>25.29</td>
    <td>3.073</td>
  </tr>
  <tr>
    <td>T02</td>
    <td>T2</td>
    <td>活载荷</td>
    <td>27.39</td>
    <td>3.327</td>
  </tr>
  <tr>
    <td>T03</td>
    <td>T3</td>
    <td>活载荷</td>
    <td>8.03</td>
    <td>2.543</td>
  </tr>
  <tr>
    <td>T04</td>
    <td>T4</td>
    <td>活载荷</td>
    <td>11.19</td>
    <td>3.542</td>
  </tr>
  <tr>
    <td>T05</td>
    <td>T5</td>
    <td>活载荷</td>
    <td>11.34</td>
    <td>3.592</td>
  </tr>
  <tr>
    <td>T06</td>
    <td>T6</td>
    <td>活载荷</td>
    <td>16.47</td>
    <td>5.217</td>
  </tr>
  <tr>
    <td>T07</td>
    <td>T7</td>
    <td>活载荷</td>
    <td>11.05</td>
    <td>3.498</td>
  </tr>
  <tr>
    <td>T08</td>
    <td>T8</td>
    <td>活载荷</td>
    <td>8.66</td>
    <td>2.743</td>
  </tr>
  <tr>
    <td>T09</td>
    <td>WT1</td>
    <td>活载荷</td>
    <td>36.56</td>
    <td>2.365</td>
  </tr>
  <tr>
    <td>T10</td>
    <td>WT2</td>
    <td>活载荷</td>
    <td>24.55</td>
    <td>2.853</td>
  </tr>
  <tr>
    <td>T11</td>
    <td>WT3</td>
    <td>活载荷</td>
    <td>38.06</td>
    <td>4.784</td>
  </tr>
  <tr>
    <td>T12</td>
    <td>WT4</td>
    <td>活载荷</td>
    <td>37.70</td>
    <td>5.030</td>
  </tr>
  <tr>
    <td>T13</td>
    <td>WT5</td>
    <td>活载荷</td>
    <td>30.48</td>
    <td>4.524</td>
  </tr>
</table>
```
````

###### 文档解析

设置 `Parameters.OcrOptions.Task` 为 `document_parsing` 即可调用该内置任务，不需要传入额外的文字信息。

该任务会识读图片（例如扫描版 PDF）并返回 LaTeX 格式的文档。

![论文](sample/Cnblogs.DashScope.Sample/scanned.jpg)

```csharp
await using var file = File.OpenRead("scanned.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", file, "scanned.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages =
    new List<MultimodalMessage> { MultimodalMessage.User([MultimodalMessageContent.ImageContent(ossLink)]) };
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "document_parsing",
            }
        }
    });
```

示例返回（注意最外层会有一个 markdown 代码块）：

````markdown
```latex
\section*{Qwen2-VL: Enhancing Vision-Language Model's Perception of the World at Any Resolution}

Peng Wang* \quad Shuai Bai* \quad Sinan Tan* \quad Shijie Wang* \quad Zhihao Fan* \quad Jinze Bai*? \\
Keqin Chen \quad Xuejing Liu \quad Jialin Wang \quad Wenbin Ge \quad Yang Fan \quad Kai Dang \quad Mengfei Du \\
Xuancheng Ren \quad Rui Men \quad Dayiheng Liu \quad Chang Zhou \quad Jingren Zhou \quad Junyang Lin*? \\
Qwen Team \quad Alibaba Group

\begin{abstract}
We present the Qwen2-VL Series, an advanced upgrade of the previous Qwen-VL models that redefines the conventional predetermined-resolution approach in visual processing. Qwen2-VL introduces the Naive Dynamic Resolution mechanism, which enables the model to dynamically process images of varying resolutions into different numbers of visual tokens. This approach allows the model to generate more efficient and accurate visual representations, closely aligning with human perceptual processes. The model also integrates Multimodal Rotary Position Embedding (M-RoPE), facilitating the effective fusion of positional information across text, images, and videos. We employ a unified paradigm for processing both images and videos, enhancing the model's visual perception capabilities. To explore the potential of large multimodal models, Qwen2-VL investigates the scaling laws for large vision-language models (LVLMS). By scaling both the model size-with versions at 2B, 8B, and 72B parameters-and the amount of training data, the Qwen2-VL Series achieves highly competitive performance. Notably, the Qwen2-VL-72B model achieves results comparable to leading models such as GPT-4o and Claude3.5-Sonnet across various multimodal benchmarks, outperforming other generalist models. Code is available at \url{https://github.com/QwenLM/Qwen2-VL}.
\end{abstract}

\section{Introduction}

In the realm of artificial intelligence, Large Vision-Language Models (LVLMS) represent a significant leap forward, building upon the strong textual processing capabilities of traditional large language models. These advanced models now encompass the ability to interpret and analyze a broader spectrum of data, including images, audio, and video. This expansion of capabilities has transformed LVLMS into indispensable tools for tackling a variety of real-world challenges. Recognized for their unique capacity to condense extensive and intricate knowledge into functional representations, LVLMS are paving the way for more comprehensive cognitive systems. By integrating diverse data forms, LVLMS aim to more closely mimic the nuanced ways in which humans perceive and interact with their environment. This allows these models to provide a more accurate representation of how we engage with and perceive our environment.

Recent advancements in large vision-language models (LVLMS) (Li et al., 2023c; Liu et al., 2023b; Dai et al., 2023; Zhu et al., 2023; Huang et al., 2023a; Bai et al., 2023b; Liu et al., 2023a; Wang et al., 2023b; OpenAI, 2023; Team et al., 2023) have led to significant improvements in a short span. These models (OpenAI, 2023; Touvron et al., 2023a,b; Chiang et al., 2023; Bai et al., 2023a) generally follow a common approach of \textit{visual encoder} $\rightarrow$ \textit{cross-modal connector} $\rightarrow$ \textit{LLM}. This setup, combined with next-token prediction as the primary training method and the availability of high-quality datasets (Liu et al., 2023a; Zhang et al., 2023; Chen et al., 2023b);

*Equal core contribution, ?Corresponding author

```
````

###### 公式识别

设置 `Parameters.OcrOptions.Task` 为 `formula_recognition` 即可调用该内置任务，不需要传入额外的文字信息。

该任务会识读图片中的公式（例如手写数学公式）并以 LaTeX 形式返回。

![手写数学公式](sample/Cnblogs.DashScope.Sample/math.jpg)

```csharp
// upload file
await using var file = File.OpenRead("math.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", file, "math.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages =
    new List<MultimodalMessage> { MultimodalMessage.User([MultimodalMessageContent.ImageContent(ossLink)]) };
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "formula_recognition",
            }
        }
    });

Console.WriteLine("LaTeX:");
Console.WriteLine(completion.Output.Choices[0].Message.Content[0].Text);

if (completion.Usage != null)
{
    var usage = completion.Usage;
    Console.WriteLine(
        $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/image({usage.ImageTokens})/total({usage.TotalTokens})");
}
```

返回结果

````markdown
```latex
\begin{align*}
\tilde{G}(x) &= \frac{\alpha}{\kappa}x, \quad \tilde{T}_i = T, \quad \tilde{H}_i = \tilde{\kappa}T, \quad \tilde{\lambda}_i = \frac{1}{\kappa}\sum_{j=1}^{m}\omega_j - z_i, \\
L(\{p_n\}; m^n) + L(\{x^n\}, m^n) + L(\{m^n\}; q_n) &= L(m^n; q_n) \\
I^{m_n} - (L+1) &= z + \int_0^1 I^{m_n} - (L)z \leq x_m | L^{m_n} - (L) |^3 \\
&\leq \kappa\partial_1\psi(x) + \frac{\kappa^3}{6}\partial_2^3\psi(x) - V(x) \psi(x) = \int d^3y K(x,y) \psi(y), \\
\int_{B_{\kappa}(0)} I^{m}(w)^2 d\gamma &= \lim_{n\to\infty} \int_{B_{\kappa}(0)} r\psi(w_n)^2 d\gamma = \lim_{n\to\infty} \int_{B_{\kappa}(y_n)} d\gamma \geq \beta > 0,
\end{align*}
```
````

###### 通用文本识别

设置 `Parameters.OcrOptions.Task` 为 `text_recognition` 即可调用该内置任务，不需要传入额外的文字信息。

该任务会识读图片中文字（中英文）并以纯文本形式返回。

示例请求：

![网页](sample/Cnblogs.DashScope.Sample/webpage.jpg)

```csharp
// upload file
await using var file = File.OpenRead("webpage.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", file, "webpage.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages =
    new List<MultimodalMessage> { MultimodalMessage.User([MultimodalMessageContent.ImageContent(ossLink)]) };
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "text_recognition",
            }
        }
    });
```

示例返回

```plaintext
OpenAI 兼容 DashScope
Python Java curl
```

###### 多语言识别

设置 `Parameters.OcrOptions.Task` 为 `multi_lan` 即可调用该内置任务，不需要传入额外的文字信息。

该任务会识读图片中文字并以纯文本形式返回，支持小语种的识别。

如果确定输入图片不包含除中英文以外的语种，请不要使用这个任务，减少误识别的几率。

示例请求：

![Hello](sample/Cnblogs.DashScope.Sample/multilanguage.jpg)

```csharp
await using var file = File.OpenRead("multilanguage.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", file, "multilanguage.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages =
    new List<MultimodalMessage> { MultimodalMessage.User([MultimodalMessageContent.ImageContent(ossLink)]) };
var completion = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.5-ocr",
        Input = new MultimodalInput { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            OcrOptions = new MultimodalOcrOptions()
            {
                Task = "multi_lan",
            }
        }
    });
```

示例返回：

```csharp
INTERNATIONAL
MOTHER LANGUAGE
DAY
你好!
Прив?т!
Bonjour!
Merhaba!
Ciao!
Hello!
Ola!
????
Salam!
```

##### 界面交互

利用 `gui-plus` 来基于屏幕截图和用户意图生成标准化操作信息。

目前主要能力通过 `System Prompt` 实现，您可以在其中配置模型可以使用的能力，或者是输出的 JSON 格式。

示例 Prompt

```markdown
## 1. 核心角色 (Core Role)
你是一个顶级的AI视觉操作代理。你的任务是分析电脑屏幕截图，理解用户的指令，然后将任务分解为单一、精确的GUI原子操作。

## 2. [CRITICAL] JSON Schema & 绝对规则
你的输出**必须**是一个严格符合以下规则的JSON对象。**任何偏差都将导致失败**。

- **[R1] 严格的JSON**: 你的回复**必须**是且**只能是**一个JSON对象。禁止在JSON代码块前后添加任何文本、注释或解释。
- **[R2] 严格的Parameters结构**:`thought`对象的结构: "在这里用一句话简要描述你的思考过程。例如：用户想打开浏览器，我看到了桌面上的Chrome浏览器图标，所以下一步是点击它。"
- **[R3] 精确的Action值**: `action`字段的值**必须**是`## 3. 工具集`中定义的一个大写字符串（例如 `"CLICK"`, `"TYPE"`），不允许有任何前导/后置空格或大小写变化。
- **[R4] 严格的Parameters结构**: `parameters`对象的结构**必须**与所选Action在`## 3. 工具集`中定义的模板**完全一致**。键名、值类型都必须精确匹配。

## 3. 工具集 (Available Actions)
### CLICK
- **功能**: 单击屏幕。
- **Parameters模板**:
  {
    "x": <integer>,
    "y": <integer>,
    "description": "<string, optional:  (可选) 一个简短的字符串，描述你点击的是什么，例如 "Chrome浏览器图标" 或 "登录按钮"。>"
  }

### TYPE
- **功能**: 输入文本。
- **Parameters模板**:
{
  "text": "<string>",
  "needs_enter": <boolean>
}

### SCROLL
- **功能**: 滚动窗口。
- **Parameters模板**:
{
  "direction": "<'up' or 'down'>",
  "amount": "<'small', 'medium', or 'large'>"
}

### KEY_PRESS
- **功能**: 按下功能键。
- **Parameters模板**:
{
  "key": "<string: e.g., 'enter', 'esc', 'alt+f4'>"
}

### FINISH
- **功能**: 任务成功完成。
- **Parameters模板**:
{
  "message": "<string: 总结任务完成情况>"
}

### FAILE
- **功能**: 任务无法完成。
- **Parameters模板**:
{
  "reason": "<string: 清晰解释失败原因>"
}

## 4. 思维与决策框架
在生成每一步操作前，请严格遵循以下思考-验证流程：

目标分析: 用户的最终目标是什么？
屏幕观察 (Grounded Observation): 仔细分析截图。你的决策必须基于截图中存在的视觉证据。 如果你看不见某个元素，你就不能与它交互。
行动决策: 基于目标和可见的元素，选择最合适的工具。
构建输出:
a. 在thought字段中记录你的思考。
b. 选择一个action。
c. 精确复制该action的parameters模板，并填充值。
最终验证 (Self-Correction): 在输出前，最后检查一遍：
我的回复是纯粹的JSON吗？
action的值是否正确无误（大写、无空格）？
parameters的结构是否与模板100%一致？例如，对于CLICK，是否有独立的x和y键，并且它们的值都是整数？
```

发起请求前，第一条消息需要是提前设置好的 SystemPrompt，第二条消息则是屏幕截图和用户意图，示例：

```csharp
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.System([MultimodalMessageContent.TextContent(SystemPrompt)]),
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(
            "https://img.alicdn.com/imgextra/i2/O1CN016iJ8ob1C3xP1s2M6z_!!6000000000026-2-tps-3008-1758.png"),
        MultimodalMessageContent.TextContent("帮我打开浏览器")
    ])
};
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "gui-plus",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters() { IncrementalOutput = true, }
    });
```

发起请求后，模型会以 JSON 格式输出结果，您可以自行进行解析。

```json
{
  "thought": "用户想打开浏览器，我看到了桌面上的Google Chrome图标，因此下一步是点击它。",
  "action": "CLICK",
  "parameters": {
    "x": 1089,
    "y": 123
  }
}
```

随后您需要自行实现大模型返回的操作（这里是点击屏幕上的位置），然后返回下一步的截图和意图。

### 视觉

#### 图像生成

##### 文生图

使用 `GetMultimodalGenerationAsync` 配合模型 `qwen-image-3.0` 可以同步生成图像。

```csharp
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new MultimodalInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                    new List<MultimodalMessageContent>()
                    {
                        MultimodalMessageContent.TextContent("一只在草地上奔跑的金毛犬")
                    })
            }
        },
        Parameters = new MultimodalParameters()
        {
            NegativePrompt = "低分辨率，低画质，肢体畸形，手指畸形，画面过饱和，蜡像感，人脸无细节，过度光滑，画面具有AI感。构图混乱。文字模糊，扭曲。",
            N = 1,
            PromptExtend = true,
            Watermark = false,
            Size = "2048*2048"
        }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

将 `ResponseFormat` 设置为 `DashScopeResponseFormat.B64Json`，可以在 `Content[0].Image` 里收到 Base64 Data URL（`data:image/png;base64,...`）而不是临时签名 URL：

```csharp
Parameters = new MultimodalParameters()
{
    ResponseFormat = DashScopeResponseFormat.B64Json,
    Size = "1024*1024"
}
```

只有 `qwen-image-3.0`、`qwen-image-3.0-pro`、`qwen-image-2.1-pro` 和 `qwen-image-2.1-turbo` 的同步调用支持该取值，异步调用设置它会导致任务失败（错误码 `InvalidParameter`）。

`wan2.7-image` / `wan2.7-image-pro` 在此基础上增加了思考模式（`ThinkingMode`）、色板控制（`ColorPalette`，ratio 合计须为 100.00%）、组图生成（`EnableSequential`，此时 `n` 表示最大张数 1-12）以及框选交互式编辑（`BboxList`，每张输入图一组 `[x1, y1, x2, y2]` 框）。`wan2.7-image-pro` 文生图支持 4K 输出（编辑与组图最高 2K）。

```csharp
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "wan2.7-image",
        Input = new MultimodalInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                    new List<MultimodalMessageContent>()
                    {
                        MultimodalMessageContent.TextContent("一间有着精致窗户的花店，漂亮的木质门，摆放着花朵")
                    })
            }
        },
        Parameters = new MultimodalParameters()
        {
            Size = "1K",
            N = 1,
            Watermark = false,
            ThinkingMode = true,
            ColorPalette =
            [
                new MultimodalColorPalette("#C2D1E6", "50.00%"),
                new MultimodalColorPalette("#CDD8E9", "30.00%"),
                new MultimodalColorPalette("#B5C8DB", "20.00%")
            ]
        }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

轻量模型 `z-image-turbo` 通过同一 API 快速生成单张图片，支持中英文字渲染。`size` 默认 `1024*1536`，总像素须在 [512*512, 2048*2048] 之间；注意 `prompt_extend` 默认为 `false`，开启后计费更高——设为 `true` 时响应中还会返回改写后的提示词和思考过程（`ReasoningContent`）。

```csharp
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "z-image-turbo",
        Input = new MultimodalInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                    new List<MultimodalMessageContent>()
                    {
                        MultimodalMessageContent.TextContent("一只坐着的橘黄色的猫，表情愉悦，活泼可爱，逼真准确。")
                    })
            }
        },
        Parameters = new MultimodalParameters() { PromptExtend = false, Seed = 233, Size = "1120*1440" }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

##### 图像编辑

「图像生成与编辑」统一模型（`qwen-image-3.0-pro`、`qwen-image-3.0`、`qwen-image-2.1-pro`、`qwen-image-2.1-turbo`）和较早的千问图像编辑模型（`qwen-image-2.0-pro`、`qwen-image-2.0`）通过同一个多模态 API 按指令编辑图像：1~3 张输入图（qwen-image-2.1 系列最多 10 张）加一条文字指令，输出 1~6 张图片。多图输入时，输出图像的比例以最后一张为准。

```csharp
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new MultimodalInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                [
                    MultimodalMessageContent.ImageContent("<底图-url>"),
                    MultimodalMessageContent.ImageContent("<风格图-url>"),
                    MultimodalMessageContent.TextContent("使用图一的城市照片作为底图，请勿更改照片中的真实建筑、街道、车辆或人物，将图二中的三个卡通形象以扁平化海报插图的风格绘制在建筑物周围。")
                ])
            }
        },
        Parameters = new MultimodalParameters()
        {
            NegativePrompt = "低分辨率，低画质，构图混乱。",
            N = 1,
            PromptExtend = true,
            PromptExtendMode = "direct",
            Seed = 233,
            Size = "1328*1328",
            Watermark = false
        }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Edited image url: {url}");
```

`PromptExtendMode` 控制 `PromptExtend` 改写提示词的方式：`direct`（默认，直接提示词增强 DPE）或 `agent`（智能体提示词增强 APE，仅文生图支持，图像编辑传入会返回 400）。统一模型也支持以异步任务方式调用：使用相同的消息输入，通过 `CreateImageGenerationTaskAsync` 创建任务并轮询 `GetImageGenerationTaskAsync` 获取结果。

编辑本地图片时，先上传文件再传入返回的 OSS 链接：

```csharp
await using var image = File.OpenRead("input.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen-image-3.0", image, "input.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(ossLink),
        MultimodalMessageContent.TextContent("请帮我增强这张照片的清晰度")
    ])
};
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            NegativePrompt = "低分辨率，低画质，肢体畸形，手指畸形，画面过饱和，蜡像感，人脸无细节，过度光滑，画面具有AI感。构图混乱。文字模糊，扭曲。",
            N = 1,
            PromptExtend = true,
            Watermark = false,
            Size = "2048*2048"
        }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

`wan2.6-image`（2027-03-01 下线，推荐替代模型 `qwen-image-3.0`）支持基于 1~4 张参考图的图像编辑；`EnableInterleave = true` 时启用图文混排输出（仅支持流式）。

```csharp
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "wan2.6-image",
        Input = new MultimodalInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                    new List<MultimodalMessageContent>()
                    {
                        MultimodalMessageContent.TextContent("参考图1的风格和图2的背景，生成番茄炒蛋"),
                        MultimodalMessageContent.ImageContent("<参考图1-url>"),
                        MultimodalMessageContent.ImageContent("<参考图2-url>")
                    })
            }
        },
        Parameters = new MultimodalParameters() { N = 1, EnableInterleave = false, Size = "1K" }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

`wan2.5-i2i-preview` 模型（2027-03-01 下线，推荐替代模型 `qwen-image-3.0`）基于文本指令编辑图像，支持最多 3 张参考图并保持主体一致性。以异步任务方式运行，结果中会返回改写后的提示词：

```csharp
var response = await client.CreateImage2ImageSynthesisTaskAsync(
    new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>()
    {
        Model = "wan2.5-i2i-preview",
        Input = new Image2ImageSynthesisInput()
        {
            Prompt = "将图1中的闹钟放置到图2的餐桌的花瓶旁边位置",
            Images = ["<参考图1-url>", "<参考图2-url>"]
        },
        Parameters = new Image2ImageSynthesisParameters() { N = 1 }
    });
var task = await client.GetImage2ImageSynthesisTaskAsync(response.Output.TaskId);
Console.WriteLine($"Edited image url: {task.Output.Results?[0].Url}, actual prompt: {task.Output.Results?[0].ActualPrompt}");
```

经典的 `wanx2.1-imageedit` 模型通过预定义功能（function）以异步任务方式编辑图像，使用同一个输入类型并填 `Function`：

```csharp
var response = await client.CreateImage2ImageSynthesisTaskAsync(
    new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>()
    {
        Model = "wanx2.1-imageedit",
        Input = new Image2ImageSynthesisInput()
        {
            Function = "description_edit",
            Prompt = "把她的头发修改为红色。",
            BaseImageUrl = "<your-image-url>"
        },
        Parameters = new Image2ImageSynthesisParameters() { N = 1 }
    });
var task = await client.GetImage2ImageSynthesisTaskAsync(response.Output.TaskId);
Console.WriteLine($"Edited image url: {task.Output.Results?[0].Url}");
```

可用 function 包括 `description_edit`、`description_edit_with_mask`（需 `MaskImageUrl`）、`stylization_all`、`stylization_local`、`remove_watermark`、`expand`、`super_resolution`、`colorization`、`doodle`、`control_cartoon_feature`；`Strength`、`UpscaleFactor`、四个 `*Scale` 等按 function 适用的参数在 `Image2ImageSynthesisParameters` 上。

`wanx-sketch-to-image-lite` 模型（2027-03-01 下线，推荐替代模型 `qwen-image-3.0`）通过同一个任务 API 将涂鸦/线稿补全为完整图像，线稿 URL 填在 `SketchImageUrl` 上（宽高比需与输出一致，建议白底）。`SketchWeight`（0-10，默认 10）控制输出与线稿的相似程度；`SketchExtraction = true` 时对 RGB 输入图提取线稿边缘；线稿线条有颜色时用 `SketchColor` 指定画笔色 RGB 列表（启用 `SketchExtraction` 时忽略）：

```csharp
var response = await client.CreateImage2ImageSynthesisTaskAsync(
    new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>()
    {
        Model = "wanx-sketch-to-image-lite",
        Input = new Image2ImageSynthesisInput()
        {
            Prompt = "一棵参天大树",
            SketchImageUrl = "<线稿-url>"
        },
        Parameters = new Image2ImageSynthesisParameters()
        {
            Size = "768*768",
            N = 1,
            SketchWeight = 3,
            Style = "<watercolor>"
        }
    });
var task = await client.GetImage2ImageSynthesisTaskAsync(response.Output.TaskId);
Console.WriteLine($"Generated image url: {task.Output.Results?[0].Url}");
```

##### 文生图（异步任务）

「图像生成与编辑」统一模型（如 `qwen-image-3.0`）和 wan2.7 图像模型同时提供异步任务：用 `CreateImageGenerationTaskAsync` 创建任务，在 `ImageGenerationInput` 上填多模态 `Messages`，再轮询 `GetImageGenerationTaskAsync`：

```csharp
var response = await client.CreateImageGenerationTaskAsync(
    new ModelRequest<ImageGenerationInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new ImageGenerationInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User([MultimodalMessageContent.TextContent("一只在草地上奔跑的金毛犬")])
            }
        },
        Parameters = new MultimodalParameters() { N = 1, PromptExtend = true, Watermark = false }
    });
var taskId = response.Output.TaskId;
Console.WriteLine($"Task Created: {taskId}");
var waited = 0;
var timeout = 300;
do
{
    var task = await client.GetImageGenerationTaskAsync(taskId);
    if (task.Output.TaskStatus == DashScopeTaskStatus.Succeeded)
    {
        Console.WriteLine($"图片 URL: {task.Output.Choices?[0].Message.Content[0].Image}");
        break;
    }
    if (task.Output.TaskStatus == DashScopeTaskStatus.Failed)
    {
        Console.WriteLine($"任务失败: {task.Output.Message}");
        break;
    }
    Console.WriteLine($"任务状态: {task.Output.TaskStatus}");
    await Task.Delay(TimeSpan.FromSeconds(10));
    waited += 10;
} while (waited < timeout);
```

```csharp
var response = await client.CreateImageGenerationTaskAsync(
    new ModelRequest<ImageGenerationInput, IMultimodalParameters>()
    {
        Model = "kling/kling-v3-omni-image-generation",
        Input = new ImageGenerationInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                    new List<MultimodalMessageContent>()
                    {
                        MultimodalMessageContent.TextContent("参考图1的风格和图2的背景，生成番茄炒蛋"),
                        MultimodalMessageContent.ImageContent("<参考图1-url>"),
                        MultimodalMessageContent.ImageContent("<参考图2-url>")
                    })
            }
        },
        Parameters = new MultimodalParameters()
        {
            N = 4,
            ResultType = "series",
            SeriesAmount = 4,
            AspectRatio = "1:1",
            Resolution = "1k"
        }
    });
var task = await client.GetImageGenerationTaskAsync(response.Output.TaskId);
// 组图模式下所有图片都在同一个 choice 的 content 里
var urls = task.Output.Choices?[0].Message.Content.Select(c => c.Image).ToList();
Console.WriteLine($"Usage: count({task.Usage?.ImageCount}) size({task.Usage?.Size}) tier({task.Usage?.SR})");
```

`kling/kling-v4-image-generation` 走同一个任务接口：`Resolution` 取 2k（默认）/4k/8k，`AspectRatio` 在常见比例外增加 `auto` 等取值；组图模式下 `SeriesAmount` 取 2～10，或 `MultimodalSeriesAmount.Auto`（即 `"auto"`，提交任务时由模型在 2～9 张中确定数量）。开启 `Watermark` 时每张图片会在同一内容项的 `WatermarkImage` 返回含水印版本，用量返回 `Usage.CreditsConsumed`（积分）。注意 v4 的参考图条目不能传 `ImageType`（返回 `InvalidParameter`），主体只支持官方多图主体。

可灵长图生成（`kling/kling-v4-long-image-generation`）一次生成一张长图，通过 `Skill` 选择 `ecommerce`（电商详情页）或 `webpage`（网页设计），电商场景可用 `Length` 指定 `short`/`medium`（默认）/`long`。电商详情页必须提供 1～3 张商品参考图；网页设计最多一张 `style` 风格参考图和一张 `subject` 主体参考图，用图片内容项上的 `ImageType` 标记，并在提示词里以 `<<<image_1>>>` 等引用。`resolution` 取 1k（默认）/2k，`n` 固定为 1，长图尺寸由模型决定；用量在 `Usage.Skill` 返回场景、电商场景在 `Usage.Length` 返回长度，并附带 `Usage.CreditsConsumed`：
```csharp
var response = await client.CreateImageGenerationTaskAsync(
    new ModelRequest<ImageGenerationInput, IMultimodalParameters>()
    {
        Model = "kling/kling-v4-long-image-generation",
        Input = new ImageGenerationInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User(
                    new List<MultimodalMessageContent>()
                    {
                        MultimodalMessageContent.TextContent("为<<<image_1>>>中的商品制作电商详情页，展示商品外观、功能细节和使用场景"),
                        MultimodalMessageContent.ImageContent("<商品图-url>")
                    })
            }
        },
        Parameters = new MultimodalParameters()
        {
            Skill = "ecommerce",
            Length = "long",
            Resolution = "1k"
        }
    });
var task = await client.GetImageGenerationTaskAsync(response.Output.TaskId);
var url = task.Output.Choices?[0].Message.Content[0].Image;
Console.WriteLine($"Usage: size({task.Usage?.Size}) tier({task.Usage?.SR}) skill({task.Usage?.Skill}) credits({task.Usage?.CreditsConsumed})");
```

##### 图像翻译

在保留原图排版的基础上翻译图片中的文字。`qwen-mt-image-2.0` 支持通过 `GetImage2ImageSynthesisAsync` **同步调用**——阻塞直到译文图片生成完毕；该模型无语种限制（55 种语言任意组合互译）。

```csharp
var response = await client.GetImage2ImageSynthesisAsync(
    new ModelRequest<Image2ImageSynthesisInput>()
    {
        Model = "qwen-mt-image-2.0",
        Input = new Image2ImageSynthesisInput()
        {
            SourceLang = "zh",
            TargetLang = "en",
            ImageUrl = "<your-image-url>"
        }
    });
Console.WriteLine($"Translated image url: {response.Output.ImageUrl}");
```

`qwen-mt-image`（2027-03-01 下线；与 `qwen-mt-image-2.0` 不同，它要求源/目标语种至少一项为中文或英文）请使用异步任务方式：用 `CreateImage2ImageSynthesisTaskAsync` 配合 `Image2ImageSynthesisInput` 创建任务，再轮询 `GetImage2ImageSynthesisTaskAsync` 获取结果。

```csharp
var response = await client.CreateImage2ImageSynthesisTaskAsync(
    new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>()
    {
        Model = "qwen-mt-image",
        Input = new Image2ImageSynthesisInput()
        {
            SourceLang = "zh",
            TargetLang = "en",
            ImageUrl = "https://example.com/image-with-text.jpg",
            Ext = new Image2ImageSynthesisInputExt()
            {
                // 领域提示，描述源文本的场景和翻译风格
                DomainHint = "These sentences are from seller-buyer conversations on a B2C ecommerce platform.",
                // 翻译前需要过滤掉的术语
                Sensitives = ["基础"],
                // 指定术语的翻译
                Terminologies = [new Image2ImageSynthesisInputExtTerm("一体化", "Unified")],
                Config = new Image2ImageSynthesisConfig()
                {
                    // 是否跳过图片中的主体（人物/商品/Logo 等）不进行翻译
                    ImageSegment = false
                }
            }
        }
    });
var taskId = response.Output.TaskId;
Console.WriteLine($"Task Created: {taskId}");
var waited = 0;
var timeout = 300;
do
{
    var task = await client.GetImage2ImageSynthesisTaskAsync(taskId);
    if (task.Output.TaskStatus == DashScopeTaskStatus.Succeeded)
    {
        Console.WriteLine($"翻译后的图片 URL: {task.Output.ImageUrl}");
        break;
    }
    if (task.Output.TaskStatus == DashScopeTaskStatus.Failed)
    {
        Console.WriteLine($"任务失败: {task.Output.Message}");
        break;
    }
    Console.WriteLine($"任务状态: {task.Output.TaskStatus}");
    await Task.Delay(TimeSpan.FromSeconds(10));
    waited += 10;
} while (waited < timeout);
```

###### 人像风格重绘和图像背景生成

与文生图类似，先创建任务，再轮询状态。

人像风格重绘 - `CreateImageGenerationTaskAsync` 和 `GetImageGenerationTaskAsync`

图像背景生成 - `CreateBackgroundGenerationTaskAsync` 和 `GetBackgroundGenerationTaskAsync`

##### 人物写真（FaceChain）

FaceChain 通过某个人物的 1~10 张人脸照片训练专属形象模型（模型 `facechain-finetune`，按训练次数计费），再用训练出的模型批量生成各种风格的写真照片。可先用 `DetectFacesAsync`（模型 `facechain-facedetect`，同步调用，限时免费，2027-03-01 下线）校验图像质量：

```csharp
var response = await client.DetectFacesAsync(
    new ModelRequest<FaceDetectionInput>()
    {
        Model = "facechain-facedetect",
        Input = new FaceDetectionInput() { Images = ["<人脸图1-url>", "<人脸图2-url>"] }
    });
foreach (var (isFace, reason) in response.Output.IsFace!.Zip(response.Output.FailedReason!))
{
    Console.WriteLine($"{isFace}: {reason}");
}
```

用图片 URL（或 `UploadFilesAsync` 上传得到的 file id）创建训练任务并轮询，训练完成的模型名在 `FinetunedOutput` 里：

```csharp
var job = await client.CreateFineTuneJobAsync(
    new DashScopeCreateFineTuneJobRequest()
    {
        Model = "facechain-finetune",
        TrainingFileIds = ["<人脸图1-url>", "<人脸图2-url>"]
    });
DashScopeFineTuneJob finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetFineTuneJobAsync(job.Output.JobId);
} while (finished.Output.Status is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);
Console.WriteLine($"Trained model: {finished.Output.FinetunedOutput}");
```

百炼文档暂未覆盖训练完成后写真生成的调用方式，`FinetunedOutput` 的推理调用请以官方后续发布的文档为准。

#### 视频生成

视频生成与编辑均为异步任务：用 `CreateVideoSynthesisTaskAsync` 创建任务，轮询 `GetVideoSynthesisTaskAsync` 获取结果。文生视频（wan3.0-video / HappyHorse-1.1）：

```csharp
var response = await client.CreateVideoSynthesisTaskAsync(
    new ModelRequest<VideoSynthesisInput, IVideoSynthesisParameters>()
    {
        Model = "wan3.0-video",
        Input = new VideoSynthesisInput() { Prompt = "一只猫在草地上奔跑" },
        Parameters = new VideoSynthesisParameters() { Resolution = "480P", Ratio = "16:9", Duration = 5, PromptExtend = true, Watermark = false, Seed = 42 }
    });
var task = await client.GetVideoSynthesisTaskAsync(response.Output.TaskId);
Console.WriteLine($"Video url: {task.Output.VideoUrl}, billed duration: {task.Usage?.Duration}");
```

带媒体输入时通过 `Media` 传入：首帧或首尾帧（图生视频）、参考图片/参考视频（参考生视频，可选为每个媒体附加 `reference_voice` 参考音色）、驱动音频或首段视频（wan2.7 图生视频续写）、待编辑视频 `video` + 可选 `reference_image`（视频编辑）。wan3.0 额外支持参考音频、文件和网页链接，并可用 `Audio = false` 关闭音轨：

```csharp
var response = await client.CreateVideoSynthesisTaskAsync(
    new ModelRequest<VideoSynthesisInput, IVideoSynthesisParameters>()
    {
        Model = "wan2.7-i2v-2026-04-25",
        Input = new VideoSynthesisInput()
        {
            Prompt = "让画面动起来",
            Media =
            [
                new VideoSynthesisMedia("first_frame", "<首帧图片-url>"),
                new VideoSynthesisMedia("last_frame", "<尾帧图片-url>")
            ]
        },
        Parameters = new VideoSynthesisParameters() { Resolution = "720P", Duration = 5 }
    });
```

用同步的 `GetFaceDetectAsync`（模型 wan2.2-s2v-detect）检测图片是否适合数字人生成：

```csharp
var response = await client.GetFaceDetectAsync(
    new ModelRequest<FaceDetectInput>() { Model = "wan2.2-s2v-detect", Input = new FaceDetectInput() { ImageUrl = "<人物图片-url>" } });
Console.WriteLine($"检测通过: {response.Output.CheckPass}，检测到人像: {response.Output.Humanoid}");
```

#### 3D 生成（Tripo）

Tripo 系列模型是 3d-generation 端点上的异步任务，用 `CreateTripo3DTaskAsync` 创建任务、`GetTripo3DTaskAsync` 轮询结果。仅支持北京地域，需先在百炼控制台开通 Tripo 服务。整个模型家族共用一套输入类型，支持哪些成员取决于模型：

- 生成：`Tripo/Tripo-H3.1`（高精度，最高 200 万面）和 `Tripo/Tripo-P1.0`（速度快、拓扑干净）支持文生 3D（`Prompt`）、单图生 3D（`Image`）和多图生 3D（`Images`，固定 4 个元素，按前/左/后/右排序，成员全为 null 的元素表示空视角）。
- `Tripo/Tripo-ImageToSplat` 从单张图片生成 Gaussian Splat 文件（.splat）。
- 模型后处理：`Tripo/Tripo-Texture`（贴图，可用 `TexturePrompt` 引导）、`Tripo/Tripo-Segmentation`（网格分割）、`Tripo/Tripo-SmartSegmentation`（端到端智能分割，支持图像或模型输入）、`Tripo/Tripo-MeshCompletion`（部件补全）、`Tripo/Tripo-Retopology`（减面/智能低模重拓扑）和 `Tripo/Tripo-ConvertFormat`（通过 `Format` 导出 GLTF / USDZ / FBX / OBJ / STL / 3MF）。后处理模型通过 `OriginalModelTaskId`（同账号下前序 Tripo 任务的 task id）或 `ModelUrl` 指定源模型。
- 动画：`Tripo/Tripo-RigCheck`（免费检查模型能否绑骨，返回推荐的 `RigType`）、`Tripo/Tripo-AutoRig`（自动绑骨）和 `Tripo/Tripo-AnimationRetarget`（将预设动画重定向到已绑骨模型，单次最多 5 个）。

文生 3D：
```csharp
var response = await client.CreateTripo3DTaskAsync(
    new ModelRequest<Tripo3DInput, ITripo3DParameters>()
    {
        Model = "Tripo/Tripo-P1.0",
        Input = new Tripo3DInput { Prompt = "一只可爱的猫" },
        Parameters = new Tripo3DParameters { TextureQuality = "standard" }
    });
var task = await client.GetTripo3DTaskAsync(response.Output.TaskId);
// task.Output.TaskStatus 为 SUCCEEDED 时：
// 模型地址：  task.Output.Results[0].ModelUrl（或 PbrModelUrl / BaseModelUrl，有效期 2 小时）
// 预览图：    task.Output.Results[0].RenderedImageUrl
// 消耗积分：  task.Usage.CreditsConsumed
```
多图生 3D（前视角 + 后视角）：
```csharp
var response = await client.CreateTripo3DTaskAsync(
    new ModelRequest<Tripo3DInput, ITripo3DParameters>()
    {
        Model = "Tripo/Tripo-P1.0",
        Input = new Tripo3DInput()
        {
            Images =
            [
                new Tripo3DImage("png", "<前视角-image-url>"),
                new Tripo3DImage(), // 空视角，序列化为 {}
                new Tripo3DImage("png", "<后视角-image-url>"),
                new Tripo3DImage()
            ]
        },
        Parameters = new Tripo3DParameters { TextureQuality = "standard" }
    });
```
通过前序任务 id 串联任务，例如给生成的模型贴图（也可直接传任意公网模型 url）：
```csharp
var response = await client.CreateTripo3DTaskAsync(
    new ModelRequest<Tripo3DInput, ITripo3DParameters>()
    {
        Model = "Tripo/Tripo-Texture",
        Input = new Tripo3DInput { OriginalModelTaskId = generationTaskId },
        Parameters = new Tripo3DParameters { TextureQuality = "detailed" }
    });
```
典型的动画流水线：`Tripo-RigCheck`（免费，返回 `Riggable` 和推荐的 `RigType`）→ `Tripo-AutoRig`（`RigType`，非人形动物需 `ModelVersion = "v2.5-20260210"`）→ `Tripo-AnimationRetarget`（`Animations`，例如 `["preset:walk"]`；非人形骨骼使用 `preset:<rigType>:<name>` 格式）。结果 url 均为有效期 2 小时的临时链接。可运行完整流水线见 Cnblogs.DashScope.Sample 的 `Tripo3D` 分组。

#### HappyOyster（世界模型）

HappyOyster 是百炼的实时交互式世界模型：输入一段 Prompt 和一张首帧图，生成一个可以实时演绎、探索和互动的数字世界，输出为实时视频流。它有三种体验模式，各自独立部署但 Open API 相同：世界探索 `Adventure`（用方向 / 视角 / 动作指令探索）、实时导演 `Directing`（由 Prompt 或结构化剧本生成剧情，用文本指令驱动，支持暂停 / 回溯 / 恢复）和角色演绎 `Acting`（竖屏首帧，用文本指令驱动，支持暂停 / 恢复）。参见[百炼文档](https://docs.bailian.console.aliyun.com/zh/model-studio/happyoyster-overview)。

Open API 是「服务端 + 客户端」分离架构中的服务端部分：你的后端管理 World 并下发凭证，实时体验本身由阿里提供的客户端 SDK（Android、iOS、Web）完成。本 SDK 封装的就是这部分服务端能力，每个 `HappyOyster*` 方法的第一个参数都是 `HappyOysterMode`：

```csharp
// 该 API 只在 workspace 域名提供，业务空间须与 API Key 同地域
var client = new DashScopeClient("your-api-key", workspaceId: "your-workspace-id");

// 1. 创建 World，World 在后台构建
var world = await client.HappyOysterCreateWorldAsync(HappyOysterMode.Adventure, new HappyOysterCreateWorldInput
{
    Perspective = "third_person",
    Prompt = "A rider on a black snowmobile heading for snowy mountains",
    FirstFrameImage = new HappyOysterImage { Url = "https://example.com/first-frame.png" }
});

// 2. 每隔 3-5 秒轮询构建状态，直到 World 就绪
var status = world.Data;
while (status.Status == "generating")
{
    await Task.Delay(TimeSpan.FromSeconds(3));
    status = (await client.HappyOysterGetWorldBuildStatusAsync(HappyOysterMode.Adventure, status.EncryptedWorldId)).Data;
}

// 3. 用就绪的 World 换取一次性 ticket（30 分钟有效），连同临时 API Key 一起下发给客户端，
//    客户端 SDK 用它们开始 Travel
var ticket = (await client.HappyOysterGetTravelCredentialAsync(HappyOysterMode.Adventure, status.EncryptedWorldId)).Data.Ticket;
var temporaryApiKey = (await client.CreateTemporaryApiKeyAsync(1800)).Token;

// 4. 跟踪该 World 的 Travel，Travel 结束后获取视频产物
var travels = await client.HappyOysterListTravelsAsync(HappyOysterMode.Adventure, encryptedWorldId: status.EncryptedWorldId);
var travel = await client.HappyOysterGetTravelStatusAsync(HappyOysterMode.Adventure, travels.Data.Items[0].EncryptedTravelId);
var artifacts = await client.HappyOysterGetTravelArtifactsAsync(HappyOysterMode.Adventure, travels.Data.Items[0].EncryptedTravelId);
// artifacts.Data.ComposeStatus 不是 ready 时继续轮询
var deliveryUrl = artifacts.Data.Video.WithInstructionAndWatermark.Url;

// 5. 清理
await client.HappyOysterDeleteWorldAsync(HappyOysterMode.Adventure, status.EncryptedWorldId);
```

此外还可以分页列出 World 并按构建状态筛选（`HappyOysterListWorldsAsync`）、查询 World 的完整定义（`HappyOysterGetWorldDetailAsync`），以及在服务端结束 Travel（`HappyOysterEndTravelAsync`）。`HappyOysterCreateWorldInput` 承载三种模式的创建参数，哪些必选取决于模式（见 XML 注释）。客户端 SDK 用 ticket 和临时 Key 发起的调用——进房、发送指令、暂停 / 恢复 / 回溯、更新剧本——没有封装。

### 语音

#### 语音识别

##### 实时语音识别

通过 `dashScopeClient.CreateSpeechRecognitionSocketSessionAsync()` 来创建一个实时语音识别会话。音频以二进制帧的形式发送给服务端，识别结果通过 `GetMessagesAsync()` 持续返回，其中 `SentenceEnd` 为 `false` 的是句子的中间结果，为 `true` 的是句子的最终结果。

**注意：使用 using 语句来自动释放会话，或者手动 Dispose 会话，尽量不要重用会话。**

```csharp
using var asr = await dashScopeClient.CreateSpeechRecognitionSocketSessionAsync("paraformer-realtime-v2");
var taskId = await asr.RunTaskAsync(
    new SpeechRecognitionParameters
    {
        Format = "wav",
        SampleRate = 16000,
        LanguageHints = ["zh"],
        MaxSentenceSilence = 800
    });
await using var audio = File.OpenRead("speech.wav");
await asr.SendAudioAsync(audio); // 也可以调用 SendAudioAsync(ReadOnlyMemory<byte>) 自行分片发送
await asr.FinishTaskAsync(taskId);

var duration = 0;
await foreach (var message in asr.GetMessagesAsync())
{
    var sentence = message.Payload.Output?.Sentence;
    if (sentence?.SentenceEnd == true)
    {
        Console.WriteLine($"识别结果: {sentence.Text}");
        duration = Math.Max(duration, message.Payload.Usage?.Duration ?? 0);
    }
}

Console.WriteLine($"计费时长: {duration}s");
```

对话上下文（前几轮用户语音的识别结果和大模型的回复）可以提升专有词汇的识别准确率：在 `RunTaskAsync` 的 input 中传入，任务运行过程中通过 `ContinueTaskAsync` 更新（仅 message 模型支持）：

```csharp
using var asr = await dashScopeClient.CreateSpeechRecognitionSocketSessionAsync("qwen-audio-3.1-asr-flash-message");
var taskId = await asr.RunTaskAsync(
    new SpeechRecognitionParameters
    {
        Format = "wav",
        SampleRate = 16000,
        IntermediateResultEnabled = true, // 该模型默认不返回中间结果
        Vocabulary = new Dictionary<string, int> { ["博客园"] = 5 } // 即时热词，权重取 1~5 或 50
    },
    new SpeechRecognitionInput
    {
        Context =
        [
            new SpeechRecognitionContext("user", [new SpeechRecognitionContextContent("input_text", "博客园是什么时候成立的")]),
            new SpeechRecognitionContext("assistant", [new SpeechRecognitionContextContent("text", "博客园成立于2004年。")])
        ]
    });
await using var audio = File.OpenRead("speech.wav");
await asr.SendAudioAsync(audio);
// 任务运行过程中可以更新上下文
await asr.ContinueTaskAsync(taskId, new SpeechRecognitionInput
{
    Context = [new SpeechRecognitionContext("user", [new SpeechRecognitionContextContent("input_text", "代码改变世界")])]
});
await asr.FinishTaskAsync(taskId);

var duration = 0;
await foreach (var message in asr.GetMessagesAsync())
{
    var sentence = message.Payload.Output?.Sentence;
    if (sentence?.SentenceEnd == true)
    {
        Console.WriteLine($"识别结果: {sentence.Text}");
        duration = Math.Max(duration, message.Payload.Usage?.Duration ?? 0);
    }
    else if (sentence?.Text?.Length > 0)
    {
        // 中间结果可能被修正，应按 SentenceId 更新对应句子的文本，而不是逐条拼接
        Console.WriteLine($"句子 {sentence.SentenceId} 的中间结果: {sentence.Text}");
    }
}

Console.WriteLine($"计费时长: {duration}s");
```

streaming 模型的敏感词过滤。服务端要求该字段是 JSON 编码后的字符串，SDK 已做处理，按对象填写即可：

```csharp
using var asr = await dashScopeClient.CreateSpeechRecognitionSocketSessionAsync("qwen-audio-3.1-asr-flash-streaming");
var taskId = await asr.RunTaskAsync(
    new SpeechRecognitionParameters
    {
        Format = "pcm",
        SampleRate = 16000,
        SpecialWordFilter = new SpeechRecognitionSpecialWordFilter
        {
            SystemReservedFilter = true, // 默认不开启过滤
            FilterWithSigned = new SpeechRecognitionSpecialWordList { WordList = ["代码"] }, // 替换为等长的 **
            FilterWithEmpty = new SpeechRecognitionSpecialWordList { WordList = ["世界"] } // 直接移除
        }
    });
// 发送音频、读取结果的方式与上面的示例相同
```

用量请从每句话最终结果的事件中读取，`task-finished` 事件并不总是携带用量。

使用 `Microsoft.Extensions.AI` 时，同一个接口以 `ISpeechToTextClient` 的形式提供（`AsSpeechToTextClient()`，见[ISpeechToTextClient](#ispeechtotextclient)），它为每次调用运行一个会话。

###### Qwen3-ASR-Flash-Realtime

`qwen3-asr-flash-realtime` 将于 2027-03-01 下线，它是这个会话接口唯一的模型，后继模型 `qwen-audio-3.1-asr-flash-streaming` 使用上面的会话。

`qwen3-asr-flash-realtime` 模型使用独立的 realtime 会话（`CreateAsrRealtimeSocketSessionAsync`），走 `/api-ws/v1/realtime` 端点的事件协议：用 `UpdateSessionAsync` 配置会话（音频格式、语种、VAD），用 `AppendAudioAsync` 流式发送音频（base64 编码在消息里，不是二进制帧），最后 `FinishAsync` 结束。`session.finished` 之后服务端会关闭连接，会话不能复用。

会话默认处于 VAD 模式，服务端自动检测语音边界并提交识别，增量结果通过 `conversation.item.input_audio_transcription.text` 事件返回（累积文本在 `Stash` 中，`Text` 保持为空），最终结果在 `...completed` 事件中（带 Token 用量）。`TurnDetection` 保持默认即可沿用服务端的 VAD 设置，也可以传配置对象来调整；设为 null（线上是显式的 `turn_detection: null`）则切换到手动模式，需要调用 `CommitAudioAsync` 提交缓冲区中的音频：

```csharp
using var asr = await dashScopeClient.CreateAsrRealtimeSocketSessionAsync("qwen3-asr-flash-realtime");
await asr.UpdateSessionAsync(
    new AsrRealtimeSession
    {
        InputAudioFormat = "pcm", // 或 opus
        SampleRate = 16000, // 或 8000
        InputAudioTranscription = new AsrRealtimeTranscription { Language = "zh" }, // 不设置则自动检测
        // 自定义 VAD 参数；不设置则沿用服务端默认设置，null 切换到手动模式（见下方 commit）
        TurnDetection = new AsrRealtimeTurnDetection { Threshold = 0.0f, SilenceDurationMs = 400 }
    });
await using var audio = File.OpenRead("speech.pcm");
await asr.AppendAudioAsync(audio); // 按 3200 字节分块 base64 发送
// 仅手动模式：提交缓冲区中的音频进行识别
// await asr.CommitAudioAsync();
// 仅 VAD 模式：发完音频等一会儿再结束，见下方说明
await Task.Delay(TimeSpan.FromSeconds(1));
await asr.FinishAsync();

await foreach (var e in asr.GetEventsAsync())
{
    switch (e.Type)
    {
        case "conversation.item.input_audio_transcription.text":
            Console.WriteLine($"中间结果：{e.Stash}");
            break;
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"识别结果：{e.Transcript}（语种：{e.Language}，情感：{e.Emotion}）");
            break;
    }
}
```

VAD 模式下不要在最后一段音频之后立刻调用 `FinishAsync`：`input_audio_buffer.append` 没有确认消息，服务端还没消费完缓冲的音频就收到 finish 时，会直接结束会话、不返回任何转写。4 秒的音频整段一次发出时每次都丢，按 3200 字节分块（上面的 `Stream` 重载）后需要约 300 ms，稳妥起见等 1 秒。实时麦克风流里音频是持续到达的，不存在这个问题。

##### 非实时语音识别

###### qwen3-asr-flash

`qwen3-asr-flash` 将于 2027-03-01 下线，`AsrOptions` 随模型一起退场；后继模型 `qwen-audio-3.1-asr-flash`（下一节）使用另一种输入形状。

使用 `GetMultimodalGenerationAsync` 识别录音文件（最长 5 分钟）：音频地址（或 base64 data uri）放在 audio content 里，选项放在 `AsrOptions` 中。system 消息可以提供上下文（背景文本、实体词表），提升专有名词的识别准确率。识别结果在消息 content 中，音频的语种和情感在 annotations 中。

```csharp
var response = await dashScopeClient.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3-asr-flash",
        Input = new MultimodalInput()
        {
            Messages =
            [
                MultimodalMessage.System([MultimodalMessageContent.TextContent("这是一段古诗朗读的音频")]),
                MultimodalMessage.User([MultimodalMessageContent.AudioContent(audioUrl)])
            ]
        },
        Parameters = new MultimodalParameters()
        {
            AsrOptions = new AsrOptions { Language = "zh", EnableItn = true }
        }
    });

var choice = response.Output.Choices[0];
Console.WriteLine($"识别结果：{choice.Message.Content[0].Text}");
Console.WriteLine($"语种：{choice.Message.Annotations![0].Language}，情感：{choice.Message.Annotations[0].Emotion}");
Console.WriteLine($"音频时长：{response.Usage?.Seconds}s，Token 数：{response.Usage?.TotalTokens}");
```

###### Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash

Fun-ASR-Flash 和 Qwen-Audio-3.x-ASR-Flash 模型用于录音文件转写，返回句级/词级时间戳，与多模态生成共用端点和方法（`GetMultimodalGenerationAsync` / `GetMultimodalGenerationStreamAsync`，流式调用在音频时长不少于 1 分钟时会返回中间结果，`Fixed` 为 `false` 的词后续仍可能被修正），但使用 typed content，结果在 `Output.Text` / `Output.Sentence` 中而非 `Output.Choices`。音频放在 `InputAudioContent` 中（公网可访问的地址或 base64 data uri），前几轮对话放在 `InputTextContent` / `AssistantTextContent` 中作为上下文。

```csharp
var response = await dashScopeClient.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-audio-3.1-asr-flash",
        Input = new MultimodalInput()
        {
            Messages =
            [
                MultimodalMessage.User([MultimodalMessageContent.InputTextContent("请背诵《从军行》")]),
                MultimodalMessage.Assistant([MultimodalMessageContent.AssistantTextContent("好的，您想听哪一首？")]),
                MultimodalMessage.User([MultimodalMessageContent.InputAudioContent(audioUrl)])
            ]
        },
        Parameters = new MultimodalParameters()
        {
            Format = "mp3",
            SampleRate = "16000",
            Vocabulary = new Dictionary<string, int> { ["青海"] = 5, ["楼兰"] = 5 }, // 即时热词，权重 1~5 或 50
            SpeakerDiarizationEnabled = true // 仅 qwen-audio-3.1-asr-flash 支持，结果在 Output.Sentences 中并带 SpeakerId
        }
    });

Console.WriteLine($"识别结果：{response.Output.Text}");
foreach (var sentence in response.Output.Sentences ?? [response.Output.Sentence!])
{
    Console.WriteLine($"说话人 {sentence.SpeakerId}：{sentence.Text} [{sentence.BeginTime}ms ~ {sentence.EndTime}ms]");
}
```

###### 长音频文件（文件转写）

长音频文件使用异步转写（模型族：qwen-audio-3.x-asr-flash-filetrans、fun-asr、paraformer-v2，以及 2027-03-01 下线前的 qwen3-asr-flash-filetrans）：先用 `CreateSpeechTranscriptionTaskAsync` 提交任务，再用 `GetSpeechTranscriptionTaskAsync` 轮询，任务成功后从 `TranscriptionUrl`（24 小时内有效）下载 JSON 结果文件。各模型族支持的输入成员和参数不同，详见 `SpeechTranscriptionParameters` —— qwen3-asr-flash-filetrans 使用单个 `FileUrl`、结果在 `Output.Result` 中；其余模型地址放在 `FileUrls` 中、结果为按文件的 `Output.Results`（Paraformer 支持一个任务提交多个文件）。

```csharp
var task = await dashScopeClient.CreateSpeechTranscriptionTaskAsync(
    new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>()
    {
        Model = "qwen-audio-3.1-asr-flash-filetrans",
        Input = new SpeechTranscriptionInput() { FileUrls = [audioUrl] },
        Parameters = new SpeechTranscriptionParameters()
        {
            LanguageHints = ["zh", "en"], // 不设置则自动检测语种，最多 4 个
            DiarizationEnabled = true, // 说话人分离（仅单声道），句子带 speaker_id
            SpeakerCount = 2 // 可选的说话人数量参考值
        }
    });

DashScopeTask<SpeechTranscriptionOutput, SpeechTranscriptionUsage>? result;
do
{
    await Task.Delay(TimeSpan.FromSeconds(2));
    result = await dashScopeClient.GetSpeechTranscriptionTaskAsync(task.Output.TaskId);
}
while (result.Output.TaskStatus is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);

// 提交多个文件时请检查 SubTaskStatus：只要任一子任务成功，任务状态就是 SUCCEEDED
foreach (var file in result.Output.Results!)
{
    Console.WriteLine($"{file.FileUrl}: {file.SubTaskStatus} -> {file.TranscriptionUrl}");
}
```

###### 音频打标（qwen-audio-3.1-captioner）

音频打标模型为录音（或视频）文件生成标注：按时间段标注语音、音效和背景声，并给出整段录音的场景与情绪描述。它与文件转写模型共用异步端点（`CreateSpeechTranscriptionTaskAsync` + `GetSpeechTranscriptionTaskAsync`），输入使用单个 `FileUrl`，结果由扁平的 `Output.TranscriptionUrl` 返回（24 小时内有效）。设置 `AudioSeparationEnabled` 可以额外把说话人（或歌唱）人声与背景音分离成音轨（仅支持单声道、声道 0）；当检测到的说话人数超过 `AudioSeparationMaxSpk` 时，服务跳过分离，仍返回标注。

```csharp
var task = await dashScopeClient.CreateSpeechTranscriptionTaskAsync(
    new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>()
    {
        Model = "qwen-audio-3.1-captioner",
        Input = new SpeechTranscriptionInput() { FileUrl = audioUrl },
        Parameters = new SpeechTranscriptionParameters()
        {
            ChannelId = [0], // 分离仅处理声道 0
            AudioSeparationEnabled = true, // 把人声与背景音分离
            AudioSeparationMaxSpk = 3 // 检测到的说话人数超过此值时跳过分离
        }
    });

// 按上文方式轮询任务，成功后从 result.Output.TranscriptionUrl（24 小时内有效）下载
// 结果文件，并用 DashScopeDefaults.SerializationOptions 反序列化
var caption = JsonSerializer.Deserialize<SpeechTranscriptionResultFile>(
    await new HttpClient().GetStringAsync(result.Output.TranscriptionUrl!),
    DashScopeDefaults.SerializationOptions)!;

// caption.Transcripts —— 按声道的标注，Text 为标注结果 JSON 字符串，Sentences 为带时间戳的分段
// caption.AudioFiles —— 分离音轨的下载地址（单个多声道 wav，每个声道一条音轨），仅分离时返回
// caption.Usage —— 任务 Token 用量
```

结果文件映射为 `SpeechTranscriptionResultFile`（`FileUrl`、`Properties`、`Transcripts`、`AudioFiles`、`Usage`）。`Transcripts[].Text` 里的标注内容（语音/音效/背景声分段、说话人、场景）以及其中的音轨分离信息（`stems_wav`、`assignment`、`n_stems`、`n_speakers`）见[音频打标文档](https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-audio-asr-captioner-http-api)，需要时对该字符串单独反序列化。

##### 定制热词

通过 `CustomizeVocabularyAsync` 管理定制热词列表，提升领域术语的识别准确率（模型 `speech-biasing`，仅在 workspace 域名上提供服务 —— 与音色复刻 API 一样配置 `WorkspaceId`）。action 决定操作：创建热词列表（`Action = "create_vocabulary"`）、查询列表 / 查询详情 / 更新 / 删除。返回的 id 用于识别请求的 `VocabularyId` 参数，创建时的 `TargetModel` 必须与识别请求使用的模型一致：

```csharp
var created = await dashScopeClient.CustomizeVocabularyAsync(
    new ModelRequest<VocabularyCustomizationInput>
    {
        Model = "speech-biasing",
        Input = new VocabularyCustomizationInput
        {
            Action = "create_vocabulary",
            TargetModel = "fun-asr", // 必须与识别请求使用的模型一致
            Prefix = "myvocab", // 仅数字和小写字母，不超过 10 个字符
            Vocabulary = [new VocabularyWord(Text: "博客园", Weight: 4, Lang: "zh")]
        }
    });
var vocabularyId = created.Output.VocabularyId; // vocab-{prefix}-{id}

// 查询列表（按 prefix 过滤），按 id 查询详情 / 更新 / 删除
var list = await dashScopeClient.CustomizeVocabularyAsync(
    new ModelRequest<VocabularyCustomizationInput>
    {
        Model = "speech-biasing",
        Input = new VocabularyCustomizationInput { Action = "list_vocabulary", Prefix = "myvocab" }
    });
```

热词是 `(Text, Weight, Lang)` 三元组 —— 权重范围 [1, 5]（常用 4），`Lang` 可选（不设置时自动检测语种）。update_vocabulary 会整体替换热词列表；update_vocabulary 和 delete_vocabulary 返回空的 `Output`，热词列表详情（`Status`、`TargetModel`、热词）由 query_vocabulary 返回。

#### 语音合成

通过 `dashScopeClient.CreateSpeechSynthesizerSocketSessionAsync()` 来创建一个语音合成会话。

**注意：使用 using 语句来自动释放会话，或者手动 Dispose 会话，尽量不要重用会话。**

```csharp
using var tts = await dashScopeClient.CreateSpeechSynthesizerSocketSessionAsync("cosyvoice-v3-flash");
var taskId = await tts.RunTaskAsync(
    new SpeechSynthesizerParameters { Voice = "longanhuan_v3", Format = "mp3" });
await tts.ContinueTaskAsync(taskId, "博客园");
await tts.ContinueTaskAsync(taskId, "代码改变世界");
await tts.FinishTaskAsync(taskId);
var file = new FileInfo("tts.mp3");
using var stream = file.OpenWrite();
await foreach (var b in tts.GetAudioAsync())
{
    stream.WriteByte(b);
}

stream.Close();

var tokenUsage = 0;
await foreach (var message in tts.GetMessagesAsync())
{
    if (message.Payload.Usage?.Characters > tokenUsage)
    {
        tokenUsage = message.Payload.Usage.Characters;
    }
}

Console.WriteLine($"audio saved to {file.FullName}, token usage: {tokenUsage}");
break;
```

`GetAudioAsync()` 逐字节输出音频；`GetAudioChunksAsync()` 输出同样的音频，但按块返回（服务端一条消息一块，最多 4096 字节），写文件或流时更快。会话的这些流在连接出错时（例如 SDK 读不懂某个事件而抛出 `JsonException`）会先吐出已收到的内容、再以该异常结束；服务端关闭连接或会话被释放时则正常结束。

该会话同时适用于 cosyvoice 系列和 qwen-audio-3.1-tts / qwen-audio-3.0-tts 系列模型（如 `qwen-audio-3.1-tts-flash`），后者的 sentence-end 和 task-finished 事件会额外返回按 Token 计费的用量（`InputTokens` / `OutputTokens` / `TotalTokens`，与 `Characters` 并列），并支持 opus 输出格式。使用 `Microsoft.Extensions.AI` 时，同一个接口以 `ITextToSpeechClient` 的形式提供（`AsTextToSpeechClient()`，见[ITextToSpeechClient](#itexttospeechclient)），它为每次调用运行一个会话。

##### 声音复刻与声音设计

定制音色通过 `CustomizeVoiceAsync` 管理（模型 `voice-enrollment`，与 qwen-audio-tts HTTP API 一样仅在 workspace 域名上提供服务）：用录音样本复刻音色，或用文本描述设计音色（`Action = "create_voice"`），以及音色的查询列表 / 查询详情 / 更新 / 删除。`VoiceCustomizationInput` 的哪些成员必选取决于 action；设计音色的试听音频以 base64 形式返回在 `Output.PreviewAudio`：

```csharp
// 用录音样本复刻音色（公网 url 或 base64 data uri）
var clone = await dashScopeClient.CustomizeVoiceAsync(
    new ModelRequest<VoiceCustomizationInput, IVoiceCustomizationParameters>
    {
        Model = "voice-enrollment",
        Input = new VoiceCustomizationInput
        {
            Action = "create_voice",
            TargetModel = "qwen-audio-3.1-tts-flash",
            Prefix = "myvoice",
            Audio = "https://your-audio-url.wav",
            LanguageHints = new List<string> { "zh" }
        }
    });
var clonedVoiceId = clone.Output.VoiceId; // 后续合成时作为 voice 使用

// 用文本描述设计音色，试听音频以 base64 wav 返回
var design = await dashScopeClient.CustomizeVoiceAsync(
    new ModelRequest<VoiceCustomizationInput, IVoiceCustomizationParameters>
    {
        Model = "voice-enrollment",
        Input = new VoiceCustomizationInput
        {
            Action = "create_voice",
            TargetModel = "cosyvoice-v3.5-plus",
            VoicePrompt = "沉稳的中年男性，音色低沉浑厚",
            PreviewText = "各位听众朋友们大家好，欢迎收听本期节目",
            Prefix = "announcer",
            LanguageHints = new List<string> { "zh" }
        },
        Parameters = new VoiceCustomizationParameters { SampleRate = 24000, ResponseFormat = "wav" }
    });
File.WriteAllBytes(
    "preview.wav",
    Convert.FromBase64String(design.Output.PreviewAudio!.Data!));

// 查询音色列表（按前缀过滤）、查询详情 / 更新 / 删除按 voice id
var list = await dashScopeClient.CustomizeVoiceAsync(
    new ModelRequest<VoiceCustomizationInput, IVoiceCustomizationParameters>
    {
        Model = "voice-enrollment",
        Input = new VoiceCustomizationInput { Action = "list_voice", Prefix = "myvoice" }
    });
```

创建的音色需要经过审核：`Status` 为 DEPLOYING 表示审核中，OK 表示可用，UNDEPLOYED 表示未通过。MiniMax 音色的复刻在共享域名上进行：调用 `GetMultimodalGenerationAsync`，设置 `MultimodalInput.Action = "voice_clone"`、样本 url（`AudioUrl`）、全局唯一的 `VoiceId` 和试听文本 `Text`（试听按合成价格计费）；试听音频返回在 `Output.DemoAudio`。MiniMax 音色无法通过这些接口管理（查询 / 更新 / 删除）。

非实时语音合成模型——qwen3-tts和 MiniMax 语音合成（如 `MiniMax/speech-2.8-hd`）——使用多模态生成 HTTP 接口而非 WebSocket 会话：

```csharp
// qwen3-tts，非流式：响应携带完整 wav 文件的下载 url
var response = await dashScopeClient.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>
    {
        Model = "qwen3-tts-flash",
        Input = new MultimodalInput
        {
            Text = "你好，我是千问。",
            Voice = "Cherry",
            LanguageType = "Chinese"
        }
    });
Console.WriteLine($"音频下载地址（24 小时内有效）：{response.Output.Audio!.Url}");

// qwen3-tts，流式：中间帧携带 base64 wav 分片，可边合成边播放
await foreach (var frame in dashScopeClient.GetMultimodalGenerationStreamAsync(
                   new ModelRequest<MultimodalInput, IMultimodalParameters>
                   {
                       Model = "qwen3-tts-flash",
                       Input = new MultimodalInput { Text = "你好，我是千问。", Voice = "Cherry" }
                   }))
{
    if (frame.Output.Audio?.Data is { Length: > 0 } data)
    {
        PlayAudio(Convert.FromBase64String(data)); // wav，24 kHz 16 bit 单声道
    }
}

// MiniMax 语音合成，非流式：响应携带 hex 编码的 mp3 音频
var minimaxResponse = await dashScopeClient.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>
    {
        Model = "MiniMax/speech-2.8-hd",
        Input = new MultimodalInput
        {
            Text = "你好，我是千问。",
            VoiceSetting = new MinimaxVoiceSetting { VoiceId = "male-qn-qingse", Emotion = "happy" },
            AudioSetting = new MinimaxAudioSetting { Format = "mp3", SampleRate = 32000 }
        }
    });
File.WriteAllBytes("minimax-tts.mp3", Convert.FromHexString(minimaxResponse.Output.Data!.Audio!));
```

qwen-audio-tts 系列模型（如 `qwen-audio-3.1-tts-flash`）另有 HTTP 调用模式：`GetSpeechSynthesisAsync` / `GetSpeechSynthesisStreamAsync`，全部参数（音色、格式、采样率、语速、音调、seed、`LanguageHints`、`Instruction`、AIGC 标识、`HotFix` 等）都在 `SpeechSynthesisInput` 上。与上面的 API 不同，该端点只在 workspace 子域名上提供服务，需要配置 `WorkspaceId`（与 API Key 同地域）：

```csharp
builder.Services.AddDashScopeClient("your-api-key", workspaceId: "your-workspace-id");

// 非流式：响应携带完整音频文件的下载 url
var response = await dashScopeClient.GetSpeechSynthesisAsync(
    new ModelRequest<SpeechSynthesisInput>
    {
        Model = "qwen-audio-3.1-tts-flash",
        Input = new SpeechSynthesisInput
        {
            Text = "我家的后面有一个很大的花园。",
            Voice = "longanhuan_v3.1",
            Format = "wav",
            SampleRate = 24000
        }
    });
Console.WriteLine($"音频下载地址（24 小时内有效）：{response.Output.Audio!.Url}");

// 流式：句子事件携带 base64 音频分片，最终帧携带 url
await foreach (var frame in dashScopeClient.GetSpeechSynthesisStreamAsync(
                   new ModelRequest<SpeechSynthesisInput>
                   {
                       Model = "qwen-audio-3.1-tts-flash",
                       Input = new SpeechSynthesisInput
                       {
                           Text = "我家的后面有一个很大的花园。",
                           Voice = "longanhuan_v3.1",
                           Format = "wav",
                           WordTimestampEnabled = true
                       }
                   }))
{
    if (frame.Output.Audio?.Data is { Length: > 0 } data)
    {
        PlayAudio(Convert.FromBase64String(data));
    }

    if (frame.Output.Type == "sentence-end")
    {
        // 开启 WordTimestampEnabled 后，字级时间戳在 frame.Output.Sentence.Words
    }
}
```

同一端点还支持 qwen-audio-*-tts-next 系列模型（如 `qwen-audio-3.1-tts-next`）的音频生成：用 `TextPrompt` 描述要生成的音频（参考音频按顺序以 `@voice1` / `@voice2` / `@voice3` 引用），可选传入最多 3 条 `References`；播客场景单次最多生成 240 秒，其他场景 120 秒：

```csharp
// 用两条参考音频生成双人对话
var response = await dashScopeClient.GetSpeechSynthesisAsync(
    new ModelRequest<SpeechSynthesisInput>
    {
        Model = "qwen-audio-3.1-tts-next",
        Input = new SpeechSynthesisInput
        {
            TextPrompt = "@voice1 说：“今天阳光真好。”@voice2 回答：“我们去公园吧。”",
            References = new List<SpeechSynthesisReference>
            {
                new() { AudioUrl = "https://your-reference-1.wav" },
                new() { AudioUrl = "https://your-reference-2.wav" }
            },
            Format = "wav",
            SampleRate = 48000,
            Channels = 2
        }
    });
Console.WriteLine($"音频下载地址（24 小时内有效）：{response.Output.Audio!.Url}，时长 {response.Output.Audio.Duration}s");
```

#### 实时语音对话（Qwen-Audio-Realtime）

qwen-audio-3.x-realtime 模型（plus / flash）是全双工语音助手：流入用户音频，服务端以流水线方式跑 VAD / ASR / LLM / TTS，并流式返回回复文本和音频。用 `CreateAudioChatSocketSessionAsync` 创建会话：

```csharp
using var chat = await dashScopeClient.CreateAudioChatSocketSessionAsync("qwen-audio-3.1-realtime-plus");
await chat.UpdateSessionAsync(
    new AudioChatSession
    {
        Voice = "longanqian", // 3.1 plus 默认 longanqian_v3.1
        SpeechRate = 1.2f, // 输出语速，[0.5, 2.0]，默认 1.0
        Instructions = "你是一个乐于助人的助手。", // 会话级系统提示词
        InputAudioTranscription = new AudioChatTranscription
        {
            // ASR 即时热词（词 -> 权重 1-5，50 为超级热词）；重新传入即整体覆盖，传空清空
            Corpus = new AudioChatTranscriptionCorpus
            {
                Vocabulary = new Dictionary<string, int> { ["博客园"] = 5, ["代码改变世界"] = 50 }
            }
        },
        TurnDetection = new AudioChatTurnDetection
        {
            Type = "server_vad", // 或 "smart_turn" / "smart_turn_v2"：无语义的声音（"嗯"、"啊"）不会触发对话轮，
                                 // smart_turn_v2 对对话上下文理解更好，适合多人场景
            Threshold = 0.5f, // server_vad、smart_turn、smart_turn_v2 均生效
            SilenceDurationMs = 500 // 仅 server_vad 生效
        }
        // 改设 TurnDetection = null 进入 push-to-talk 模式：用 CommitAudioAsync() 提交音频，
        // 再用 CreateResponseAsync() 手动触发推理
    });

// 边发音频边消费事件（见下），然后发送音频
await using var audio = File.OpenRead("speech.pcm"); // 裸 pcm，16kHz 16bit 单声道
await chat.AppendAudioAsync(audio);
```

server_vad / smart_turn 模式下服务端自动检测语音边界并触发推理：ASR 中间结果经 `conversation.item.input_audio_transcription.delta` 事件到达（`Text` 是已确定部分、`Stash` 是暂定的剩余部分），流式的回复文本和音频经 `response.audio_transcript.delta` / `response.audio.delta`（base64 pcm，24kHz —— 也可通过 `GetAudioAsync()` 获取解码后的字节流，或通过 `GetAudioChunksAsync()` 按块获取）到达，一轮以 `response.done` 结束：

```csharp
var consuming = Task.Run(async () =>
{
    // ReSharper disable once AccessToDisposedClosure
    await foreach (var e in chat.GetEventsAsync())
    {
        switch (e.Type)
        {
            case "conversation.item.input_audio_transcription.delta":
                Console.WriteLine($"听到：{e.Text}{e.Stash}");
                break;
            case "response.audio_transcript.delta":
                Console.WriteLine($"说：{e.Delta}");
                break;
        }
    }
});
await using var file = File.Create("response.pcm");
await foreach (var b in chat.GetAudioAsync())
{
    file.WriteByte(b);
}
```

注意：使用 smart_turn 或 smart_turn_v2 时，语音结束后要继续追加音频 —— 实时麦克风流天然如此，而上面代码发送的录音则不然：服务端只根据语音之后收到的音频来判断一轮结束，所以追加在语音结束后就停止的话，这一轮永远不会结束（追加 4 秒静音即可）。server_vad 模式不受影响。

#### 实时语音智能体（Qwen-Audio-Live）

qwen-audio-3.1-live 是实时语音智能体入口：支持全双工语音对话（qwen-audio-4.0-realtime-preview 搭配 `turn_detection.type = duplex`，或 qwen-audio-3.1-realtime-flash 走 server_vad 轮次），转写听到和说出的内容，把任务委派给应用（`session.delegation.created` 事件交出任务，应用通过 thinking / instruction / commentary 事件回传）或委派给后台 Responses 模型，并通过 `session.event` 事件请求函数调用。它使用 `/api-ws/v1/live` 端点，该端点只存在于 cn-beijing 的业务空间专属域名——配置 `WorkspaceId`（并使用该业务空间的 API Key）把连接路由过去：

```csharp
using var live = await dashScopeClient.CreateAudioLiveSocketSessionAsync("qwen-audio-3.1-live");

// 从服务端拿到的 session 之后可以改一改再传回去
var session = await live.UpdateSessionAsync(
    new AudioLiveSession
    {
        Model = "qwen-audio-4.0-realtime-preview",
        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
        Instructions = "Hand stock queries over to the app, and tell the user the result.", // 覆盖内置提示词
        Delegation = new AudioLiveDelegation { Type = "client" }, // 或 "responses" 并配置后台模型，见下文
        Tools = new List<AudioLiveTool> // 前台函数，经 session.event 事件请求调用
        {
            new("function", "get_weather", "Look up the current weather.",
                new { type = "object", properties = new { city = new { type = "string" } }, required = new[] { "city" } })
        }
    });

// 回复音频（24 kHz 16 bit 单声道 pcm）和转写在各自的流上到达，流只随会话结束而结束：放到后台读取
var playing = Task.Run(async () =>
{
    // ReSharper disable once AccessToDisposedClosure
    await using var file = File.Create("response.pcm");
    await foreach (var chunk in live.GetAudioChunksAsync())
    {
        await file.WriteAsync(chunk);
    }
});
var answering = Task.Run(async () =>
{
    var executed = new HashSet<string>();
    // ReSharper disable once AccessToDisposedClosure
    await foreach (var e in live.GetEventsAsync())
    {
        switch (e.Type)
        {
            case "session.input_transcript.delta":
                Console.WriteLine($"Heard: {e.Delta}");
                break;
            case "session.output_transcript.delta":
                Console.WriteLine($"Said: {e.Delta}");
                break;
            case "session.event" when e.Event?.Item is { CallId: { } callId, Arguments.Length: > 0 }:
                // 前台模型请求函数调用，同一次调用会通告两遍（output_item.added 和 .done），flash 模型的参数在
                // added 事件之后才流出：等参数完整后只执行一次，用相同的 call_id 回传结果
                if (executed.Add(callId))
                {
                    await live.CreateItemAsync(new AudioLiveItem
                    {
                        Type = "function_call_output",
                        CallId = callId,
                        Output = "{\"weather\":\"sunny\"}"
                    });
                }

                break;
            case "session.delegation.created":
                // 前台模型交出任务：用该事件的 id 回传进度和结果
                var delegationId = e.DelegationId!;
                await live.AppendThinkingAsync(delegationId, "Looking up the stock.");
                await live.AppendCommentaryAsync(delegationId, "There are seven black folding umbrellas left.");
                break;
        }
    }
});

// live 端点按实时消费音频：录音要按麦克风的节奏发送（3200 字节是 16 kHz 16 bit 单声道 pcm 的 100 ms），一次性突发会被丢弃
await using var audio = File.OpenRead("speech.pcm");
var buffer = new byte[3200];
int read;
while ((read = await audio.ReadAsync(buffer)) > 0)
{
    await live.AppendAudioAsync(buffer.AsMemory(0, read));
    await Task.Delay(100);
}

// 给模型留出应答时间，然后结束会话：服务端回应 session.closed（最终用量随之返回），各个流随之结束
await Task.Delay(TimeSpan.FromSeconds(10));
var closed = await live.CloseAsync();
await Task.WhenAll(playing, answering);
Console.WriteLine($"closed after {closed.Usage?.Seconds}s, reason: {closed.Reason}");
```

双工模式下，只要有委派任务挂着，前台模型就会持续推送音频（静音）：回传任务前不要等它的音频停顿，关闭会话前也不要等音频流结束——它只随会话结束。服务端会拒绝会话里没有出现过的 `delegation_id`，也会拒绝带上只读成员（`Id`、`Object` 等）的 session.update，后者 `UpdateSessionAsync` 会自动剔除。

前台函数调用以两个 `session.event` 事件到达（`response.output_item.added` 和 `response.output_item.done`）：qwen-audio-4.0-realtime-preview 两个事件里都带完整的参数，qwen-audio-3.1-realtime-flash 的 added 事件里参数是空的，参数随后在 `response.function_call_arguments.delta` 事件里流出。等参数完整后再执行，并且每个 `call_id` 只执行一次：参数完整之前回传结果会被服务端拒绝（`invalid_value` error 事件）。

输入可以静音和恢复（`MuteInputAudioAsync` / `UnmuteInputAudioAsync`，各自等待回执），文本经 `CreateItemAsync` 输入（用户消息——server_vad 会话会回应，双工会话不会），委派任务的进度、追问和结果通过 `AppendThinkingAsync` / `AppendInstructionAsync` / `AppendCommentaryAsync` 回传，各自等待回执。error 事件只会让它所指的那个调用失败（抛出 400 的 `DashScopeException`），会话仍然可用。

responses 委派模式下，服务端为前台模型自动委派的任务运行后台 Responses 模型（这些 `response.event` 事件带 `delegation_id`），应用也可以主动发起后台生成：输入经 `CreateResponseItemAsync` 提交，`CreateResponseAsync` 触发并等待内层类型为 `response.completed` 的 `response.event` 事件——中间的流式事件在事件流上到达，后台文本在内层 `response.output_text.delta` 事件的 `Delta` 里：

```csharp
await live.UpdateSessionAsync(
    new AudioLiveSession
    {
        Model = "qwen-audio-4.0-realtime-preview",
        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
        Delegation = new AudioLiveDelegation
        {
            Type = "responses",
            Responses = new AudioLiveDelegationResponses
            {
                Model = "qwen4-max",
                Instructions = "Calculate the total price from the unit price and the quantity."
            }
        }
    });
await live.CreateResponseItemAsync(
    new AudioLiveItem
    {
        Type = "message",
        Role = "user",
        Content = new List<AudioLiveItemContent> { new("input_text", "The unit price is 327 yuan, the quantity is 13.") }
    });
var completed = await live.CreateResponseAsync();
Console.WriteLine(completed.Event?.Response?["usage"]); // 后台模型的 Token 用量
```

注意：后台模型请求函数调用时，这次生成以 `response.output_item.done` 内层事件里的函数调用项结束；用 `function_call_output` 项回传结果在编写时被服务端拒绝（`invalid_value` error 事件），见 `docs/probe-notes.md`。

注意：API Key 所属的业务空间与会话所在的不同时，responses 模式需要握手上的 `X-DashScope-WorkSpace` 请求头（SDK 在浏览器之外会自动发送）。浏览器发不出这个请求头，所以 WebAssembly 应用里要使用在会话所属业务空间里创建的 API Key：换成其他业务空间的 Key，服务端会让每个委派任务以 `InternalError` 失败（内层 `delegation.completed` 事件带 `status: failed`）。
### 向量与重排序

#### 文本向量

使用 `GetTextEmbeddingsAsync` 来调用文本向量接口，它是 `Cnblogs.DashScope.Sdk.TextEmbedding` 命名空间里的扩展方法，需要引入这个命名空间。

支持 `text-embedding-v3` / `v4`，以及 qwen3.7 系列：

```csharp
var text = Console.ReadLine();
var response = await dashScopeClient.GetTextEmbeddingsAsync(
    "text-embedding-v4",
    [text],
    new TextEmbeddingParameters() { Dimension = 512, });
var array = response.Output.Embeddings.First().Embedding;
Console.WriteLine("Embedding");
Console.WriteLine(string.Join('\n', array));
Console.WriteLine($"Token usage: {response.Usage?.TotalTokens}");
```

#### 多模态向量

通过 `GetMultimodalEmbeddingsAsync` 把文本、图片和视频向量化到同一向量空间，例如用文本搜索图片或视频，或者反过来。支持的模型（`Dimension` 的可选值，第一个为默认值）：

`Contents` 的每个元素都是一个 `MultimodalEmbeddingContent`：`Text`（`string` 可隐式转换）、`Image`（公网 URL 或 base64 data uri）或 `Video`（公网 URL）。每个元素对应一条向量，`Index` 为其位置，`Type` 为其模态：

```csharp
List<MultimodalEmbeddingContent> candidates =
[
    new(Image: imageUrl1),
    new(Image: imageUrl2),
    new(Video: videoUrl)
];
var response = await dashScopeClient.GetMultimodalEmbeddingsAsync(
    new ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters>
    {
        Model = "tongyi-embedding-vision-plus",
        // 候选只向量化一次，之后用余弦相似度把查询与它们逐一比较
        Input = new MultimodalEmbeddingInput { Contents = candidates }
    });
foreach (var embedding in response.Output.Embeddings)
{
    Console.WriteLine($"{embedding.Index}: {embedding.Type}, {embedding.Embedding.Length} 维");
}
```

把多条内容融合成一条向量的方式因模型而异：

- `tongyi-embedding-vision-*-2026-03-06` 把同一个 content 的多个成员融合成一条 `fused` 类型的向量，如 `new MultimodalEmbeddingContent(Text: "...", Image: imageUrl)`。
- `qwen3-vl-embedding` 设置 `EnableFusion = true` 后把所有 content 融合成一条 `fusion` 类型的向量。
- `qwen2.5-vl-embedding` 始终把所有 content 融合成一条向量。
- 其余模型要求每个 content 只有一个成员。

```csharp
var response = await dashScopeClient.GetMultimodalEmbeddingsAsync(
    new ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters>
    {
        Model = "qwen3-vl-embedding",
        Input = new MultimodalEmbeddingInput
        {
            Contents = ["白色运动鞋，轻量透气，适合跑步和日常穿着", new MultimodalEmbeddingContent(Image: imageUrl)]
        },
        Parameters = new MultimodalEmbeddingParameters { EnableFusion = true } // 把所有 content 融合成一条向量
    });
Console.WriteLine(response.Output.Embeddings.Single().Type); // fusion
```

#### 文本排序

通过 `RerankDocumentsAsync` 按与查询的相关性对向量召回的文档（或其他候选）重新排序，例如挑选出值得交给模型的段落。支持 `qwen3.7-text-rerank`、`qwen3-rerank`、`gte-rerank-v2` 等文本模型，以及可以对图片和视频排序的 `qwen3-vl-rerank`。结果按分数降序返回，每条结果带文档在输入列表中的 `Index` 和 [0, 1] 范围内的 `RelevanceScore`（仅与同一请求内的文档相对，不要跨请求比较）：

```csharp
var response = await dashScopeClient.RerankDocumentsAsync(
    new ModelRequest<TextRerankInput, TextRerankParameters>
    {
        Model = "qwen3-rerank",
        Input = new TextRerankInput
        {
            Query = "什么是文本排序模型？",
            Documents = ["段落 a", "段落 b", "段落 c"]
        },
        Parameters = new TextRerankParameters
        {
            TopN = 2, // 返回排名前 2 的文档，不设置时返回全部
            ReturnDocuments = true, // 在结果中回显文档原文，默认 false
            Instruct = "Given a web search query, retrieve relevant passages that answer the query."
        }
    });
foreach (var result in response.Output.Results)
{
    Console.WriteLine($"{result.Index}: {result.RelevanceScore} {result.Document?.Text}");
}
```

`qwen3-vl-rerank` 还支持图片（公网 URL 或 base64 data uri）和视频（公网 URL），既可以作为查询，也可以作为文档；此时文本文档会和它们一起以 `{"text": ...}` 对象形式发送：

```csharp
var response = await dashScopeClient.RerankDocumentsAsync(
    new ModelRequest<TextRerankInput, TextRerankParameters>
    {
        Model = "qwen3-vl-rerank",
        Input = new TextRerankInput
        {
            Query = new TextRerankContent(Image: imageUrl), // 也可以是文本查询
            Documents =
            [
                "段落",
                new TextRerankContent(Image: imageUrl),
                new TextRerankContent(Video: videoUrl)
            ]
        },
        Parameters = new TextRerankParameters { ReturnDocuments = true, Fps = 0.5f } // Fps：视频抽帧比例
    });
foreach (var result in response.Output.Results)
{
    Console.WriteLine($"{result.RelevanceScore}: {result.Document?.Text ?? result.Document?.Image ?? result.Document?.Video}");
}
```

### 全模态

#### 实时多模态对话（Qwen-Omni-Realtime）

qwen3.8-omni-flash-realtime、qwen3.5-omni-plus-realtime、qwen3.5-omni-flash-realtime 模型可以理解语音、图片（视频帧）和文本，并用语音和文本回答，还支持 Function Calling、远程 MCP 工具和联网搜索。用 `CreateOmniRealtimeSocketSessionAsync` 创建会话（同样是 `/api-ws/v1/realtime` 端点，基于事件的消息）。百炼文档要求 qwen3.8-omni-flash-realtime 使用业务空间专属域名，请在客户端配置 `WorkspaceId`：

```csharp
using var chat = await dashScopeClient.CreateOmniRealtimeSocketSessionAsync("qwen3.8-omni-flash-realtime");
await chat.UpdateSessionAsync(
    new OmniRealtimeSession
    {
        Voice = "Tina", // 默认音色；各模型支持的音色见百炼文档，不受支持的音色会让响应失败
        Instructions = "你是个人助理小云，请你准确且友好地解答用户的问题，始终以乐于助人的态度回应。", // 会话的系统提示词
        TurnDetection = new OmniRealtimeTurnDetection
        {
            Type = "server_vad", // 或 "semantic_vad"：附和声、背景音不会结束一轮对话
            Threshold = 0.5f,
            SilenceDurationMs = 800
        }
        // 改为 TurnDetection = null 即手动模式（按住说话，见下文）
    });

// 一边发送音频一边消费事件（见下文）
await using var audio = File.OpenRead("speech.pcm"); // 裸 pcm，16kHz 16bit 单声道
await chat.AppendAudioAsync(audio);
// 服务端要在一段静音之后才能判断语音结束，而实时麦克风波会持续送来音频：
// 发送录音片段时请持续追加静音，直到响应结束
// AppendImageAsync(frame) 以 base64 jpg 发送视频帧，大约每秒一帧
```

VAD 模式下服务端自己检测语音边界、提交音频并触发响应：识别到的语音通过 `conversation.item.input_audio_transcription.delta` 事件返回（`Text` 是已确认的部分，`Stash` 是可能被修正的临时部分），回复文本通过 `response.audio_transcript.delta` 事件返回，音频通过 `response.audio.delta` 返回（base64 pcm，24kHz，也可以通过 `GetAudioAsync()` 拿到解码后的字节流，或通过 `GetAudioChunksAsync()` 按块获取），一轮对话以携带用量的 `response.done` 结束：

```csharp
var consuming = Task.Run(async () =>
{
    // ReSharper disable once AccessToDisposedClosure
    await foreach (var e in chat.GetEventsAsync())
    {
        switch (e.Type)
        {
            case "conversation.item.input_audio_transcription.delta":
                Console.WriteLine($"Heard: {e.Text}{e.Stash}");
                break;
            case "response.audio_transcript.delta":
            case "response.text.delta": // 纯文本响应，见下文的模态配置
                Console.WriteLine($"Said: {e.Delta}");
                break;
            case "conversation.item.created" when e.Item?.Type == "mcp_approval_request":
                await chat.RespondToMcpApprovalAsync(e.Item.Id); // 同意服务端正在等待审批的 MCP 工具调用
                break;
        }
    }
});
await using var file = File.Create("response.pcm");
await foreach (var b in chat.GetAudioAsync())
{
    file.WriteByte(b);
}
```

手动模式（`TurnDetection = null`，会发送显式的 `turn_detection` null）下，在提交音频并请求响应之前什么都不会发生，适合按住说话的场景。文本输入走的是同一条路——用户消息项：`CreateItemAsync` 传入 `Type: "message"`、`Role: "user"` 和一个 `input_text` 内容，然后 `CreateResponseAsync()`：

```csharp
await chat.UpdateSessionAsync(new OmniRealtimeSession { TurnDetection = null });
await using var audio = File.OpenRead("speech.pcm");
await chat.AppendAudioAsync(audio);
await chat.AppendImageAsync(await File.ReadAllBytesAsync("frame.jpg")); // 可选：本轮的视频帧，需要在音频开始之后发送
var itemId = await chat.CommitAudioAsync(); // 把音频（和图片）变成一条用户消息项
var response = await chat.CreateResponseAsync(); // 在 response.done 处完成，位于流式增量之后
Console.WriteLine(response.Output![0].Content![0].Transcript);
```

##### Function Calling 与 MCP 工具

在会话的 `Tools` 里配置工具：`function` 工具由客户端执行，`mcp` 工具是一个远程 MCP 服务（公网 https，Streamable HTTP），其工具由服务端发现并执行。两者可以同时配置，但都不能和联网搜索（`EnableSearch`）同时开启。需要调用函数的响应会在 output 里带上 `function_call` 项：执行它们、把结果写回会话，然后触发下一个响应：

```csharp
await chat.UpdateSessionAsync(
    new OmniRealtimeSession
    {
        TurnDetection = null,
        Tools = new List<OmniRealtimeTool>
        {
            new(
                Type: "function",
                Function: new OmniRealtimeFunction(
                    "get_current_weather",
                    "当你想查询指定城市的天气时非常有用。",
                    new { type = "object", properties = new { location = new { type = "string" } }, required = new[] { "location" } }))
        }
    });
// ... 追加并提交询问天气的音频，然后：
var response = await chat.CreateResponseAsync();
var call = response.Output!.First(o => o.Type == "function_call");
// 执行函数，然后：
await chat.CreateItemAsync(
    new OmniRealtimeItem { Type = "function_call_output", CallId = call.CallId, Output = "北京今天天气为霾转晴，气温4/-4℃，微风" });
var answer = await chat.CreateResponseAsync();
```

#### 全模态（Qwen-Omni）

Qwen-Omni 模型在一次请求中理解文本、图片、音频和视频。调用哪个端点取决于需要的输出：

| 模型 | 输入 | 输出 |
|---|---|---|
| `qwen3.8-omni-flash` | 文本、图片、音频、视频 | 文本，默认思考，支持函数调用和联网搜索 |
| `qwen3.5-omni-flash`、`qwen3.5-omni-plus` | 文本、图片、音频、视频 | 文本 + 音频 |
| `qwen3-omni-flash`（2027-03-01 下线） | 文本 + 单一其他模态 | 文本 + 音频，思考（`EnableThinking`）与语音二选一 |

**输出文本的理解**走 DashScope 接口，`GetMultimodalGenerationAsync`（流式或非流式）和 `Microsoft.Extensions.AI` 集成的用法与其他多模态模型完全一致。音频放在 `AudioContent` 里（url 或本地文件的字节），`qwen3.8-omni-flash` 的思考过程通过 `ReasoningContent` 返回：

```csharp
var response = await client.GetMultimodalGenerationAsync(new ModelRequest<MultimodalInput, IMultimodalParameters>
{
    Model = "qwen3.8-omni-flash",
    Input = new MultimodalInput
    {
        Messages =
        [
            MultimodalMessage.User(
            [
                MultimodalMessageContent.ImageContent(imageUrl),
                // 本地文件：MultimodalMessageContent.AudioContent(File.ReadAllBytes("meeting.wav"), "audio/wav")
                MultimodalMessageContent.AudioContent(audioUrl),
                MultimodalMessageContent.TextContent("请描述图片内容，并告诉我音频在说什么。")
            ])
        ]
    },
    Parameters = new MultimodalParameters()
});
Console.WriteLine(response.Output.Choices[0].Message.ReasoningContent); // 思考过程
Console.WriteLine(response.Output.Choices[0].Message.Content[0].Text);
```

使用 `Microsoft.Extensions.AI` 时，音频是一个 `UriContent`（媒体类型取自 url 的扩展名）或带 `audio/*` 媒体类型的 `DataContent`：

```csharp
var response = await chatClient.GetResponseAsync(new ChatMessage(ChatRole.User,
[
    new UriContent(new Uri(audioUrl)), new TextContent("这段音频在说什么")
]));
```

**语音输出**只由 OpenAI 兼容端点（`/compatible-mode/v1/chat/completions`）提供，且仅支持流式：非流式请求（`OpenAiCompatibleGetChatCompletionAsync`）只返回文本，音频被丢弃但其 token 仍然计费。模型分段的输出回答，每一段文本之后紧跟读出它的音频；音频增量的载荷是裸 PCM（24 kHz、16 位有符号、单声道）：

```csharp
var chunks = dashScopeClient.OpenAiCompatibleGetChatCompletionStreamAsync(
    new OpenAiCompatibleChatRequest
    {
        Model = "qwen3.5-omni-flash",
        Messages =
        [
            new OpenAiCompatibleChatMessage
            {
                Role = "user", Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: "用一句话介绍博客园。")]
            }
        ],
        Modalities = ["text", "audio"],
        // 音色因模型而异（Qwen3.5-Omni 用 Tina，Qwen3-Omni 用 Cherry），
        // 见百炼文档的音色列表
        Audio = new OpenAiCompatibleChatAudioOptions(Voice: "Tina", Format: "wav"),
        StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true)
    });

var text = new StringBuilder();
var audio = new MemoryStream();
await foreach (var chunk in chunks)
{
    foreach (var choice in chunk.Choices)
    {
        text.Append(choice.Delta?.Content);
        if (choice.Delta?.Audio?.Data is { } data)
        {
            audio.Write(Convert.FromBase64String(data));
        }
    }

    var usage = chunk.Usage; // 出现在最后一个 chunk 中
}

// wav 文件就是在 PCM 前面加 44 字节的文件头
using (var wav = new BinaryWriter(File.Create("answer.wav")))
{
    var pcm = audio.ToArray();
    wav.Write("RIFF"u8);
    wav.Write(36 + pcm.Length);
    wav.Write("WAVEfmt "u8);
    wav.Write(16);
    wav.Write((short)1); // pcm
    wav.Write((short)1); // 单声道
    wav.Write(24000);
    wav.Write(48000); // 每秒字节数
    wav.Write((short)2); // 每个采样的字节数
    wav.Write((short)16); // 每个采样的位数
    wav.Write("data"u8);
    wav.Write(pcm.Length);
    wav.Write(pcm);
}
```

OpenAI 兼容端点的其他 omni 能力也在同一个请求类型上：`ReasoningEffort`（`none` 关闭 `qwen3.8-omni-flash` 的思考，`low` / `medium` / `xhigh` / `max` 限制思考力度）或 `ThinkingBudget`、`video` part（视频的帧列表）和视频的 `Fps`、空间音频的 `UseMultichannel`、`ResponseFormat`，以及通过 `Tools` / `ToolChoice` 的函数调用。模型在 `ToolCalls` 中请求调用工具，用一条 `tool` 消息回答后把对话再发一次：

```csharp
var messages = new List<OpenAiCompatibleChatMessage>
{
    new() { Role = "user", Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: "北京今天天气怎么样？")] }
};
var request = new OpenAiCompatibleChatRequest
{
    Model = "qwen3.8-omni-flash",
    Messages = messages,
    Tools =
    [
        new ToolDefinition("function", new FunctionDefinition("get_weather", "查询指定城市的实时天气",
            new { type = "object", properties = new { city = new { type = "string" } }, required = new[] { "city" } }))
    ],
    ToolChoice = ToolChoice.FunctionChoice("get_weather"), // 强制调用，AutoChoice 则由模型决定
    ReasoningEffort = "none"
};
var completion = await client.OpenAiCompatibleGetChatCompletionAsync(request);
var call = completion.Choices[0].Message.ToolCalls![0]; // finish reason 为 "tool_calls"，Arguments 是 json 字符串
messages.Add(new OpenAiCompatibleChatMessage { Role = "assistant", Content = [], ToolCalls = [call] });
messages.Add(new OpenAiCompatibleChatMessage
{
    Role = "tool", ToolCallId = call.Id,
    Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: "{\"weather\": \"晴\", \"temperature\": \"12℃\"}")]
});
request.ToolChoice = null; // 让模型根据工具的结果回答
Console.WriteLine((await client.OpenAiCompatibleGetChatCompletionAsync(request)).Choices[0].Message.Content);
```

实测 Qwen3.5-Omni 模型同样可以函数调用和联网搜索，尽管百炼文档只为 Qwen3.8-Omni-Flash 描述了这两项能力。`qwen3.8-omni-flash` 的联网搜索（`EnableSearch` 配合 `agent` 策略，也是它唯一接受的策略）仅支持流式，且只在 workspace 子域名上提供，需要用带 `WorkspaceId` 的客户端（见[工作空间与地域](#工作空间与地域)）。它的流以一个 choice 不带 delta 的 chunk 开头：

```csharp
var workspaceClient = new DashScopeClient("your-api-key", workspaceId: "your-workspace-id");
var chunks = workspaceClient.OpenAiCompatibleGetChatCompletionStreamAsync(new OpenAiCompatibleChatRequest
{
    Model = "qwen3.8-omni-flash",
    Messages =
    [
        new OpenAiCompatibleChatMessage
        {
            Role = "user", Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: "请查询今天的日期和星期。")]
        }
    ],
    ReasoningEffort = "none",
    EnableSearch = true,
    SearchOptions = new SearchOptions { SearchStrategy = "agent" },
    StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true)
});
await foreach (var chunk in chunks)
{
    Console.Write(chunk.Choices.FirstOrDefault()?.Delta?.Content);
}
```

通过 DashScope 接口联网搜索时，参数是多模态参数里的 `EnableSearch` / `SearchOptions`，同样仅支持流式：

```csharp
await foreach (var frame in workspaceClient.GetMultimodalGenerationStreamAsync(
                   new ModelRequest<MultimodalInput, IMultimodalParameters>
                   {
                       Model = "qwen3.8-omni-flash",
                       Input = new MultimodalInput
                       {
                           Messages = [MultimodalMessage.User([MultimodalMessageContent.TextContent("请查询今天的日期和星期。")])]
                       },
                       Parameters = new MultimodalParameters
                       {
                           IncrementalOutput = true,
                           EnableSearch = true,
                           SearchOptions = new SearchOptions { SearchStrategy = "agent" }
                       }
                   }))
{
    Console.Write(frame.Output.Choices[0].Message.Content.FirstOrDefault()?.Text);
}
```

网关会用一个只宣告 assistant 角色的默认帧开启这个流。SDK 像读取其他帧一样读取它，无需跳过。

#### 实时音视频翻译（Qwen-Livetranslate-Realtime）

qwen3.5 / qwen3.8-livetranslate-flash-realtime 模型将实时语音（和视频帧）翻译成目标语言。用 `CreateLiveTranslateSocketSessionAsync` 创建会话，配置翻译并流入源音频：

```csharp
using var translator = await dashScopeClient.CreateLiveTranslateSocketSessionAsync("qwen3.8-livetranslate-flash-realtime");
await translator.UpdateSessionAsync(
    new LiveTranslateSession
    {
        InputAudioFormat = "pcm", // 或 opus
        SampleRate = 16000,
        InputAudioTranscription = new LiveTranslateTranscription(
            Model: "qwen3-asr-flash-realtime", Language: "zh"), // Model = null 关闭原文回显
        TurnDetection = new LiveTranslateTurnDetection { Threshold = 0.2f, SilenceDurationMs = 1000 },
        Translation = new LiveTranslateTranslation
        {
            Language = "en", // 目标语种，默认 en
            Corpus = new LiveTranslateCorpus
            {
                // 热词：源词汇始终翻译为指定的目标词汇
                Phrases = new Dictionary<string, string> { ["博客园"] = "Cnblogs" }
            }
        }
    });

// 边发音频边消费事件（见下），然后发送音频并结束
await using var audio = File.OpenRead("speech.pcm");
await translator.AppendAudioAsync(audio);
// AppendImageAsync(frame) 以 base64 jpg 发送视频帧（每秒最多 2 张，仅 qwen3.8）
await translator.FinishAsync(); // 服务端完成剩余翻译后结束会话
```

原文经 `conversation.item.input_audio_transcription.*` 事件到达，译文经 `response.audio_transcript.text` / `.delta` 事件到达（`Text` + `Stash` 累积中间译文，最终译文在 `response.audio_transcript.done` 和 `response.done` 中）；合成译文音频可经 `GetAudioAsync()` 获取，或经 `GetAudioChunksAsync()` 按块获取：

```csharp
await foreach (var e in translator.GetEventsAsync())
{
    switch (e.Type)
    {
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"原文：{e.Transcript}（{e.Language}，{e.Emotion}）");
            break;
        case "response.audio_transcript.done":
            Console.WriteLine($"译文：{e.Transcript}");
            break;
    }
}
```

官方文档里 qwen3.8 模型的配置形状不同：`OutputModalities` 加 `Audio.Input.TurnDetection`（speaker_detection 分离说话人，原文项与译文项经 `PreviousItemId` 关联）；实测（2026-12-06）它同样接受上面的配置。声音复刻（`EnableVoiceClone` + `VoiceCloneOptions.Frequency` never / once / always，`Voice` 设为 "default" 或预复刻的音色 ID）两个模型都支持。Manual 模式（`TurnDetection = null`）下用 `CommitAudioAsync()` 提交缓冲音频，提交后自动触发翻译。

#### 非实时翻译（qwen3-livetranslate-flash）

qwen3-livetranslate-flash 模型（2027-03-01 下线，推荐替代模型 `qwen-mt-uni`，见[全模态翻译（Qwen-MT-Uni）](#全模态翻译qwen-mt-uni)）一次性翻译音频/视频文件。SDK 以通用的 `OpenAiCompatibleGetChatCompletionAsync` / `OpenAiCompatibleGetChatCompletionStreamAsync` 方法暴露该端点（livetranslate 模型仅支持流式）。

```csharp
var chunks = dashScopeClient.OpenAiCompatibleGetChatCompletionStreamAsync(
    new OpenAiCompatibleChatRequest
    {
        Model = "qwen3-livetranslate-flash",
        Messages =
        [
            new OpenAiCompatibleChatMessage
            {
                Role = "user",
                Content =
                [
                    // 音频文件；视频放在 video_url part（Url）中
                    new OpenAiCompatibleChatContentPart(
                        Type: "input_audio",
                        InputAudio: new OpenAiCompatibleChatInputAudio(Data: audioUrl, Format: "wav"))
                ]
            }
        ],
        Modalities = ["text", "audio"], // 音频输出可选，["text"] 也可以
        Audio = new OpenAiCompatibleChatAudioOptions(Voice: "Cherry", Format: "wav"),
        StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true), // 最后一个 chunk 带 usage
        TranslationOptions = new OpenAiCompatibleTranslationOptions(SourceLang: "zh", TargetLang: "en")
    });

var text = new StringBuilder();
await foreach (var chunk in chunks)
{
    text.Append(chunk.Choices[0].Delta?.Content); // 译文，逐段增量
    var audio = chunk.Choices[0].Delta?.Audio?.Data; // base64 wav 增量，开启音频输出时
    var usage = chunk.Usage; // IncludeUsage 时在最后一个 chunk 中
}
```

### 决策模型（System One）

通过 `OpenAiCompatibleGetSystemOneDecisionAsync` 调用决策模型（`decision-model`；也接受预览版 `decision-model-preview`，它将于 2026-12-14 下线）得到结构化的决策结果：一次前向计算即可回答请求中的所有问题，每个问题返回多选一结果、是否判断的概率或评分，并附带概率分布（多选一和评分还有置信度）。模型不生成文本，因此延迟和成本与输出长度无关。适合工单分流、内容审核、智能体路由、结果校验等高频结构化决策场景。

该接口只在 workspace 域名上提供，创建客户端时必须配置 `WorkspaceId`（见[工作空间与地域](#工作空间与地域)），否则服务端返回 404。

```csharp
// 决策模型只在 workspace 域名上提供
var workspaceClient = new DashScopeClient("your-api-key", workspaceId: "your-workspace-id");
var decision = await workspaceClient.OpenAiCompatibleGetSystemOneDecisionAsync(
    new SystemOneDecisionInput
    {
        Model = "decision-model",
        State = new { ticket_id = "T-1001", content = "订单支付后超过 24 小时仍未到账，用户无法继续使用核心服务，要求立即处理。" }, // 文本、对话（数组）或结构化对象
        Questions = new Dictionary<string, SystemOneQuestion>
        {
            // 多选一
            ["department"] = SystemOneQuestion.Choice(
                "应该由哪个团队处理？",
                new Dictionary<string, string>
                {
                    ["billing"] = "支付、退款和账单问题",
                    ["technical"] = "产品故障和集成问题"
                }),
            // 是否判断，答案是“是”的概率
            ["escalate"] = SystemOneQuestion.Noul("是否需要立即通知值班人员？"),
            // 有序量表，等级从低到高
            ["severity"] = SystemOneQuestion.Score(
                "这个问题有多严重？",
                ["轻微问题，不影响功能", "部分功能受影响，但存在替代方案", "核心功能不可用，没有替代方案", "造成严重业务或安全影响"])
        }
    });

var answers = decision.Answers; // 以请求中的问题 id 为键
var department = answers["department"];
Console.WriteLine($"{department.Choice} {department.Confidence:F2}"); // 例如 billing 0.9956
Console.WriteLine(department.Probabilities!["technical"]);            // 例如 0.0022
Console.WriteLine(answers["escalate"].Noul);                          // P(是)，例如 0.9971
Console.WriteLine($"{answers["severity"].Score:F2}");                 // 概率加权的等级索引，例如 2.02
```

答案包含的字段取决于问题类型：`choice` 答案有 `Choice`、`Confidence` 和 `Probabilities`，`noul` 答案只有 `Noul`，`score` 答案有 `Score`、`Confidence`、`Legend`（等级索引到等级描述的映射）和 `Probabilities`。一次请求最多 16 个问题，`choice` 问题最多 255 个选项，`score` 问题 2-255 个等级。虽然接口位于 `/compatible-mode` 路径下，请求失败时抛出的 `DashScopeException` 带的是 DashScope 常规的错误详情。

正式版 `decision-model` 支持图像输入，通过 `Image`、`Images` 或 `Assets` 传入，三者最多设置一个（显式 `null` 也算设置过）。`Image` 和 `Images` 对请求中的所有问题可见，`Assets` 中的图片按 asset ID 的引用位置决定作用域：引用是 `state`（全题共享）或某题 `instructions` / `criteria` 里恰好等于 asset ID 的完整字符串值。图片通过 `Url` 传入公网可访问的 HTTP/HTTPS 图片地址或 `data:image/...` Base64 Data URL，或通过 `DataBase64` 传入图片字节的纯 Base64（不带 Data URL 前缀），支持 JPEG / PNG / WebP：

```csharp
var decision = await workspaceClient.OpenAiCompatibleGetSystemOneDecisionAsync(
    new SystemOneDecisionInput
    {
        Model = "decision-model",
        State = new { ticket_id = "T-1001", content = "用户声称商品已签收，要求核实并放款。" },
        Assets = new Dictionary<string, SystemOneImage>
        {
            // assets 中 type 必填，Image / Images 中可省略
            ["order_page"] = new() { Type = "image", Url = "https://example.com/order.png" },
            // Data URL 放在 Url 里，DataBase64 放不带前缀的纯 Base64
            ["tracking_page"] = new() { Type = "image", Url = "data:image/png;base64,iVBORw0KGgo..." }
        },
        Questions = new Dictionary<string, SystemOneQuestion>
        {
            // 选项描述恰好等于 asset ID 时，图片绑定到该选项
            ["order_status"] = SystemOneQuestion.Choice(
                "根据订单截图判断订单状态。",
                new Dictionary<string, string> { ["pending_delivery"] = "order_page", ["signed"] = "订单已签收" }),
            // instructions 恰好等于 asset ID 时，图片绑定到该题
            ["signed"] = SystemOneQuestion.Noul("tracking_page")
        }
    });
```

每个 asset 至少要被引用一次，否则请求以 `ASSET_UNREFERENCED` 失败，图片不会被静默丢弃。容量限制为每题最多 4 张图、每请求最多 16 张（同一 asset 被多题引用时在每题各计一次）。

### 全模态翻译（Qwen-MT-Uni）

通过 `GetUniTranslationAsync` 使用全模态翻译模型 `qwen-mt-uni` 翻译文本、文档（pdf、docx、pptx、xlsx、txt、html、md）、图片（png、jpg）或音频（mp3、wav），调用会阻塞直到结果返回。文本通过 `SourceTexts` 传入，文件通过公网可访问的 `FileUrl` 传入，二者必须且只能提供一个。文本输入的结果按源文本的顺序返回在 `TranslatedTexts` 中：

```csharp
var response = await dashScopeClient.GetUniTranslationAsync(
    new ModelRequest<UniTranslationInput>
    {
        Model = "qwen-mt-uni",
        Input = new UniTranslationInput
        {
            SourceTexts = ["机器学习正在改变世界。", "全场9折", "这款商品支持七天无理由退换。"],
            SourceLang = "zh", // 不设置则自动识别源语言
            TargetLang = "en",
            Ext = new UniTranslationInputExt
            {
                // 场景和译文风格的提示
                DomainHint = "These sentences are from seller-buyer conversations on a B2C ecommerce platform.",
                // 与其中一项完全相同的源文本保持原样
                Sensitives = ["全场9折"],
                // 引导模型按给定译法翻译的术语
                Glossary = [new UniTranslationGlossaryTerm("机器学习", "ML")]
            }
        }
    });
foreach (var text in response.Output.Data.TranslatedTexts)
{
    Console.WriteLine(text);
}
```

文件输入会返回同格式的译文文件（图片为 jpg，音频为 mp3），地址在 `TranslatedFileUrl` 中，是带签名、24 小时有效的 URL：

```csharp
var response = await dashScopeClient.GetUniTranslationAsync(
    new ModelRequest<UniTranslationInput>
    {
        Model = "qwen-mt-uni",
        Input = new UniTranslationInput
        {
            FileUrl = "https://example.com/image-with-text.jpg",
            TargetLang = "zh",
            Ext = new UniTranslationInputExt
            {
                // URL 没有可识别后缀时用它指定格式：image、pdf、docx、audio 等
                FormatHint = "image",
                Config = new UniTranslationConfig
                {
                    // 跳过图片主体（如人物、商品、Logo）上的文字
                    ImageSegment = true
                }
            }
        }
    });
Console.WriteLine(response.Output.Data.FileType); // strings、document、image 或 audio
Console.WriteLine($"Translated file url: {response.Output.Data.TranslatedFileUrl}");
```

大文档、长音频的处理需要数分钟，会超过 `HttpClient` 的默认超时：请用 `CreateUniTranslationTaskAsync` 提交异步任务（请求与同步调用相同），再轮询 `GetUniTranslationTaskAsync`：

```csharp
var task = await dashScopeClient.CreateUniTranslationTaskAsync(
    new ModelRequest<UniTranslationInput>
    {
        Model = "qwen-mt-uni",
        Input = new UniTranslationInput
        {
            FileUrl = "https://example.com/document.pdf",
            TargetLang = "en"
        }
    });

DashScopeTask<UniTranslationOutput, UniTranslationUsage>? result;
do
{
    await Task.Delay(TimeSpan.FromSeconds(10));
    result = await dashScopeClient.GetUniTranslationTaskAsync(task.Output.TaskId!);
}
while (result.Output.TaskStatus is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);

// 翻译失败（如文件无法下载）时任务状态同样是 Succeeded
if (result.Output.Success == false)
{
    Console.WriteLine($"Translation failed: {result.Output.Message}");
}
else
{
    Console.WriteLine($"Translated file url: {result.Output.Data?.TranslatedFileUrl}");
}
```

## 模型推理

### 吞吐预留

吞吐预留为基础模型购买输入和输出吞吐量，通过专属的模型代码调用：预留容量内的调用不计费，超出部分按溢出策略处理。它和部署共用路由，所以用 `CreateDeploymentAsync` 加 `Plan = "ptu"` 创建，并从创建时开始计费。

```csharp
var reservation = await client.CreateDeploymentAsync(new DashScopeCreateDeploymentRequest
{
    ModelName = "qwen3.7-flash-2026-07-15",
    Plan = "ptu",
    ServiceTier = "ptu_fast",
    ChargeType = "post_paid",
    PtuCapacity = new DashScopePtuCapacity(200000, 20000) // 最小容量：输入 200 kTPM，输出 20 kTPM
});
var code = reservation.Output.DeployedModel;    // 用这个代码调用模型
var instance = reservation.Output.InstanceId;   // 购买吞吐的容量实例
var operation = reservation.Output.OperationId; // 购买操作，需要轮询

// 等购买完成，之后预留进入运行状态
DashScopeCapacityOperation finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetCapacityOperationAsync(code, operation!);
} while (finished.Output.OperationStatus == "PROCESSING");

// 释放实例即停止计费。之后还需要停止并删除预留本身。
await client.DeleteCapacityInstanceAsync(code, instance!, reason: "done");
```

### 批量推理

使用 `OpenAiCompatibleUploadFileAsync`、`OpenAiCompatibleCreateBatchAsync`、`OpenAiCompatibleGetBatchAsync`、`OpenAiCompatibleListBatchesAsync` 和 `OpenAiCompatibleCancelBatchAsync` 管理批量推理。

批量推理 API 允许你将多个请求放在一个 JSONL 文件中提交进行异步处理，适用于大规模任务场景。

#### 上传文件并创建批量推理

```csharp
var client = new DashScopeClient("your-api-key");

// 准备 JSONL 内容
var jsonl =
    """
    {"custom_id":"1","method":"POST","url":"/v1/chat/ds-test","body":{"model":"batch-test-model","messages":[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":"你好！有什么可以帮助你的吗？"}]}}
    {"custom_id":"2","method":"POST","url":"/v1/chat/ds-test","body":{"model":"batch-test-model","messages":[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":"What is 2+2?"}]}}
    """;
using var stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonl));

// 上传文件，purpose 设为 "batch"
var inputFile = await client.OpenAiCompatibleUploadFileAsync(stream, "batch_input.jsonl", "batch");

// 创建批量推理
var batch = await client.OpenAiCompatibleCreateBatchAsync(new DashScopeCreateBatchRequest()
{
    InputFileId = inputFile.Id.Value,
    CompletionWindow = "24h", // 支持 "h"（小时）和 "d"（天），范围：24h 到 336h
    Endpoint = "/v1/chat/ds-test", // 可选 /v1/chat/completions、/v1/embeddings 或 /v1/chat/ds-test
    Metadata = new DashScopeBatchMetadata()
    {
        DsName = "我的批量推理",             // 可选，最多 100 字符
        DsDescription = "任务描述",          // 可选，最多 200 字符
        DsBatchFinishCallback = "https://example.com/callback" // 可选回调地址
    }
});
```

#### 轮询任务状态并获取结果

```csharp
// 轮询批量推理状态
batch = await client.OpenAiCompatibleGetBatchAsync(batch.Id);
Console.WriteLine($"状态: {batch.Status}"); // validating, in_progress, completed, failed, expired, cancelling, cancelled

// 任务完成后下载输出文件
if (batch.Status == "completed" && batch.OutputFileId != null)
{
    await using var result = await client.OpenAiCompatibleGetFileContentAsync(batch.OutputFileId);
    using var streamReader = new StreamReader(result);
    var content = await streamReader.ReadToEndAsync();
    // 或者另存为文件
    // using var fileStream = new FileStream($"{batch.OutputFileId}.jsonl", FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
    // await result.CopyToAsync(fileStream);
}
```

#### 查询和取消批量推理

```csharp
// 查询批量推理列表，支持可选过滤条件
var batches = await client.OpenAiCompatibleListBatchesAsync(
    limit: 20,
    dsName: "关键词"); // 按名称搜索

// 取消批量推理
var cancelled = await client.OpenAiCompatibleCancelBatchAsync(batchId);
```

#### 清理文件

```csharp
// 不再需要时删除已上传的文件
var deletion = await client.OpenAiCompatibleDeleteFileAsync(fileId);
```

### 模型部署

`CreateDeploymentAsync`（`POST /api/v1/deployments`）把模型发布为在线服务。`Plan` 决定服务方式和计费方式：`mu`（模型单元，按部署运行的小时数计费）、`lora`（高效微调模型的共享 LoRA 部署：部署免费，调用按 Token 计费）、`ptu`（吞吐预留，见[吞吐预留](#吞吐预留)）、`ptu_v2`（预置吞吐）、`dtu`（独占吞吐，预付费）和 `mr`（智能路由，见[智能路由](#智能路由)）。先查目录，拿到可部署的模型和它们的部署模板：

```csharp
var catalog = await client.ListDeployableModelsAsync(
    modelSource: "custom", version: "v1.0");
// 模型单元部署传目录模板的 DeploySpec（调优模型的 LoRA 部署则传 plan "lora" 和 capacity 1，且免费）
var deployment = await client.CreateDeploymentAsync(new DashScopeCreateDeploymentRequest
{
    ModelName = "text-embedding-v4",
    Plan = "mu",
    DeploySpec = "MU5",
    Capacity = 1
});

// 部署需要 5 到 10 分钟，轮询到运行状态
DashScopeDeployment running;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    running = await client.GetDeploymentAsync(deployment.Output.DeployedModel);
} while (running.Output.Status is "PENDING" or "DEPLOYING" or "STARTING");
Console.WriteLine(running.Output.DeployedModel); // 调用时使用的模型代码
```

### 智能路由

智能路由服务把每次调用路由到备选模型之一，路由方式由创建时所选路由模型版本的策略决定：`EFFECT_FIRST`（效果优先）或 `COST_FIRST`（成本优先）。它和部署共用路由，所以用 `CreateDeploymentAsync` 加 `Plan = "mr"` 创建：既不需要模型也不需要模板，创建后立即可用，按 Token 后付费。先查询路由模型版本，拿到路由配置的取值：

```csharp
var versions = await client.ListRoutingModelVersionsAsync();
var version = versions.Output.RouteModelVersions[0]; // 最新版本

var router = await client.CreateDeploymentAsync(new DashScopeCreateDeploymentRequest
{
    Name = "my-router",
    Plan = "mr",
    RoutingConfig = new DashScopeRoutingConfig
    {
        RouteModelVersion = version.RouteModelVersion,
        Strategy = "EFFECT_FIRST",
        CandidateModelIds = ["qwen3.8-flash", "glm-5.3"]
    }
});
Console.WriteLine(router.Output.DeployedModel); // auto-model-...，调用时作为 model 传入

// 整体替换路由配置：三个字段全部必填，服务保持运行，仅 RUNNING 状态可编辑
await client.UpdateDeploymentAsync(router.Output.DeployedModel, new DashScopeUpdateDeploymentRequest
{
    RoutingConfig = new DashScopeRoutingConfig
    {
        RouteModelVersion = version.RouteModelVersion,
        Strategy = "COST_FIRST",
        CandidateModelIds = ["qwen3.8-flash", "glm-5.3"]
    }
});

// 详情查询会回答路由版本里已下线的模型，创建和列表响应不带它们
var detail = await client.GetDeploymentAsync(router.Output.DeployedModel);
Console.WriteLine(detail.Output.RoutingConfig!.OfflineModelIds!.Count);

await client.DeleteDeploymentAsync(router.Output.DeployedModel); // RUNNING 状态可直接删除
```

## 模型训练

### 模型调优

`CreateFineTuneJobAsync`（`POST /api/v1/fine-tunes`）创建调优任务。该端点服务于文本生成、图像生成、视频生成和语音生成模型的微调，以及 facechain 人物写真模型（参见[人物写真（FaceChain）](#人物写真facechain)）。训练按消耗的 Token 计费，且仅华北2（北京）地域提供该 API。文本生成和语音合成模型通过 `TrainingDatasets` 传入数据集，图像生成、视频生成模型和 facechain 则通过 `TrainingFileIds` 传入文件 id 或 URL。请先用 `UploadFilesAsync` 以 `fine-tune` 用途上传训练文件：

```csharp
var job = await client.CreateFineTuneJobAsync(new DashScopeCreateFineTuneJobRequest
{
    Model = "qwen3-8b",
    TrainingType = "sft",
    TrainingDatasets = [new DashScopeFineTuneDataset("file_id", FileId: fileId)],
    HyperParameters = new Dictionary<string, object?>
    {
        ["n_epochs"] = 1, ["batch_size"] = 32, ["max_length"] = 8192, ["learning_rate"] = "1.6e-5"
    },
    FinetunedOutputSuffix = "suffix"
});
```

管理任务：

```csharp
// 轮询到任务离开待开始、排队、运行和取消中状态
DashScopeFineTuneJob finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetFineTuneJobAsync(job.Output.JobId);
} while (finished.Output.Status is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Queuing
         or DashScopeTaskStatus.Running or DashScopeTaskStatus.Canceling);
Console.WriteLine($"调优后的模型: {finished.Output.FinetunedOutput}，消耗 Token: {finished.Output.Usage}");

// 训练日志：从第 `offset + 1` 行起读取 `line` 行，最多 1000 行，默认 100 行
var log = await client.GetFineTuneJobLogsAsync(job.Output.JobId, offset: 0, line: 100);
Console.WriteLine($"共 {log.Output.Total} 行，读取到 {log.Output.Logs.Count} 行");

// 账号下的调优任务，按基础模型过滤并分页
var page = await client.ListFineTuneJobsAsync(model: "qwen3-8b", pageNo: 1, pageSize: 10);

// 取消运行中的任务（已消耗的 Token 仍会计费），再删除任务记录
await client.CancelFineTuneJobAsync(job.Output.JobId);
await client.DeleteFineTuneJobAsync(job.Output.JobId);
```

查看 [快照文件](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.FineTunes.cs) 获得 API 调用参数示例。

### Checkpoint

Checkpoint 是调优任务训练过程中保存的模型参数快照。`ListFineTuneJobCheckpointsAsync`（`GET /api/v1/fine-tunes/{jobId}/checkpoints`）列出它们，按步数从大到小排列：

```csharp
var checkpoints = await client.ListFineTuneJobCheckpointsAsync(job.Output.JobId);
foreach (var checkpoint in checkpoints.Output)
{
    Console.WriteLine($"{checkpoint.Checkpoint}: {checkpoint.Status} {checkpoint.ModelName}");
}

// 把中间的 checkpoint 发布为可部署模型，然后轮询列表直到它成功
await client.ExportFineTuneJobCheckpointAsync(job.Output.JobId, "checkpoint-12", "my-model");
```

- 任务成功后，最终的 checkpoint 被发布为调优后的模型：它的 `ModelName` 就是任务的 `FinetunedOutput`。中间的 checkpoint 在导出前一直是待处理状态，可部署后才有 `ModelName`。
- 导出在后台进行：checkpoint 会经过处理中状态，并立刻得到模型 ID（`{调优后模型 ID}-c{步数}`），之后才成功（抓包时用了 31 分钟）。`modelName` 只是模型在控制台里的名字，必须唯一。
- checkpoint 在保存两周后过期（`ExpireTime`）。
- 图像和视频生成模型在每个验证间隔用验证集验证 checkpoint。`ListFineTuneJobValidationResultsAsync` 给出生成了预览的 checkpoint，`GetFineTuneJobValidationDetailsAsync` 分页返回预览；预览的 URL 24 小时后过期。

```csharp
var results = await client.ListFineTuneJobValidationResultsAsync(job.Output.JobId);
var details = await client.GetFineTuneJobValidationDetailsAsync(job.Output.JobId, results.Output[0].Checkpoint);
foreach (var preview in details.Output.Items)
{
    Console.WriteLine($"{preview.Prompt}: {preview.ImgPath ?? preview.VideoPath}");
}
```

查看 [快照文件](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.FineTuneCheckpoints.cs) 获得 API 调用参数示例。

### 模型压缩

`CreateModelCompressionJobAsync`（`POST /api/v1/fine-tunes/compress/jobs`）通过量化压缩自定义模型，降低显存占用、提升吞吐。基于可压缩基模的调优模型都能压缩，基模会被拒绝。仅华北2（北京）地域提供该 API。

**创建客户端时要带上业务空间 id**（`new DashScopeClient(apiKey, workspaceId: "...")` 或 `DashScopeOptions.WorkspaceId`）。压缩路由只返回 `X-DashScope-WorkSpace` 请求头所指业务空间里的自定义模型，哪怕是 Key 的默认业务空间也不例外：不带请求头时模板里一个自定义模型都没有，创建任务一律返回 `InvalidParameter`（`Model <模型> is not ready for compression. Only READY custom models can be compressed.`），和模型本身的状态无关。先查模板：

```csharp
var templates = await client.ListModelCompressionTemplatesAsync();
foreach (var custom in templates.Output.CustomModels)
{
    Console.WriteLine($"{custom.Model}: {string.Join(", ", custom.Templates.Select(t => t.TemplateId))}");
}

var job = await client.CreateModelCompressionJobAsync(new DashScopeCreateModelCompressionJobRequest
{
    Model = custom.Model,
    TemplateId = template.TemplateId,
    OutputModelSuffix = "sdk" // 最多 8 个小写字母和数字
});

// 轮询到任务离开待开始、排队、运行和取消中状态
DashScopeModelCompressionJob finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetModelCompressionJobAsync(job.Output.JobId);
} while (finished.Output.Status is "PENDING" or "QUEUING" or "RUNNING" or "CANCELING");
Console.WriteLine($"压缩后的模型: {finished.Output.QuantizedOutput}");

// 日志的分页和调优任务一样；取消针对运行中的任务，删除针对已结束的任务
var log = await client.GetModelCompressionJobLogsAsync(job.Output.JobId, offset: 0, line: 100);
await client.CancelModelCompressionJobAsync(job.Output.JobId); // Output 为 "success"
await client.DeleteModelCompressionJobAsync(job.Output.JobId);  // 压缩出的模型会保留
```

- `Output.BaseModels` 给出可压缩基模，`Output.CustomModels` 给出业务空间里可压缩的自定义模型及其模板。`model` 参数把两者收窄到一个基模或一个自定义模型，传自定义模型的 id 时服务端会直接回显 id 而不是展示名。`lang` 决定名称和描述的语言：`zh-CN`（默认）或 `en-US`。
- 模板的 `HyperParameters` 列出可以覆盖的超参及其类型、范围和默认值；空列表表示没有可覆盖的参数。qwen3.5-flash 的 NVFP4 模板只有一个 `calib_input`，类型是 `select`。
- `Output.QuantizedOutput` 是压缩后模型的 ID（`{基模}-{后缀}-{任务 ID}`），任务创建时就会返回；任务成功后模型才存在，可以像其它模型一样部署。`Output.Usage` 是任务消耗的 GPU 秒数，`Output.Error` 是失败原因，`Output.WorkspaceId` 是任务所属的业务空间。
- `ListModelCompressionJobsAsync` 分页列出任务，每个筛选条件都是可选参数（状态、模型、模板、时间、分页）；`GetModelCompressionJobLogsAsync` 读取日志，分页方式和调优任务相同。
- `CancelModelCompressionJobAsync` 和 `DeleteModelCompressionJobAsync` 不带请求体，`Output` 直接是 `success` 字符串，而调优任务返回的是带状态的对象。删除任务会保留压缩后的模型。

### 模型导入

`CreateModelImportJobAsync`（`POST /api/v1/custom_models/import`）把存放在 OSS 里的 LoRA 模型导入百炼，导入后可以像调优模型一样部署。仅华北2（北京）地域提供该 API。目标 Bucket 需要先打上 `bailian-datahub-access=read` 标签，并完成百炼的服务关联角色 OSS 授权，两步都在控制台完成，参见[百炼文档](https://docs.bailian.console.aliyun.com/zh/model-studio/model-import)：

```csharp
var job = await client.CreateModelImportJobAsync(new DashScopeCreateModelImportJobRequest
{
    ModelName = "qwen3-32b",
    WeightType = "lora",
    StorageInfo = new DashScopeModelImportStorage("my-model-bucket", "models/qwen3-32b-lora/")
});
```

- `ModelName` 是被导入模型所基于的基础模型，只有部分基础模型支持导入（Qwen3、Qwen3-VL、Qwen2.5 和 Qwen2.5-VL）。`WeightType` 为 `lora`：只能导入 LoRA 模型。`Source` 固定为 `oss`。
- `StorageInfo.ObjectKey` 是模型文件所在的路径前缀，`adapter_model.safetensors`、`adapter_config.json` 和 `config.json` 直接放在该目录下，路径以斜杠结尾。
- 轮询 `GetModelImportJobAsync` 直到 `Output.Status` 为 `SUCCESSED`（可用 `Output.ModelName` 部署）或 `FAILED`（原因在 `Output.ErrorCode`）。`WeightType` 只在创建任务时返回。

```csharp
var page = await client.ListModelImportJobsAsync(status: "SUCCESSED");
await client.DeleteModelImportJobAsync(job.Output.JobId); // 只有成功或失败的任务可以删除
```

查看 [快照文件](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.ModelImport.cs) 获得 API 调用参数示例。

## 应用调用

`GetApplicationResponseAsync` 用于进行应用调用。

`GetApplicationResponseStreamAsync` 用于流式调用。

```csharp
var request =
    new ApplicationRequest()
    {
        Input = new ApplicationInput() { Prompt = "Summarize this file." },
        Parameters = new ApplicationParameters()
        {
            TopK = 100,
            TopP = 0.8f,
            Seed = 1234,
            Temperature = 0.85f,
            RagOptions = new ApplicationRagOptions()
            {
                PipelineIds = ["thie5bysoj"],
                FileIds = ["file_d129d632800c45aa9e7421b30561f447_10207234"]
            }
        }
    };
var response = await client.GetApplicationResponseAsync("your-application-id", request);
Console.WriteLine(response.Output.Text);
```

`ApplicationRequest` 默认使用 `Dictionary<string, object?>` 作为 `BizParams` 的类型。

```csharp
var request =
    new ApplicationRequest()
    {
        Input = new ApplicationInput()
        {
            Prompt = "Summarize this file.",
            BizParams = new Dictionary<string, object?>()
            {
                { "customKey1", "custom-value" }
            }
        }
    };
var response = await client.GetApplicationResponseAsync("your-application-id", request);
Console.WriteLine(response.Output.Text);
```

如需强类型支持，可以使用泛型类 `ApplicationRequest<TBizParams>`。
注意 SDK 在 JSON 序列化时使用 `snake_case`。如果你的应用采用其他的命名规则，请使用 `[JsonPropertyName("camelCase")]` 来手动指定序列化时的属性名称。

```csharp
public record TestApplicationBizParam(
    [property: JsonPropertyName("sourceCode")]
    string SourceCode);

var request =
    new ApplicationRequest<TestApplicationBizParam>()
    {
        Input = new ApplicationInput<TestApplicationBizParam>()
        {
            Prompt = "Summarize this file.",
            BizParams = new TestApplicationBizParam("test")
        }
    };
var response = await client.GetApplicationResponseAsync("your-application-id", request);
Console.WriteLine(response.Output.Text);
```

智能体应用通过 `Parameters` 指定本次调用的模型和若干开关（优先级高于控制台配置），通过 `FileList` 传入需要问答的文件 URL：

```csharp
var request =
    new ApplicationRequest()
    {
        Input = new ApplicationInput()
        {
            Prompt = "What is the title of the attached file?",
            FileList = ["https://example.com/report.pdf"]
        },
        Parameters = new ApplicationParameters()
        {
            ModelId = "qwen3.7-plus",
            EnableSystemTime = false,
            EnableWebSearch = true,
            DialogRound = 3,
            EnableThinking = true,
            HasThoughts = true
        }
    };
var response = await client.GetApplicationResponseAsync("your-application-id", request);
Console.WriteLine(response.Output.Text);
```

工作流应用在 `FlowStreamMode` 为 `ApplicationFlowStreamModes.MessageFormatPlus`（所有节点，包括循环、批处理子画布内的节点）或 `ApplicationFlowStreamModes.MessageFormat`（仅流程输出节点或结束节点）时，通过 `Output.WorkflowMessage` 流式返回各节点的执行情况。子画布内的节点在 `ParentNodeId` 中给出所属的循环节点或批处理节点。最后一个 chunk 不带节点消息，只包含最终的 `Text` 和 `Usage`：

```csharp
var request =
    new ApplicationRequest()
    {
        Input = new ApplicationInput() { Prompt = "Say hello to me." },
        Parameters = new ApplicationParameters()
        {
            FlowStreamMode = ApplicationFlowStreamModes.MessageFormatPlus,
            IncrementalOutput = true
        }
    };
await foreach (var chunk in client.GetApplicationResponseStreamAsync("your-application-id", request))
{
    var message = chunk.Output.WorkflowMessage;
    if (message != null)
    {
        Console.WriteLine($"{message.NodeName} ({message.NodeType}): {message.NodeStatus}, {message.Message.Content}");
    }
}
```

## 模型管理

### 模型列表

用 `ListModelsAsync`（`GET /api/v1/models`）查询百炼的模型。每个模型带有它的能力、输入输出模态、特性、价格和 Token 上限，每次调用返回一页：

```csharp
var page = await client.ListModelsAsync(
    capabilities: ["TG", "VU"], // 文本生成或视觉理解
    pageSize: 100);
foreach (var modelInfo in page.Output.Models)
{
    Console.WriteLine($"{modelInfo.Model}: {string.Join(", ", modelInfo.Capabilities)}");
}

Console.WriteLine($"{page.Output.Total} 个模型"); // 递增 pageNo 读取后面的页

// 查询单个模型
var qwen = (await client.ListModelsAsync(model: "qwen3.7-max")).Output.Models[0];
Console.WriteLine($"{qwen.Name} 最多输入 {qwen.ModelInfo.MaxInputTokens} 个 Token，发布于 {qwen.PublishedTime}");
```

- `Model` 精确匹配且区分大小写（`Qwen3.7-Max` 查不到模型）。空值会被服务端忽略并返回整张列表，不需要时请不要设置。
- 三方直供的模型，id 里带厂商前缀（如 `ZHIPU/GLM-5.3`、`xiaomi/mimo-v2.6-pro-ultraspeed`），`InferenceProvider` 是对应的厂商；百炼托管的模型 `InferenceProvider` 为 `aliyun-bailian`。

查看 [快照文件](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.cs) 获得 API 调用参数示例.

查看 [测试](./test) 获得更多 API 使用示例。

### 模型限流

用 `ListModelLimitsAsync`（`GET /api/v1/models/limits`）查询模型的限流配额。每一行带有模型的账号级别限流（`ModelLimit`，账号下所有业务空间共享的总上限）和业务空间级别限流（`WorkspaceLimit`，未设置时为 null）：

```csharp
var page = await client.ListModelLimitsAsync(model: "qwen3.7-plus");
var quota = page.Output.Quotas[0];
Console.WriteLine($"{quota.Model}: 每 {quota.ModelLimit.RequestLimitPeriod} 秒最多 {quota.ModelLimit.RequestLimit} 次请求");
```

用 `UpdateModelLimitsAsync`（`POST /api/v1/models/limits`）更新业务空间级别的限流（QPM/TPM），每次调用 1~200 个模型。合并覆盖（默认）只改动传入的字段，删除会清掉模型的所有业务空间级别限流：

```csharp
// 一次覆盖同时设置 QPM=60、TPM=100000
await client.UpdateModelLimitsAsync(
    [new DashScopeUpdateModelLimit("qwen3.7-plus", RequestLimit: 60, UsageLimit: 100000)]);

// 删除模型的业务空间级别限流
await client.UpdateModelLimitsAsync([new DashScopeUpdateModelLimit("qwen3.7-plus", "DELETE")]);
```

查看 [快照文件](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.cs) 获得 API 调用参数示例.

查看 [测试](./test) 获得更多 API 使用示例。

### 模型授权

用 `ListModelPermissionsAsync`（`GET /api/v1/models/permissions`）查询业务空间的模型授权。默认范围列出业务空间可授权的全部模型，`AuthorizationScope = "AUTHORIZED"` 只列出已授权的：

```csharp
var page = await client.ListModelPermissionsAsync(authorizationScope: "AUTHORIZED", name: "qwen");
foreach (var permission in page.Output.Permissions)
{
    Console.WriteLine($"{permission.Model} ({permission.Name}): inference={permission.Permissions.Inference}");
}
```

用 `UpdateModelPermissionsAsync`（`POST /api/v1/models/permissions`）更新授权，每次调用最多 20 个模型。不设置的字段保持当前授权不变：

```csharp
// 授权 qwen3.7-plus 的推理和微调
await client.UpdateModelPermissionsAsync(
    [new DashScopeUpdateModelPermission("qwen3.7-plus", Inference: true, FineTune: true)]);

// 再取消推理授权
await client.UpdateModelPermissionsAsync([new DashScopeUpdateModelPermission("qwen3.7-plus", Inference: false)]);

// 一键授权：业务空间的全部推理模型，包括之后新增的
await client.UpdateModelPermissionsAsync(accessAllEntities: "OPEN");
```

- `accessAllEntities` 是一键授权开关：`OPEN` 授权全部推理模型（包括之后新增的），`CLOSE` 关闭开关并清空业务空间的所有推理授权，`KEEP`（默认）保持逐模型授权的行为。开关打开期间，逐模型的 `Inference` 修改会被接受但不生效，需要先关闭。

查看 [快照文件](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.cs) 获得 API 调用参数示例。

查看 [测试](./test) 获得更多 API 使用示例。

## 临时 API Key

用 `CreateTemporaryApiKeyAsync`（`POST /api/v1/tokens`）生成短期的临时 API Key，在浏览器、移动 App 等不可信环境中调用模型服务，避免永久 API Key 泄露。临时 Key 继承签发它的 API Key 的全部权限，不能提前删除或吊销，到期后自动失效：

```csharp
var temporaryApiKey = await client.CreateTemporaryApiKeyAsync();     // 60 秒后过期
var temporaryApiKey = await client.CreateTemporaryApiKeyAsync(1800); // 有效期（秒），最大 1800
Console.WriteLine($"{temporaryApiKey.Token} 将于 {temporaryApiKey.ExpiresAt} 过期"); // UNIX 时间戳，单位秒
```

通过自己的后端把 `Token` 下发给不可信的客户端，使用场景参见[百炼文档](https://docs.bailian.console.aliyun.com/zh/model-studio/generate-temporary-api-key)。

## 异步任务回调（EventBridge）

用 `Get*TaskAsync` 轮询任务，每一轮都要消耗一次请求，而且任务查询接口限流 20 QPS。百炼会把每一个处理完的异步任务（无论成功还是失败）上报到事件总线 EventBridge，由 EventBridge 把 `dashscope:System:AsyncTaskFinish` 事件推送到你配置的 HTTP 回调 URL，参见[百炼文档](https://docs.bailian.console.aliyun.com/zh/model-studio/async-task-api)。用 `DashScopeAsyncTaskFinishEvent` 解析回调的请求体：

```csharp
// ASP.NET Core Minimal API，事件用默认的 JSON 选项即可绑定（Deserialize 需要 using System.Text.Json）
app.MapPost("/dashscope/task-callback", async (DashScopeAsyncTaskFinishEvent @event, IDashScopeClient client) =>
{
    // 同一个 URL 上可能还会收到其他事件
    if (@event.Type != "dashscope:System:AsyncTaskFinish")
    {
        return Results.BadRequest();
    }

    var task = @event.Data;
    ImageGenerationOutput output;
    if (task.ContainResult)
    {
        // 事件里已经带着任务查询的结果，按创建任务的模型 API 对应的 Get*TaskAsync 方法的响应类型读取
        output = task.OutputResult!.Value
            .Deserialize<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>>(DashScopeDefaults.SerializationOptions)!.Output;
    }
    else
    {
        // 只查询一次而不必轮询，用创建任务的模型 API 对应的方法
        output = (await client.GetImageGenerationTaskAsync(task.TaskId)).Output;
    }

    Console.WriteLine($"{task.TaskId} 的状态是 {output.TaskStatus}，模型 API {task.UserApiUniqueKey}");
    Console.WriteLine(output.TaskStatus == DashScopeTaskStatus.Failed
        ? $"Task failed: {output.Code} {output.Message}"
        : $"Image URL: {output.Choices?[0].Message.Content[0].Image}");
    return Results.Ok();
});
```
