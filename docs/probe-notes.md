# 探测记录

抓取 RawHttpData 夹具时查明的百炼服务端行为（接受什么、拒绝什么、返回什么），以及由此产生的 SDK 设计决定和历史。这里是记录而不是指南：如何新增用例、回放夹具见 [CONTRIBUTING.md](../CONTRIBUTING.md)。探测得出的记录都注明了来源用例和探测日期。服务端会变化（模型下线、限流调整），依赖某条记录之前请先向服务端核实；新的探测结论也记在这里，不要写进贡献指南。

## 聊天消息

文本生成端点和多模态生成端点。

### 消息的角色与 `name`

消息的角色和 `name`（`single-generation-message-developer-role-nosse`、`multimodal-generation-developer-role-nosse`）：两个端点都不认识 developer 角色，无论消息放在哪个位置都返回 `400 InternalError.Algo.InvalidParameter: Role must be in ["user", "assistant", "system", "function", "plugin", "tool"] and the role in last message must be in ["user", "function", "tool"]`；`IChatClient` 把 developer 消息作为 system 消息发送，其他角色抛出 `NotSupportedException`（以前两者都被静默丢弃）。2026-12-02 用 qwen-plus、qwen-max、qwen3.6-plus 和 qwen3-vl-plus 探测：角色校验区分大小写（`System`、`User` 得到同样的报错），而 Microsoft.Extensions.AI 比较角色时不区分大小写，所以聊天客户端一律发送小写角色；developer 角色只在 OpenAI 兼容的 Conversations 和 Responses 接口文档里有（`openai-compatible-conversations.md`、`qwen-api-via-openai-responses.md`），`IChatClient` 不调用它们；system、user、assistant、tool 消息上的 `name` 两个端点都不拒绝（中文、空白、80 个字符都一样），但这是服务端忽略了未知字段，而不是支持：文档没有列出它，带不带它的 prompt token 数完全相同，问模型"我叫什么"回答 `UNKNOWN`，带 name 的 system 消息照常生效。所以聊天客户端丢弃消息的 `AuthorName`，不发送 `name`。以前文本生成端点上它被当成 `tool_call_id` 发出（服务端同样没有拒绝），`TextChatMessage.Assistant(name: ...)` 也把它放进了 `tool_call_id`；该参数随 2.0.0 删除。

### 联网搜索

用例：`single-generation-message-search-*`、`multimodal-generation-with-websearch-*`。

联网搜索用例需要 `search_options.enable_source: true`，服务端才会在 `search_info` 里返回来源：只传 `enable_search` 会搜索（`usage.plugins.search` 有计数），但没有 `search_info`。

2026-11-30 探测：流式响应默认每个 chunk 都重复完整的 `search_results`，`prepend_search_result` 为 `true` 时只有第一个 chunk 带，其余 chunk 返回空列表；思考模型在多模态端点上会先流出几百个 `content: []` 的 chunk（先输出思考内容）才出现正文，这些 chunk 同样带着搜索结果；`search_results[].title` 可能为 `null`；开启 `enable_citation` 后模型会在文本里加 `[1]` / `[ref_1]` 角标（编号即结果的 `index`，也会出现表示“无来源”的 `[无]`），而且角标经常被切在两个 chunk 之间（`…[1` | `]…`）；`tools: []`，以及没有任何工具时的 `tool_choice` / `parallel_tool_calls`，两个端点都接受。

### 托管文件：`fileid://`

`fileid://` 只在文本生成端点的 system 消息里被读取，且只有 qwen-long 和 qwen-doc-turbo 支持（`conversation-generation-message-with-files-sse`，多个 id 可以用逗号连接）。2026-11-30 探测：放在 user 消息里时模型只会把 id 当成文本，并回答无法访问文件（状态码 200）；多模态端点和 qwen-plus 会接受请求但忽略文件；文本生成端点要求 content 是字符串（数组形式返回 `400 Input error. Input should be a valid string: input.messages.0.content`）。`IChatClient` 据此映射 `HostedFileContent`，并拒绝两个端点都无法承载的内容（见 README 的「托管文件」）；`AsHostedFileClient()` 封装的是 SDK 的文件路由。两者都由 `Cnblogs.DashScope.AI.UnitTests` 里基于文件用例抓包的映射测试覆盖。

### PDF

用例：`multimodal-generation-pdf-url-sse`、`multimodal-generation-pdf-base64-sse`。

PDF 是唯一能被多模态端点内联读取的文档；后者的字节放在用例旁的 `<name>.input.pdf` 里，以 data URI 发送。

2026-12-01 探测：PDF 放在 **user** 消息里，写成 `{"file_url": ...}` 或 `{"file_data": "data:application/pdf;base64,..."}` 并带 `filename`（文档要求带文件名，服务端不带也接受；data URI 里写什么媒体类型也都不影响），qwen4-max、qwen3.8-max、qwen3.8-flash、kimi-k3.1-pro 都能读取（qwen3.8-27b 和 qwen3.8-max-0902 在文档的支持列表里，未探测）；放在 system 消息里会被拒绝：`400 An incorrect modal `file` was entered ... in the wrong position`；非 PDF 的 URL 返回 `400 Input file must be a valid PDF`；`fileid://` 返回 `400 file_url must be a valid HTTP or HTTPS URL`；临时上传得到的 `oss://` 链接只有带上 `X-DashScope-OssResourceResolve: enable` 时才会被解析，SDK 会在内容里出现这种链接时发送该请求头；已存储文件的签名下载链接（`GetFileAsync`）同样可以作为 URL 传入；解析页数在 `usage.plugins.pdf_page_parser`（`count`、`strategy: normal`）里返回。这个功能的页面在服务端的用户指南里，不在 `docs/bailian/` 快照中（刷新脚本只拉 API 参考那棵树）；把 PDF 塞进 `image` 会被拒绝（`The image format is illegal and cannot be opened`），最初就是这样误判成不支持的。

### base64 data uri 形式的音频、额度校验与端点校验

用例：`multimodal-generation-omni-audio-input-base64-sse`，字节放在用例旁的 `<name>.input.mp3` 里，请求体里是 `data:audio/mpeg;base64,...`。

2026-11-30 探测：qwen3.8-omni-flash 对 `audio/wav` 和 `audio/mpeg` 都接受带媒体类型的 data uri，而百炼文档里的写法不带媒体类型（`data:;base64,...`），这种写法 Microsoft.Extensions.AI 的 `DataContent` 只有在调用方传入媒体类型时才会被映射；额度校验先于端点校验，免费额度用完的模型（`qwen-audio-turbo`，已不在模型列表接口中）在多模态端点和文本生成端点上都返回 `403 Throttling.AllocationQuota`，这说明模型仍然存在（已下线的模型返回 `400 Model not exist`，如 `qwen-audio-plus`），但不能说明它由哪个端点提供服务。

## 文件存储

用例：`upload-file-compatible`、`get-file-compatible`、`list-files-compatible`、`delete-file-compatible`、`get-file-content-compatible`、`get-file-content-compatible-not-batch-output`、`get-file-content-compatible-unknown`。

2026-11-30 探测：兼容上传必须带 purpose（400 `'purpose' is a required property`），小文件上传后立即是 `status: processed`；列表最新的文件在前，`after` 是上一页最后一个文件的 id，`limit` 最大 2000（列表路由不认识的 purpose 返回 400 `The request parameters is in a wrong format`）；内容接口只提供 `batch_output` 文件，其他 purpose 一律 400 `file purpose must be batch_output`，这类文件要从原生详情（`GET /api/v1/files/{file_id}`，仅北京地域开放）的 `url` 下载，那是服务端以 `http://` 写出的 OSS 签名链接，换成 `https://` 同样可用（GET 和 Range 可用，HEAD 返回 403 `SignatureDoesNotMatch`）；不存在的 id 在兼容路由上返回 404 `No such File object`，在原生路由上返回 400 `InvalidParameter` `File not found`；两套接口共用同一个存储（兼容接口的列表和删除也能看到原生上传的文件，它们的 id 是 UUID，没有 `purpose`），但只有兼容上传得到的 id（`file-fe-…`）能作为聊天消息里的 `fileid://`（原生 id 返回 400 `Invalid file [id:…]`）；上传路由限流 3 QPS，查询、列表和删除路由共用 10 QPS（连发会返回 429 `Too many requests in route`）。

### SDK 的文件存储客户端

`IDashScopeClient.DownloadFileAsync` 对批量任务的输出走内容接口，对其他文件走其详情里的下载链接；`DownloadFileSerializationTests` 用上面的拒绝抓包、`get-file` 抓包和一个模拟的下载链接覆盖这三次请求（抓包里的链接提交时早已过期；无论服务端写成什么 scheme，链接都以 `https` 请求，GET 和 Range 可用，HEAD 不可用）。无论以哪种方式创建客户端，与百炼通信的 HttpClient 都把 API Key 放在默认请求头里，而默认请求头无法针对单个请求去掉：下载链接和临时上传都属于文件存储（`dashscope-file-mgr.oss-cn-beijing.aliyuncs.com`），它靠签名链接或授权字段校验请求，所以它们走 `DashScopeClientCore` 的第三个参数，一个单独的、不带 Key 的客户端。`DashScopeClient` 的所有实例共用一个，DI 下是命名客户端 `Cnblogs.DashScope.FileStorage`。`IDashScopeClient.DownloadFromUrlAsync` 用它下载服务端给出的任意签名 URL（生成图片的 URL 在 `dashscope-result-*.oss-*.aliyuncs.com`、kling / vidu 自己的 CDN 上，不属于文件存储，但同样是签名链接、同样不能带 Key），`IImageGenerator` 取 `DataContent` 时走的就是它。它返回 `DashScopeDownloadStream`：一个 `Stream`，`MediaType` 取自响应头的 `Content-Type`（去掉参数）；2026-12-03 实测 qwen-image-3.0 和 wanx2.1-t2i-turbo 生成的图片（`dashscope-a717.oss-accelerate.aliyuncs.com` 与 `dashscope-5859.oss-cn-wulanchabu-acdr-1.aliyuncs.com` 两个 bucket）都返回 `Content-Type: image/png`，所以 `IImageGenerator` 下载后的媒体类型以响应头为准，响应头不是图片类型时退回 URL 的扩展名，再没有就按文档默认 png。跟进下载链接（`DownloadFileAsync`）以前把链接一律改写成 `https` 加 443 端口，现在只在链接写的是 `http` 时改写，显式的 80 端口换成 443，其他端口保持不变；入口还要求 URL 是绝对的 http / https 地址，`UriBuilder` 会把 `--nologo` 这样的字符串当成主机名去连接。`UploadTemporaryFileAsync` 以前用主客户端把表单提交到该主机，会带上 Key；`Upload_SubmitFileForm_SendsNoApiKeyAsync` 防止这个问题回来。

## 语音合成

用例：`speech-synthesizer`、`speech-synthesizer-invalid-voice`、`qwen-audio-tts`、`sambert`（抓包）；`TextToSpeechClientTests`（`ITextToSpeechClient` 的映射，跑在 fake socket 上）。下面的结论来自 2026-12-02 对 `wss://dashscope.aliyuncs.com/api-ws/v1/inference/` 的直接探测，模型为 cosyvoice-v2、cosyvoice-v3-flash 和 qwen-audio-3.1-tts-flash。

- **默认格式是 pcm，不是文档写的 mp3**：run-task 不带 `format` 时三个模型返回的都是裸 PCM（cosyvoice-v2 用 ffprobe 核对为 24 kHz、16 位、单声道，文档写的默认采样率是 22050）。显式指定时 `mp3` 以 ID3 标签开头，实测码率约 150–160 kbps（文档写的默认 `bit_rate` 是 32）；`wav` 的 RIFF 长度是 `0x7FFFFFFF` 占位（流式拿不到总长度）；`opus` 是 Ogg 封装（`OggS`）。`ITextToSpeechClient` 不指定 `AudioFormat` 时据此从音频的前几个字节识别媒体类型，识别不出来按 pcm。
- **音频分片**：每帧之前有一条 `sentence-synthesis` 事件。cosyvoice 约每 180 ms 一阵，每帧 PCM 8000 字节、mp3 3360 字节、opus 250–320 字节，一阵里有 3–6 帧；qwen-audio-tts 的 PCM 以 2400 字节为单位。`DashScopeClientWebSocket` 以前把二进制帧拆成逐字节写进通道，会话层拿不到帧边界；现在二进制通道按「一次接收一块」传递（`BinaryChunks`；套接字一次最多读 4096 字节，所以 8000 字节的 PCM 帧是 4096 + 3904 两块，mp3 一帧就是一块），`BinaryOutput` 经 `FlatteningChannelReader` 保持逐字节的读法，`SpeechSynthesizerSocketSession.GetAudioChunksAsync()` 和 `ITextToSpeechClient` 按块消费，mp3 下一个 update 对应服务端一帧。
- **错误路径**：音色不存在、不传音色、`format` 非法、模型不存在时，服务端都是先回 `task-started`，收到 continue-task / finish-task 之后才回 `task-failed`（`InvalidParameter`：`[cosyvoice:]Engine return error code: 418`、`Request format is invalid!`、`Model not exist.`），没有 run-task 直接被拒的情况。`task-failed` 事件**不带 `attributes`**（其他事件带 `{}`），`DashScopeWebSocketResponseHeader.Attributes` 读出来是 null。`DashScopeClientWebSocket.ReceiveMessagesAsync` 的 task-failed 分支因此一度抛不出它想抛的 `DashScopeException`：分支里的 `CloseAsync()` 已经完成了两个输出通道，紧接着的 `Writer.Complete()` 对已完成的通道会抛 `ChannelClosedException`（`TryComplete()` 才是空操作），后面带 `Attributes.RequestUuid` 解引用的 `throw` 从未执行到。两处都已修复，接收任务现在以 `DashScopeException` 结束（`ReceiveMessageAsync_TaskFailedWithoutAttributes_FaultsReceiveLoopWithTaskErrorAsync`）；该任务无人 await，对外可观察的行为没有变化。单条 continue-task 超过 20000 字符会被拒绝（`Each request sends text is limited: 20000, current: 20001`）。cosyvoice-v1 已下线（`Model not exist.`）。
- **取值校验**：`rate: 5.0`、`volume: 500`、`language_hints: ["zh-CN"]` 都被接受并正常合成（文档的范围是 rate 0.5–2.0、volume 0–100、语言码两位），服务端不校验这些取值。
- `task-started` 事件带 `task_uuid`，cosyvoice 也有（此前只在 Sambert 和 qwen-audio-asr-flash-streaming 上记录过）。
- **字级时间戳的事件会超过接收缓冲**：`word_timestamp_enabled: true` 时，带 `sentence` 的 `result-generated` 事件是累积快照，每条都带到目前为止的全部 `words`（每个词约 120 字节）：300 字的文本里这种文本消息从 4501 字节一路涨到 40958 字节。`DashScopeClientWebSocket.ReceiveMessageAsync` 以前对文本消息只 `ReceiveAsync` 一次（4096 字节的缓冲，不看 `EndOfMessage`），多出来的部分被丢掉，截断的 JSON 反序列化抛 `JsonReaderException`，`catch` 里把套接字关掉：cosyvoice-v2（mp3）上 40 字及以上的文本，消息流停在 `result-generated`、没有 `task-finished`，音频在 139771 字节处截断，消费方拿不到任何异常；19 字的文本碰巧不超限。现在文本消息按 `EndOfMessage` 拼接（`ReceiveMessageAsync_ReceiveLongText_AssembleThePartsOfTheMessageAsync`、`GetMessagesAsync_SentenceEndLongerThanTheReceiveBuffer_YieldsTheWholeEventAsync`），修复后 300 字的文本收到 401 条消息（其中 38 条超过 4096 字节）、以 `task-finished` 结束，1191931 字节的音频长 59.6 秒，最后一个词的 `end_time` 是 59525 毫秒。走这个接收循环的只有语音合成和语音识别（`SpeechRecognitionSocketSession`）两个会话；realtime 系列的会话各有自己的接收循环，一直按 `EndOfMessage` 拼接，它们的 `response.audio.delta` 事件本来就常有 10–26 KB（`socket-qwen-*-realtime*.response.audio.delta*.json`）。
- **提前中断**：消费方在 `task-finished` 之前放弃枚举时，会话释放、套接字关闭而不归还连接池，之后的调用照常可用。`finish-task` 的 `directive: cancel` 只有北京地域的 CosyVoice v2 及以上支持，所以 `ITextToSpeechClient` 清理时不发取消指令。

## 语音识别

用例：`speech-recognition`、`speech-recognition-8k`、`speech-recognition-en`、`speech-recognition-invalid`、`fun-asr-realtime`、`qwen-audio-asr-streaming`、`qwen-asr-message`（抓包）；`SpeechToTextClientTests`（`ISpeechToTextClient` 的映射，跑在 fake socket 上）。下面的结论来自 2026-12-02 对 `wss://dashscope.aliyuncs.com/api-ws/v1/inference/` 的直接探测，模型为 paraformer-realtime-v2，音频是 3.86 秒的 16 kHz 单声道 speech.wav 及其重采样版本。

- **服务端按 `sample_rate` 解读音频**：同一段 8 kHz 的裸 PCM 不声明采样率（默认 16000）时被当成两倍速，句子的 `end_time` 是 1920 ms、计费时长 2 秒；声明 `sample_rate: 8000` 后是 3600 ms、4 秒。`ISpeechToTextClient` 因此在流能回绕时从头几个字节识别格式，wav 文件连采样率一起从 `fmt ` 块读取（`SpeechToTextOptions.SpeechSampleRate` 优先）。
- **格式识别**：`RIFF....WAVE` → `wav`；`ID3` 或合法的 MPEG 帧头 → `mp3`（11 个同步位之外还要求版本、层级都不是保留值，码率索引和采样率索引也都不是保留值，裸 PCM 开头的两个采样碰巧以 0xFF 打头时不会误判）；`OggS` → `opus`；其余按参数里的 `format`。8 kHz 的 wav 和英文 mp3（`socket-speech-recognition-en.input.mp3`）不声明格式都能正确识别，时间戳和计费时长与实际一致。
- **推送速率**：整段音频以最快速度推完再发 finish-task，中间结果照常逐句返回（3.86 秒的音频有 8 条中间结果和 1 条最终结果），不需要按实时速率发送。
- **用量**：paraformer 和 fun-asr 按音频时长计费，`usage.duration` 按文档是当前任务的计费时长，随每句的最终结果返回，`task-finished` 不一定带；qwen-audio-3.1 系列另外带 `input_tokens` / `output_tokens` / `total_tokens`。`ISpeechToTextClient` 把最后一次上报的用量放进 `SessionClose` 更新。

## 图像生成

用例：`multimodal-generation-image`、`multimodal-generation-image-edit`、`multimodal-generation-wan26-t2i`、`multimodal-generation-wan26-image-edit`、`multimodal-generation-wan27-t2i`、`multimodal-generation-z-image`（同步接口）；`image-generation-wan26-t2i-task`、`image-generation-kling-t2i-task`、`image-generation-kling-omni-series-task`、`image-generation-vidu-r2i-task` 及其 `get-task-*`（新版异步接口）；`image-synthesis`、`image-edit-instruction`、`image-edit-function` 及其 `get-task-*`（旧版异步接口）；`ImageGeneratorTests`（`IImageGenerator` 的映射，Mock `IDashScopeClient`）。

- **模型到接口的归属**（来自 `docs/bailian/` 快照：`qwen-image-generation-and-editing-api-reference.md`、`text-to-image-v2-api-reference.md`、`wan-image-generation-api-reference.md`、`wan-image-generation-and-editing-api-reference.md`、`kling-image-generation-api-reference.md`、`vidu-image-generation-api-reference.md`、`wanx-image-edit-api-reference.md`、`wan2-5-image-edit-api-reference.md`，2026-12-03 核对）：同步接口 `services/aigc/multimodal-generation/generation` 服务 qwen-image 全系（2.0 / 2.1 / 3.0 及编辑模型）、`wan2.6-t2i`、`wan2.6-image`、`wan2.7-image(-pro)` 和 z-image，文生图和编辑共用同一个请求体（单条 user 消息，`content` 里是 `image` 加一个 `text`）。qwen-image 2.1 / 3.0 和 wan2.6 / wan2.7 另有异步接口，但 URL 不同：是 `services/aigc/image-generation/generation` 加 `X-DashScope-Async: enable`，缺请求头报 `current user api does not support synchronous calls`；kling / vidu 的图像模型只有这个异步接口（结果在 `choices[].message.content[].image`，风格重绘模型 wanx-style-repaint-v1 在 `results[].url`）。wan2.5 及以下的文生图模型（wanx-v1、wanx2.0 / wanx2.1、wan2.2、wan2.5-t2i-preview）只有旧版的 `services/aigc/text2image/image-synthesis`（`input.prompt`、`input.negative_prompt`，反向提示词不在 `parameters` 里），编辑模型 wan2.5-i2i-preview（`images` + `prompt`）和 wanx2.1-imageedit（`function` + `base_image_url`，`function` 必填）只有 `services/aigc/image2image/image-synthesis`；两个旧版接口的结果都在 `output.results[].url`，多图任务部分失败时任务状态仍是 SUCCEEDED，失败的子项带 `code` / `message` 而没有 `url`。`IImageGenerator` 据此按模型前缀选择接口，未命中的模型走同步接口，由服务端拒绝。
- **`usage` 的形状随模型不同**：qwen-image-3.0 是 `input_image_count` / `input_image_type` / `output_image_count` / `output_image_type` / `output_width` / `output_height`（没有 `image_count`，也没有 token），qwen-image-2.x 和 z-image 是 `image_count` / `width` / `height`，wan2.6 是 `image_count` / `size`（`1280*1280`）加恒为 0 的 token，wan2.7 的 token 不为 0（104 / 2），kling / vidu 是 `image_count` / `size` / `SR`。`MultimodalTokenUsage` 补上了 qwen-image-3.0 的六个成员；`IImageGenerator` 把宽高在这些写法之间归一，`size` 是 `width*height` 时解析出宽高。
- **z-image 会把提示词一起返回**：`content` 里除了 `image` 还有一个 `text`，映射时只取带 `image` 的内容。
- 2026-12-03 用 qwen-image-3.0 和 wanx2.1-t2i-turbo 真机验证 `IImageGenerator`：文生图（`size: 1024*1024`）由同步接口一次返回；用返回的签名 URL 作为原图做编辑可用，不需要先下载；**编辑时不传 `size`，模型自己选了 2048\*2048**（5.5 MB，按像素面积落在 2K 计费档），要控制价格就显式传 `ImageSize`。wanx2.1-t2i-turbo 带 `input.negative_prompt` 的任务被接受并成功出图。查询间隔默认 5 秒（文档建议 10 秒左右，查询接口默认 20 RPS）。

## 限流与配额

- 调优路由：一秒内连发 7 个请求，第 7 个被返回 429 `Throttling.RateQuota`（已留存为 `create-fine-tune-rate-limited-nosse`），约两分钟后同一请求正常通过。
- 部署：部署路由的写操作受账号配额限制（`429 QuotaLimit`，`Deployments quota limit`）：连续购买容量的请求被这样拒绝，一分钟后的重试也是。相关抓包保留为 `*-rate-limited-nosse`。
- 模型授权的更新接口：连续更新遇到过一次 429 `Throttling.RateQuota`，20 秒后重试成功。
- 模型压缩路由：连发 6 个请求，第 6 个被限流，已留存为 `delete-model-compression-job-rate-limited-nosse`。
- 文件存储各路由的限流见上文「文件存储」。

## 部署

只要请求带着 `template_id`，创建模型单元部署就会被以一条关于模型的消息拒绝，请改传 `deploy_spec`（`create-deployment-mu-template-id-nosse`）。

模型单元部署的生命周期用例（`get-deployment-mu-*`、`list-deployments-mu-nosse`、`update-deployment-*-mu-nosse`、`scale-deployment-mu-*`、`stop-deployment-mu-nosse`、`start-deployment-mu-nosse`、`delete-deployment-mu-nosse`）依赖一个已创建的部署，要在部署创建后按这个顺序回放：查询、更新限流、扩缩容（是否被接受取决于地域库存）、停止、已停止查询、启动、重新运行查询、删除。

## 吞吐预留

已停止预留的第一次删除可能不会完成（代码又带着零容量运行），这时先停止代码再删除一次。

## 模型导入

模型导入需要一个百炼服务关联角色可以读取的 OSS Bucket：给它打上 `bailian-datahub-access=read` 标签（控制台的导入页有一键授权的入口），并把一个 LoRA 适配器（rank 为 8、16、32 或 64，张量键保持 PEFT 保存时的形式，带 `base_model.model.` 前缀）的 `adapter_model.safetensors`、`adapter_config.json` 和 `config.json` 放进一个子目录。抓包用的是 `qwen3-8b` 的一个无操作适配器（rank 16，`lora_B` 全零），放在 Bucket 的 `models/qwen3-8b-lora/`，以及一个没有权重的目录 `models/qwen3-8b-missing/`。`create-model-import-nosse` 每次重放都会创建一个任务，并会在账号里留下一个导入的模型；其余创建用例在创建任务前就被拒绝。服务端拒绝删除未结束的导入任务；`get-model-import-job-invalid-lora-nosse` 需要一个张量键不带 `base_model.model.` 前缀的适配器。

## 模型压缩

压缩路由需要 workspace 请求头（`X-DashScope-WorkSpace`）：带上请求头时才返回业务空间里的自定义模型，不带时一个都不返回，并且把每次创建都拒绝为「未就绪」，`*-no-workspace*` 用例保留的就是这种回应。

## 应用调用

用例：`application-*`。

2026-11-30 的探测结论：`workflow_message` 只在流式响应中返回，非流式调用无论 `flow_stream_mode` 传什么都没有，所以 workflow message 用例只有 `-sse` 变体；`file_list` 里不是 URL 的条目同样被以 `Model not exist` 拒绝；`flow_stream_mode=agent_format` 虽已不在文档中，服务端仍然接受；工作流应用的 `thoughts` 项只有 `response`（节点结果的 JSON 字符串），`full_thoughts` 模式下每个 chunk 都重复完整列表，大模型节点的思考内容出现在这些 JSON 字符串里，以及 `message_format_plus` 模式的 `message.content` 里，键名是 camelCase 的 `reasoningContent`，从未作为 `thoughts` 项的成员出现；主画布上大模型节点的 `message.content` 是携带增量、需要拼接的 JSON 包装，而文档把它描述为完整快照（循环节点内的节点确实每次迭代返回一份完整快照）。
