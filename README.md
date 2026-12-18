# Cnblogs.DashScopeSDK

[![NuGet Version](https://img.shields.io/nuget/v/Cnblogs.DashScope.AI?style=flat&logo=nuget&label=Cnblogs.DashScope.AI)](https://www.nuget.org/packages/Cnblogs.DashScope.AI)
[![NuGet Version](https://img.shields.io/nuget/v/Cnblogs.DashScope.Sdk?style=flat&logo=nuget&label=Cnblogs.DashScope.Sdk&link=https%3A%2F%2Fwww.nuget.org%2Fpackages%2FCnblogs.DashScope.Sdk)](https://www.nuget.org/packages/Cnblogs.DashScope.Sdk)
[![NuGet Version](https://img.shields.io/nuget/v/Cnblogs.DashScope.AspNetCore?style=flat&logo=nuget&label=Cnblogs.DashScope.AspNetCore&link=https%3A%2F%2Fwww.nuget.org%2Fpackages%2FCnblogs.DashScope.AspNetCore)](https://www.nuget.org/packages/Cnblogs.DashScope.AspNetCore)

A non-official DashScope (Bailian) service SDK maintained by Cnblogs.

Visit https://cnblogs.github.io/dashscope-sdk/ for living demos.

## Quick Start

### Console Application

Install NuGet package `Cnblogs.DashScope.Sdk`
```csharp
// The SDK defaults to the Beijing region, pass region if your API key belongs to another region
var client = new DashScopeClient("your-api-key", region: DashScopeRegion.Singapore);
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

### ASP.NET Core Application

Install NuGet package `Cnblogs.DashScope.AspNetCore`

`Program.cs`
```csharp
builder.AddDashScopeClient(builder.Configuration);
```

`appsettings.json`

```json
{
    "DashScope": {
        "ApiKey": "your-api-key",
        "RegionId": "ap-southeast-1"
    }
}
```

Application class:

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

### Using `Microsoft.Extensions.AI`

Install NuGet package `Cnblogs.DashScope.AI` to enable MSEAI support.

```csharp
var chatClient = client.AsChatClient("qwen3.7-plus");
var generator = client.AsEmbeddingGenerator("text-embedding-v4", 1024);
var ttsClient = client.AsTextToSpeechClient("cosyvoice-v3-flash");
var sttClient = client.AsSpeechToTextClient("qwen-audio-3.1-asr-flash-streaming");
var realtimeClient = client.AsRealtimeClient("qwen3.8-omni-flash-realtime");
var imageGenerator = client.AsImageGenerator("qwen-image-3.0");
```

#### IChatClient

Use `AsChatClient` to get an `IChatClient` object.

```csharp
var client = new DashScopeClient("your-api-key", region: DashScopeRegion.Singapore).AsChatClient("qwen4-max");
var completion = await client.GetResponseAsync("hello");
Console.WriteLine(completion.Text);
```

#### IEmbeddingGenerator

`AsEmbeddingGenerator(modelId, dimensions)` sends `EmbeddingGenerationOptions.Dimensions`, the dimensions of the generator when the options name none. The settings the options don't expose (the type of the text, the instruct of the instruct models ...) go into a `TextEmbeddingParameters` returned by `RawRepresentationFactory` or passed as `AdditionalProperties["raw"]`; the members it leaves unset are filled from the options.

The service limits the texts a request may carry (10 for `text-embedding-v3` / `v4`, 20 for the qwen3.7 series, 25 for `text-embedding-v1` / `v2`), so the generator splits the texts of a call into requests of at most 10 texts and sends them one after another. The embeddings come back in the order of the texts, the usage is the sum of the requests, and `AdditionalProperties["RequestId"]` holds the id of the request, or the ids of all the requests in their order when the call took several. A model that takes more texts gets bigger requests through the `maxBatchSize` argument of `AsEmbeddingGenerator()`, or through the `maxBatchSize` additional property of a single request:

```csharp
var generator = client.AsEmbeddingGenerator("qwen3.7-text-embedding", 1024, maxBatchSize: 20);
var embeddings = await generator.GenerateAsync(
    texts,
    new EmbeddingGenerationOptions { AdditionalProperties = new() { ["maxBatchSize"] = 20 } });
```

##### ToolCall

```csharp
var chatClient = client.AsChatClient("qwen3.7-plus").AsBuilder().UseFunctionInvocation().Build();
var options = new ChatOptions()
{
    Tools = [AIFunctionFactory.Create(GetWeather)],
    ToolMode = new AutoChatToolMode(),
    AllowMultipleToolCalls = true,
};
var stream = chatClient.GetStreamingResponseAsync("What's weather today?", options);
await foreach (var chatResponseUpdate in stream)
{
    Console.Write(chatResponseUpdate);
}
```

##### Web search

Add a `HostedWebSearchTool` to `Tools` to let the model use the server-side web search (the `enable_search` parameter, billed per search). The search results come back as `CitationAnnotation`s on the first `TextContent` of the message, on a dedicated `TextContent` when the answer has no text:

```csharp
var options = new ChatOptions { Tools = [new HostedWebSearchTool()] };
var response = await chatClient.GetResponseAsync("杭州西湖最近有什么新闻？", options);
foreach (var citation in response.Messages[0].Contents.OfType<TextContent>().First().Annotations?.OfType<CitationAnnotation>() ?? [])
{
    Console.WriteLine($"{citation.Title}: {citation.Url}");
}
```

To refine the search, pass a `SearchOptions` in the `SearchOptions` additional property of the tool, the way other providers read the settings of a hosted tool; the options are sent as `search_options` (strategy, forced search, sites, time range ...):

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

##### Code interpreter

Add a `HostedCodeInterpreterTool` to `Tools` to let the model write and run Python code on the service (the `enable_code_interpreter` parameter, see [Code Interpreter](#code-interpreter)):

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

##### Multimodal/text routing

The SDK picks the text or the multimodal endpoint automatically by the model of each request (`ChatOptions.ModelId`, or the model passed to `AsChatClient()`).

To force the mapping, set `AdditionalProperties["useVl"]` / `AdditionalProperties["useMaxCompletionTokens"]` to `true` / `false`.

The endpoint can also be fixed for a whole `IChatClient`: set the `useVl` of `AsChatClient(modelId, useVl)` to `true` for the multimodal API and `false` for the text API.

Or turn on `AutoSyncModelList` through `AsChatClient(modelId, options)` to let the SDK sync the model list itself: a model is looked up in the [model list](#model-list) (`GET /api/v1/models?model=<modelId>`) the first time it is used, and it goes to the multimodal API when the service lists it with the `VU` or `Multimodal-Omni` capability and Bailian hosts it.

```csharp
var chatClient = dashScopeClient.AsChatClient(
    "qwen3.7-plus",
    new DashScopeChatClientOptions(AutoSyncModelList: true));
```

#### IHostedFileClient

`AsHostedFileClient()` returns an `IHostedFileClient` over the OpenAI compatible file API of DashScope (`/compatible-mode/v1/files`):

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

DashScope keeps the files of an account in one storage, `HostedFileClientOptions.Scope` has no effect. The storage holds at most 10000 files and 100 GB, files that are not deleted count against both.

Reference an uploaded file in a chat request with a `HostedFileContent`. Only qwen-long (which retires on 2027-03-01) and qwen-doc-turbo (one file per request) read a hosted file: the chat client sends the file ids as a system message (`fileid://{id}`) right before the message that carries them, the way the service injects the file into the context. A leading system message (e.g. `ChatOptions.Instructions`) keeps the model from taking the file for its instructions.

```csharp
var chatClient = dashScopeClient.AsChatClient("qwen-doc-turbo");
var response = await chatClient.GetResponseAsync(
    new ChatMessage(ChatRole.User, [new HostedFileContent(file.FileId), new TextContent("总结这个文件")]),
    new ChatOptions { Instructions = "You are a helpful assistant." });
```

#### ITextToSpeechClient

`AsTextToSpeechClient()` returns an `ITextToSpeechClient` over the speech synthesizer websocket API (`CreateSpeechSynthesizerSocketSessionAsync`), which serves the cosyvoice models and the qwen-audio-tts models.

```csharp
var ttsClient = dashScopeClient.AsTextToSpeechClient("cosyvoice-v3-flash");

// streaming: the audio arrives in DataContent chunks, the last update carries the usage
await foreach (var update in ttsClient.GetStreamingAudioAsync(
                   "博客园成立于2004年，代码改变世界。",
                   new TextToSpeechOptions { VoiceId = "longanhuan_v3", AudioFormat = "mp3", Speed = 1.1f }))
{
    foreach (var audio in update.Contents.OfType<DataContent>())
    {
        await stream.WriteAsync(audio.Data); // audio/mpeg, one update per audio frame of the service
    }
}

// not streaming: the whole audio in one DataContent
var response = await ttsClient.GetAudioAsync("欢迎来到博客园。", new TextToSpeechOptions { VoiceId = "longanhuan_v3", AudioFormat = "wav" });
```

#### ISpeechToTextClient

`AsSpeechToTextClient()` returns an `ISpeechToTextClient` over the real-time speech recognition websocket API (`CreateSpeechRecognitionSocketSessionAsync`), which serves the paraformer-realtime models, fun-asr-realtime and the qwen-audio-*-asr-flash models.

```csharp
var sttClient = dashScopeClient.AsSpeechToTextClient("qwen-audio-3.1-asr-flash-streaming");

// streaming: the recognized sentences arrive while the audio is still being sent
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

// not streaming: one TextContent per recognized sentence
await using var file = File.OpenRead("speech.wav");
var response = await sttClient.GetTextAsync(file, new SpeechToTextOptions { SpeechLanguage = "zh" });
Console.WriteLine(response.Text);
```

#### IRealtimeClient

`AsRealtimeClient()` returns an `IRealtimeClient` over the omni realtime websocket API (`CreateOmniRealtimeSocketSessionAsync`), which serves the qwen3.8-omni-flash-realtime, qwen3.5-omni-plus-realtime and qwen3.5-omni-flash-realtime models: a session understands speech, images and text and answers in speech and text, with function calling, remote MCP tools and web search on top (see [Real-Time Multimodal Conversation](#real-time-multimodal-conversation-qwen-omni-realtime) for the protocol).

```csharp
// UseFunctionInvocation runs the functions the model asks for and writes their results back
var realtimeClient = dashScopeClient.AsRealtimeClient("qwen3.8-omni-flash-realtime").AsBuilder().UseFunctionInvocation().Build();
await using var session = await realtimeClient.CreateSessionAsync(
    new RealtimeSessionOptions
    {
        Instructions = "你是个人助理小云，请你准确且友好地解答用户的问题。",
        Voice = "Tina",
        Tools = [AIFunctionFactory.Create(GetCurrentTime, "get_current_time")],

        // push-to-talk: the client commits the audio and requests the response
        VoiceActivityDetection = new VoiceActivityDetectionOptions { Enabled = false }
    });

// the messages arrive on their own stream: read them from one place while the audio goes out
var answering = Task.Run(async () =>
{
    await foreach (var message in session.GetStreamingResponseAsync())
    {
        switch (message)
        {
            case OutputTextAudioRealtimeServerMessage audio when audio.Type == RealtimeServerMessageType.OutputAudioDelta:
                await speaker.WriteAsync(Convert.FromBase64String(audio.Audio!)); // 24kHz 16bit mono pcm
                break;
            case ResponseCreatedRealtimeServerMessage done when done.Type == RealtimeServerMessageType.ResponseDone:
                Console.WriteLine($"{done.Status}, {done.Usage?.TotalTokenCount} tokens");
                break;
        }
    }
});
await session.SendAsync(new InputAudioBufferAppendRealtimeClientMessage(new DataContent(chunk, "audio/pcm"))); // 16kHz 16bit mono
await session.SendAsync(new InputAudioBufferCommitRealtimeClientMessage());
await session.SendAsync(new CreateResponseRealtimeClientMessage());
```

#### IImageGenerator

`AsImageGenerator()` returns an `IImageGenerator` over the image generation APIs of DashScope.

```csharp
var imageGenerator = dashScopeClient.AsImageGenerator("qwen-image-3.0");

// text to image: one UriContent per image, the urls are valid for 24 hours
var response = await imageGenerator.GenerateImagesAsync(
    "一只在月球上骑自行车的熊猫，水彩风格",
    new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });
foreach (var image in response.Contents.OfType<UriContent>())
{
    Console.WriteLine(image.Uri);
}

// image editing: the original images and the prompt
var edited = await imageGenerator.EditImageAsync(
    new DataContent(await File.ReadAllBytesAsync("cat.png"), "image/png"),
    "给猫戴上一顶红色的帽子");

// the images as bytes instead of urls
var downloaded = await imageGenerator.GenerateImagesAsync(
    "a lighthouse at dawn",
    new ImageGenerationOptions { ResponseFormat = ImageGenerationResponseFormat.Data });
foreach (var image in downloaded.Contents.OfType<DataContent>())
{
    await File.WriteAllBytesAsync("lighthouse.png", image.Data.ToArray());
}
```

You can pass custom parameters via `RawRepresentationFactory`:

```csharp
var response = await imageGenerator.GenerateImagesAsync("a panda riding a bicycle", new ImageGenerationOptions
{
    ImageSize = new Size(1664, 928),
    RawRepresentationFactory = _ => new MultimodalParameters { PromptExtend = false, Watermark = true }
});

// wan2.7-image has a synchronous API and is pinned to the task API here: the generator polls the task until it
// ends, the way it does for the kling / vidu image models that are served asynchronously only. The wanx2.0 / wanx2.1
// text-to-image models (wanx2.1-t2i-turbo among them) read the negative prompt from the raw input, they retire on 2027-03-01.
var drawn = await dashScopeClient
    .AsImageGenerator("wan2.7-image", new DashScopeImageGeneratorOptions { Endpoint = DashScopeImageGenerationEndpoint.ImageGenerationTask })
    .GenerateImagesAsync("a lighthouse at dawn", new ImageGenerationOptions { ImageSize = new Size(1024, 1024) });
```

#### Message roles and author names

The chat client sends the roles `system`, `user`, `assistant` and `tool`, which the DashScope API matches case sensitively. A message of the developer role is sent as a system message. A message of any other role throws a `NotSupportedException`.

```csharp
var response = await chatClient.GetResponseAsync(
[
    new ChatMessage(new ChatRole("developer"), "You are a professional translator."),
    new ChatMessage(ChatRole.User, "hello")
]);
```

The `AuthorName` of a message is ignored: the DashScope API has no name for a message. Put a name into the text of the message when the model is meant to know it.

#### Telemetry

Telemetry is enabled with `UseOpenTelemetry()`:

```csharp
var chatClient = client.AsChatClient("qwen3.7-plus").AsBuilder().UseOpenTelemetry().Build();
```

#### Fallback to raw messages

If you need to use input data or parameters not supported by `Microsoft.Extensions.AI`, you can directly invoke the underlying SDK by passing a raw `TextChatMessage` or `MultimodalMessage` via `RawRepresentation`.

Example(Using `qwen-doc-turbo`)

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

Similarly, to pass unsupported parameters, return a `TextGenerationParameters` (text API) or a `MultimodalParameters` (multimodal API) from `RawRepresentationFactory`, or pass it as the `raw` entry of `AdditionalProperties`. It is the base of the request and the options fill the members it leaves unset, the way other M.E.AI providers (e.g. OpenAI) do. The text API always gets `result_format: message`, the format the response is read in, and the instance is never edited in place, so it can be shared by several requests.

```csharp
// the thinking budget has no ChatOptions property, the temperature has one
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

Similarly, you can also retrieve the raw message from the `RawRepresentation` in the message returned by the model.

Example (Getting the token count for an image when calling `qwen3.7-plus`):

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

## Workspace and Region

Bailian serves different regions with different endpoints. The SDK defaults to the Beijing region (`cn-beijing`). If your API key belongs to another region, specify it via the `region` parameter (or `RegionId` in configuration):

| `DashScopeRegion` | Region ID | Endpoint without workspace |
| ----------------- | --------- | -------------------------- |
| `Beijing` (default) | `cn-beijing` | `https://dashscope.aliyuncs.com` |
| `Singapore` | `ap-southeast-1` | `https://dashscope-intl.aliyuncs.com` |
| `HongKong` | `cn-hongkong` | `https://cn-hongkong.dashscope.aliyuncs.com` |
| `UsEast` | `us-east-1` | workspace required |
| `Germany` | `eu-central-1` | workspace required |
| `Japan` | `ap-northeast-1` | workspace required |

Console application:

```csharp
var client = new DashScopeClient("your-api-key", region: DashScopeRegion.Singapore);
```

ASP.NET Core:

```csharp
builder.Services.AddDashScopeClient("your-api-key", region: DashScopeRegion.Singapore);
```

If you are using a Bailian workspace (业务空间), pass the workspace id together with its region. The SDK then switches to the workspace-specific endpoint `{workspaceId}.{regionId}.maas.aliyuncs.com` and appends the `X-DashScope-WorkSpace` header automatically. Note that the `UsEast`, `Germany` and `Japan` regions do not provide a shared endpoint, a workspace id is required for them:

```csharp
var client = new DashScopeClient(
    "your-api-key",
    workspaceId: "your-workspace-id",
    region: DashScopeRegion.Singapore);
// requests are sent to https://{workspaceId}.ap-southeast-1.maas.aliyuncs.com/api/v1/
```

`appsettings.json`

```json
{
    "DashScope": {
        "ApiKey": "your-api-key",
        "WorkspaceId": "your-workspace-id",
        "RegionId": "ap-southeast-1"
    }
}
```

If you access Bailian through a proxy, set `BaseAddress`/`WebsocketBaseAddress` (or the `baseAddress` parameter) instead. An explicit base address always takes precedence over region and workspace.

### Content Inspection (AI Safety Guardrail)

Bailian supports the `X-DashScope-DataInspection` request header, which further inspects input and output content for violations using the AI safety guardrail. The inspection is disabled by default (the header is not sent). The guardrail service needs to be enabled on your account first, otherwise the API returns `403 Header.AccessDenied`. Not available for Qwen-Audio models.

Enable it for all requests on the client:

```csharp
// Console application
var client = new DashScopeClient("your-api-key")
{
    DataInspection = DataInspectionOptions.CipInputAndOutput
};

// ASP.NET Core
builder.Services.AddDashScopeClient("your-api-key");
builder.Services.Configure<DashScopeOptions>(o => o.DataInspection = DataInspectionOptions.CipInputAndOutput);
```

Or enable/override it on a single request:

```csharp
var completion = await client.GetTextCompletionAsync(new ModelRequest<TextGenerationInput, ITextGenerationParameters>
{
    Model = "qwen3.7-max",
    Input = new TextGenerationInput { Messages = new List<TextChatMessage> { TextChatMessage.User("你好") } },
    Parameters = new TextGenerationParameters { ResultFormat = "message" },
    DataInspection = DataInspectionOptions.CipInput
});
```

Available values are `Disabled` (default), `CipInput`, `CipOutput` and `CipInputAndOutput`. Request level configuration takes precedence over client level configuration, and setting `DataInspectionOptions.Disabled` on a request disables client level inspection for that request.

Client level configuration also applies to the WebSocket API (e.g. CosyVoice), which only supports enabling inspection for both directions at once, so any enabled direction turns on the `X-DashScope-DataInspection` header for WebSocket connections. The header is not sent by default. For a single WebSocket session, pass the `dataInspection` parameter when creating the session; when it differs from the client level configuration, a temporary connection is created for that session only and disposed afterwards.

### Browser (WebAssembly)

The SDK runs in a browser as well (Blazor WebAssembly, or a JavaScript frontend on top of a .NET WebAssembly backend as in the [Interactive Web Sample](#interactive-web-sample)). The API is the same, the platform differs in two points:

- The websocket api of a browser sends no custom header with its handshake. The api key goes into the uri as its `api_key` query parameter there (`wss://dashscope.aliyuncs.com/api-ws/v1/inference/?api_key=...`) instead of the `Authorization` header, which DashScope accepts. The key is visible in the network tools of the browser and in the logs of the proxies on the way: prefer a [temporary API key](#temporary-api-key).
- Data compliance inspection can not be enabled for a websocket connection, the handshake has no header for it: the request fails with a `PlatformNotSupportedException`.

DashScope answers the cross origin requests of a page, so no proxy of your own is needed. A few endpoints answer none, among them the OpenAI compatible endpoint of the [Decision Model](#decision-model-system-one), which can not be called from a browser.

## Not Covered by This SDK

The SDK covers the DashScope API of Bailian. The APIs below are not covered: each of them belongs to a protocol or a product with a client library of its own, which takes the base URL of the workspace instead (`cn-beijing` is the region id, the workspace id is described in [Workspace and Region](#workspace-and-region)):

| API | Use instead |
| --- | --- |
| [OpenAI compatible Responses API](https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-api-via-openai-responses) | The `OpenAI` library, through `Microsoft.Extensions.AI.OpenAI` |
| [Anthropic compatible Messages API](https://docs.bailian.console.aliyun.com/zh/model-studio/anthropic-api-messages) | The `Anthropic` library, the official .NET SDK |
| [OpenAI compatible Agents API (Beta)](https://docs.bailian.console.aliyun.com/zh/model-studio/openai-compatible-agents-api-overview) | The `OpenAI` library has no client for it (2.15.0), the requests go to `https://{workspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1` |
| [Token Plan API](https://docs.bailian.console.aliyun.com/zh/model-studio/token-plan-api-overview) | The Alibaba Cloud SDK: it authenticates with an AccessKey signed by ACS3-HMAC-SHA256, API keys are not accepted |

### OpenAI compatible Responses API

Install NuGet package `Microsoft.Extensions.AI.OpenAI`, which brings the `OpenAI` library.

```csharp
// OPENAI001: the Responses client of the OpenAI library is experimental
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
// without the workspace header the service rejects an API key that is not bound to a business workspace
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

### Anthropic compatible Messages API

Install NuGet package `Anthropic`.

```csharp
using Anthropic;
using Anthropic.Core;
using Microsoft.Extensions.AI;

var anthropic = new AnthropicClient(new ClientOptions
{
    ApiKey = "your-api-key",
    BaseUrl = "https://your-workspace-id.cn-beijing.maas.aliyuncs.com/apps/anthropic"
});
// the model to call, and the maximum number of tokens it may output
IChatClient chatClient = anthropic.AsIChatClient("qwen3.7-plus", 1024);
Console.WriteLine((await chatClient.GetResponseAsync("用一句话介绍博客园。")).Text);
```

## Supported APIs

- [Model Calls](#model-calls)
  - [Text Generation and Visual Understanding](#text-generation-and-visual-understanding) - QWen3, DeepSeek, etc. Supports reasoning/tool calling/web search/translation scenarios
    - [Image and Video Understanding](#image-and-video-understanding) - qwen3.7-plus, qwen3.8-flash, etc. Understands images and videos, with reasoning
      - [Upload file for multimodal usage](#upload-file-for-multimodal-usage)
        - [Limit Upload Speed](#limit-upload-speed)
      - [Image recognition/thinking](#image-recognitionthinking)
        - [Image detail](#image-detail)
    - [Conversation](#conversation)
      - [Quick Start](#quick-start-1)
      - [Explicit Context Cache](#explicit-context-cache)
    - [Thinking Models](#thinking-models)
      - [Streaming Output](#streaming-output)
      - [Limiting Thinking Length](#limiting-thinking-length)
      - [Thinking Summary (qwen4-max)](#thinking-summary-qwen4-max)
    - [Structured Output (JSON Output)](#structured-output-json-output)
    - [Prefix Completion](#prefix-completion)
    - [Tool Calling](#tool-calling) - Function calling, web search, code interpreter and PDF understanding
      - [Function Calling](#function-calling)
      - [Web Search](#web-search-1)
      - [Code Interpreter](#code-interpreter)
      - [PDF understanding](#pdf-understanding) - qwen4-max, qwen3.8-max, qwen3.8-flash etc. read a PDF of a user message (url or bytes)
      - [Agents (Microsoft Agent Framework)](#agents-microsoft-agent-framework)
    - [Specialized Models](#specialized-models) - The models built for one task: long context, document mining, OCR and GUI
      - [Long Context (Qwen-doc-turbo)](#long-context-qwen-doc-turbo)
      - [PPT Generation (Qwen-doc-turbo)](#ppt-generation-qwen-doc-turbo)
      - [OCR](#ocr)
        - [Advanced Recognition](#advanced-recognition)
        - [Key Information Extraction](#key-information-extraction)
        - [Table Parsing](#table-parsing)
        - [Document Parsing](#document-parsing)
        - [Formula Recognition](#formula-recognition)
        - [Text Recognition](#text-recognition)
        - [Multilanguage](#multilanguage)
      - [GUI](#gui)
  - [Vision](#vision) - Image, video, 3D and world generation
    - [Image Generation](#image-generation) - qwen-image-3.0, wan2.7-image, etc. For text-to-image, image editing, portrait style transfer and image translation
      - [Text-to-Image](#text-to-image)
      - [Image Editing](#image-editing)
      - [Text-to-Image (Async Task)](#text-to-image-async-task)
      - [Image Translation](#image-translation)
        - [Portrait Style Transfer](#portrait-style-transfer)
        - [Background Generation](#background-generation)
      - [Portrait (FaceChain)](#portrait-facechain)
    - [Video Generation](#video-generation) - wan2.7/wan3.0, PixVerse, Kling, Vidu, etc. For text-to-video, image-to-video and video editing
    - [3D Generation (Tripo)](#3d-generation-tripo) - Tripo-H3.1/P1.0 3D generation, Gaussian Splat, mesh post-processing and animation
    - [HappyOyster (World Model)](#happyoyster-world-model) - The interactive world model: create and manage worlds, hand out travel tickets, follow the travels and fetch their videos
  - [Speech](#speech) - Speech recognition, speech synthesis and real-time voice conversation
    - [Speech Recognition](#speech-recognition) - Real-time and recorded speech recognition, and custom hotword vocabularies
      - [Real-Time Speech Recognition](#real-time-speech-recognition) - Paraformer, Qwen-Audio ASR. For streaming ASR applications
        - [Qwen3-ASR-Flash-Realtime](#qwen3-asr-flash-realtime)
      - [Recorded Speech Recognition](#recorded-speech-recognition) - Qwen-Audio ASR, Fun-ASR-Flash, qwen3-asr-flash (retires on 2027-03-01). For recorded audio files
        - [qwen3-asr-flash](#qwen3-asr-flash)
        - [Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash](#fun-asr-flash--qwen-audio-3x-asr-flash)
        - [Long audio files (file transcription)](#long-audio-files-file-transcription)
        - [Audio captioning (qwen-audio-3.1-captioner)](#audio-captioning-qwen-audio-31-captioner)
      - [Custom Hotword Vocabularies](#custom-hotword-vocabularies)
    - [Text-to-Speech](#text-to-speech) - CosyVoice, Sambert, etc. For TTS applications
      - [Voice Cloning and Designing](#voice-cloning-and-designing)
    - [Audio Understanding](#audio-understanding)
    - [Real-Time Voice Conversation (Qwen-Audio-Realtime)](#real-time-voice-conversation-qwen-audio-realtime)
    - [Live Voice Agent (Qwen-Audio-Live)](#live-voice-agent-qwen-audio-live)
  - [Embedding and Rerank](#embedding-and-rerank) - Vectorize texts, images and videos, and rerank the documents a vector search recalled
    - [Text Embeddings](#text-embeddings)
    - [Multimodal Embedding](#multimodal-embedding) - tongyi-embedding-vision-plus/flash, qwen3-vl-embedding, qwen2.5-vl-embedding, multimodal-embedding-v1 (the last two retire on 2027-03-01). For embedding texts, images and videos into one vector space
    - [Text Rerank](#text-rerank) - qwen3-rerank, qwen3.7-text-rerank, gte-rerank-v2, qwen3-vl-rerank. For refining the documents recalled by a vector search
  - [Omni-Modal](#omni-modal) - Qwen-Omni and Qwen-Livetranslate: understand text, images, audio and video, answer in text or speech, translate live
    - [Real-Time Multimodal Conversation (Qwen-Omni-Realtime)](#real-time-multimodal-conversation-qwen-omni-realtime)
      - [Function calling and MCP tools](#function-calling-and-mcp-tools)
    - [Qwen-Omni (understanding and speech output)](#qwen-omni-understanding-and-speech-output)
    - [Real-Time Live Translation (Qwen-Livetranslate-Realtime)](#real-time-live-translation-qwen-livetranslate-realtime)
    - [Non-realtime translation (qwen3-livetranslate-flash)](#non-realtime-translation-qwen3-livetranslate-flash)
  - [Decision Model (System One)](#decision-model-system-one) - decision-model. For classification, yes/no judgement and scoring with a single forward pass, without generating text
  - [Omni-Modal Translation (Qwen-MT-Uni)](#omni-modal-translation-qwen-mt-uni) - qwen-mt-uni. For translating texts, documents, images and audio
- [Model Inference](#model-inference) - Throughput reservation, batch inference and model deployment
  - [Throughput Reservation](#throughput-reservation) - Buy input and output throughput for a model under its own model code: capacity instances, scaling, renewal, release and the overflow strategy
  - [Batch](#batch)
    - [Upload File and Create Batch Job](#upload-file-and-create-batch-job)
    - [Poll for Completion and Get Results](#poll-for-completion-and-get-results)
    - [List and Cancel Batches](#list-and-cancel-batches)
    - [Cleanup](#cleanup)
  - [Model Deployment](#model-deployment) - Publish a model as an online service: the catalog of deployable models, the model unit, LoRA, preset and dedicated throughput plans, scale, rate limits, stop, start and delete
  - [Model Routing](#model-routing) - Route every call to one of the candidate models of a routing model version: the versions, the strategies, edit and delete
- [Model Training](#model-training) - Fine-tune, compress and import models, and manage their checkpoints
  - [Fine-Tuning](#fine-tuning) - Create and manage fine-tune jobs of the text, image, video and speech models: datasets, hyper parameters, training log, cancel and delete
  - [Checkpoints](#checkpoints) - The checkpoints of a fine-tune job: list them, export one as a deployable model, read the validation previews of the image and video models
  - [Model Compression](#model-compression) - Compress a full parameter tuned model by quantization: the templates, the job and its log, cancel and delete
  - [Model Import](#model-import) - Import a LoRA model stored in OSS, to deploy it like a fine-tuned one
- [Application Call](#application-call)
- [Model Management](#model-management) - Query the model list, and configure the rate limits and the permissions
  - [Model List](#model-list) - Query the models of Bailian: capabilities, modalities, features, prices and token limits
  - [Model Rate Limits](#model-rate-limits)
  - [Model Permissions](#model-permissions)
- [Temporary API Key](#temporary-api-key) - A short-lived key for calling the models from an untrusted environment (browser, mobile app) without exposing the permanent key
- [Async Task Callback (EventBridge)](#async-task-callback-eventbridge) - Receive the `dashscope:System:AsyncTaskFinish` event on an HTTP callback url instead of polling a task

## Model Calls

<!-- Anchors of the headings that were renamed or split when the outline was aligned with the Bailian docs, kept so that existing links keep working -->
<a id="text-generation"></a>
<a id="long-context-qwen-long"></a>

### Text Generation and Visual Understanding

Use `dashScopeClient.GetTextCompletionAsync` and `dashScopeClient.GetTextCompletionStreamAsync()` to access text generation APIs.

Common models: `qwen3.7-max` (`qwen-plus` and `qwen-max` are served until they retire on 2027-03-01).

The text generation API serves `qwen3.7-max` and the third-party models (deepseek, glm ...) among the current models. The newer qwen models - `qwen3.7-plus`, `qwen3.7-flash`, `qwen3.8-flash`, `qwen3.8-max`, `qwen4-max` - answer it with `400 InvalidParameter: url error`: they are served by the multimodal generation API (`GetMultimodalGenerationAsync` / `GetMultimodalGenerationStreamAsync` with `MultimodalMessage` / `MultimodalParameters`, see [Image and Video Understanding](#image-and-video-understanding)), which offers the same features (thinking, structured output, tool calling, web search). `AsChatClient()` of the `Microsoft.Extensions.AI` integration picks the endpoint by the model.

Basic example (see [Workspace and Region](#workspace-and-region) for client configuration):

```csharp
var client = new DashScopeClient("your-api-key", region: DashScopeRegion.Singapore);
var completion = await client.GetTextCompletionAsync(
    new ModelRequest<TextGenerationInput, ITextGenerationParameters>()
    {
        Model = "qwen3.7-max",
        Input = new TextGenerationInput()
        {
            Messages = new List<TextChatMessage>()
            {
                TextChatMessage.System("You are a helpful assistant"),
                TextChatMessage.User("Who are you?")
            }
        },
        Parameters = new TextGenerationParameters() { ResultFormat = "message" }
    });
Console.WriteLine(completion.Output.Choices![0].Message.Content)
```

`TextGenerationParameters` and `MultimodalParameters` carry the sampling options of the API under their names there, e.g. `Temperature`, `TopP`, `TopK`, `PresencePenalty` and `RepetitionPenalty`; `FrequencyPenalty` is read by `qwen4-max` only.

<a id="multimodal"></a>

#### Image and Video Understanding

Use `GetMultimodalGenerationAsync`/`GetMultimodalGenerationStreamAsync`

##### Upload file for multimodal usage

You can upload file to get an oss link before multimodal usage.

```csharp
await using var video = File.OpenRead("sample.mp4");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.7-plus", video, "sample.mp4");
Console.WriteLine($"File uploaded: {ossLink}");

var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        MultimodalMessageContent.VideoContent(ossLink, fps: 2),
        // MultimodalMessageContent.VideoFrames(links),
        // MultimodalMessageContent.ImageContent(link)
        MultimodalMessageContent.TextContent("这段视频的内容是什么？")
    ]));
```

The form is posted to the file storage of DashScope, which authenticates it by the fields of the upload grant. The HTTP client that posts it carries no api key, like the one that follows the download links of `DownloadFileAsync`: `DashScopeClient` keeps one for all of its instances, and with ASP.NET Core it is the named client `Cnblogs.DashScope.FileStorage`.

###### Limit Upload Speed

You can limit the upload speed for all file upload APIs (`UploadTemporaryFileAsync`, `OpenAiCompatibleUploadFileAsync`, `UploadFilesAsync`) by setting `MaximumUploadSpeed`. The default value is `-1` (no limit).

Console application:

```csharp
var client = new DashScopeClient("your-api-key", region: DashScopeRegion.Singapore);
client.MaximumUploadSpeed = 1024 * 1024; // 1 MB/s
```

ASP.NET Core application (`appsettings.json`):

```json
{
    "DashScope": {
        "ApiKey": "your-api-key",
        "MaximumUploadSpeed": 1048576
    }
}
```

##### Image recognition/thinking

```csharp
var image = await File.ReadAllBytesAsync("Lenna.jpg");
var response = dashScopeClient.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.7-plus",
        Input = new MultimodalInput()
        {
            Messages =
            [
                MultimodalMessage.User(
                [
                    MultimodalMessageContent.ImageContent(image, "image/jpeg"),
                    MultimodalMessageContent.TextContent("她是谁？")
                ])
            ]
        },
        Parameters =
            new MultimodalParameters
            {
                IncrementalOutput = true,
                // EnableThinking = true,
                VlHighResolutionImages = false
            }
    });

// output
var reasoning = false;
await foreach (var modelResponse in response)
{
    var choice = modelResponse.Output.Choices.FirstOrDefault();
    if (choice != null)
    {
        if (choice.FinishReason != "null")
        {
            break;
        }

        if (string.IsNullOrEmpty(choice.Message.ReasoningContent) == false)
        {
            if (reasoning == false)
            {
                reasoning = true;
                Console.WriteLine("<think>");
            }

            Console.Write(choice.Message.ReasoningContent);
            continue;
        }

        if (reasoning)
        {
            reasoning = false;
            Console.WriteLine("</think>");
        }

        Console.Write(choice.Message.Content[0].Text);
    }
}
```

###### Image detail

qwen4-max reads `detail` next to the image: `high` (the default) processes it at the original resolution, up to 16,777,216 pixels; `low` and `auto` cap it at 2,621,440 pixels, which costs fewer input tokens. An explicit `max_pixels` (`MaxPixels`) takes precedence over it.

```csharp
var message = MultimodalMessage.User(
[
    MultimodalMessageContent.ImageContent("https://dashscope.oss-cn-beijing.aliyuncs.com/images/dog_and_girl.jpeg", detail: "low"),
    MultimodalMessageContent.TextContent("这个图片是哪里，请用简短的语言回答")
]);
```

#### Conversation

##### Quick Start

The key is maintaining a `TextChatMessage` array as conversation history.

```csharp
var messages = new List<TextChatMessage>();
messages.Add(TextChatMessage.System("You are a helpful assistant"));
while (true)
{
    Console.Write("User > ");
    var input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Using default input: Who are you?");
        input = "Who are you?";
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
```

##### Explicit Context Cache

A `CacheControl` on a content block marks a cache breakpoint: the service caches everything from the start of the messages up to it, and the next request with the same prefix reads that part from the cache (`Usage.PromptTokensDetails.CachedTokens`). It pays off for a long prompt that is reused: it caches from 1024 tokens on, at most 4 breakpoints take effect, and a cache lives 5 minutes, renewed by every hit. kimi-k3.1-pro, kimi-k3 and qwen4-max also read a lifetime of one hour (`Ttl = "1h"`), the tokens that created the cache are reported by lifetime in `Usage.PromptTokensDetails.CacheCreation`.

```csharp
// a system prompt of at least 1024 tokens, e.g. the instructions of an agent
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

The text generation API takes the breakpoint the same way, on a `TextChatMessageContent` created with the `CacheControlOptions`.

#### Thinking Models

The model's thinking process is stored in a separate `ReasoningContent` property. You can leave it out of the conversation history and only keep the model's reply `Content`; passing it back (`TextChatMessage.Assistant(content, reasoningContent: ...)`) lets the models that read it continue from the earlier thinking: qwen4-max and the qwen3.8 series do by default, the other models with `PreserveThinking = true` in `Parameters`, and where it is read it counts as input tokens.

Some models accept `EnableThinking` to control deep thinking, which can be set in `Parameters`.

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
```

##### Streaming Output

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

Use `client.GetTextCompletionStreamAsync` for streaming output. It's recommended to enable `IncrementalOutput` in `Parameters` for incremental output.

Incremental output:
> Example: ["I love","eating","apples"]

Non-incremental output:
> Example: ["I love","I love eating","I love eating apples"]

Streaming output returns an `IAsyncEnumerable`. Use `await foreach` to iterate, record incremental content, then save to conversation history.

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

##### Limiting Thinking Length

Use `ThinkingBudget` in `Parameters` to limit the model's thinking length.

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
```

##### Thinking Summary (qwen4-max)

With `ThinkingDisplay = "summarized"` the model returns a summary of its thinking in `ReasoningContent`, and the complete thinking as ciphertext in `EncryptedContent` of the message. The default, `full`, is the complete thinking in plain text.

Turn it on in every request, and put the ciphertext back with the assistant message of the history: the model then continues from the thinking of the earlier turns. `PreserveThinking` is on by default for qwen4-max, and the summary (`ReasoningContent`) may be left out of the history. When streaming, the summary arrives as `ReasoningContent` deltas, then the ciphertext arrives once in a frame of its own with an empty `Content`, then the answer follows.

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
        // the ciphertext arrives in one frame, before the answer
        encryptedContent ??= message.EncryptedContent;
    }

    Console.WriteLine();
    // the ciphertext restores the thinking of this turn in the next ones
    messages.Add(MultimodalMessage.Assistant(
        [MultimodalMessageContent.TextContent(reply.ToString())],
        encryptedContent: encryptedContent));
}
```

The ciphertext is opaque: the service silently drops a modified one, and the thinking of that turn is then not restored. `sample/Cnblogs.DashScope.Sample/Multimodal/ThinkingSummarySample.cs` runs two turns of it.

#### Structured Output (JSON Output)

Set `ResponseFormat` (remarks: **not** `ResultFormat`) in `Parameters` to JSON to force JSON output.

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

To make the model strictly follow a given JSON Schema, use `DashScopeResponseFormat.JsonSchema()` with a `DashScopeJsonSchema` (`Strict` is recommended to be `true`).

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

Notes on using `json_schema`:

- Only a few models support `json_schema` (e.g. qwen3.7/qwen3.8 series). Check the [structured output doc](https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-structured-output) before using it, otherwise fall back to `json_object`.
- Among them, qwen3.7-plus / qwen3.7-flash and the qwen3.8 series are called via the multimodal API (`MultimodalParameters`), while qwen3.7-max is called via the text API (`TextGenerationParameters`): the endpoint does not follow the model version.
- Unlike `json_object`, `json_schema` does not require the prompt to contain the word "json".
- In the `IChatClient` (Microsoft.Extensions.AI) integration, when `ChatResponseFormat.ForJsonSchema(...)` is used: whitelisted models (qwen3.7/qwen3.8 series) are automatically mapped to `json_schema`; other models fall back to `json_object` (the schema is ignored). Set `AdditionalProperties["useJsonSchema"]` to `true`/`false` to force the mapping (similar to `useVl`), e.g. when a new model supports `json_schema` before the whitelist is updated. `ChatResponseFormat.Json` is always mapped to `json_object`.

#### Prefix Completion

Place the prefix to complete as an `assistant` message at the end of the `messages` array with `Partial` set to `true`. The model will complete the remaining content based on this prefix.

Deep thinking cannot be enabled in this mode.

The text generation API and the multimodal generation API (qwen3-vl series and the other [supported models](https://docs.bailian.console.aliyun.com/zh/model-studio/partial-mode)) both support the prefix completion.

Text generation:

```cs
var messages = new List<TextChatMessage>
{
    TextChatMessage.User("Complete following C# method."),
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

Multimodal generation, the prefix continues an output from an image input:

```cs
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

#### Tool Calling

##### Function Calling

Provide available tools to the model via `Tools` in `Parameters`. The model returns messages with `ToolCall` properties to invoke tools.

After receiving the message, the server needs to call the corresponding tools and insert results as `Tool` role messages into the conversation history before making another request. The model will summarize the tool call results.

By default, the model calls tools once per turn. To enable multiple tool calls, enable `ParallelToolCalls` in `Parameters`.

```
var tools = new List<ToolDefinition>
{
    new(
        ToolTypes.Function,
        new FunctionDefinition(
            nameof(GetWeather),
            "Get current weather",
            new JsonSchemaBuilder().FromType<WeatherReportParameters>().Build()))
};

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
        ToolChoice = ToolChoice.AutoChoice,
        ParallelToolCalls = true // Model can call multiple tools at once
    }
}
```

##### Web Search

Controlled mainly through `EnableSearch` and `SearchOptions` in `Parameters`.

Example request:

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
            SearchStrategy = "max", // max/turbo - controls number of search results
            EnableCitation = true,  // Add source citations to model reply
            CitationFormat = "[ref_<number>]", // Citation format
            EnableSource = true, // Return search source list in SearchInfo
            ForcedSearch = true, // Force model to search
            EnableSearchExtension = true, // Enable vertical domain search, results in SearchInfo.Extra
            PrependSearchResult = true // First packet contains only search results
        }
    }
};
```

##### Code Interpreter

**This capability is mutually exclusive with Function Call and cannot be used simultaneously.**

Use the `EnableCodeInterpreter` parameter in `Parameters` to allow the model to write code and call an internal code interpreter for calculations.

Example Request:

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

The code that model generated will be included in `chunk.Output.ToolInfo.CodeInterpreter`. The invocation process can be considered part of the reasoning process.

Full example,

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
Reasoning > ... (the model decides to compute the number with the code interpreter)
Assistant > 123的21次方的精确结果是：
**77269364466549865653073473388030061522211723**
为了方便阅读，加上千位分隔符如下：
77,269,364,466,549,865,653,073,473,388,030,061,522,211,723
Usage: in(1036)/out(898)/reasoning(698)/plugins(1)/total(1934)
*/
```

##### PDF understanding

The models qwen4-max, qwen3.8-max, qwen3.8-flash, qwen3.8-27b and kimi-k3.1-pro read a PDF passed in a **user** message of the multimodal API, by a public url or as its bytes: at most 150 MB and 256 pages a file. Every page is parsed and billed (0.02 CNY a page in Beijing), the parsed text and images count as input tokens, and the number of parsed pages comes back in `usage.plugins.pdf_page_parser`.

```csharp
// by url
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

// by bytes: sent as a base64 data uri (a third larger than the file) with the name of the document
var report = await File.ReadAllBytesAsync("report.pdf");
messages[0] = MultimodalMessage.User(
[
    MultimodalMessageContent.FileContent(report, "report.pdf"),
    MultimodalMessageContent.TextContent("What is the release codename written in the document?")
]);
```

`FileContent` takes the `oss://` link of `UploadTemporaryFileAsync` as well, the SDK asks the service to resolve it. A `fileid://` id is no url for it (`file_url must be a valid HTTP or HTTPS URL`) and no other document is read (`Input file must be a valid PDF`): upload those with the purpose `file-extract` and pass the id to qwen-doc-turbo (or qwen-long until it retires on 2027-03-01) as `TextChatMessage.File`, see [Long Context (Qwen-doc-turbo)](#long-context-qwen-doc-turbo).

With `Microsoft.Extensions.AI` the chat client maps a `DataContent` of the media type `application/pdf` to the bytes form (its `Name` names the document, `document.pdf` when it has none) and a `UriContent` to the url form:

```csharp
var chatClient = dashScopeClient.AsChatClient("qwen3.8-flash");
var report = await DataContent.LoadFromAsync("report.pdf");
var response = await chatClient.GetResponseAsync(
    new ChatMessage(ChatRole.User, [report, new TextContent("What is the release codename written in the document?")]));
Console.WriteLine($"{response.Text} (parsed pages: {response.Usage?.AdditionalCounts.GetValueOrDefault("Plugins.PdfPageParser.Count")})");
```

##### Agents (Microsoft Agent Framework)

The `IChatClient` returned by `AsChatClient()` works with [Microsoft Agent Framework](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-agent-framework-overview) (`Microsoft.Agents.AI` NuGet package). The agent keeps the conversation history itself and passes the agent-level persona via `ChatOptions.Instructions`, which this SDK maps to a leading system message; tool calls are executed by the agent loop automatically.

```csharp
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

var chatClient = dashScopeClient.AsChatClient("qwen3.7-plus");
var agent = new ChatClientAgent(
    chatClient,
    instructions: "你是智能助理，可以查询天气和当前时间，回答要简洁。",
    name: "assistant",
    tools: [AIFunctionFactory.Create(GetWeather), AIFunctionFactory.Create(GetNow)]);

// The session carries the conversation history across runs.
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

See `sample/Cnblogs.DashScope.Sample/MsExtensionsAI/AgentExample.cs` for a runnable sample. If you prefer no extra dependency, `ChatOptions.Instructions` + tool messages (`FunctionCallContent`/`FunctionResultContent`) are enough to build a minimal agent loop by hand, see [Function Calling](#function-calling).

#### Specialized Models

##### Long Context (Qwen-doc-turbo)

Upload a document and ask questions about it: `qwen-doc-turbo` reads one hosted file per request (a context of 262,144 tokens), referenced as a system message with `TextChatMessage.File` right before the question. A leading system message keeps the model from taking the file for its instructions:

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

qwen-long took several hosted files in one request; it retires on 2027-03-01, and its recommended replacement qwen4-max does not read hosted files: it is called via the multimodal API, which takes a PDF passed inline instead (see [PDF understanding](#pdf-understanding)).

With `Microsoft.Extensions.AI`, pass the id of an uploaded file as a `HostedFileContent` and upload it with `AsHostedFileClient()`, see [IHostedFileClient](#ihostedfileclient).

`DownloadFileAsync` downloads the content of a stored file whatever its purpose: the result files of batch jobs come from `GET /compatible-mode/v1/files/{file_id}/content`, which serves no other file, every other file from the download link of its detail. `OpenAiCompatibleGetFileContentAsync` calls that content endpoint alone.

```csharp
await using var content = await dashScopeClient.DownloadFileAsync(uploadedFile.Id);
```

`DownloadFromUrlAsync` downloads any resource by the url the service answered, e.g. a generated image. The urls are signed, so the request is made by the HTTP client that carries no api key, the one `DownloadFileAsync` follows the download links with (the named client `Cnblogs.DashScope.FileStorage` with ASP.NET Core). The content comes back as a `DashScopeDownloadStream`, a stream that also tells the media type the response named:

```csharp
await using var image = await dashScopeClient.DownloadFromUrlAsync(response.Output.Choices[0].Message.Content[0].Image);
Console.WriteLine(image.MediaType); // image/png
await image.CopyToAsync(File.Create("image.png"));
```

##### PPT Generation (Qwen-doc-turbo)

Use `qwen-doc-turbo` with the PPT skill to generate a presentation from a document URL or prompt. Pass the document link via `TextChatMessage.DocUrl` and enable the PPT skill through `Parameters.Skill`.

- `DashScopeModelSkill.PptCreative` — generate a presentation in creative mode (no template required).
- `DashScopeModelSkill.PptGeneral(templateId)` — generate in general mode using the given template.

The model emits the slide storyboard in `ReasoningContent`, and the final reply `Content` contains a download URL for the generated `.pptx` file.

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

// reply.ToString() contains the .pptx download URL
```

##### OCR

Base example of OCR

```csharp
// upload file
await using var tilted = File.OpenRead("tilted.png");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.5-ocr", tilted, "tilted.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>();
messages.Add(
    MultimodalMessage.User(
    [
        // set enableRotate to true if your source image is tilted.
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
```

###### Advanced Recognition

When using this task, do not enable streaming. Otherwise, `completion.Output.Choices[0].Message.Content[0].OcrResult.WordsInfo` will be `null`.

In addition to the standard text content, this task also returns the coordinates of the text.

To call this built-in task, set `Parameters.OcrOptions.Task` to `advanced_recognition`. No additional prompt is required.

![](sample/Cnblogs.DashScope.Sample/tilted.png)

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

Output usage:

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

Output:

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

###### Key Information Extraction

When using built-in tasks, it is not recommended to enable streaming; otherwise, `completion.Output.Choices[0].Message.Content[0].OcrResult.KvResult` will be `null`.

To invoke this built-in task, set `Parameters.OcrOptions.Task` to `key_information_extraction`. No additional text information needs to be provided.

You can customize the output JSON format via `Parameters.OcrOptions.TaskConfig.ResultSchema` (with a maximum of 3 levels of nesting). If left blank, all fields will be output by default.

For example, suppose we want to extract objects of the following type from an image (JSON property names should, as much as possible, be based on the text present in the image):

![](sample/Cnblogs.DashScope.Sample/receipt.jpg)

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

Property could be `null` if model failed to extract value for it.
Example request:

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

Consume:

`KvResult` is `JsonElement`，you can deserialize it to any type you desire, or you could just use `Dictionary<string, JsonElement?>` .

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

###### Table Parsing

To invoke this built-in task, set `Parameters.OcrOptions.Task` to `table_parsing`. No additional text information needs to be provided.

This task will extract tables from images and return them in HTML format.

Example:

![](sample/Cnblogs.DashScope.Sample/table.jpg)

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

Return value(Model would wrap the html code in a markdown code fence):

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

###### Document Parsing

To invoke this built-in task, set `Parameters.OcrOptions.Task` to `document_parsing`. No additional text information needs to be provided.

This task read images(usually scanned PDF) and return them in LaTeX format.

Example:

![](sample/Cnblogs.DashScope.Sample/scanned.jpg)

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

Returns:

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

###### Formula Recognition

To invoke this built-in task, set `Parameters.OcrOptions.Task` to `formula_recognition`. No additional text information needs to be provided.

This task read images(like handwriting formulas) and return them in LaTeX format.

Example:

![](sample/Cnblogs.DashScope.Sample/math.jpg)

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

Returns:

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

$$
\begin{align*}
\tilde{G}(x) &= \frac{\alpha}{\kappa}x, \quad \tilde{T}_i = T, \quad \tilde{H}_i = \tilde{\kappa}T, \quad \tilde{\lambda}_i = \frac{1}{\kappa}\sum_{j=1}^{m}\omega_j - z_i, \\
L(\{p_n\}; m^n) + L(\{x^n\}, m^n) + L(\{m^n\}; q_n) &= L(m^n; q_n) \\
I^{m_n} - (L+1) &= z + \int_0^1 I^{m_n} - (L)z \leq x_m | L^{m_n} - (L) |^3 \\
&\leq \kappa\partial_1\psi(x) + \frac{\kappa^3}{6}\partial_2^3\psi(x) - V(x) \psi(x) = \int d^3y K(x,y) \psi(y), \\
\int_{B_{\kappa}(0)} I^{m}(w)^2 d\gamma &= \lim_{n\to\infty} \int_{B_{\kappa}(0)} r\psi(w_n)^2 d\gamma = \lim_{n\to\infty} \int_{B_{\kappa}(y_n)} d\gamma \geq \beta > 0,
\end{align*}
$$

###### Text Recognition

To invoke this built-in task, set `Parameters.OcrOptions.Task` to `text_recognition`. No additional text information needs to be provided.

This task read the images and returns content in plain text(Chinese and English only).

Example:

![](sample/Cnblogs.DashScope.Sample/webpage.jpg)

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

Returns

```plaintext
OpenAI 兼容 DashScope
Python Java curl
```

###### Multilanguage

To invoke this built-in task, set `Parameters.OcrOptions.Task` to `multi_lan`. No additional text information needs to be provided.

This task read the images and returns content in plain text(Support more languages).

![](sample/Cnblogs.DashScope.Sample/multilanguage.jpg)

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

Returns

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

##### GUI

Use `gui-plus` to generate standardized operational information based on screenshots and user intent.

Currently, the main capabilities are implemented through the `System Prompt`, where you can configure the model’s available capabilities and the output JSON format.

Sample system prompt:

```markdown
## 1. Core Role
You are an expert AI Vision Operation Agent. Your task is to analyze computer screenshots, understand user instructions, and then break down the task into single, precise GUI atomic operations.
## 2. [CRITICAL] JSON Schema & Absolute Rules
Your output **must** be a JSON object that strictly adheres to the following rules. **Any deviation will result in failure**.
- **[R1] Strict JSON**: Your response **must** be *and only be* a JSON object. Do not add any text, comments, or explanations before or after the JSON code block.
- **[R2] Strict `thought` Structure**: The `thought` object must contain a single sentence briefly describing your thought process. For example: "The user wants to open the browser. I see the Chrome icon on the desktop, so the next step is to click it."
- **[R3] Precise `action` Value**: The value of the `action` field **must** be an uppercase string defined in `## 3. Toolset` (e.g., `"CLICK"`, `"TYPE"`). No leading/trailing spaces or case variations are allowed.
- **[R4] Strict `parameters` Structure**: The structure of the `parameters` object **must** be **perfectly identical** to the template defined for the selected Action in `## 3. Toolset`. Key names and value types must match exactly.
## 3. Toolset (Available Actions)
### CLICK
- **Description**: Click on the screen.
- **Parameters Template**:
  {
    "x": <integer>,
    "y": <integer>,
    "description": "<string, optional: A short string describing what you are clicking on, e.g., 'Chrome browser icon' or 'Login button'.>"
  }

### TYPE
- **Description**: Type text.
- **Parameters Template**:
{
  "text": "<string>",
  "needs_enter": <boolean>
}

### SCROLL
- **Description**: Scroll the window.
- **Parameters Template**:
{
  "direction": "<'up' or 'down'>",
  "amount": "<'small', 'medium', or 'large'>"
}

### KEY_PRESS
- **Description**: Press a function key.
- **Parameters Template**:
{
  "key": "<string: e.g., 'enter', 'esc', 'alt+f4'>"
}

### FINISH
- **Description**: Task completed successfully.
- **Parameters Template**:
{
  "message": "<string: A summary of the task completion>"
}

### FAILE
- **Description**: Task cannot be completed.
- **Parameters Template**:
{
  "reason": "<string: A clear explanation of the failure reason>"
}

## 4. Thinking and Decision Framework
Before generating each action, strictly follow the following thought-verification process:
**Goal Analysis**: What is the user's ultimate goal?
**Screen Observation (Grounded Observation)**: Carefully analyze the screenshot. Your decisions must be based on visual evidence present in the screenshot. If you cannot see an element, you cannot interact with it.
**Action Decision**: Based on the goal and visible elements, select the most appropriate tool.
**Construct Output**:
a. Record your thought process in the `thought` field.
b. Select an `action`.
c. Precisely copy the `parameters` template for that action and fill in the values.
**Final Verification (Self-Correction)**: Before outputting, perform a final check:
- Is my response pure JSON?
- Is the `action` value correct (uppercase, no spaces)?
- Is the `parameters` structure 100% identical to the template? For example, for `CLICK`, are there separate `x` and `y` keys, and are their values integers?
```

Request:

```csharp
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.System([MultimodalMessageContent.TextContent(SystemPrompt)]),
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(
            "https://img.alicdn.com/imgextra/i2/O1CN016iJ8ob1C3xP1s2M6z_!!6000000000026-2-tps-3008-1758.png"),
        MultimodalMessageContent.TextContent("Open browser")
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

Response:

```csharp
{
  "thought": "用户想打开浏览器，我看到了桌面上的Google Chrome图标，因此下一步是点击它。",
  "action": "CLICK",
  "parameters": {
    "x": 1089,
    "y": 123
  }
}
```

Then you can execute the command that model returns, and reply the screenshot with next intension.

### Vision

#### Image Generation

##### Text-to-Image

Use `GetMultimodalGenerationAsync` with model `qwen-image-3.0` to generate images synchronously.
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
                        MultimodalMessageContent.TextContent("A futuristic cityscape at sunset")
                    })
            }
        },
        Parameters = new MultimodalParameters()
        {
            NegativePrompt = "low resolution, low quality, deformed limbs, distorted fingers, oversaturated, wax figure, lack of facial detail, overly smooth, AI artifacts, chaotic composition, blurry or distorted text.",
            N = 1,
            PromptExtend = true,
            Watermark = false,
            Size = "2048*2048"
        }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

Set `ResponseFormat` to `DashScopeResponseFormat.B64Json` to receive the generated image as a base64 data url (`data:image/png;base64,...`) in `Content[0].Image` instead of the temporary signed url:
```csharp
Parameters = new MultimodalParameters()
{
    ResponseFormat = DashScopeResponseFormat.B64Json,
    Size = "1024*1024"
}
```
Only the sync calls of `qwen-image-3.0`, `qwen-image-3.0-pro`, `qwen-image-2.1-pro` and `qwen-image-2.1-turbo` read this value, async tasks fail with `InvalidParameter` when it is set.

The `wan2.7-image` / `wan2.7-image-pro` models add thinking mode (`ThinkingMode`), color palette control (`ColorPalette`, ratios sum up to 100.00%), sequential image group generation (`EnableSequential`, `n` becomes the max count 1-12) and interactive editing with bounding boxes (`BboxList`, one list of `[x1, y1, x2, y2]` boxes per input image). `wan2.7-image-pro` supports 4K output for text-to-image (2K for editing and groups).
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

The lightweight `z-image-turbo` model generates a single image fast over the same API, with Chinese/English text rendering. `size` defaults to `1024*1536` with total pixels in [512*512, 2048*2048]; note that `prompt_extend` defaults to `false` and is billed higher when enabled — when set to `true` the response also carries the rewritten prompt and the reasoning process (`ReasoningContent`).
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

##### Image Editing

The unified generation-and-editing models (`qwen-image-3.0-pro`, `qwen-image-3.0`, `qwen-image-2.1-pro`, `qwen-image-2.1-turbo`) and the older qwen-image edit models (`qwen-image-2.0-pro`, `qwen-image-2.0`) edit images by instruction through the same multimodal API: 1~3 input images (up to 10 for the qwen-image-2.1 series) followed by one text instruction, generating 1~6 images. When multiple images are provided, the output aspect ratio follows the last one.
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
                    MultimodalMessageContent.ImageContent("<base-image-url>"),
                    MultimodalMessageContent.ImageContent("<style-image-url>"),
                    MultimodalMessageContent.TextContent("Use the city photo in image 1 as the base. Do not change the buildings, streets, vehicles or people. Draw three cartoon figures from image 2 around the building in a flat poster illustration style.")
                ])
            }
        },
        Parameters = new MultimodalParameters()
        {
            NegativePrompt = "low resolution, low quality, chaotic composition",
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
`PromptExtendMode` controls how `PromptExtend` rewrites the prompt: `direct` (default, DPE) or `agent` (APE, text-to-image only, rejected for image editing). The unified models also accept the same message-based input as an async task via `CreateImageGenerationTaskAsync` / `GetImageGenerationTaskAsync`.

To edit a local image, upload it first and pass the returned OSS link:
```csharp
await using var image = File.OpenRead("input.jpg");
var ossLink = await client.UploadTemporaryFileAsync("qwen-image-3.0", image, "input.jpg");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        MultimodalMessageContent.ImageContent(ossLink),
        MultimodalMessageContent.TextContent("Please enhance the clarity of this photo")
    ])
};
var response = await client.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters()
        {
            NegativePrompt = "low resolution, low quality, deformed limbs, distorted fingers, oversaturated, wax figure, lack of facial detail, overly smooth, AI artifacts, chaotic composition, blurry or distorted text.",
            N = 1,
            PromptExtend = true,
            Watermark = false,
            Size = "2048*2048"
        }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

`wan2.6-image` (it retires on 2027-03-01, the recommended replacement is `qwen-image-3.0`) supports image editing with 1~4 reference images, and interleaved text-image output when `EnableInterleave` is set to `true` (streaming only).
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
                        MultimodalMessageContent.ImageContent("<reference-image-1-url>"),
                        MultimodalMessageContent.ImageContent("<reference-image-2-url>")
                    })
            }
        },
        Parameters = new MultimodalParameters() { N = 1, EnableInterleave = false, Size = "1K" }
    });
var url = response.Output.Choices[0].Message.Content[0].Image;
Console.WriteLine($"Generated image url: {url}");
```

The `wan2.5-i2i-preview` model (it retires on 2027-03-01, the recommended replacement is `qwen-image-3.0`) edits images by instruction with up to 3 reference images, keeping subject consistency across images. It runs as an async task and reports the rewritten prompt in the result:
```csharp
var response = await client.CreateImage2ImageSynthesisTaskAsync(
    new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>()
    {
        Model = "wan2.5-i2i-preview",
        Input = new Image2ImageSynthesisInput()
        {
            Prompt = "将图1中的闹钟放置到图2的餐桌的花瓶旁边位置",
            Images = ["<reference-image-1-url>", "<reference-image-2-url>"]
        },
        Parameters = new Image2ImageSynthesisParameters() { N = 1 }
    });
var task = await client.GetImage2ImageSynthesisTaskAsync(response.Output.TaskId);
Console.WriteLine($"Edited image url: {task.Output.Results?[0].Url}, actual prompt: {task.Output.Results?[0].ActualPrompt}");
```

The classic `wanx2.1-imageedit` model edits images through predefined functions via an async task, using the same input type with a `Function`:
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
Available functions include `description_edit`, `description_edit_with_mask` (requires `MaskImageUrl`), `stylization_all`, `stylization_local`, `remove_watermark`, `expand`, `super_resolution`, `colorization`, `doodle` and `control_cartoon_feature`; function-specific parameters like `Strength`, `UpscaleFactor` and the four `*Scale` properties live on `Image2ImageSynthesisParameters`.

The `wanx-sketch-to-image-lite` model (it retires on 2027-03-01, the recommended replacement is `qwen-image-3.0`) turns a doodle/sketch into a complete image via the same task API, taking the sketch url on `SketchImageUrl` (aspect ratio should match the output, white background recommended). `SketchWeight` (0-10, defaults to 10) controls how close the output stays to the sketch; `SketchExtraction = true` extracts sketch edges from an RGB input; `SketchColor` lists the RGB pen-stroke colors when the sketch lines are colored (ignored with `SketchExtraction`):
```csharp
var response = await client.CreateImage2ImageSynthesisTaskAsync(
    new ModelRequest<Image2ImageSynthesisInput, IImage2ImageSynthesisParameters>()
    {
        Model = "wanx-sketch-to-image-lite",
        Input = new Image2ImageSynthesisInput()
        {
            Prompt = "一棵参天大树",
            SketchImageUrl = "<your-sketch-url>"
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

##### Text-to-Image (Async Task)

The unified generation-and-editing models (e.g. `qwen-image-3.0`) and the wan2.7 image models are served as asynchronous tasks as well: create the task with `CreateImageGenerationTaskAsync`, filling the multimodal `Messages` on `ImageGenerationInput`, then poll `GetImageGenerationTaskAsync`:

```csharp
var response = await client.CreateImageGenerationTaskAsync(
    new ModelRequest<ImageGenerationInput, IMultimodalParameters>()
    {
        Model = "qwen-image-3.0",
        Input = new ImageGenerationInput()
        {
            Messages = new List<MultimodalMessage>()
            {
                MultimodalMessage.User([MultimodalMessageContent.TextContent("A futuristic cityscape at sunset")])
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
        Console.WriteLine($"Image URL: {task.Output.Choices?[0].Message.Content[0].Image}");
        break;
    }
    if (task.Output.TaskStatus == DashScopeTaskStatus.Failed)
    {
        Console.WriteLine($"Task failed: {task.Output.Message}");
        break;
    }
    Console.WriteLine($"Task Status: {task.Output.TaskStatus}");
    await Task.Delay(TimeSpan.FromSeconds(10));
    waited += 10;
} while (waited < timeout);
```

`CreateImageSynthesisTaskAsync` / `GetImageSynthesisTaskAsync` with `ImageSynthesisInput` (`Prompt`, `NegativePrompt`) and `ImageSynthesisParameters` is the older protocol of the wanx text-to-image models (`wanx2.0-t2i-turbo`, `wanx2.1-t2i-*`, `wan2.2-t2i-plus`, `wan2.5-t2i-preview`, and `qwen-image-plus`, which retired on 2026-10-10); the wanx models retire on 2027-03-01.

For the legacy wanx style repaint models (they retire on 2027-03-01) the same `ImageGenerationInput` takes `ImageUrl` + `StyleIndex` instead of the `Messages`.

Kling (`kling/kling-v3-image-generation`, `kling/kling-v3-omni-image-generation`, `kling/kling-v4-image-generation`) and Vidu (`vidu/vidu-image_reference2image`, `vidu/vidu-image-pro_reference2image`, `vidu/vidu-image-lite_reference2image`, `vidu/viduq3-fast_reference2image`, `vidu/viduq3.1-fast_reference2image`, `vidu/viduq2-pro_reference2image`, `vidu/viduq2-fast_reference2image`, `vidu/vidu-i2.5-fos_reference2image`, `vidu/vidu-i2.5-solis_reference2image`) image models run on the same task API with optional reference images in the message content. Kling takes `AspectRatio` (16:9 / 9:16 / 1:1; v4 adds `auto` / 2:3 / 3:4 / 4:3 / 3:2 / 21:9) with `Resolution` (1k / 2k, 4k on omni, 2k default plus 4k / 8k on v4) instead of `Size`; `kling-v3-omni` and `kling-v4` additionally generate a storyboard series with `ResultType = "series"` + `SeriesAmount` (2-9 on omni; 2-10 on v4, which also takes `"auto"` / `MultimodalSeriesAmount.Auto` to let the model pick 2-9 images when the task is submitted) and can keep subjects from the Kling subject list via `ElementList` on the input (v4 takes official multi-image subjects only and answers `InvalidParameter` when a reference image carries `ImageType`). When `Watermark` is enabled, `kling-v4` returns a watermarked copy of every image in `WatermarkImage` of the same content item. Vidu takes `Size` / `Seed` and returns one image (`N = 1`), except `viduq3.1-fast`, which pairs `Resolution` (1K / 2K / 4K) with `AspectRatio` (14 values, from 1:8 to 8:1) instead of `Size`, and the vidu-i2.5 models, which generate up to 10 images (`N`, default 1) and additionally take `Quality` (auto / Lite / Std / Pro / Prime / Ultra, default auto), `Background` (auto / opaque / transparent, default auto — when transparent, prefer an `OutputFormat` of png / webp since jpeg has no alpha channel), `OutputFormat` (png / jpeg / webp, default png) and, when a reference image makes the task an image editing one, `Mask` to mark the region of the reference image to edit; the vidu-i2.5 and kling-v4 models report `CreditsConsumed` in the usage.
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
                        MultimodalMessageContent.ImageContent("<reference-image-1-url>"),
                        MultimodalMessageContent.ImageContent("<reference-image-2-url>")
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
// series mode returns all images in the content of the single choice
var urls = task.Output.Choices?[0].Message.Content.Select(c => c.Image).ToList();
Console.WriteLine($"Usage: count({task.Usage?.ImageCount}) size({task.Usage?.Size}) tier({task.Usage?.SR})");
```

Kling long image generation (`kling/kling-v4-long-image-generation`) renders one tall image — an e-commerce product detail page or a webpage design — and is selected with `Skill` (`ecommerce` / `webpage`), optionally with `Length` (`short` / `medium` (default) / `long`, ecommerce only). Ecommerce requires 1-3 product reference images; webpage takes at most one `style` and one `subject` reference image, marked with `ImageType` on the image content and referenced in the prompt as `<<<image_1>>>` etc. `Resolution` takes 1k (default) or 2k, `n` is fixed to 1, the size of the long image is decided by the model, and the usage reports the scene (`Skill`), the length for ecommerce (`Length`) and `CreditsConsumed`:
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
                        MultimodalMessageContent.ImageContent("<product-image-url>")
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

##### Image Translation

Translate the text within an image while preserving the original layout. With `qwen-mt-image-2.0` you can call `GetImage2ImageSynthesisAsync` to translate synchronously - the call blocks until the translated image is ready. The 2.0 model has no language restrictions (any of the 55 supported languages works for both source and target).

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

For `qwen-mt-image` (which retires on 2027-03-01 and requires the source or target language to be Chinese or English), use the async task flow: create the task with `CreateImage2ImageSynthesisTaskAsync` and an `Image2ImageSynthesisInput`, then poll `GetImage2ImageSynthesisTaskAsync` for the result.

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
                // Hint for the scene and translation style of the source text
                DomainHint = "These sentences are from seller-buyer conversations on a B2C ecommerce platform.",
                // Terms that should be filtered out before translation
                Sensitives = ["基础"],
                // Predefined translations for specific terms
                Terminologies = [new Image2ImageSynthesisInputExtTerm("一体化", "Unified")],
                Config = new Image2ImageSynthesisConfig()
                {
                    // Skip translation for the main subject in the image, like people/product/logo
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
        Console.WriteLine($"Translated image URL: {task.Output.ImageUrl}");
        break;
    }
    if (task.Output.TaskStatus == DashScopeTaskStatus.Failed)
    {
        Console.WriteLine($"Task failed: {task.Output.Message}");
        break;
    }
    Console.WriteLine($"Task Status: {task.Output.TaskStatus}");
    await Task.Delay(TimeSpan.FromSeconds(10));
    waited += 10;
} while (waited < timeout);
```

###### Portrait Style Transfer

Use `CreateImageGenerationTaskAsync` and `GetImageGenerationTaskAsync`

###### Background Generation

Use `CreateBackgroundGenerationTaskAsync` and `GetBackgroundGenerationTaskAsync`

##### Portrait (FaceChain)

FaceChain trains a dedicated portrait model from 1~10 face images of a person (model `facechain-finetune`, billed per training run), then uses the trained model to generate portrait photos in various styles. Validate the images first with `DetectFacesAsync` (model `facechain-facedetect`, synchronous, currently free; the model retires on 2027-03-01):
```csharp
var response = await client.DetectFacesAsync(
    new ModelRequest<FaceDetectionInput>()
    {
        Model = "facechain-facedetect",
        Input = new FaceDetectionInput() { Images = ["<face-image-1-url>", "<face-image-2-url>"] }
    });
foreach (var (isFace, reason) in response.Output.IsFace!.Zip(response.Output.FailedReason!))
{
    Console.WriteLine($"{isFace}: {reason}");
}
```

Create the fine-tune job with the image urls (or file ids from `UploadFilesAsync`) and poll until it finishes; the trained model name is in `FinetunedOutput`:
```csharp
var job = await client.CreateFineTuneJobAsync(
    new DashScopeCreateFineTuneJobRequest()
    {
        Model = "facechain-finetune",
        TrainingFileIds = ["<face-image-1-url>", "<face-image-2-url>"]
    });
DashScopeFineTuneJob finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetFineTuneJobAsync(job.Output.JobId);
} while (finished.Output.Status is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);
Console.WriteLine($"Trained model: {finished.Output.FinetunedOutput}");
```
The Bailian documentation does not cover a portrait generation API for the trained model yet, use `FinetunedOutput` with the generation API documented for your workspace once available.

#### Video Generation

Video generation and editing are async tasks: create the task with `CreateVideoSynthesisTaskAsync` and poll `GetVideoSynthesisTaskAsync`. Text-to-video (wan3.0-video / HappyHorse-1.1):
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
Media-driven generation passes `Media` items: first frame or first and last frames (image-to-video), reference images and videos (reference-to-video, optionally with a per-item `reference_voice` audio), a driving audio or a first clip (wan2.7 image-to-video), and a source `video` plus reference images (video editing). wan3.0 additionally accepts reference audio, files and web links, and can disable the audio track with `Audio = false`:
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
                new VideoSynthesisMedia("first_frame", "<first-frame-image-url>"),
                new VideoSynthesisMedia("last_frame", "<last-frame-image-url>")
            ]
        },
        Parameters = new VideoSynthesisParameters() { Resolution = "720P", Duration = 5 }
    });
```

Check whether an image is suitable for digital human generation with the synchronous `GetFaceDetectAsync` (model wan2.2-s2v-detect):
```csharp
var response = await client.GetFaceDetectAsync(
    new ModelRequest<FaceDetectInput>() { Model = "wan2.2-s2v-detect", Input = new FaceDetectInput() { ImageUrl = "<person-image-url>" } });
Console.WriteLine($"Check passed: {response.Output.CheckPass}, humanoid detected: {response.Output.Humanoid}");
```

#### 3D Generation (Tripo)

The Tripo models are async tasks on the 3d-generation endpoint, create the task with `CreateTripo3DTaskAsync` and poll `GetTripo3DTaskAsync`. They are Beijing region only — activate the Tripo service in the Bailian console first. One input type covers the whole family, the supported members depend on the model:

- Generation: `Tripo/Tripo-H3.1` (high precision, up to 2M faces) and `Tripo/Tripo-P1.0` (fast, clean topology) support text-to-3d (`Prompt`), image-to-3d (`Image`) and multi-image-to-3d (`Images`, exactly four entries ordered front / left / back / right, an entry with null members marks an empty view).
- `Tripo/Tripo-ImageToSplat` generates a Gaussian Splat file (.splat) from a single image.
- Post-processing: `Tripo/Tripo-Texture` (texturing, guided by `TexturePrompt`), `Tripo/Tripo-Segmentation` (mesh segmentation), `Tripo/Tripo-SmartSegmentation` (end-to-end segmentation from an image or model), `Tripo/Tripo-MeshCompletion` (complete segmented parts), `Tripo/Tripo-Retopology` (decimation / low-poly retopology) and `Tripo/Tripo-ConvertFormat` (export to GLTF / USDZ / FBX / OBJ / STL / 3MF via `Format`). Post-processing models take the source model via `OriginalModelTaskId` (the task id of a preceding Tripo task from the same account) or `ModelUrl`.
- Animation: `Tripo/Tripo-RigCheck` (free check whether a model is riggable, returns the recommended `RigType`), `Tripo/Tripo-AutoRig` (skeleton binding) and `Tripo/Tripo-AnimationRetarget` (retarget preset animations onto a rigged model, up to 5 per task).

Text-to-3d:
```csharp
var response = await client.CreateTripo3DTaskAsync(
    new ModelRequest<Tripo3DInput, ITripo3DParameters>()
    {
        Model = "Tripo/Tripo-P1.0",
        Input = new Tripo3DInput { Prompt = "一只可爱的猫" },
        Parameters = new Tripo3DParameters { TextureQuality = "standard" }
    });
var task = await client.GetTripo3DTaskAsync(response.Output.TaskId);
// when task.Output.TaskStatus is Succeeded:
// model url:    task.Output.Results[0].ModelUrl (or PbrModelUrl / BaseModelUrl, valid for 2 hours)
// preview:      task.Output.Results[0].RenderedImageUrl
// credits used: task.Usage.CreditsConsumed
```
Multi-image-to-3d (front and back views):
```csharp
var response = await client.CreateTripo3DTaskAsync(
    new ModelRequest<Tripo3DInput, ITripo3DParameters>()
    {
        Model = "Tripo/Tripo-P1.0",
        Input = new Tripo3DInput()
        {
            Images =
            [
                new Tripo3DImage("png", "<front-image-url>"),
                new Tripo3DImage(), // empty view, serialized as {}
                new Tripo3DImage("png", "<back-image-url>"),
                new Tripo3DImage()
            ]
        },
        Parameters = new Tripo3DParameters { TextureQuality = "standard" }
    });
```
Chain tasks by passing the preceding task id, e.g. texture the generated model (or any public model url):
```csharp
var response = await client.CreateTripo3DTaskAsync(
    new ModelRequest<Tripo3DInput, ITripo3DParameters>()
    {
        Model = "Tripo/Tripo-Texture",
        Input = new Tripo3DInput { OriginalModelTaskId = generationTaskId },
        Parameters = new Tripo3DParameters { TextureQuality = "detailed" }
    });
```
A typical animation pipeline: `Tripo-RigCheck` (free, returns `Riggable` and the recommended `RigType`) → `Tripo-AutoRig` (`RigType`, non-biped animals need `ModelVersion = "v2.5-20260210"`) → `Tripo-AnimationRetarget` (`Animations`, e.g. `["preset:walk"]`; non-biped rigs use the `preset:<rigType>:<name>` form). The result urls are signed temporary links valid for 2 hours. See the `Tripo3D` group in Cnblogs.DashScope.Sample for a runnable pipeline.

#### HappyOyster (World Model)

HappyOyster is the interactive world model of Bailian: a prompt and a first frame make a digital world that is experienced as a real-time video stream. It has three experience modes, each one an independent deployment with the same Open API: `Adventure` (world exploration, driven by direction / view / action commands), `Directing` (real-time directing, a prompt or a structured script driven by text instructions, with pause / rewind / resume) and `Acting` (role acting, a portrait first frame driven by text instructions, with pause / resume). See [the Bailian documentation](https://docs.bailian.console.aliyun.com/zh/model-studio/happyoyster-overview).

The Open API is the server half of a split architecture: your backend manages the worlds and hands out the credentials, the real-time experience itself is up to the client SDKs of Alibaba (Android, iOS, Web). The SDK wraps this server half, every `HappyOyster*` method takes the `HappyOysterMode` as its first argument:

```csharp
// the API is only served on the workspace domain, in the region of the API key
var client = new DashScopeClient("your-api-key", workspaceId: "your-workspace-id");

// 1. create a world, it is built in the background
var world = await client.HappyOysterCreateWorldAsync(HappyOysterMode.Adventure, new HappyOysterCreateWorldInput
{
    Perspective = "third_person",
    Prompt = "A rider on a black snowmobile heading for snowy mountains",
    FirstFrameImage = new HappyOysterImage { Url = "https://example.com/first-frame.png" }
});

// 2. poll the build status every 3-5 seconds until the world is ready
var status = world.Data;
while (status.Status == "generating")
{
    await Task.Delay(TimeSpan.FromSeconds(3));
    status = (await client.HappyOysterGetWorldBuildStatusAsync(HappyOysterMode.Adventure, status.EncryptedWorldId)).Data;
}

// 3. exchange the ready world for a one-time ticket (valid for 30 minutes) and hand it to the
//    client together with a temporary API key, the client SDK starts the travel with them
var ticket = (await client.HappyOysterGetTravelCredentialAsync(HappyOysterMode.Adventure, status.EncryptedWorldId)).Data.Ticket;
var temporaryApiKey = (await client.CreateTemporaryApiKeyAsync(1800)).Token;

// 4. follow the travels of the world and fetch the videos once a travel completed
var travels = await client.HappyOysterListTravelsAsync(HappyOysterMode.Adventure, encryptedWorldId: status.EncryptedWorldId);
var travel = await client.HappyOysterGetTravelStatusAsync(HappyOysterMode.Adventure, travels.Data.Items[0].EncryptedTravelId);
var artifacts = await client.HappyOysterGetTravelArtifactsAsync(HappyOysterMode.Adventure, travels.Data.Items[0].EncryptedTravelId);
// poll while artifacts.Data.ComposeStatus is not ready
var deliveryUrl = artifacts.Data.Video.WithInstructionAndWatermark.Url;

// 5. clean up
await client.HappyOysterDeleteWorldAsync(HappyOysterMode.Adventure, status.EncryptedWorldId);
```

Besides that, worlds can be listed with a build status filter (`HappyOysterListWorldsAsync`) and read in full (`HappyOysterGetWorldDetailAsync`), and a travel can be ended from the server (`HappyOysterEndTravelAsync`). `HappyOysterCreateWorldInput` carries the parameters of the three modes, which ones are required depends on the mode (see the XML documentation). The calls the client SDKs make with the ticket and the temporary key - entering the travel, sending instructions, pause / resume / rewind, updating the script - are not wrapped.

### Speech

#### Speech Recognition

##### Real-Time Speech Recognition

Create a real-time speech recognition session using `dashScopeClient.CreateSpeechRecognitionSocketSessionAsync()`.

Audio is sent to the server as binary websocket frames, and recognition results are continuously returned via `GetMessagesAsync()`. Results with `SentenceEnd` set to `false` are intermediate results of the sentence, and the one with `true` is the final result.

Note: Use the using statement to automatically dispose the session, or manually call Dispose() to release resources. Avoid reusing sessions.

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
await asr.SendAudioAsync(audio); // or send chunks yourself via SendAudioAsync(ReadOnlyMemory<byte>)
await asr.FinishTaskAsync(taskId);

var duration = 0;
await foreach (var message in asr.GetMessagesAsync())
{
    var sentence = message.Payload.Output?.Sentence;
    if (sentence?.SentenceEnd == true)
    {
        Console.WriteLine($"Recognized: {sentence.Text}");
        duration = Math.Max(duration, message.Payload.Usage?.Duration ?? 0);
    }
}

Console.WriteLine($"Billed duration: {duration}s");
```

The conversation context (previous turns of the user's speech and the LLM's replies) improves the recognition of proper nouns: pass it in the input of `RunTaskAsync` and update it while the task is running with `ContinueTaskAsync` (message model only):

```csharp
using var asr = await dashScopeClient.CreateSpeechRecognitionSocketSessionAsync("qwen-audio-3.1-asr-flash-message");
var taskId = await asr.RunTaskAsync(
    new SpeechRecognitionParameters
    {
        Format = "wav",
        SampleRate = 16000,
        IntermediateResultEnabled = true, // off by default for this model
        Vocabulary = new Dictionary<string, int> { ["博客园"] = 5 } // instant hot words, weight 1~5 or 50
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
// the context can be updated while the task is running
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
        Console.WriteLine($"Recognized: {sentence.Text}");
        duration = Math.Max(duration, message.Payload.Usage?.Duration ?? 0);
    }
    else if (sentence?.Text?.Length > 0)
    {
        // intermediate results may be revised, update the text of the sentence identified by SentenceId instead of appending them
        Console.WriteLine($"Interim result of sentence {sentence.SentenceId}: {sentence.Text}");
    }
}

Console.WriteLine($"Billed duration: {duration}s");
```

Sensitive word filtering of the streaming models. The server expects the filter JSON-encoded as a string, the SDK takes care of it:

```csharp
using var asr = await dashScopeClient.CreateSpeechRecognitionSocketSessionAsync("qwen-audio-3.1-asr-flash-streaming");
var taskId = await asr.RunTaskAsync(
    new SpeechRecognitionParameters
    {
        Format = "pcm",
        SampleRate = 16000,
        SpecialWordFilter = new SpeechRecognitionSpecialWordFilter
        {
            SystemReservedFilter = true, // filtering is off by default
            FilterWithSigned = new SpeechRecognitionSpecialWordList { WordList = ["代码"] }, // replaced with **
            FilterWithEmpty = new SpeechRecognitionSpecialWordList { WordList = ["世界"] } // removed
        }
    });
// send audio and read the results the same way as above
```

Read the usage from the final result of each sentence, the `task-finished` event does not always carry it.

With `Microsoft.Extensions.AI` the same API is available as an `ISpeechToTextClient` (`AsSpeechToTextClient()`, see [ISpeechToTextClient](#ispeechtotextclient)), which runs the session for each call.

###### Qwen3-ASR-Flash-Realtime

`qwen3-asr-flash-realtime` retires on 2027-03-01; it is the only model of this session api, its successor `qwen-audio-3.1-asr-flash-streaming` uses the session above.

The `qwen3-asr-flash-realtime` models use a separate realtime session (`CreateAsrRealtimeSocketSessionAsync`), which talks to the `/api-ws/v1/realtime` endpoint with event-based messages: configure the session (audio format, language, VAD) with `UpdateSessionAsync`, stream the audio with `AppendAudioAsync` (base64 encoded inside the messages, no binary frames) and end it with `FinishAsync`. The server closes the connection after `session.finished`, so a session cannot be reused.

The session starts in the VAD mode, where the server detects speech boundaries and submits the audio automatically, delivering incremental results in `conversation.item.input_audio_transcription.text` events (the accumulated text arrives in `Stash`, `Text` stays empty) and the final one in `...completed` (with the token usage). Leave `TurnDetection` at its default to keep the server's VAD settings, or set a configuration to tune them. Setting it to null (sent as an explicit `turn_detection` null) switches to the manual mode, where you call `CommitAudioAsync` to submit the buffered audio:

```csharp
using var asr = await dashScopeClient.CreateAsrRealtimeSocketSessionAsync("qwen3-asr-flash-realtime");
await asr.UpdateSessionAsync(
    new AsrRealtimeSession
    {
        InputAudioFormat = "pcm", // or opus
        SampleRate = 16000, // or 8000
        InputAudioTranscription = new AsrRealtimeTranscription { Language = "zh" }, // unset to auto detect
        // the VAD mode with custom settings; leave it unset to keep the server settings,
        // null switches to the manual mode (commit below)
        TurnDetection = new AsrRealtimeTurnDetection { Threshold = 0.0f, SilenceDurationMs = 400 }
    });
await using var audio = File.OpenRead("speech.pcm");
await asr.AppendAudioAsync(audio); // sent as base64 chunks of 3200 bytes
// manual mode only: submit the buffered audio for recognition
// await asr.CommitAudioAsync();
// VAD mode only: give the server a moment after the audio, see below
await Task.Delay(TimeSpan.FromSeconds(1));
await asr.FinishAsync();

await foreach (var e in asr.GetEventsAsync())
{
    switch (e.Type)
    {
        case "conversation.item.input_audio_transcription.text":
            Console.WriteLine($"Interim: {e.Stash}");
            break;
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"Recognized: {e.Transcript} (language: {e.Language}, emotion: {e.Emotion})");
            break;
    }
}
```

In the VAD mode, do not call `FinishAsync` right after the last audio: `input_audio_buffer.append` has no acknowledgement, and a finish that arrives before the server has consumed the buffered audio ends the session without any transcription. Pushing a 4 second clip in one message lost it every time, in 3200 byte chunks (the `Stream` overload above) it takes about 300 ms, so wait a second to be safe. A live microphone stream delivers the audio continuously and does not run into this.

##### Recorded Speech Recognition

###### qwen3-asr-flash

`qwen3-asr-flash` retires on 2027-03-01; the `AsrOptions` of this api go away with it, its successor `qwen-audio-3.1-asr-flash` (next section) takes another input shape.

Recognize an audio file (up to 5 minutes) with `GetMultimodalGenerationAsync`, passing the audio url (or a base64 data uri) as the audio content and the options in `AsrOptions`. A system message provides context (background text, entity word lists) that improves the recognition of proper nouns. The recognized text is in the message content, the language and emotion of the audio are in the annotations.

```csharp
var response = await dashScopeClient.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3-asr-flash",
        Input = new MultimodalInput()
        {
            Messages =
            [
                MultimodalMessage.System([MultimodalMessageContent.TextContent("This is a recording of a classical Chinese poem")]),
                MultimodalMessage.User([MultimodalMessageContent.AudioContent(audioUrl)])
            ]
        },
        Parameters = new MultimodalParameters()
        {
            AsrOptions = new AsrOptions { Language = "zh", EnableItn = true }
        }
    });

var choice = response.Output.Choices[0];
Console.WriteLine($"Recognized: {choice.Message.Content[0].Text}");
Console.WriteLine($"Language: {choice.Message.Annotations![0].Language}, emotion: {choice.Message.Annotations[0].Emotion}");
Console.WriteLine($"Audio duration: {response.Usage?.Seconds}s, tokens: {response.Usage?.TotalTokens}");
```

###### Fun-ASR-Flash / Qwen-Audio-3.x-ASR-Flash

Fun-ASR-Flash and Qwen-Audio-3.x-ASR-Flash models transcribe recorded audio files with sentence / word level timestamps on the same endpoint, but with typed contents and a sentence based response: call `GetMultimodalGenerationAsync` (or `GetMultimodalGenerationStreamAsync`, which returns intermediate results when the audio is at least 1 minute long; words with `Fixed` set to `false` may still be revised). The audio goes into an `InputAudioContent` (a publicly accessible url or a base64 data uri), previous turns of the conversation go into `InputTextContent` / `AssistantTextContent` as the context, and the result is in `Output.Text` / `Output.Sentence` instead of `Output.Choices`.

```csharp
var response = await dashScopeClient.GetMultimodalGenerationAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen-audio-3.1-asr-flash",
        Input = new MultimodalInput()
        {
            Messages =
            [
                MultimodalMessage.User([MultimodalMessageContent.InputTextContent("Please recite Cong Jun Xing")]),
                MultimodalMessage.Assistant([MultimodalMessageContent.AssistantTextContent("Which one would you like to hear?")]),
                MultimodalMessage.User([MultimodalMessageContent.InputAudioContent(audioUrl)])
            ]
        },
        Parameters = new MultimodalParameters()
        {
            Format = "mp3",
            SampleRate = "16000",
            Vocabulary = new Dictionary<string, int> { ["青海"] = 5, ["楼兰"] = 5 }, // instant hot words, weight 1~5 or 50
            SpeakerDiarizationEnabled = true // qwen-audio-3.1-asr-flash only, returns Output.Sentences with SpeakerId
        }
    });

Console.WriteLine($"Recognized: {response.Output.Text}");
foreach (var sentence in response.Output.Sentences ?? [response.Output.Sentence!])
{
    Console.WriteLine($"Speaker {sentence.SpeakerId}: {sentence.Text} [{sentence.BeginTime}ms ~ {sentence.EndTime}ms]");
}
```

###### Long audio files (file transcription)

Transcribe long audio files asynchronously with the file transcription models (qwen-audio-3.x-asr-flash-filetrans, fun-asr, paraformer-v2, and qwen3-asr-flash-filetrans until it retires on 2027-03-01): submit a task with `CreateSpeechTranscriptionTaskAsync`, poll it with `GetSpeechTranscriptionTaskAsync`, and download the JSON result file from the `TranscriptionUrl` (valid for 24 hours) once the task succeeds. Which input members and parameters each model family supports varies, see `SpeechTranscriptionParameters` for the details — qwen3-asr-flash-filetrans takes a single `FileUrl` and returns `Output.Result`, while the other models take urls in `FileUrls` and return per-file results in `Output.Results` (Paraformer accepts multiple urls in one task).

```csharp
var task = await dashScopeClient.CreateSpeechTranscriptionTaskAsync(
    new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>()
    {
        Model = "qwen-audio-3.1-asr-flash-filetrans",
        Input = new SpeechTranscriptionInput() { FileUrls = [audioUrl] },
        Parameters = new SpeechTranscriptionParameters()
        {
            LanguageHints = ["zh", "en"], // unset to detect the language, at most 4 values
            DiarizationEnabled = true, // speaker diarization (single channel audio), the sentences carry a speaker_id
            SpeakerCount = 2 // optional reference count of speakers
        }
    });

DashScopeTask<SpeechTranscriptionOutput, SpeechTranscriptionUsage>? result;
do
{
    await Task.Delay(TimeSpan.FromSeconds(2));
    result = await dashScopeClient.GetSpeechTranscriptionTaskAsync(task.Output.TaskId);
}
while (result.Output.TaskStatus is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Running);

// check SubTaskStatus when multiple files were submitted: the task status is SUCCEEDED
// as long as any subtask succeeded
foreach (var file in result.Output.Results!)
{
    Console.WriteLine($"{file.FileUrl}: {file.SubTaskStatus} -> {file.TranscriptionUrl}");
}
```

###### Audio captioning (qwen-audio-3.1-captioner)

The audio captioning model annotates a recorded audio or video file: per segment descriptions of speech, sound effects and background audio, plus an overall scene and emotion description of the whole recording. It is submitted through the same asynchronous endpoint as the file transcription models (`CreateSpeechTranscriptionTaskAsync` + `GetSpeechTranscriptionTaskAsync`), takes a single `FileUrl`, and answers with the flat `Output.TranscriptionUrl` (valid for 24 hours). Set `AudioSeparationEnabled` to also separate the speaker voices from the background audio into stems (mono input, channel 0 only); when the detected speaker count exceeds `AudioSeparationMaxSpk`, the server skips the separation and still returns the annotation.

```csharp
var task = await dashScopeClient.CreateSpeechTranscriptionTaskAsync(
    new ModelRequest<SpeechTranscriptionInput, SpeechTranscriptionParameters>()
    {
        Model = "qwen-audio-3.1-captioner",
        Input = new SpeechTranscriptionInput() { FileUrl = audioUrl },
        Parameters = new SpeechTranscriptionParameters()
        {
            ChannelId = [0], // separation only processes channel 0
            AudioSeparationEnabled = true, // separate the voices from the background audio
            AudioSeparationMaxSpk = 3 // skip the separation when more speakers are detected
        }
    });

// poll the task as above, then download the result file from
// result.Output.TranscriptionUrl (valid for 24 hours) and deserialize it with
// DashScopeDefaults.SerializationOptions
var caption = JsonSerializer.Deserialize<SpeechTranscriptionResultFile>(
    await new HttpClient().GetStringAsync(result.Output.TranscriptionUrl!),
    DashScopeDefaults.SerializationOptions)!;

// caption.Transcripts — the per-channel annotation, Text carries the annotation JSON
// encoded as a string, Sentences the timestamped segments of the channel
// caption.AudioFiles — download urls of the separated tracks (one multi-channel wav
// file, one stem per channel), only present when the separation ran
// caption.Usage — the token usage of the task
```

The result file maps to `SpeechTranscriptionResultFile` (`FileUrl`, `Properties`, `Transcripts`, `AudioFiles`, `Usage`). The annotation inside `Transcripts[].Text` (speech / sound / background segments, speakers, scene) and the separation summary inside it (`stems_wav`, `assignment`, `n_stems`, `n_speakers`) are documented in the [audio captioning docs](https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-audio-asr-captioner-http-api); deserialize that string separately when needed.

##### Custom Hotword Vocabularies

Boost the recognition accuracy of domain terms with custom hotword vocabularies, managed with `CustomizeVocabularyAsync` (model `speech-biasing`, served on the workspace domain only — configure `WorkspaceId` as for the voice cloning API). The action picks the operation: create a vocabulary of hotwords (`Action = "create_vocabulary"`), then list / query / update / delete vocabularies. The returned id feeds the `VocabularyId` parameter of recognition requests and the vocabulary must be created with the same `TargetModel` as the recognition requests use:

```csharp
var created = await dashScopeClient.CustomizeVocabularyAsync(
    new ModelRequest<VocabularyCustomizationInput>
    {
        Model = "speech-biasing",
        Input = new VocabularyCustomizationInput
        {
            Action = "create_vocabulary",
            TargetModel = "fun-asr", // must match the model of the recognition requests
            Prefix = "myvocab", // digits and lowercase letters, at most 10 characters
            Vocabulary = [new VocabularyWord(Text: "博客园", Weight: 4, Lang: "zh")]
        }
    });
var vocabularyId = created.Output.VocabularyId; // vocab-{prefix}-{id}

// list (filter by prefix), query / update / delete by vocabulary id
var list = await dashScopeClient.CustomizeVocabularyAsync(
    new ModelRequest<VocabularyCustomizationInput>
    {
        Model = "speech-biasing",
        Input = new VocabularyCustomizationInput { Action = "list_vocabulary", Prefix = "myvocab" }
    });
```

Hotwords are `(Text, Weight, Lang)` triples — weight range [1, 5] (commonly 4), and `Lang` is optional (detected automatically when unset). update_vocabulary replaces the whole hotword list; update_vocabulary and delete_vocabulary return an empty `Output`, the vocabulary detail (`Status`, `TargetModel`, hotwords) is returned by query_vocabulary.

#### Text-to-Speech

Create a speech synthesis session using `dashScopeClient.CreateSpeechSynthesizerSocketSessionAsync()`.

Note: Use the using statement to automatically dispose the session, or manually call Dispose() to release resources. Avoid reusing sessions.

Create a synthesis session:
```csharp
using var tts = await dashScopeClient.CreateSpeechSynthesizerSocketSessionAsync("cosyvoice-v3-flash");
var taskId = await tts.RunTaskAsync(new SpeechSynthesizerParameters { Voice = "longanhuan_v3", Format = "mp3" });
await tts.ContinueTaskAsync(taskId, "Cnblogs");
await tts.ContinueTaskAsync(taskId, "Code changes the world");
await tts.FinishTaskAsync(taskId);
var file = new FileInfo("tts.mp3");
using var stream = file.OpenWrite();
await foreach (var b in tts.GetAudioAsync())
{
    stream.WriteByte(b);
}
Console.WriteLine($"Audio saved to {file.FullName}");
```
`GetAudioAsync()` yields the audio one byte at a time; `GetAudioChunksAsync()` yields the same audio in chunks (one per message of the service, at most 4096 bytes), which is the faster way to write it to a stream. The streams of a session end with the error that broke the connection, e.g. a `JsonException` for an event the SDK can not read, once what was received before was read; a connection closed by the server, or a disposed session, ends them without an error.

The session is shared by the cosyvoice models and the qwen-audio-3.1-tts / qwen-audio-3.0-tts models (e.g. `qwen-audio-3.1-tts-flash`), which report token based usage (`InputTokens` / `OutputTokens` / `TotalTokens` alongside `Characters`) in sentence-end and task-finished events, and additionally support the opus output format. With `Microsoft.Extensions.AI` the same API is available as an `ITextToSpeechClient` (`AsTextToSpeechClient()`, see [ITextToSpeechClient](#itexttospeechclient)), which runs the session for each call.

##### Voice Cloning and Designing

Custom voices are managed with `CustomizeVoiceAsync` (model `voice-enrollment`, same workspace domain as the qwen-audio-tts HTTP API): clone a voice from a sample audio or design one from a text description (`Action = "create_voice"`), then list / query / update / delete voices. Which `VoiceCustomizationInput` members are required depends on the action; the preview audio of a designed voice comes back as base64 in `Output.PreviewAudio`:

```csharp
// clone a voice from a sample audio (public url or base64 data uri)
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
var clonedVoiceId = clone.Output.VoiceId; // use it as the voice of synthesis requests

// design a voice from a text description, the preview audio comes back as base64 wav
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

// list voices (filter by prefix), query / update / delete by voice id
var list = await dashScopeClient.CustomizeVoiceAsync(
    new ModelRequest<VoiceCustomizationInput, IVoiceCustomizationParameters>
    {
        Model = "voice-enrollment",
        Input = new VoiceCustomizationInput { Action = "list_voice", Prefix = "myvoice" }
    });
```

Created voices go through a review: `Status` is DEPLOYING while reviewing, OK when usable and UNDEPLOYED when rejected. MiniMax voices are cloned on the shared domain instead: call `GetMultimodalGenerationAsync` with `MultimodalInput.Action = "voice_clone"`, the sample url (`AudioUrl`), a globally unique `VoiceId`, and the `Text` of the audition audio (billed at the synthesis price); the audition comes back in `Output.DemoAudio`. MiniMax voices cannot be managed (listed / updated / deleted) via these APIs.

The non-realtime speech synthesis models - qwen3-tts and MiniMax speech (e.g. `MiniMax/speech-2.8-hd`) - use the multimodal generation HTTP API instead of a websocket session:

```csharp
// qwen3-tts, non-streaming: the response carries the download url of the complete wav file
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
Console.WriteLine($"Audio url (valid for 24 hours): {response.Output.Audio!.Url}");

// qwen3-tts, streaming: intermediate frames carry base64 wav chunks for immediate playback
await foreach (var frame in dashScopeClient.GetMultimodalGenerationStreamAsync(
                   new ModelRequest<MultimodalInput, IMultimodalParameters>
                   {
                       Model = "qwen3-tts-flash",
                       Input = new MultimodalInput { Text = "你好，我是千问。", Voice = "Cherry" }
                   }))
{
    if (frame.Output.Audio?.Data is { Length: > 0 } data)
    {
        PlayAudio(Convert.FromBase64String(data)); // e.g. wav, 24 kHz 16 bit mono
    }
}

// MiniMax speech, non-streaming: the response carries the hex encoded mp3 audio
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

The qwen-audio-tts models (e.g. `qwen-audio-3.1-tts-flash`) also have an HTTP mode via `GetSpeechSynthesisAsync` / `GetSpeechSynthesisStreamAsync`, with all parameters (voice, format, sample rate, speech rate, pitch, seed, `LanguageHints`, `Instruction`, AIGC tag, `HotFix` etc.) on `SpeechSynthesisInput`. Unlike the APIs above, this one is only served on the workspace domain, so configure `WorkspaceId` (same region as the API key) on the client:

```csharp
builder.Services.AddDashScopeClient("your-api-key", workspaceId: "your-workspace-id");

// non-streaming: the response carries the download url of the complete audio file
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
Console.WriteLine($"Audio url (valid for 24 hours): {response.Output.Audio!.Url}");

// streaming: sentence events with base64 audio chunks, the final frame carries the url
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
        // word timestamps in frame.Output.Sentence.Words when enabled
    }
}
```

The same endpoint also serves audio generation with the qwen-audio-*-tts-next models (e.g. `qwen-audio-3.1-tts-next`): describe the audio in `TextPrompt` (reference audios are referenced in order as `@voice1` / `@voice2` / `@voice3`) and optionally pass up to 3 `References`; generated podcasts run up to 240 seconds and other scenarios up to 120 seconds:

```csharp
// generate a two-speaker dialogue with two reference audios
var response = await dashScopeClient.GetSpeechSynthesisAsync(
    new ModelRequest<SpeechSynthesisInput>
    {
        Model = "qwen-audio-3.1-tts-next",
        Input = new SpeechSynthesisInput
        {
            TextPrompt = "@voice1 says: \"What a sunny day!\" @voice2 answers: \"Let's go to the park.\"",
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
Console.WriteLine($"Audio url (24h): {response.Output.Audio!.Url}, duration: {response.Output.Audio.Duration}s");
```

#### Audio Understanding

Example (use `qwen3.8-omni-flash`; `qwen3-omni-30b-a3b-captioner`, the dedicated captioning model, retired on 2026-10-10). The omni models are chat models, so a text content tells them what to do with the audio:

```csharp
// upload file
await using var audio = File.OpenRead("noise.wav");
var ossLink = await client.UploadTemporaryFileAsync("qwen3.8-omni-flash", audio, "noise.wav");
Console.WriteLine($"File uploaded: {ossLink}");
var messages = new List<MultimodalMessage>
{
    MultimodalMessage.User(
    [
        // 也可以直接传入公网地址
        MultimodalMessageContent.AudioContent(ossLink),
        MultimodalMessageContent.TextContent("Describe the sounds in this audio clip in English.")
    ])
};
var completion = client.GetMultimodalGenerationStreamAsync(
    new ModelRequest<MultimodalInput, IMultimodalParameters>()
    {
        Model = "qwen3.8-omni-flash",
        Input = new MultimodalInput() { Messages = messages },
        Parameters = new MultimodalParameters() { IncrementalOutput = true, }
    });
var reply = new StringBuilder();
var first = true;
MultimodalTokenUsage? usage = null;
await foreach (var chunk in completion)
{
    var choice = chunk.Output.Choices[0];
    if (first)
    {
        first = false;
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
        $"Usage: in({usage.InputTokens})/out({usage.OutputTokens})/audio({usage.InputTokensDetails?.AudioTokens})/total({usage.TotalTokens})");
}
```

Sample output

```csharp
Assistant > The audio clip features a loud, rhythmic metallic hammering or clanging sound that dominates the background. Over this noise, a man speaks in Mandarin Chinese, sounding frustrated. He complains, "Oh, how am I supposed to work quietly like this?", indicating that the constant hammering is disturbing his ability to concentrate. The hammering sound continues throughout the entire clip.
Usage: in(106)/out(296)/audio(44)/total(402)
```

#### Real-Time Voice Conversation (Qwen-Audio-Realtime)

The qwen-audio-3.x-realtime models (plus / flash) are full-duplex voice assistants: stream the user audio in, the server runs VAD / ASR / LLM / TTS in a pipeline and streams back the response text and audio. Create a session with `CreateAudioChatSocketSessionAsync`:

```csharp
using var chat = await dashScopeClient.CreateAudioChatSocketSessionAsync("qwen-audio-3.1-realtime-plus");
await chat.UpdateSessionAsync(
    new AudioChatSession
    {
        Voice = "longanqian", // longanqian_v3.1 on 3.1 plus
        SpeechRate = 1.2f, // the output speech rate, [0.5, 2.0], defaults to 1.0
        Instructions = "You are a helpful assistant.", // system prompt of the session
        InputAudioTranscription = new AudioChatTranscription
        {
            // instant hotwords of the ASR (word -> weight 1-5, 50 marks a super hotword);
            // sending a new vocabulary overwrites it, an empty one clears it
            Corpus = new AudioChatTranscriptionCorpus
            {
                Vocabulary = new Dictionary<string, int> { ["博客园"] = 5, ["代码改变世界"] = 50 }
            }
        },
        TurnDetection = new AudioChatTurnDetection
        {
            Type = "server_vad", // or "smart_turn" / "smart_turn_v2": meaningless sounds ("um") do not trigger a turn,
                                 // smart_turn_v2 understands the dialogue context better and fits multi-speaker scenarios
            Threshold = 0.5f, // applies to server_vad, smart_turn and smart_turn_v2
            SilenceDurationMs = 500 // server_vad only
        }
        // set TurnDetection = null instead for the push-to-talk mode: commit the audio with
        // CommitAudioAsync() and trigger the inference with CreateResponseAsync()
    });

// consume the events while the audio streams in (see below), then send the audio
await using var audio = File.OpenRead("speech.pcm"); // raw pcm, 16kHz 16bit mono
await chat.AppendAudioAsync(audio);
```

In the server_vad / smart_turn mode the server detects the speech boundaries and triggers the inference automatically; the interim ASR results arrive as `conversation.item.input_audio_transcription.delta` events (`Text` is the confirmed part, `Stash` the tentative remainder), the streamed response text and audio as `response.audio_transcript.delta` / `response.audio.delta` (base64 pcm, 24kHz — also available decoded via `GetAudioAsync()`, or in chunks via `GetAudioChunksAsync()`), and a turn ends with `response.done`:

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
                Console.WriteLine($"Said: {e.Delta}");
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

Note: With smart_turn or smart_turn_v2 keep appending audio after the speech — a live microphone stream does, while the recording sent by the code above does not: the server ends a turn only on the audio it receives following the speech, so when the appends stop right after the speech the turn never ends (4 seconds of appended silence are enough). The server_vad mode is not affected.

#### Live Voice Agent (Qwen-Audio-Live)

The qwen-audio-3.1-live model is a live voice agent entry: it serves a full duplex speech dialogue (qwen-audio-4.0-realtime-preview with `turn_detection.type = duplex` or a server_vad turn with qwen-audio-3.1-realtime-flash), transcribes what it hears and what it says, delegates tasks to the app (a `session.delegation.created` event hands a task over, the app reports back through thinking / instruction / commentary events) or to a backend Responses model, and asks for function calls through `session.event` events. It talks to the `/api-ws/v1/live` endpoint, which only exists on the workspace domain of cn-beijing - configure `WorkspaceId` (with an api key of that workspace) to route the connection there:

```csharp
using var live = await dashScopeClient.CreateAudioLiveSocketSessionAsync("qwen-audio-3.1-live");

// a session received from the server can be handed back with changes later on
var session = await live.UpdateSessionAsync(
    new AudioLiveSession
    {
        Model = "qwen-audio-4.0-realtime-preview",
        TurnDetection = new AudioLiveTurnDetection { Type = "duplex" },
        Instructions = "Hand stock queries over to the app, and tell the user the result.", // overrides the built in prompt
        Delegation = new AudioLiveDelegation { Type = "client" }, // or "responses" with its backend model, see below
        Tools = new List<AudioLiveTool> // frontend functions, asked for through session.event events
        {
            new("function", "get_weather", "Look up the current weather.",
                new { type = "object", properties = new { city = new { type = "string" } }, required = new[] { "city" } })
        }
    });

// the reply audio (24 kHz 16 bit mono pcm) and the transcripts arrive on their streams, and
// the streams only end with the session: read them in the background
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
                // the frontend model announces a call twice (output_item.added and .done), and the
                // flash model streams the arguments after the added event: run the call once, when
                // its arguments are complete, and write the result back with the same call_id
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
                // the frontend model hands a task over: report its progress and result with the id of the event
                var delegationId = e.DelegationId!;
                await live.AppendThinkingAsync(delegationId, "Looking up the stock.");
                await live.AppendCommentaryAsync(delegationId, "There are seven black folding umbrellas left.");
                break;
        }
    }
});

// the live endpoint consumes the audio in real time: a recording goes out at the pace of a
// microphone (3200 bytes are 100 ms of 16 kHz 16 bit mono pcm), a burst is dropped
await using var audio = File.OpenRead("speech.pcm");
var buffer = new byte[3200];
int read;
while ((read = await audio.ReadAsync(buffer)) > 0)
{
    await live.AppendAudioAsync(buffer.AsMemory(0, read));
    await Task.Delay(100);
}

// give the model time to answer, then end the session: the server answers with session.closed
// (the final usage travels with it) and the streams end
await Task.Delay(TimeSpan.FromSeconds(10));
var closed = await live.CloseAsync();
await Task.WhenAll(playing, answering);
Console.WriteLine($"closed after {closed.Usage?.Seconds}s, reason: {closed.Reason}");
```

In the duplex mode the frontend model keeps streaming audio (silence) while a delegated task is pending: do not wait for its audio to pause before reporting a task, and do not wait for the audio stream to end before closing the session - it only ends with the session. The server rejects a `delegation_id` that no `session.delegation.created` event of the session carried, and a session.update that carries the members only the server sets (the `Id`, the `Object`, ...), which `UpdateSessionAsync` leaves out by itself.

A frontend function call arrives as two `session.event` events, a `response.output_item.added` and a `response.output_item.done` one: qwen-audio-4.0-realtime-preview sends the complete arguments with both, qwen-audio-3.1-realtime-flash sends them empty with the added one and streams them in `response.function_call_arguments.delta` events. Run the call once its arguments are complete, and once per `call_id`: the service rejects a result written back before the arguments are complete (an `invalid_value` error event).

The input can be muted and unmuted (`MuteInputAudioAsync` / `UnmuteInputAudioAsync`, each waits for its acknowledgement), text goes in through `CreateItemAsync` (a user message - a server_vad session answers it, a duplex one does not), and the progress, the questions and the results of a delegated task go out through `AppendThinkingAsync` / `AppendInstructionAsync` / `AppendCommentaryAsync`, each waiting for its acknowledgement. An error event answers the call whose client event it names (with a 400 `DashScopeException`), the session stays usable.

In the responses delegation mode the service runs the backend Responses model for the tasks the frontend model delegates by itself (their `response.event` events carry a `delegation_id`), and the app can start a backend generation on its own: the input goes in through `CreateResponseItemAsync`, `CreateResponseAsync` triggers it and waits for the `response.event` event whose inner type is `response.completed` - the streaming events in between arrive on the event stream, the backend text in the `Delta` of the inner `response.output_text.delta` events:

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
Console.WriteLine(completed.Event?.Response?["usage"]); // the token usage of the backend model
```

Note: when the backend model asks for a function call, the generation ends with the function call item in a `response.output_item.done` inner event; writing its result back with a `function_call_output` item was rejected by the service at the time of writing (an `invalid_value` error event), see `docs/probe-notes.md`.

Note: with an api key of another workspace than the one the session runs in, the responses mode needs the `X-DashScope-WorkSpace` header on the handshake (the SDK sends it outside a browser). A browser sends none, so in a WebAssembly app use an api key created in the workspace of the session: with a key of another workspace the service fails every delegated task with an `InternalError` (the inner `delegation.completed` event arrives with `status: failed`).
### Embedding and Rerank

#### Text Embeddings

Call the text embedding API via `GetTextEmbeddingsAsync`, an extension method of the `Cnblogs.DashScope.Sdk.TextEmbedding` namespace (import that namespace). Supported models are `text-embedding-v3` / `v4` plus the qwen3.7 series:

```csharp
var text = "Sample text for embedding";
var response = await dashScopeClient.GetTextEmbeddingsAsync(
    "text-embedding-v4",
    [text],
    new TextEmbeddingParameters { Dimension = 512 });
var embedding = response.Output.Embeddings.First().Embedding;
Console.WriteLine($"Embedding vector length: {embedding.Length}");
```

#### Multimodal Embedding

Compute the embeddings of texts, images and videos in one vector space via `GetMultimodalEmbeddingsAsync`, e.g. to search images or videos by a text, or the other way round. Supported models (the `Dimension` values they accept, the first one is the default):

Every element of `Contents` is a `MultimodalEmbeddingContent`: a `Text` (a `string` converts to it implicitly), an `Image` (a public url or a base64 data uri) or a `Video` (a public url). One embedding comes out of each, at its `Index` and with the `Type` of its modality:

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
        // index the candidates once, then match the queries against them by the cosine similarity
        Input = new MultimodalEmbeddingInput { Contents = candidates }
    });
foreach (var embedding in response.Output.Embeddings)
{
    Console.WriteLine($"{embedding.Index}: {embedding.Type}, {embedding.Embedding.Length} dimensions");
}
```

The models differ in how they fuse several contents into one embedding:

- `tongyi-embedding-vision-*-2026-03-06` fuse the members of one content into one embedding of the type `fused`, e.g. `new MultimodalEmbeddingContent(Text: "...", Image: imageUrl)`.
- `qwen3-vl-embedding` fuses all the contents into one embedding of the type `fusion` with `EnableFusion = true`.
- `qwen2.5-vl-embedding` always fuses all the contents into one embedding.
- The other models expect one member per content.

```csharp
var response = await dashScopeClient.GetMultimodalEmbeddingsAsync(
    new ModelRequest<MultimodalEmbeddingInput, MultimodalEmbeddingParameters>
    {
        Model = "qwen3-vl-embedding",
        Input = new MultimodalEmbeddingInput
        {
            Contents = ["白色运动鞋，轻量透气，适合跑步和日常穿着", new MultimodalEmbeddingContent(Image: imageUrl)]
        },
        Parameters = new MultimodalEmbeddingParameters { EnableFusion = true } // one fused embedding out of all the contents
    });
Console.WriteLine(response.Output.Embeddings.Single().Type); // fusion
```

#### Text Rerank

Rank the documents recalled by a vector search (or any other candidates) by their relevance to the query via `RerankDocumentsAsync`, e.g. to pick the passages worth passing to the model. Supported models: `qwen3.7-text-rerank`, `qwen3-rerank` and `gte-rerank-v2` for texts, and `qwen3-vl-rerank` which also ranks images and videos. The results are sorted by the score descending, each one carries the `Index` of its document in the input list and a `RelevanceScore` in [0, 1] (relative to the documents of the same request, do not compare it across requests):

```csharp
var response = await dashScopeClient.RerankDocumentsAsync(
    new ModelRequest<TextRerankInput, TextRerankParameters>
    {
        Model = "qwen3-rerank",
        Input = new TextRerankInput
        {
            Query = "What is a text rerank model?",
            Documents = ["passage a", "passage b", "passage c"]
        },
        Parameters = new TextRerankParameters
        {
            TopN = 2, // the top ranked documents to return, all when unset
            ReturnDocuments = true, // echo each document in its result, false by default
            Instruct = "Given a web search query, retrieve relevant passages that answer the query."
        }
    });
foreach (var result in response.Output.Results)
{
    Console.WriteLine($"{result.Index}: {result.RelevanceScore} {result.Document?.Text}");
}
```

`qwen3-vl-rerank` also accepts images (a public url or a base64 data uri) and videos (a public url), as the query or as documents; the text documents are then sent as `{"text": ...}` objects along with them:

```csharp
var response = await dashScopeClient.RerankDocumentsAsync(
    new ModelRequest<TextRerankInput, TextRerankParameters>
    {
        Model = "qwen3-vl-rerank",
        Input = new TextRerankInput
        {
            Query = new TextRerankContent(Image: imageUrl), // or a text query
            Documents =
            [
                "passage",
                new TextRerankContent(Image: imageUrl),
                new TextRerankContent(Video: videoUrl)
            ]
        },
        Parameters = new TextRerankParameters { ReturnDocuments = true, Fps = 0.5f } // Fps: the ratio of the video frames to read
    });
foreach (var result in response.Output.Results)
{
    Console.WriteLine($"{result.RelevanceScore}: {result.Document?.Text ?? result.Document?.Image ?? result.Document?.Video}");
}
```

### Omni-Modal

#### Real-Time Multimodal Conversation (Qwen-Omni-Realtime)

The qwen3.8-omni-flash-realtime, qwen3.5-omni-plus-realtime and qwen3.5-omni-flash-realtime models understand speech, images (video frames) and text, and answer in speech and text - with function calling, remote MCP tools and web search on top. Create a session with `CreateOmniRealtimeSocketSessionAsync` (same `/api-ws/v1/realtime` endpoint, event-based messages). The Bailian documentation serves qwen3.8-omni-flash-realtime on the workspace domain only, configure `WorkspaceId` on the client for it:

```csharp
using var chat = await dashScopeClient.CreateOmniRealtimeSocketSessionAsync("qwen3.8-omni-flash-realtime");
await chat.UpdateSessionAsync(
    new OmniRealtimeSession
    {
        Voice = "Tina", // the default; the voices a model takes are listed in the Bailian documentation, an unsupported one fails the response
        Instructions = "你是个人助理小云，请你准确且友好地解答用户的问题，始终以乐于助人的态度回应。", // system prompt of the session
        TurnDetection = new OmniRealtimeTurnDetection
        {
            Type = "server_vad", // or "semantic_vad": backchannel responses and background noise do not end a turn
            Threshold = 0.5f,
            SilenceDurationMs = 800
        }
        // set TurnDetection = null instead for the manual mode (push-to-talk, see below)
    });

// consume the events while the audio streams in (see below), then send the audio
await using var audio = File.OpenRead("speech.pcm"); // raw pcm, 16kHz 16bit mono
await chat.AppendAudioAsync(audio);
// the server only detects the end of the speech after some silence, which a live microphone keeps
// delivering: with a recorded clip keep appending silence until the response is done
// AppendImageAsync(frame) sends video frames as base64 jpg, about one per second
```

In the VAD mode the server detects the speech boundaries, commits the audio and triggers the response by itself: the recognized speech arrives as `conversation.item.input_audio_transcription.delta` events (`Text` is the confirmed part, `Stash` the tentative remainder), the response text as `response.audio_transcript.delta` events, the audio as `response.audio.delta` (base64 pcm, 24kHz — also available decoded via `GetAudioAsync()`, or in chunks via `GetAudioChunksAsync()`), and a turn ends with `response.done` carrying the usage:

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
            case "response.text.delta": // text only responses, see the modalities below
                Console.WriteLine($"Said: {e.Delta}");
                break;
            case "conversation.item.created" when e.Item?.Type == "mcp_approval_request":
                await chat.RespondToMcpApprovalAsync(e.Item.Id); // approve the MCP tool call the server waits for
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

In the manual mode (`TurnDetection = null`, sent as an explicit `turn_detection` null) nothing happens until the audio is committed and the response is requested, e.g. for a push-to-talk button. Text goes in the same way, as a user message item: `CreateItemAsync` with `Type: "message"`, `Role: "user"` and an `input_text` content, followed by `CreateResponseAsync()`:

```csharp
await chat.UpdateSessionAsync(new OmniRealtimeSession { TurnDetection = null });
await using var audio = File.OpenRead("speech.pcm");
await chat.AppendAudioAsync(audio);
await chat.AppendImageAsync(await File.ReadAllBytesAsync("frame.jpg")); // optional: the frames of the turn, after its audio started
var itemId = await chat.CommitAudioAsync(); // turns the audio (and the images) into a user message item
var response = await chat.CreateResponseAsync(); // completes at response.done, after the streamed deltas
Console.WriteLine(response.Output![0].Content![0].Transcript);
```

##### Function calling and MCP tools

Configure `Tools` in the session: a `function` tool is executed by the client, a `mcp` tool is a remote MCP server (public https, streamable HTTP) whose tools the server discovers and executes. The two can be combined, neither with the web search (`EnableSearch`). A response that needs a function ends with `function_call` items in its output: execute them, write the results back and trigger the next response:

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
// ... append and commit the audio asking for the weather, then:
var response = await chat.CreateResponseAsync();
var call = response.Output!.First(o => o.Type == "function_call");
// execute the function, then:
await chat.CreateItemAsync(
    new OmniRealtimeItem { Type = "function_call_output", CallId = call.CallId, Output = "北京今天天气为霾转晴，气温4/-4℃，微风" });
var answer = await chat.CreateResponseAsync();
```

#### Qwen-Omni (understanding and speech output)

The Qwen-Omni models understand text, images, audio and video within one request. Which endpoint to call depends on the output you need:

| Model | Input | Output |
|---|---|---|
| `qwen3.8-omni-flash` | text, image, audio, video | text, with thinking (on by default), function calling and web search |
| `qwen3.5-omni-flash`, `qwen3.5-omni-plus` | text, image, audio, video | text + audio |
| `qwen3-omni-flash` (retires on 2027-03-01) | text + one other modality | text + audio, either thinking (`EnableThinking`) or speech |

**Understanding with a text answer** works through the DashScope API, so `GetMultimodalGenerationAsync` (streaming or not) and the `Microsoft.Extensions.AI` integration apply as for every multimodal model. An audio goes in an `AudioContent`, a url or the bytes of a local file, and `qwen3.8-omni-flash` returns its thinking in `ReasoningContent`:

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
                // a local file: MultimodalMessageContent.AudioContent(File.ReadAllBytes("meeting.wav"), "audio/wav")
                MultimodalMessageContent.AudioContent(audioUrl),
                MultimodalMessageContent.TextContent("请描述图片内容，并告诉我音频在说什么。")
            ])
        ]
    },
    Parameters = new MultimodalParameters()
});
Console.WriteLine(response.Output.Choices[0].Message.ReasoningContent); // the thinking
Console.WriteLine(response.Output.Choices[0].Message.Content[0].Text);
```

With `Microsoft.Extensions.AI` the audio is a `UriContent` (the media type follows the extension of the url) or a `DataContent` with an `audio/*` media type:

```csharp
var response = await chatClient.GetResponseAsync(new ChatMessage(ChatRole.User,
[
    new UriContent(new Uri(audioUrl)), new TextContent("这段音频在说什么")
]));
```

**Speech output** is delivered by the OpenAI compatible endpoint (`/compatible-mode/v1/chat/completions`) only, and in the streaming mode only: a non-streaming request (`OpenAiCompatibleGetChatCompletionAsync`) answers with the text, the audio is dropped although its tokens are still billed. The model streams the answer part by part, the audio speaking a part right after its text. The payload of the audio deltas is raw PCM (24 kHz, signed 16 bit, mono):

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
        // the voices differ by model (Tina for Qwen3.5-Omni, Cherry for Qwen3-Omni),
        // see the voice list of the Bailian docs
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

    var usage = chunk.Usage; // present in the last chunk
}

// a wav file is a 44 byte header in front of the pcm
using (var wav = new BinaryWriter(File.Create("answer.wav")))
{
    var pcm = audio.ToArray();
    wav.Write("RIFF"u8);
    wav.Write(36 + pcm.Length);
    wav.Write("WAVEfmt "u8);
    wav.Write(16);
    wav.Write((short)1); // pcm
    wav.Write((short)1); // mono
    wav.Write(24000);
    wav.Write(48000); // bytes per second
    wav.Write((short)2); // bytes per sample
    wav.Write((short)16); // bits per sample
    wav.Write("data"u8);
    wav.Write(pcm.Length);
    wav.Write(pcm);
}
```

The same request carries the other omni features of the OpenAI compatible endpoint: `ReasoningEffort` (`none` turns the thinking of `qwen3.8-omni-flash` off, `low` / `medium` / `xhigh` / `max` limit it) or `ThinkingBudget`, a `video` part (the frames of a video) and the `Fps` of a video, `UseMultichannel` for a spatial audio, `ResponseFormat`, and function calling with `Tools` / `ToolChoice`. The model asks for a tool in `ToolCalls`, answer it with a `tool` message and send the conversation again:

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
    ToolChoice = ToolChoice.FunctionChoice("get_weather"), // force the call, AutoChoice lets the model decide
    ReasoningEffort = "none"
};
var completion = await client.OpenAiCompatibleGetChatCompletionAsync(request);
var call = completion.Choices[0].Message.ToolCalls![0]; // finish reason "tool_calls", Arguments is a json string
messages.Add(new OpenAiCompatibleChatMessage { Role = "assistant", Content = [], ToolCalls = [call] });
messages.Add(new OpenAiCompatibleChatMessage
{
    Role = "tool", ToolCallId = call.Id,
    Content = [new OpenAiCompatibleChatContentPart(Type: "text", Text: "{\"weather\": \"晴\", \"temperature\": \"12℃\"}")]
});
request.ToolChoice = null; // let the model answer with the result of the tool
Console.WriteLine((await client.OpenAiCompatibleGetChatCompletionAsync(request)).Choices[0].Message.Content);
```

Function calling and web search also answered on the Qwen3.5-Omni models when tested, although the Bailian docs only describe them for Qwen3.8-Omni-Flash. The web search of `qwen3.8-omni-flash` (`EnableSearch` with the `agent` strategy, the only one it accepts) works in the streaming mode only and is served on the workspace domain only, so create the client with a `WorkspaceId` for it (see [Workspace and Region](#workspace-and-region)). Its stream opens with a chunk whose choice carries no delta:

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

Through the DashScope API the web search takes the `EnableSearch` / `SearchOptions` of the multimodal parameters, streaming only as well:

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

The gateway opens that stream with a default frame that only announces the assistant. The SDK reads it as any other frame, there is nothing to skip.

#### Real-Time Live Translation (Qwen-Livetranslate-Realtime)

The qwen3.5 / qwen3.8-livetranslate-flash-realtime models translate live speech (and video frames) into a target language. Create a session with `CreateLiveTranslateSocketSessionAsync`, configure the translation and stream the source audio:

```csharp
using var translator = await dashScopeClient.CreateLiveTranslateSocketSessionAsync("qwen3.8-livetranslate-flash-realtime");
await translator.UpdateSessionAsync(
    new LiveTranslateSession
    {
        InputAudioFormat = "pcm", // or opus
        SampleRate = 16000,
        InputAudioTranscription = new LiveTranslateTranscription(
            Model: "qwen3-asr-flash-realtime", Language: "zh"), // Model = null disables the source echo
        TurnDetection = new LiveTranslateTurnDetection { Threshold = 0.2f, SilenceDurationMs = 1000 },
        Translation = new LiveTranslateTranslation
        {
            Language = "en", // target language, defaults to en
            Corpus = new LiveTranslateCorpus
            {
                // hotwords: the source phrase always translates to the given target phrase
                Phrases = new Dictionary<string, string> { ["博客园"] = "Cnblogs" }
            }
        }
    });

// consume the events while the audio streams in (see below), then send the audio and finish
await using var audio = File.OpenRead("speech.pcm");
await translator.AppendAudioAsync(audio);
// AppendImageAsync(frame) sends video frames as base64 jpg (at most 2 per second, qwen3.8 only)
await translator.FinishAsync(); // the server finishes the remaining translation, then ends the session
```

The source text arrives as `conversation.item.input_audio_transcription.*` events and the translated text as `response.audio_transcript.text` / `.delta` events (`Text` + `Stash` accumulate the interim translation, the final one arrives in `response.audio_transcript.done` and `response.done`); the synthesized translation audio is available via `GetAudioAsync()`, or in chunks via `GetAudioChunksAsync()`:

```csharp
await foreach (var e in translator.GetEventsAsync())
{
    switch (e.Type)
    {
        case "conversation.item.input_audio_transcription.completed":
            Console.WriteLine($"Source: {e.Transcript} ({e.Language}, {e.Emotion})");
            break;
        case "response.audio_transcript.done":
            Console.WriteLine($"Translated: {e.Transcript}");
            break;
    }
}
```

The qwen3.8 model is documented with a different shape: `OutputModalities` plus `Audio.Input.TurnDetection` (speaker_detection separates speakers, the source and the translation items are correlated via `PreviousItemId`); it accepted the configuration above as well when tested (2026-12-06). Voice cloning (`EnableVoiceClone` + `VoiceCloneOptions.Frequency` never / once / always, with `Voice` set to "default" or a pre-cloned voice id) works on both models. In the manual mode (`TurnDetection = null`) the buffered audio is submitted with `CommitAudioAsync()`, which triggers the translation automatically.

#### Non-realtime translation (qwen3-livetranslate-flash)

The qwen3-livetranslate-flash models (they retire on 2027-03-01; the recommended replacement is `qwen-mt-uni`, see [Omni-Modal Translation](#omni-modal-translation-qwen-mt-uni)) translate an audio / video file in one shot. The SDK exposes their OpenAI compatible endpoint as the generic `OpenAiCompatibleGetChatCompletionAsync` / `OpenAiCompatibleGetChatCompletionStreamAsync` methods (the livetranslate models only support the streaming mode):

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
                    // an audio file; a video goes in a video_url part (Url)
                    new OpenAiCompatibleChatContentPart(
                        Type: "input_audio",
                        InputAudio: new OpenAiCompatibleChatInputAudio(Data: audioUrl, Format: "wav"))
                ]
            }
        ],
        Modalities = ["text", "audio"], // audio output is optional, ["text"] also works
        Audio = new OpenAiCompatibleChatAudioOptions(Voice: "Cherry", Format: "wav"),
        StreamOptions = new OpenAiCompatibleChatStreamOptions(IncludeUsage: true), // usage in the last chunk
        TranslationOptions = new OpenAiCompatibleTranslationOptions(SourceLang: "zh", TargetLang: "en")
    });

var text = new StringBuilder();
await foreach (var chunk in chunks)
{
    text.Append(chunk.Choices[0].Delta?.Content); // the translated text, delta by delta
    var audio = chunk.Choices[0].Delta?.Audio?.Data; // the base64 wav deltas, when audio output is on
    var usage = chunk.Usage; // present in the last chunk with IncludeUsage
}
```

### Decision Model (System One)

Get a structured decision from the decision model (`decision-model`; the preview `decision-model-preview` is accepted too and retires on 2026-12-14) via `OpenAiCompatibleGetSystemOneDecisionAsync`: a single forward pass answers every question of the request with a choice, a yes / no probability or a score, together with the probability distribution and, for a choice / score answer, the confidence. No text is generated, so the latency and the cost do not depend on the output length. It fits the high frequency decisions like ticket triage, content moderation, agent routing or result verification.

The API is only served on the workspace domain, the client has to be created with a `WorkspaceId` (see [Workspace and Region](#workspace-and-region)), otherwise the server answers 404.

```csharp
// the decision model is only served on the workspace domain
var workspaceClient = new DashScopeClient("your-api-key", workspaceId: "your-workspace-id");
var decision = await workspaceClient.OpenAiCompatibleGetSystemOneDecisionAsync(
    new SystemOneDecisionInput
    {
        Model = "decision-model",
        State = new { ticket_id = "T-1001", content = "订单支付后超过 24 小时仍未到账，用户无法继续使用核心服务，要求立即处理。" }, // a text, a conversation (an array) or a structured object
        Questions = new Dictionary<string, SystemOneQuestion>
        {
            // pick one of the options
            ["department"] = SystemOneQuestion.Choice(
                "应该由哪个团队处理？",
                new Dictionary<string, string>
                {
                    ["billing"] = "支付、退款和账单问题",
                    ["technical"] = "产品故障和集成问题"
                }),
            // yes / no, the answer is the probability of yes
            ["escalate"] = SystemOneQuestion.Noul("是否需要立即通知值班人员？"),
            // an ordered scale, from low to high
            ["severity"] = SystemOneQuestion.Score(
                "这个问题有多严重？",
                ["轻微问题，不影响功能", "部分功能受影响，但存在替代方案", "核心功能不可用，没有替代方案", "造成严重业务或安全影响"])
        }
    });

var answers = decision.Answers; // keyed by the question id of the request
var department = answers["department"];
Console.WriteLine($"{department.Choice} {department.Confidence:F2}"); // e.g. billing 0.9956
Console.WriteLine(department.Probabilities!["technical"]);            // e.g. 0.0022
Console.WriteLine(answers["escalate"].Noul);                          // P(yes), e.g. 0.9971
Console.WriteLine($"{answers["severity"].Score:F2}");                 // the probability weighted level index, e.g. 2.02
```

The fields of an answer depend on the type of the question: a `choice` answer carries `Choice`, `Confidence` and `Probabilities`, a `noul` answer carries `Noul` only, a `score` answer carries `Score`, `Confidence`, `Legend` (the level index to level description map) and `Probabilities`. A request takes at most 16 questions, a `choice` question at most 255 options and a `score` question 2-255 levels. Although the endpoint lives under `/compatible-mode`, a failed request throws a `DashScopeException` with the usual DashScope error detail.

The formal `decision-model` accepts one image input through `Image`, `Images` or `Assets`, at most one of the three may be set - even an explicit null counts as set. `Image` and `Images` are visible to every question of the request, an `Assets` image is only visible to the questions that reference its asset id: a reference is the asset id as a whole string value inside the `state` (shared by every question) or inside the `instructions` / `criteria` of the question. An image passes either a public HTTP / HTTPS url or a `data:image/...` Base64 data url in `Url`, or the pure Base64 of the image bytes (no data url prefix) in `DataBase64`, JPEG / PNG / WebP:

```csharp
var decision = await workspaceClient.OpenAiCompatibleGetSystemOneDecisionAsync(
    new SystemOneDecisionInput
    {
        Model = "decision-model",
        State = new { ticket_id = "T-1001", content = "用户声称商品已签收，要求核实并放款。" },
        Assets = new Dictionary<string, SystemOneImage>
        {
            // the type member is required for an asset, optional for Image / Images
            ["order_page"] = new() { Type = "image", Url = "https://example.com/order.png" },
            // a data url goes into Url, DataBase64 takes the pure Base64 without the prefix
            ["tracking_page"] = new() { Type = "image", Url = "data:image/png;base64,iVBORw0KGgo..." }
        },
        Questions = new Dictionary<string, SystemOneQuestion>
        {
            // an option description that equals the asset id attaches the image to the option
            ["order_status"] = SystemOneQuestion.Choice(
                "根据订单截图判断订单状态。",
                new Dictionary<string, string> { ["pending_delivery"] = "order_page", ["signed"] = "订单已签收" }),
            // an instructions string that equals the asset id attaches the image to the question
            ["signed"] = SystemOneQuestion.Noul("tracking_page")
        }
    });
```

Every asset has to be referenced at least once, otherwise the request fails with `ASSET_UNREFERENCED` - an image is never silently dropped. The limits are 4 images per question and 16 per request (an asset referenced by several questions counts once per question).

### Omni-Modal Translation (Qwen-MT-Uni)

Translate texts, documents (pdf, docx, pptx, xlsx, txt, html, md), images (png, jpg) or audio (mp3, wav) with the omni-modal translation model `qwen-mt-uni` via `GetUniTranslationAsync`, the call blocks until the result is ready. Pass the texts in `SourceTexts` or a publicly accessible file url in `FileUrl`, exactly one of them. A texts input comes back in `TranslatedTexts`, in the order of the source texts:

```csharp
var response = await dashScopeClient.GetUniTranslationAsync(
    new ModelRequest<UniTranslationInput>
    {
        Model = "qwen-mt-uni",
        Input = new UniTranslationInput
        {
            SourceTexts = ["机器学习正在改变世界。", "全场9折", "这款商品支持七天无理由退换。"],
            SourceLang = "zh", // unset to detect the source language
            TargetLang = "en",
            Ext = new UniTranslationInputExt
            {
                // Hint for the scene and translation style
                DomainHint = "These sentences are from seller-buyer conversations on a B2C ecommerce platform.",
                // A source text equal to one of them is kept as it is
                Sensitives = ["全场9折"],
                // Terms the model is guided to translate as given
                Glossary = [new UniTranslationGlossaryTerm("机器学习", "ML")]
            }
        }
    });
foreach (var text in response.Output.Data.TranslatedTexts)
{
    Console.WriteLine(text);
}
```

A file input comes back as a translated file of the same format (images as jpg, audio as mp3) in `TranslatedFileUrl`, a signed url valid for 24 hours:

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
                // The format when the url has no recognizable extension: image, pdf, docx, audio, ...
                FormatHint = "image",
                Config = new UniTranslationConfig
                {
                    // Skip translation for the main subject in the image, like people/product/logo
                    ImageSegment = true
                }
            }
        }
    });
Console.WriteLine(response.Output.Data.FileType); // strings, document, image or audio
Console.WriteLine($"Translated file url: {response.Output.Data.TranslatedFileUrl}");
```

Large documents and long audio take minutes, longer than the default `HttpClient` timeout: submit them as an asynchronous task with `CreateUniTranslationTaskAsync` (the same request) and poll `GetUniTranslationTaskAsync`:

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

// a translation that fails (e.g. the file cannot be downloaded) still ends with the status Succeeded
if (result.Output.Success == false)
{
    Console.WriteLine($"Translation failed: {result.Output.Message}");
}
else
{
    Console.WriteLine($"Translated file url: {result.Output.Data?.TranslatedFileUrl}");
}
```

## Model Inference

### Throughput Reservation

A throughput reservation buys input and output throughput for a base model under its own model code: the calls within the reserved throughput are not billed, what exceeds it follows the overflow strategy. It shares the routes of the deployments, so it is created with `CreateDeploymentAsync` and `Plan = "ptu"`, and it is billed from its creation.

```csharp
var reservation = await client.CreateDeploymentAsync(new DashScopeCreateDeploymentRequest
{
    ModelName = "qwen3.7-flash-2026-07-15",
    Plan = "ptu",
    ServiceTier = "ptu_fast",
    ChargeType = "post_paid",
    PtuCapacity = new DashScopePtuCapacity(200000, 20000) // the minimum: 200 kTPM in, 20 kTPM out
});
var code = reservation.Output.DeployedModel;    // call the model with this code
var instance = reservation.Output.InstanceId;   // the capacity instance the throughput was bought as
var operation = reservation.Output.OperationId; // the purchase, poll it

// wait until the purchase finished, the reservation runs then
DashScopeCapacityOperation finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetCapacityOperationAsync(code, operation!);
} while (finished.Output.OperationStatus == "PROCESSING");

// release the instance: it stops the billing. The reservation has to be stopped and deleted afterwards.
await client.DeleteCapacityInstanceAsync(code, instance!, reason: "done");
```

### Batch

Use `OpenAiCompatibleUploadFileAsync`, `OpenAiCompatibleCreateBatchAsync`, `OpenAiCompatibleGetBatchAsync`, `OpenAiCompatibleListBatchesAsync`, and `OpenAiCompatibleCancelBatchAsync` to manage batch jobs.

Batch API allows you to submit multiple requests in a single JSONL file for asynchronous processing, which is useful for large-scale tasks.

#### Upload File and Create Batch Job

```csharp
var client = new DashScopeClient("your-api-key", region: DashScopeRegion.Singapore);

// Prepare JSONL content
var jsonl =
    """
    {"custom_id":"1","method":"POST","url":"/v1/chat/ds-test","body":{"model":"batch-test-model","messages":[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":"你好！有什么可以帮助你的吗？"}]}}
    {"custom_id":"2","method":"POST","url":"/v1/chat/ds-test","body":{"model":"batch-test-model","messages":[{"role":"system","content":"You are a helpful assistant."},{"role":"user","content":"What is 2+2?"}]}}
    """;
using var stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonl));

// Upload file with purpose "batch"
var inputFile = await client.OpenAiCompatibleUploadFileAsync(stream, "batch_input.jsonl", "batch");

// Create batch job
var batch = await client.OpenAiCompatibleCreateBatchAsync(new DashScopeCreateBatchRequest()
{
    InputFileId = inputFile.Id.Value,
    CompletionWindow = "24h", // Supports "h" (hours) and "d" (days), range: 24h to 336h
    Endpoint = "/v1/chat/ds-test",
    Metadata = new DashScopeBatchMetadata()
    {
        DsName = "My Batch Job",           // Optional, max 100 characters
        DsDescription = "Description",      // Optional, max 200 characters
        DsBatchFinishCallback = "https://example.com/callback" // Optional callback URL
    }
});
```

#### Poll for Completion and Get Results

```csharp
// Poll batch status
batch = await client.OpenAiCompatibleGetBatchAsync(batch.Id);

// When completed, download the output file
if (batch.Status == "completed" && batch.OutputFileId != null)
{
    await using var result = await client.OpenAiCompatibleGetFileContentAsync(batch.OutputFileId);
    using var streamReader = new StreamReader(result);
    var content = await streamReader.ReadToEndAsync();
    // or save to a jsonl file
    // using var fileStream = new FileStream($"{batch.OutputFileId}.jsonl", FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
    // await result.CopyToAsync(fileStream);
}
```

#### List and Cancel Batches

```csharp
// List batches with optional filters
var batches = await client.OpenAiCompatibleListBatchesAsync(
    limit: 20,
    dsName: "keyword"); // Search by name

// Cancel a batch
var cancelled = await client.OpenAiCompatibleCancelBatchAsync(batchId);
```

#### Cleanup

```csharp
// Delete uploaded files when no longer needed
var deletion = await client.OpenAiCompatibleDeleteFileAsync(fileId);
Console.WriteLine(deletion.Deleted ? $"Deleted: {deletion.Id}" : $"Deletion failed: {deletion.Id}");
```

### Model Deployment

`CreateDeploymentAsync` (`POST /api/v1/deployments`) publishes a model as an online service. The `Plan` decides how it is served and billed: `mu` (model units, billed by the hour the deployment runs), `lora` (the shared LoRA deployment of an efficiently tuned model: the deployment is free, the calls are billed by their tokens), `ptu` (a throughput reservation, see [Throughput Reservation](#throughput-reservation)), `ptu_v2` (preset throughput), `dtu` (dedicated throughput, pre-paid) and `mr` (model routing, see [Model Routing](#model-routing)). Ask the catalog for the models and their templates first:

```csharp
var catalog = await client.ListDeployableModelsAsync(
    modelSource: "custom", version: "v1.0");

// a model unit deployment takes the deploy spec of its catalog template (a LoRA deployment of
// a tuned model takes plan "lora" and capacity 1 instead, and is free)
var deployment = await client.CreateDeploymentAsync(new DashScopeCreateDeploymentRequest
{
    ModelName = "text-embedding-v4",
    Plan = "mu",
    DeploySpec = "MU5",
    Capacity = 1
});

// a deployment takes 5 to 10 minutes, poll it until it runs
DashScopeDeployment running;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    running = await client.GetDeploymentAsync(deployment.Output.DeployedModel);
} while (running.Output.Status is "PENDING" or "DEPLOYING" or "STARTING");
Console.WriteLine(running.Output.DeployedModel); // the model code to call
```

### Model Routing

A model routing service routes every call to one of its candidate models, following the strategy of the routing model version it was created with: `EFFECT_FIRST` (quality before cost) or `COST_FIRST` (cost before quality). It shares the routes of the deployments, so it is created with `CreateDeploymentAsync` and `Plan = "mr"`, it needs neither a model nor a template, it runs as soon as it is created, and it is billed per token (post-paid only). List the routing model versions for the values to route with first:

```csharp
var versions = await client.ListRoutingModelVersionsAsync();
var version = versions.Output.RouteModelVersions[0]; // the latest one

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
Console.WriteLine(router.Output.DeployedModel); // auto-model-..., call it as the model

// replace the routing config as a whole: all three members are required, the service keeps
// running, only a running service accepts the change
await client.UpdateDeploymentAsync(router.Output.DeployedModel, new DashScopeUpdateDeploymentRequest
{
    RoutingConfig = new DashScopeRoutingConfig
    {
        RouteModelVersion = version.RouteModelVersion,
        Strategy = "COST_FIRST",
        CandidateModelIds = ["qwen3.8-flash", "glm-5.3"]
    }
});

// the lookup answers the models of the routing version that went offline, the list responses
// and the creation leave them out
var detail = await client.GetDeploymentAsync(router.Output.DeployedModel);
Console.WriteLine(detail.Output.RoutingConfig!.OfflineModelIds!.Count);

await client.DeleteDeploymentAsync(router.Output.DeployedModel); // from the running status directly
```

## Model Training

### Fine-Tuning

`CreateFineTuneJobAsync` (`POST /api/v1/fine-tunes`) creates a fine-tune job. The endpoint serves the fine-tuning of the text generation, image generation, video generation and speech synthesis models, and the facechain portrait model (see [Portrait (FaceChain)](#portrait-facechain)). Training is billed by the tokens it consumes, and only the Beijing region (cn-beijing) serves the API. The text generation and speech synthesis models take their datasets as `TrainingDatasets`, the image and video generation models and facechain take file ids or urls in `TrainingFileIds`. Upload the training file with `UploadFilesAsync` and the purpose `fine-tune` first:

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

Manage the job:

```csharp
// poll until it leaves the pending, queuing, running and canceling states
DashScopeFineTuneJob finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetFineTuneJobAsync(job.Output.JobId);
} while (finished.Output.Status is DashScopeTaskStatus.Pending or DashScopeTaskStatus.Queuing
         or DashScopeTaskStatus.Running or DashScopeTaskStatus.Canceling);
Console.WriteLine($"Tuned model: {finished.Output.FinetunedOutput}, tokens consumed: {finished.Output.Usage}");

// the training log: `line` lines from line `offset + 1` on, at most 1000 lines, 100 by default
var log = await client.GetFineTuneJobLogsAsync(job.Output.JobId, offset: 0, line: 100);
Console.WriteLine($"{log.Output.Logs.Count} of {log.Output.Total} lines");

// the jobs of the account, filtered by base model and paged
var page = await client.ListFineTuneJobsAsync(model: "qwen3-8b", pageNo: 1, pageSize: 10);

// cancel a running job (the tokens consumed so far are still billed) and delete its record
await client.CancelFineTuneJobAsync(job.Output.JobId);
await client.DeleteFineTuneJobAsync(job.Output.JobId);
```

See [Snapshot Files](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.FineTunes.cs) for API parameter examples.

### Checkpoints

A checkpoint is a snapshot of the model parameters a fine-tune job saved while it trained. `ListFineTuneJobCheckpointsAsync` (`GET /api/v1/fine-tunes/{jobId}/checkpoints`) lists them, ordered by step, the highest first:

```csharp
var checkpoints = await client.ListFineTuneJobCheckpointsAsync(job.Output.JobId);
foreach (var checkpoint in checkpoints.Output)
{
    Console.WriteLine($"{checkpoint.Checkpoint}: {checkpoint.Status} {checkpoint.ModelName}");
}

// publish an intermediate checkpoint as a deployable model, then poll the list until it succeeded
await client.ExportFineTuneJobCheckpointAsync(job.Output.JobId, "checkpoint-12", "my-model");
```

- The final checkpoint of a succeeded job is published as the tuned model: its `ModelName` is the `FinetunedOutput` of the job. An intermediate checkpoint stays pending until it is exported, and answers `ModelName` once it can be deployed.
- The export runs in the background: the checkpoint goes through the processing status and gets its model id right away, `{tuned model id}-c{step}`, and succeeds some time later (31 minutes in the capture). `modelName` only names the model in the console and has to be unique.
- The checkpoints expire two weeks after they were saved (`ExpireTime`).
- The image and video generation models validate their checkpoints against the validation dataset after every evaluation interval. `ListFineTuneJobValidationResultsAsync` names the checkpoints that produced a preview, `GetFineTuneJobValidationDetailsAsync` returns the previews page by page; the urls of the previews expire after 24 hours.

```csharp
var results = await client.ListFineTuneJobValidationResultsAsync(job.Output.JobId);
var details = await client.GetFineTuneJobValidationDetailsAsync(job.Output.JobId, results.Output[0].Checkpoint);
foreach (var preview in details.Output.Items)
{
    Console.WriteLine($"{preview.Prompt}: {preview.ImgPath ?? preview.VideoPath}");
}
```

See [Snapshot Files](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.FineTuneCheckpoints.cs) for API parameter examples.

### Model Compression

`CreateModelCompressionJobAsync` (`POST /api/v1/fine-tunes/compress/jobs`) compresses a custom model by quantization, which lowers its memory footprint and raises its throughput. A tuned model of a compressible base model can be compressed; a base model is rejected. The API is served in the Beijing region (cn-beijing) only.

**Create the client with the workspace id** (`new DashScopeClient(apiKey, workspaceId: "...")` or `DashScopeOptions.WorkspaceId`). The compression routes only answer the custom models of the workspace the `X-DashScope-WorkSpace` header names, even for the default business space of the key: without the header the templates list no custom model, and creating a job fails with `InvalidParameter` (`Model <model> is not ready for compression. Only READY custom models can be compressed.`) whatever the state of the model. Start with the templates:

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
    OutputModelSuffix = "sdk" // at most 8 lower case letters and digits
});

// poll until the job leaves the pending, queuing, running and canceling statuses
DashScopeModelCompressionJob finished;
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    finished = await client.GetModelCompressionJobAsync(job.Output.JobId);
} while (finished.Output.Status is "PENDING" or "QUEUING" or "RUNNING" or "CANCELING");
Console.WriteLine($"Compressed model: {finished.Output.QuantizedOutput}");

// the log is paged like the one of a fine-tune job; cancel takes a running job, delete a finished one
var log = await client.GetModelCompressionJobLogsAsync(job.Output.JobId, offset: 0, line: 100);
await client.CancelModelCompressionJobAsync(job.Output.JobId); // Output is "success"
await client.DeleteModelCompressionJobAsync(job.Output.JobId);  // keeps the compressed model
```

- `Output.BaseModels` names the base models whose tuned models can be compressed, `Output.CustomModels` the compressible models of the workspace with their templates. The `model` filter narrows both to one base model or to one custom model, and answers the id of a custom model in place of its display name. `lang` picks the language of the names and descriptions, `zh-CN` (the default) or `en-US`.
- A template lists the hyper parameters that may be overridden, with their types, ranges and defaults, in `HyperParameters`; an empty list means there is nothing to override. The NVFP4 template of qwen3.5-flash carries one, `calib_input`, of the type `select`.
- `Output.QuantizedOutput` is the id of the compressed model, `{base model}-{suffix}-{job id}`, answered from the creation of the job on; the model exists once the job succeeded, deploy it like any other model. `Output.Usage` is the GPU time the job consumed in seconds, `Output.Error` the reason of a failure, `Output.WorkspaceId` the workspace of the job.
- `ListModelCompressionJobsAsync` pages through the jobs, every filter is an optional parameter (status, model, template, times, paging). `GetModelCompressionJobLogsAsync` reads the log like the log of a fine-tune job.
- `CancelModelCompressionJobAsync` and `DeleteModelCompressionJobAsync` carry no payload and answer `success` in `Output`, a plain string where the fine-tune jobs answer an object with a status. Deleting a job keeps the compressed model.

### Model Import

`CreateModelImportJobAsync` (`POST /api/v1/custom_models/import`) imports a LoRA model stored in OSS, so it can be deployed like a fine-tuned one. Only the Beijing region (cn-beijing) serves the API. The bucket has to be tagged `bailian-datahub-access=read` and the Bailian service linked role has to be authorized for OSS first, both is done in the console, see [the Bailian documentation](https://docs.bailian.console.aliyun.com/zh/model-studio/model-import):

```csharp
var job = await client.CreateModelImportJobAsync(new DashScopeCreateModelImportJobRequest
{
    ModelName = "qwen3-32b",
    WeightType = "lora",
    StorageInfo = new DashScopeModelImportStorage("my-model-bucket", "models/qwen3-32b-lora/")
});
```

- `ModelName` is the base model the imported model was tuned from, only some base models can be imported (Qwen3, Qwen3-VL, Qwen2.5 and Qwen2.5-VL). `WeightType` is `lora`: only LoRA models can be imported. `Source` is always `oss`.
- `StorageInfo.ObjectKey` is the path prefix holding `adapter_model.safetensors`, `adapter_config.json` and `config.json` directly in it, ending with a slash.
- Poll `GetModelImportJobAsync` until `Output.Status` is `SUCCESSED` (the model can be deployed with `Output.ModelName`) or `FAILED` (the reason is in `Output.ErrorCode`). `WeightType` is only answered when the job is created.

```csharp
var page = await client.ListModelImportJobsAsync(status: "SUCCESSED");
await client.DeleteModelImportJobAsync(job.Output.JobId); // only a job that succeeded or failed
```

See [Snapshot Files](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.ModelImport.cs) for API parameter examples.

## Application Call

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
`ApplicationRequest` uses `Dictionary<string, object?>` as the default type for `BizParams`.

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
For strong typing support, you can use the generic class `ApplicationRequest<TBizParams>`.
Note that the SDK uses `snake_case` for JSON serialization. If your application uses different naming conventions, manually specify the serialized property names using `[JsonPropertyName("camelCase")]`.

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

Agent applications take the model of this call and some switches in `Parameters`, which take precedence over the configuration of the console, and the urls of the files to answer questions upon in `FileList`:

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

A workflow application streams the execution of its nodes in `Output.WorkflowMessage` when `FlowStreamMode` is `ApplicationFlowStreamModes.MessageFormatPlus` (every node, including the nodes inside loop and batch sub-canvases) or `ApplicationFlowStreamModes.MessageFormat` (the output node or the end node only). Nodes inside a sub-canvas name the loop or batch node in `ParentNodeId`. The last chunk carries the final `Text` and `Usage` instead of a workflow message:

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

## Model Management

### Model List

List the models of Bailian with `ListModelsAsync` (`GET /api/v1/models`). Every model carries its capabilities, the input / output modalities, the features, the prices and the token limits. One page is returned per call:

```csharp
var page = await client.ListModelsAsync(
    capabilities: ["TG", "VU"], // text generation or visual understanding
    pageSize: 100);
foreach (var modelInfo in page.Output.Models)
{
    Console.WriteLine($"{modelInfo.Model}: {string.Join(", ", modelInfo.Capabilities)}");
}

Console.WriteLine($"{page.Output.Total} models in total"); // increase pageNo to read the next pages

// look one model up
var qwen = (await client.ListModelsAsync(model: "qwen3.7-max")).Output.Models[0];
Console.WriteLine($"{qwen.Name} takes up to {qwen.ModelInfo.MaxInputTokens} input tokens, published at {qwen.PublishedTime}");
```

- `Model` matches the id exactly and the letter case matters (`Qwen3.7-Max` lists nothing). The service ignores an empty value and answers the whole list, leave it unset instead.
- A model supplied directly by a third party carries the vendor in its id (`ZHIPU/GLM-5.3`, `xiaomi/mimo-v2.6-pro-ultraspeed`) and in `InferenceProvider`, the models hosted by Bailian have `aliyun-bailian` there.

See [Snapshot Files](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.cs) for API parameter examples.

Review [Tests](./test) for comprehensive usage examples.

### Model Rate Limits

Query the rate limit quotas of the models with `ListModelLimitsAsync` (`GET /api/v1/models/limits`). Every row carries the account level limit of the model (`ModelLimit`, the upper bound shared by every workspace of the account) and its workspace level limit (`WorkspaceLimit`, null when none was set):

```csharp
var page = await client.ListModelLimitsAsync(model: "qwen3.7-plus");
var quota = page.Output.Quotas[0];
Console.WriteLine($"{quota.Model}: {quota.ModelLimit.RequestLimit} requests / {quota.ModelLimit.RequestLimitPeriod}s");
```

Update the workspace level limits (QPM/TPM) with `UpdateModelLimitsAsync` (`POST /api/v1/models/limits`), 1 to 200 models per call. An overlay (the default) only changes the given members, a deletion clears every workspace level limit of the model:

```csharp
// set QPM=60 and TPM=100000 in one overlay
await client.UpdateModelLimitsAsync(
    [new DashScopeUpdateModelLimit("qwen3.7-plus", RequestLimit: 60, UsageLimit: 100000)]);

// remove the workspace level limits of a model again
await client.UpdateModelLimitsAsync([new DashScopeUpdateModelLimit("qwen3.7-plus", "DELETE")]);
```

See [Snapshot Files](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.cs) for API parameter examples.

Review [Tests](./test) for comprehensive usage examples.

### Model Permissions

Query the model authorizations of the workspace with `ListModelPermissionsAsync` (`GET /api/v1/models/permissions`). The default scope lists every model the workspace may authorize, `AuthorizationScope = "AUTHORIZED"` only the ones it is authorized for:

```csharp
var page = await client.ListModelPermissionsAsync(authorizationScope: "AUTHORIZED", name: "qwen");
foreach (var permission in page.Output.Permissions)
{
    Console.WriteLine($"{permission.Model} ({permission.Name}): inference={permission.Permissions.Inference}");
}
```

Update the authorizations with `UpdateModelPermissionsAsync` (`POST /api/v1/models/permissions`), up to 20 models per call. A member left null keeps the current authorization:

```csharp
// authorize qwen3.7-plus for inference and fine tuning
await client.UpdateModelPermissionsAsync(
    [new DashScopeUpdateModelPermission("qwen3.7-plus", Inference: true, FineTune: true)]);

// revoke the inference authorization again
await client.UpdateModelPermissionsAsync([new DashScopeUpdateModelPermission("qwen3.7-plus", Inference: false)]);

// one click authorization: every inference model of the workspace, including the ones added later
await client.UpdateModelPermissionsAsync(accessAllEntities: "OPEN");
```

- `accessAllEntities` is the one click authorization switch: `OPEN` authorizes every inference model (including the ones added later), `CLOSE` turns it off and clears every inference authorization of the workspace, `KEEP` (the default) keeps the per model behavior. While it is on, the per model `Inference` changes are accepted but have no effect, turn it off first.

See [Snapshot Files](./test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.cs) for API parameter examples.

Review [Tests](./test) for comprehensive usage examples.

## Temporary API Key

Create a short-lived API key with `CreateTemporaryApiKeyAsync` (`POST /api/v1/tokens`) to call the models from an untrusted environment (browser, mobile app) without exposing the permanent key. The temporary key inherits all the permissions of the key signing the request, it cannot be revoked and stops working once it expired:

```csharp
var temporaryApiKey = await client.CreateTemporaryApiKeyAsync();     // expires in 60 seconds
var temporaryApiKey = await client.CreateTemporaryApiKeyAsync(1800); // time to live in seconds, at most 1800
Console.WriteLine($"{temporaryApiKey.Token} expires at {temporaryApiKey.ExpiresAt}"); // Unix timestamp, in seconds
```

Hand the `Token` to the untrusted client through your own backend, see [the Bailian documentation](https://docs.bailian.console.aliyun.com/zh/model-studio/generate-temporary-api-key) for the usage scenarios.

## Async Task Callback (EventBridge)

Polling a task with the `Get*TaskAsync` methods costs a request per round, and the task query API is throttled at 20 QPS. Bailian reports every finished asynchronous task to EventBridge, whether it succeeded or failed, and EventBridge pushes a `dashscope:System:AsyncTaskFinish` event to the HTTP callback url you configure, see [the Bailian documentation](https://docs.bailian.console.aliyun.com/zh/model-studio/async-task-api). `DashScopeAsyncTaskFinishEvent` maps the body of the callback:

```csharp
// ASP.NET Core minimal API, the event binds with the default JSON options (Deserialize needs using System.Text.Json)
app.MapPost("/dashscope/task-callback", async (DashScopeAsyncTaskFinishEvent @event, IDashScopeClient client) =>
{
    // other events may be routed to the same url
    if (@event.Type != "dashscope:System:AsyncTaskFinish")
    {
        return Results.BadRequest();
    }

    var task = @event.Data;
    ImageGenerationOutput output;
    if (task.ContainResult)
    {
        // the event carries the result of the task query already, read it as the response type of
        // the Get*TaskAsync method of the model api the task was created with
        output = task.OutputResult!.Value
            .Deserialize<ModelResponse<ImageGenerationOutput, MultimodalTokenUsage>>(DashScopeDefaults.SerializationOptions)!.Output;
    }
    else
    {
        // query once instead of polling, with the method of the model api the task was created with
        output = (await client.GetImageGenerationTaskAsync(task.TaskId)).Output;
    }

    Console.WriteLine($"{task.TaskId} is {output.TaskStatus}, model api {task.UserApiUniqueKey}");
    Console.WriteLine(output.TaskStatus == DashScopeTaskStatus.Failed
        ? $"Task failed: {output.Code} {output.Message}"
        : $"Image URL: {output.Choices?[0].Message.Content[0].Image}");
    return Results.Ok();
});
```

