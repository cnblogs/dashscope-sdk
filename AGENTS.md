# AGENTS.md

面向在本仓库工作的 AI agent。项目是阿里云百炼（DashScope）的 .NET SDK，本质是两层映射：

1. `Microsoft.Extensions.AI` 抽象 → DashScope 模型（`src/Cnblogs.DashScope.AI`）
2. DashScope 模型 → 官方 wire format（`src/Cnblogs.DashScope.Core` 序列化 + `src/Cnblogs.DashScope.Sdk` HTTP/WebSocket）

测试分两层：MSEAI 层验证 MSEAI → DashScope SDK 的对象映射，wire 层以 `test/Cnblogs.DashScope.Tests.Shared/RawHttpData` 下的真实抓包为契约（见「两层测试的分工」）。详细规范见 [CONTRIBUTING.md](./CONTRIBUTING.md)，本文只讲操作流程和经验教训。

## 常用命令

```bash
dotnet build Cnblogs.DashScope.Sdk.slnx -v q --nologo         # 0 错误才算过
dotnet test Cnblogs.DashScope.Sdk.slnx --no-build --nologo    # Sdk.UnitTests × 3 TFM + AI.UnitTests
```

- 真机调用需要 `DASHSCOPE_API_KEY` 环境变量（已配置）。
- `pwsh`（7+）、`ffmpeg/ffprobe` 本机可用。
- `git status` 里的 `bin/`、`obj/` 噪音直接忽略。
- 示例站 `sample/Cnblogs.DashScope.WebSample` 是解决方案里的 WebAssembly 项目（Angular 在它的 `ClientApp/`）：构建解决方案会一并编译它的 C#（不需要 Node），改了 SDK 的公开 API 后它的 `Bridge/` 跟着受影响，要一起修；站点的调试和发布走 `ClientApp` 里的 npm 脚本，流程见其 `README.md`。
- 控制台示例 `sample/Cnblogs.DashScope.Sample` 是交互式菜单（反射列出所有 `ISample`，输入菜单上的编号运行），Key 读的是 `DASHSCOPE_KEY` 环境变量，不是 `DASHSCOPE_API_KEY`。非交互运行时先空输入列一次菜单，用 `^[0-9]+\. <Description>` 取**菜单编号**，不要拿输出的行号当序号：行号里混着分组标题，会跑到别的示例上，其中有些会真实创建资源（2026-12-07 把行号 72 当序号，误跑了批量推理示例，留下一条已完成的任务记录）。

## 两层测试的分工

| 层 | 测试项目 | 验证什么 | 期望值形态 |
|---|---|---|---|
| MSEAI → DashScope SDK | `test/Cnblogs.DashScope.AI.UnitTests` | MSEAI 抽象被映射成**形状正确的 DashScope 对象** | 纯内存对象，无 Name，不挂抓包 |
| DashScope SDK → 阿里云 | `test/Cnblogs.DashScope.Sdk.UnitTests` | 出站 HTTP/WebSocket 与真实抓包等价 | RawHttpData 真实快照（RequestSnapshot，Name ↔ 抓包契约） |

- MSEAI 层的测试：NSubstitute Mock `IDashScopeClient`，调用 chat/embedding client，用 `IsEquivalent` 断言 SDK 收到的 `ModelRequest` 与期望等价。**不验证真实快照**——它只关心映射后的对象形状。
- 真实快照永远属于 wire 层，用于验证 DashScope SDK → 阿里云的映射。不要给 MSEAI 层的期望值加 Name 或关联 RawHttpData 抓包；快照放 `Snapshots.MicrosoftExtensionsAi.cs`，用 `AiClientSnapshot<TRequest, TResponse>`（非流式）或 `SdkMessageSnapshot<TRequest, TResponse>`（流式）。真实快照允许两层共用（如 `ConversationMessageWithDocUrlsIncremental`、`SpeechRecognition` / `OmniRealtime` 分组的事件）。多轮映射可以直接复用抓包：`RequestSnapshot.ReadStreamFramesAsync()` 读出 SSE 抓包的各帧交给 Mock，把合并后的响应消息放回历史再调一次，断言第二轮请求与第二轮的抓包等价（如 `ThinkingDisplaySse` → `ThinkingDisplayMultiTurnNoSse`）。注意 NSubstitute 的 `.Returns(...)` 参数里不能 `await`，帧要先读出来再配置。
- 实操含义：给 MSEAI 层加测试不需要真机；给 wire 层加用例必须走真机捕获流程（见下）。

## API 同步工作流（issue → PR）

### 1. Issue

- 用 `.github/ISSUE_TEMPLATE/` 的模板（API 缺失 → `[API Sync]`），创建前先 `gh issue list --search` 查重。
- 正文结构：百炼文档链接 / SDK 对应的方法 / 其他信息（参数语义、取值范围、模型限制）。

### 2. 分支

- 命名：`support-<feature>` / `fix-<bug>` / `update-<doc>` / `remove-<target>`。
- 不推送，等用户审查后才提交&推送。

### 3. 对照官方文档

- 百炼文档的 markdown 快照在 `docs/bailian/`，用 `git diff` 看官方变更；`scripts/Update-BailianDocs.ps1` 可刷新。
- 文档没写的细节（参数格式校验、模型/音色支持范围）以**真机探测**为准。
- **下线计划**：脚本会用 `-ExtraPage`（默认 `model-depreciation`）一并抓取「模型下线机制说明」（`docs/bailian/model-depreciation.md`）。机制页只讲流程（T 日公告 → T+30 天停止售卖 → T+3 个月下线），**下线清单在阿里云公告里**（[118434](https://www.aliyun.com/notice/118434)：2026-10-10 已下线；[118917](https://www.aliyun.com/notice/118917)：2027-03-01 下线、2026-12-30 停售，含推荐替代模型），公告正文由 JS 渲染，要读表格用无头浏览器。
- **按下线计划排优先级**（示例、README、API 同步都适用）：
  1. 已下线的模型：示例和 README 不再出现；只被它们使用的参数、类型、方法和文档章节，在下线后的下一次 API 同步里删除。
  2. 已公布下线日期的模型：示例和 README 改用公告里的推荐替代模型；没有替代的保留并注明下线日期。只被它们使用的成员是**删除候选**，到期即删（当前候选见下表）。
  3. 现行模型优先。换模型前先在下线清单和价目表里确认模型仍在服务，并真机确认端点——端点和模型版本没有对应规律（`qwen3.7-max` 只在文本生成端点，`qwen3.7-plus` / `qwen3.8` / `qwen4` 只再多模态端点，调错返回 `400 url error`），探测结论见 `docs/probe-notes.md`「模型下线计划与现行模型」。

当前删除候选（2026-12-06 盘点，到期后连同示例、README 章节一起删）：

| 候选项 | 只被谁使用 | 下线日期 |
|---|---|---|
| 分词接口（`/api/v1/tokenizer`，示例站「文本分词」页）及其 `TokenizeAsync`（已标记 Obsolete，替代是静态的 `QWenTokenizer`） | qwen-plus / qwen-max / qwen-turbo | 2027-03-01 |
| `CreateAsrRealtimeSocketSessionAsync` 及其会话、事件类型 | qwen3-asr-flash-realtime | 2027-03-01 |
| `CreateTtsRealtimeSocketSessionAsync` 及其会话、事件类型 | qwen3-tts-flash-realtime | 2027-03-01 |
| `SpeechSynthesizerSocketSession.SynthesizeAsync` 的一次性调用模式、`PhonemeTimestampEnabled` | sambert-*-v1 | 2027-03-01 |
| `MultimodalParameters.AsrOptions`（录音文件识别的旧输入形状）、`MultimodalTokenUsage.Seconds` | qwen3-asr-flash | 2027-03-01 |
| `SpeechTranscriptionOutput.Result`（`SpeechTranscriptionInput.FileUrl` 和 `SpeechTranscriptionOutput` 的扁平 `FileUrl`/`SubTaskStatus`/`TranscriptionUrl` 成员在 #483 之后还被 qwen-audio-3.1-captioner 使用，保留） | qwen3-asr-flash-filetrans | 2027-03-01 |
| `qwen3-livetranslate-flash` 的文件翻译调用（OpenAI 兼容端点 + `OpenAiCompatibleTranslationOptions`） | qwen3-livetranslate-flash（`OpenAiCompatibleTranslationOptions` 是否 3.8 也读取需到期前确认） | 2027-03-01 |
| 多模态端点上 qwen3-tts 的调用方式（`MultimodalInput.Text` / `Voice` / `LanguageType`、`MultimodalOutput.Audio`；MiniMax 语音合成也用 `MultimodalInput`，类型本身不删） | qwen3-tts-flash | 2027-03-01 |
| `CreateImageSynthesisTaskAsync` / `ImageSynthesisInput` / `ImageSynthesisParameters`（旧 wanx 协议） | wanx2.0 / wan2.1 / wan2.2 / wan2.5 文生图 | 2027-03-01 |
| `Image2ImageSynthesisInput` 的线稿参数、wan2.5-i2i-preview、`ImageGenerationInput.ImageUrl` + `StyleIndex` | wanx-sketch-to-image-lite、wan2.5-i2i-preview、wanx 风格重绘 | 2027-03-01 |
| `VideoSynthesisInput.ImgUrl` / `ReferenceUrls`、`ShotType`、wanx2.1-vace 的 `Function`、`CreateImage2VideoSynthesisTaskAsync` 一族（kf2v / animate / s2v / videoretalk） | wan2.1-2.6、wanx2.1-vace、wan2.2 系列 | 2027-03-01 |
| `FaceDetectAsync` / `FaceDetectInput`（`wan2.2-s2v-detect`）、`DetectFacesAsync`（`facechain-facedetect`） | 数字人与 FaceChain 的人脸检测 | 2027-03-01 |
| `MultimodalEmbeddingUsage.ImageCount` / `Duration`（multimodal-embedding-v1） | multimodal-embedding-v1、qwen2.5-vl-embedding | 2027-03-01 |
| `DashScopeChatClient` 多模态白名单里的 `qwen3-vl`、`qwen3-omni`、`qwen-vl`、`qwen-audio-turbo`、`kimi-k2.5` 前缀（`qwen3.5` 仍是 qwen3.5-ocr 等现行模型的前缀，只能收窄） | 对应模型 | 2027-03-01（qwen3.5-plus 为 2027-01-19） |
| 应用调用夹具里的 `model_id: qwen-plus` | `application-*` 夹具 | 2027-03-01（到期前用 `qwen3.7-plus` 重抓） |
| `decision-model-preview` 的兼容说明 | decision-model-preview | 2026-12-14 |

### 4. Core 改动规则

- 序列化用 `SnakeCaseLower` + `WhenWritingNull`（见 `DashScopeDefaults.SerializationOptions`），PascalCase 属性自动映射 snake_case，一般不需要 `JsonPropertyName`；字典键不会被转换。
- `WhenWritingNull` 会把 null 属性整个省略。文档里「传 null = 关闭、不传 = 服务端默认」的成员（如 realtime session 的 `turn_detection`：对象 = 配置，`null` = 手动模式，不传 = 默认 VAD）这样表达：属性加 `[JsonIgnore(Condition = JsonIgnoreCondition.Never)]` 让 null 一定上线，再用一个静态哨兵对象表示「省略」并设为属性默认值（如 `AsrRealtimeTurnDetection.Omit`，用户只在要改时才显式设 null 或配置），发送前用 `ReferenceEquals` 比较并移除该成员（见 `AsrRealtimeSocketSession.UpdateSessionAsync`）。**不要为此加额外的 bool 字段**。STJ 的值级别 converter 只能把哨兵写成 null，做不到「省略成员」，所以比较放在组装事件的地方；只有两态（null 即关闭、不需要「省略」）的成员只加 `Never` 即可。同一个类型也用于反序列化服务端回显，默认值会让缺失的成员读成哨兵，要在服务端事件的 `Session` 上挂属性级别的 converter 归一成 null（见 `AsrRealtimeSessionJsonConverter`）。新 API 的「设为 null 即可」类参数一律真机确认回显。
- 新类型放独立文件；公开 API 写英文 XML 注释（CONTRIBUTING 要求）。
- **一个端点的一种调用模式对应一个方法，输入类型也只有一个**：类比 ASP.NET Core 的「HTTP 动词 + 路径 = 一个 handler」。body 的差异（不同模型族的字段）用同一输入/参数类型上的**可选属性**表达，注释标明适用模型；不要为不同 body 形态发明新类型或新重载（如 `VideoSynthesisInput` / `IVideoSynthesisParameters` 一个类型族覆盖 HappyHorse/wan2.7/wan3.0/legacy wan2.1-2.6/VACE 的全部字段）。同一 URL 的同步调用与异步任务（`X-DashScope-Async` 头区分）算两种调用模式，各有一个方法名（如 `GetEmbeddingsAsync` / `BatchGetEmbeddingsAsync`）；REST 资源组（Files/Batches）按路由+动词区分，不受此限。理由：本 SDK 非官方（百炼文档里不存在），用户是拿着百炼文档的 curl 示例在 IDE 里找对应方法的，任何我们自己发明的类型名都会迫使他们频繁翻 README。
- **列表接口的筛选和分页参数直接作为可选参数 inline 到方法签名**，不引入 `*Query` 对象（如 `ListModelsAsync`、`ListDeploymentsAsync`）。参数全部可空、不传不上线，顺序为资源标识 → 筛选条件 → `pageNo`、`pageSize` → `cancellationToken`，取值范围和默认值写在各自的 `<param>` 里。理由同上：参数名对应百炼文档，用户在 IDE 里按名字直接填。
- **`Cnblogs.DashScope.Tests.Shared` 目标是 net6.0 / C# 10**：不能用集合表达式 `["x"]`，用 `new List<T> { "x" }`。
- 不硬编码模型名（Wanx 层和 `TextEmbeddingModel` 已删除），用户传字符串；新 API 只接受 string model。
- 发送给 DashScope API 的类型通常选择可变的 `class`（例如各类 Parameter/Input），遵守一般公开 API 的维护约定。而从 DashScope API 返回的类型通常为不可变的 `record`（Output/Result 等）。返回类型由于通常不由用户自己构造，在 breaking changes 方面比较宽松，以对齐百炼服务端类型优先。

### 5. 快照三种流程

所有流程共同点：**只有请求（体/消息）是手写的，响应一律真机捕获**；捕获后把真实值同步进 `Snapshots.<Api>.cs` 的类型化快照并注册到测试的 TheoryData。`pwsh scripts/Update-Snapshots.ps1 -Case <name> -RedactAuth`（提交必须带 `-RedactAuth`）。

**HTTP 用例**（`{name}-{nosse|sse}.*` 四件套）：
1. 手写 `request.body.json` + 最小 `request.header.txt`（请求行 + Host）。
2. 脚本重放生成其余三个文件。
3. 新用例优先 sse 变体；非流式路径本身是被测对象时才用 nosse。
4. 响应里带大段 base64（如音频）时加 `-TrimAudioDeltas`：脚本只保留每段音频 chunk 的首尾、载荷换成 `<base64>` 占位符。不要手工修剪夹具 —— 重跑脚本会被整份覆盖回去。

**GET 用例**（如 `get-task-*`，无 request body）：
- 脚本按 `request.header.txt` 里记录的 URL 原样重放。
- 任务查询只在 24h 保留期内有效；每次轮询返回新 request id，重放后需同步 `ResponseModel` 的 `RequestId`。

**需要子业务空间 Key 的用例**（`update-model-limits-*`、`*-model-permissions-*`）：模型管理接口的业务空间由 API Key 决定，workspace 域名和 `X-DashScope-WorkSpace` 请求头都不切换业务空间。默认业务空间不能更新限流，模型授权连查询都被拒绝。除「默认业务空间被拒绝」的用例外，都要用子业务空间的 Key（`-ApiKey`）并按固定顺序回放（用默认 Key 重跑会拿拒绝响应覆盖成功抓包；模型授权的流程中途停在一键授权关闭的状态）；顺序、限流和原因见 CONTRIBUTING「刷新 RawHttpData 快照」。

**应用调用用例**（`application-*`）：每次重放都真实调用模型。智能体应用 `010aa085…` 配置的模型已下线，不传 `model_id` 会报 `Model not exist`（`file_list` 里放了非法 URL 也是同一个报错），新用例一律带 `model_id: qwen3.7-plus`（`qwen3.8-flash` 也可；旧夹具里的 `qwen-plus` 2027-03-01 下线，届时要重抓）。工作流应用 `debbb624…` 每次调用模型 4 次，重放后要同步 `ResponseModel`，并运行 `pwsh scripts/Update-ApplicationWorkflowMessages.ps1` 回填 `Snapshots.Application.cs` 里的两个 workflow message 列表。`workflow_message` 只在流式响应里返回，所以它的用例只有 sse 变体。探测细节见 `docs/probe-notes.md`。

**WebSocket 用例**（`socket-{group}.{message}.json`）：
1. 手写 `run-task` / `continue-task` / `finish-task` 三个请求消息。
2. `pwsh scripts/Update-Snapshots.ps1 -Socket -Case <group>` 跑完整会话，服务端事件按原始报文写回 `socket-{group}.{event}.json`，音频写 `socket-{group}.audio.<format>`。
3. 故意填无效值（如不存在的模型）可以捕获真实的 `task-failed` 夹具。
4. 回放没有产生的事件文件脚本不会删，只会提示 `kept socket-{group}.{event}.json: not produced by this run`：不是有意保留的就删掉；有意保留的（如真实捕获的 `error` 事件）要有测试用上它。

### 6. 真机探测惯例

- **不要直接改正式夹具去试错**：复制到 `.tmp-probe/` 临时目录，用 `-DataDir .tmp-probe` 回放，结束后删除。
- 探测常见结论要沉淀到 `docs/probe-notes.md`（CONTRIBUTING 是贡献指南，不记探测结果）：参数格式校验（如 `aigc_propagate_id` 拒绝 UUID、接受数字）、模型支持范围（如 cosyvoice-v2 不支持 instruction）、模型下线（`Model not exist`）。
- 音频相关参数用 ffprobe 验证：`bit_rate` 对应 bps（96 → 96000）；AIGC 隐性标写入库后 `ffprobe -show_entries format_tags` 能看到 `TAG:AIGC` 里的 `ContentPropagator`/`PropagateID`。
- 思考类参数（`reasoning_effort`、`thinking_budget`）是否生效，先发一个非法值看状态码（模型是否校验），再看 `input_tokens`：服务端按档位换系统提示词，不同档位的输入 Token 数是定值，可以当指纹。没有指纹的模型用开放式问题（方案、分析类，思考长度随力度变化）多次取样比较 `reasoning_tokens`；有唯一答案的题（数独、计算题）不行，各档位的思考长度落在同一区间甚至倒挂。各模型的结论见 `docs/probe-notes.md`「`reasoning_effort` 的档位因模型而异」。
- 失败捕获也是资产：跑挂了的 task-failed 会写进夹具，记得同步类型化快照，否则等价断言会挂。

### 7. 文档

- README.md 和 README.zh-Hans.md **双语同步更新**（新增 API 示例时两份都要）。
- sample 只在新调用形态出现时添加：与现有调用模式完全一致、仅模型名/参数不同的 API 不加 sample，README 示例即可（如 z-image-turbo 走 `GetMultimodalGenerationAsync`）。
- 流程/脚本行为变化时更新 CONTRIBUTING.md（也是双语）。

### 8. 提交

- Conventional commits，英文：`feat: ...` / `fix: ...` / `docs: ...` / `refactor!: ...`；破坏性加 `!`；标题关联 issue 号 `(#xxx)`。
- 提交前全量测试必须绿。

## 快速参考：一次典型的参数同步

```bash
git checkout main && git pull --ff-only && git checkout -b support-xxx
# 1. Core 加属性/类型
# 2. 手写请求体（HTTP）或 run-task 消息（WebSocket）
pwsh scripts/Update-Snapshots.ps1 -Case <name> -RedactAuth            # HTTP
pwsh scripts/Update-Snapshots.ps1 -Socket -Case <group>               # WebSocket
# 3. 同步 Snapshots.<Api>.cs 的 ResponseModel（request id/usage/输出等真实值）
# 4. README 双语
dotnet build Cnblogs.DashScope.Sdk.slnx -v q --nologo
dotnet test Cnblogs.DashScope.Sdk.slnx --no-build --nologo
git add -A && git commit -m "feat: ... (#issue)"
```
