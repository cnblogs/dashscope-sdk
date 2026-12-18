# Before submitting your PR

- DON'T make PRs for style changes or just typos.
- DON'T surprise us with big pull requests. Instead, file an issue and start a discussion so we can agree on a direction before you invest a large amount of time.
- DON'T add API additions without filing an issue and discussing with us first.
- DO write tests for your code.
- DO write XML comments for your public APIs.
- DO give priority to the current style of the project or file you're changing.

# 提交 PR 之前

- 拒绝 PR 突袭。在添加新的 API 之前，请先提 Issue 与我们讨论。
- 只包含代码风格改变/修改错字的 PR 会被拒绝，请提 Issue。
- 拒绝超大 PR。请确保已经在 Issue 里进行了充分讨论并达成了一致。
- 为你的代码添加测试。如果是 BUG 修复，尽可能添加一个回归测试。
- 为公开 API 添加 XML 注释，注释内容需要是英文的。
- 尊重原有文件或项目的代码风格。

# Testing the two mapping layers

The SDK is essentially two layers of mapping, and each layer has its own kind of test:

1. `Microsoft.Extensions.AI` abstractions → DashScope models (`src/Cnblogs.DashScope.AI`, e.g. `ChatOptions.ToolMode` → `ToolChoice`)
2. DashScope models → Alibaba Cloud wire format (`src/Cnblogs.DashScope.Core` serialization + `src/Cnblogs.DashScope.Sdk` HTTP)

## Layer 2: wire format tests (`test/Cnblogs.DashScope.Sdk.UnitTests`)

- Test cases are `RequestSnapshot<TRequest, TResponse>` records defined in `test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.<Api>.cs` (e.g. `Snapshots.TextGeneration.cs`). The `Name` is a contract, not decoration: it maps to four captured raw HTTP files under `test/Cnblogs.DashScope.Tests.Shared/RawHttpData`:

  ```
  {name}-{nosse|sse}.request.header.txt
  {name}-{nosse|sse}.request.body.json
  {name}-{nosse|sse}.response.header.txt
  {name}-{nosse|sse}.response.body.txt
  ```

- The `*SerializationTests` assert that the outgoing HTTP request body is JSON-equivalent to the captured request, and that captured responses deserialize into the expected models. Snapshots are referenced from the `TheoryData` fields at the bottom of each test class.
- Adding a case here means capturing real traffic: hand-write only the request body, then generate the other three files with `scripts/Update-Snapshots.ps1` (see [Refreshing RawHttpData snapshots](#refreshing-rawhttpdata-snapshots)). Finish by adding the snapshot record and registering it in the theory data.
- Prefer the SSE (streaming) variant when adding a new case: LLM APIs are expected to be streaming-first going forward, so a new case should always ship with `-sse` capture, and `-nosse` is only added when the non-streaming path itself is what you are testing.

## Layer 1: M.E.AI mapping tests (`test/Cnblogs.DashScope.AI.UnitTests`)

- These tests verify the mapping only, so expectations are plain in-memory objects with no raw files behind them. Mock `IDashScopeClient` with NSubstitute, call the chat/embedding client, and assert that the mapped `ModelRequest` is equivalent to the snapshot via `IsEquivalent`.
- Snapshots live in `Snapshots.MicrosoftExtensionsAi.cs` and deliberately carry no `Name`:
  - `AiClientSnapshot<TRequest, TResponse>` — non-streaming (`RequestModel` + `ResponseModel`)
  - `SdkMessageSnapshot<TRequest, TResponse>` — streaming (`Request` + a list of `Response`s)

## The rule

Never add a `RequestSnapshot` whose `Name` has no matching RawHttpData capture. Per-API snapshot files (`Snapshots.TextGeneration.cs`, `Snapshots.MultimodalGeneration.cs`, ...) must keep the "Name ↔ real capture" contract; M.E.AI expectations belong in `Snapshots.MicrosoftExtensionsAi.cs` with the Name-less types. A real snapshot may be shared by both layers (e.g. `ConversationMessageWithDocUrlsIncremental`).

## When to add an OpenAI compatible method

Some Bailian capabilities (e.g. qwen3-livetranslate-flash, temporary file upload for batch) are only served on the OpenAI compatible endpoints (`/compatible-mode/v1/*`); the SDK exposes them as the `OpenAiCompatible*` methods. **These methods are the fallback, not the default**: when a capability can be called via the DashScope API, always prefer the DashScope method (or the Microsoft.Extensions.AI integration for chat) - the OpenAI compatible family is only for capabilities the DashScope API cannot reach. The generic chat completions pair (`OpenAiCompatibleGetChatCompletionAsync` / `OpenAiCompatibleGetChatCompletionStreamAsync`) should not grow model-specific siblings; model-specific extras (e.g. `translation_options`, `speech_rate`) live as optional properties of the shared request type.

## Refreshing RawHttpData snapshots

Of the four files behind a snapshot case, only `<name>-<nosse|sse>.request.body.json` is hand-maintained. `scripts/Update-Snapshots.ps1` replays a request body against the live DashScope API and regenerates the other three files (`request.header.txt`, `response.header.txt`, `response.body.txt`), so fixtures always reflect what the API actually sends. Generating the three derived files with this script is the default; don't hand-write them.

1. Write the request body by hand. Optionally scaffold the four empty files first with `./Create-TestFiles.ps1 <name> <nosse|sse>`.
2. Put a minimal `request.header.txt` next to it — the script only reads the request line (`POST /api/v1/... HTTP/1.1`, or an absolute URL) plus the `Host` header for relative URLs. The file gets rewritten by the replay. An `-sse` case of a native endpoint (`/api/v1/services/...`) also needs `Accept: text/event-stream` in it: the script replays the headers it finds, and without that one the service answers a request with `incremental_output: true` with a single JSON document instead of a stream (the OpenAI compatible endpoints stream by `stream: true` in the body and need no such header).
3. Set `$env:DASHSCOPE_API_KEY` and run the script:

   ```bash
   pwsh scripts/Update-Snapshots.ps1 -Case <name>-<nosse|sse> -RedactAuth
   # omit -Case to pick interactively from git-modified request bodies
   ```

4. Open the regenerated `response.body.txt` and copy the real values (request id, token counts, message content, ...) into the case's `ResponseModel` in `Snapshots.<Api>.cs`, then register the snapshot in the theory data.

The values the server computes (request ids, token counts, model output, ...) change between replays, so running the script again on an existing case means syncing its `ResponseModel` again. Always use `-RedactAuth` when committing, so the refreshed `request.header.txt` carries a redacted token instead of your real key.

Some streams answer with hundreds of chunks carrying large base64 payloads. Add `-TrimAudioDeltas` for such a case: the script keeps every chunk outside the audio and only the first and the last chunk of each run of audio chunks, with the base64 payload replaced by `<base64>`:

```bash
pwsh scripts/Update-Snapshots.ps1 -Case openai-compatible-livetranslate-sse -RedactAuth -TrimAudioDeltas
```

Some APIs are only served on the workspace domain (`{WorkspaceId}.{region}.maas.aliyuncs.com`). For those cases write the request line with a `{WorkspaceId}` placeholder, mirroring the Bailian docs; a header value may carry the same placeholder (`X-DashScope-WorkSpace: {WorkspaceId}`):

```
POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer
```

The script resolves the placeholder from `-WorkspaceId` or `$env:DASHSCOPE_WORKSPACE_ID` (the workspace must belong to the API key's region) and writes it back when regenerating `request.header.txt`, so committed fixtures never carry the real workspace id.

A case without a `.request.body.json` is replayed without a body whatever its method (the GET cases such as the `get-task-*` task queries, and bodyless `POST`/`DELETE` cases). The script replays the recorded URL as-is. Task queries only work within the task retention window of the service, and each poll returns a fresh request id, so replaying a task query case also means syncing the `RequestId` of its `ResponseModel`.

### Replaying existing cases

A replay is a real call. Before running the script on cases that already exist, know what it does to the account and to the fixture:

- Billed cases: the script asks before it replays a case that creates a billed resource (the name prefixes are listed in `$paidCases` in the script, `-Yes` skips the question). Delete what the replay created once its capture is synced.
- Leftovers: a replay can leave something else in the account, e.g. an uploaded file or a job with the model it trains or imports. Delete it too once the capture is synced.
- Resources of an account: many request lines and request bodies name ids that exist in the account the capture was taken in only (files, jobs, deployments, applications). Replayed with another key, these cases answer 404 or a rejection. To capture such a case again, create the resource in the account you use, put its id into the request line or body, replay, and delete the resource afterwards.
- States: the fixture of a lookup holds the state its resource had when it was captured, a replay answers the current state instead. Replay such a case only to capture a new state, and sync its `ResponseModel` then.
- Rate limits: some routes answer a burst with 429 (`Throttling.RateQuota`, `QuotaLimit`). Replay the cases of one route in batches with a pause in between, and re-run a case that answered 429.
- Application calls: after a replay of the `application-workflow-*` cases, sync their `ResponseModel` and run `pwsh scripts/Update-ApplicationWorkflowMessages.ps1` to refill the two workflow message lists in `Snapshots.Application.cs` from the fixtures.

The model limits and permissions routes take the workspace from the API key, and the default workspace of a key can neither update the limits nor read or update the permissions, so capture these cases with a key created in a sub workspace (`-ApiKey`). The cases of an endpoint are one ordered flow, replay them in this order:

```bash
# model limits: the usage limit only rejection needs a model without a request limit, the with-workspace-limit lookup needs the overlay
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case update-model-limits-usage-limit-only-nosse,update-model-limits-nosse,list-model-limits-with-workspace-limit-nosse,update-model-limits-delete-nosse

# model permissions: the first two lookups are taken with the one click authorization on, CLOSE turns it off, the per model changes only take effect then, OPEN turns it on again
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case list-model-permissions-nosse,list-model-permissions-by-name-nosse,update-model-permissions-close-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case update-model-permissions-nosse,list-model-permissions-authorized-nosse,update-model-permissions-fine-tune-nosse,list-model-permissions-fine-tune-nosse,update-model-permissions-revoke-fine-tune-nosse,update-model-permissions-revoke-nosse,list-model-permissions-not-authorized-nosse,update-model-permissions-unknown-model-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case update-model-permissions-open-nosse
```

Run the flow to the end: until the last group ran, the sub workspace has no inference authorization left. `update-model-limits-default-workspace-nosse`, `list-model-permissions-default-workspace-nosse` and the `list-model-limits-*` lookups replay with the plain `$env:DASHSCOPE_API_KEY`.

What these calls found out about the service — what it accepts, refuses and reports — is recorded in [docs/probe-notes.md](docs/probe-notes.md) (Chinese), not in this guide. Add new findings there.

## Refreshing socket snapshots

Websocket cases (`socket-<group>.<message>.json`, e.g. the speech synthesizer) are replayed with the same script plus `-Socket`. The three request messages (`run-task`, `continue-task`, `finish-task`) are hand-maintained; the script connects to `wss://dashscope.aliyuncs.com/api-ws/v1/inference/`, drives one live session with them, and writes the captured server events verbatim as `socket-<group>.<event>.json` plus the audio stream as `socket-<group>.audio.<format>` (format taken from the run-task parameters). Afterwards, sync the typed `SocketMessageSnapshot` models in `Snapshots.SocketRequests.cs` with the captured values, same as the HTTP flow above.

For speech recognition (ASR) groups the audio flows the other way: put the hand-maintained input audio next to the requests as `socket-<group>.input.<format>` and the script sends it as binary frames (3200-byte chunks) after `task-started`, before `finish-task`. Repeated server events are kept in arrival order as `socket-<group>.<event>.json`, `socket-<group>.<event>-2.json`, ... which is how the intermediate and final `result-generated` events of one sentence end up in separate fixtures.

```bash
pwsh scripts/Update-Snapshots.ps1 -Socket -Case speech-synthesizer
```

TTS realtime groups (qwen3-tts-*-realtime models) use a different event protocol and are replayed with `-RealtimeTts -Model <model>`: the four client events (`session-update`, `append-text`, `commit-text`, `finish-session`) are hand-maintained; the script connects to `wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=<model>`, drives one live session, and writes the server events verbatim as `socket-<group>.<type>.json` (type contains dots, e.g. `response.audio.delta.json`; repeated events numbered `-2`, ...) plus the base64-decoded audio as `socket-<group>.audio.<format>` (format taken from the session-update).

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeTts -Model qwen3-tts-flash-realtime -Case qwen-tts-realtime
```

If a `task-failed` event comes back the error body is captured too — a deliberately invalid model in `run-task` is a handy way to (re)capture the `task-failed` fixture. Verify audio-related parameters with `ffprobe` (e.g. `ffprobe -show_entries stream=bit_rate` should match the `bit_rate` parameter, in bps).

ASR realtime groups (qwen3-asr-*-realtime models, they retire on 2027-03-01 without a successor for this session api) are replayed with `-RealtimeAsr -Model <model>`: the client events (`session-update`, optional `commit-audio`, `finish-session`) are hand-maintained and the input audio is put in `socket-<group>.input.<format>` (format taken from the session-update); the script connects to `wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=<model>`, appends the audio as base64 chunks of 3200 bytes, and writes the server events verbatim as `socket-<group>.<type>.json` (repeated events numbered `-2`, ...).

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAsr -Model qwen3-asr-flash-realtime -Case qwen-asr-realtime
```

Audio chat / live translation groups (qwen-audio-*-realtime, qwen*-livetranslate-*-realtime models) are replayed with `-RealtimeAudio -Model <model>`: same group files as `-RealtimeAsr` plus an optional `response-create` (sent after `input_audio_buffer.committed`, for the push-to-talk mode). The session ends at `session.finished` or at `response.done` (whichever arrives); because these sessions fire hundreds of delta events, the repeated delta streams (response.audio.delta, `*`.transcription delta / text, ...) are trimmed to their first and last occurrences before being written. For live translation VAD groups, put the `finish-session` alongside - the server needs it right after the audio to flush the remaining translation (otherwise the response stream times out). For smart_turn / smart_turn_v2 groups the input audio must carry silence after the speech (the `qwen-audio-realtime-smart-turn-v2` fixture appends 4 seconds): the server ends a turn only on the audio it receives following the speech, so a replay that stops appending right after the speech never sees the turn end and times out.

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAudio -Model qwen-audio-3.0-realtime-flash -Case qwen-audio-realtime,qwen-audio-realtime-manual
pwsh scripts/Update-Snapshots.ps1 -RealtimeAudio -Model qwen-audio-3.1-realtime-plus -Case qwen-audio-realtime-smart-turn-v2
```

Event files of the group that a replay does not produce are left untouched (e.g. an `error` captured once and kept on purpose) and are reported as `kept socket-<group>.<event>.json: not produced by this run` - delete them unless they are meant to stay.

# 测试两层映射

本 SDK 本质上是两层映射，每层各有对应的测试：

1. `Microsoft.Extensions.AI` 抽象 → DashScope 模型（`src/Cnblogs.DashScope.AI`，例如 `ChatOptions.ToolMode` → `ToolChoice`）
2. DashScope 模型 → 阿里云 wire format（`src/Cnblogs.DashScope.Core` 序列化 + `src/Cnblogs.DashScope.Sdk` HTTP）

## 第二层：wire format 测试（`test/Cnblogs.DashScope.Sdk.UnitTests`）

- 测试用例是 `RequestSnapshot<TRequest, TResponse>` record，定义在 `test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.<Api>.cs`（例如 `Snapshots.TextGeneration.cs`）。其中 `Name` 是契约而不是装饰：它对应 `test/Cnblogs.DashScope.Tests.Shared/RawHttpData` 下的四个真实抓包文件：

  ```
  {name}-{nosse|sse}.request.header.txt
  {name}-{nosse|sse}.request.body.json
  {name}-{nosse|sse}.response.header.txt
  {name}-{nosse|sse}.response.body.txt
  ```

- `*SerializationTests` 断言出站 HTTP 请求体与抓包请求 JSON 等价，且抓包响应能反序列化为期望的模型。快照通过各测试类底部的 `TheoryData` 字段引用。
- 在这一层新增用例意味着抓取真实流量：只需手写请求体，其余三个文件用 `scripts/Update-Snapshots.ps1` 生成（见「刷新 RawHttpData 快照」），然后添加快照并注册到 TheoryData。
- 新增用例时优先提供 SSE（流式）变体：后续大模型 API 预计以流式输出为主，因此新用例应当总是附带 `-sse` 抓包；只有当要验证的就是非流式路径本身时才补充 `-nosse` 变体。

## 第一层：M.E.AI 映射测试（`test/Cnblogs.DashScope.AI.UnitTests`）

- 这层测试只验证映射，因此期望值是纯内存对象，背后没有原始文件。用 NSubstitute Mock `IDashScopeClient`，调用 chat/embedding 客户端，然后通过 `IsEquivalent` 断言映射出的 `ModelRequest` 与快照等价。
- 快照放在 `Snapshots.MicrosoftExtensionsAi.cs`，刻意不带 `Name`：
  - `AiClientSnapshot<TRequest, TResponse>` —— 非流式（`RequestModel` + `ResponseModel`）
  - `SdkMessageSnapshot<TRequest, TResponse>` —— 流式（`Request` + 一组 `Response`）

## 一条规则

不要添加 `Name` 没有对应 RawHttpData 抓包的 `RequestSnapshot`。按 API 分类的快照文件（`Snapshots.TextGeneration.cs`、`Snapshots.MultimodalGeneration.cs`、...）必须保持「Name ↔ 真实抓包」的契约；M.E.AI 的期望值应放在 `Snapshots.MicrosoftExtensionsAi.cs`，使用不带 Name 的类型。真实快照允许两层共用（例如 `ConversationMessageWithDocUrlsIncremental`）。

## 什么时候加 OpenAI 兼容方法

百炼的某些能力（如 qwen3-livetranslate-flash、批处理的临时文件上传）只在 OpenAI 兼容端点（`/compatible-mode/v1/*`）上提供服务，SDK 以 `OpenAiCompatible*` 方法暴露它们。**这些方法是兜底，不是默认选项**：能力可以通过 DashScope 接口调用时，一律优先 DashScope 方法（聊天用 Microsoft.Extensions.AI 集成也行）—— OpenAI 兼容族只覆盖 DashScope 接口够不到的能力。通用的 chat completions 方法对（`OpenAiCompatibleGetChatCompletionAsync` / `OpenAiCompatibleGetChatCompletionStreamAsync`）不要再长出模型专用的兄弟方法；模型特有的扩展参数（如 `translation_options`、`speech_rate`）作为共享请求类型的可选属性存在。

## 刷新 RawHttpData 快照

每个快照用例背后的四个文件中，只有 `<name>-<nosse|sse>.request.body.json` 需要手工维护。`scripts/Update-Snapshots.ps1` 会把请求体重放到真实 DashScope API 并重新生成其余三个文件（`request.header.txt`、`response.header.txt`、`response.body.txt`），保证夹具始终反映 API 的真实行为。**用脚本生成这三个派生文件是默认流程，不要手写。**

1. 手写请求体。可以先用 `./Create-TestFiles.ps1 <name> <nosse|sse>` 生成四个空文件。
2. 在旁边放一个最小化的 `request.header.txt` —— 脚本只读取请求行（`POST /api/v1/... HTTP/1.1`，或绝对 URL）和相对 URL 时需要的 `Host` 头。该文件会被回放结果重写。原生端点（`/api/v1/services/...`）的 `-sse` 用例还需要在里面写上 `Accept: text/event-stream`：脚本会原样回放找到的请求头，缺了这个头时，即使请求体里 `incremental_output: true`，服务端也只返回一整个 JSON 而不是流（OpenAI 兼容端点靠请求体里的 `stream: true` 流式输出，不需要这个头）。
3. 设置 `$env:DASHSCOPE_API_KEY` 后运行脚本：

   ```bash
   pwsh scripts/Update-Snapshots.ps1 -Case <name>-<nosse|sse> -RedactAuth
   # 省略 -Case 可从 git 修改过的请求体中交互式选择
   ```

4. 打开重新生成的 `response.body.txt`，把真实值（request id、token 计数、消息内容等）同步到 `Snapshots.<Api>.cs` 中对应用例的 `ResponseModel`，然后将快照注册到 TheoryData。

服务端计算的值（request id、token 计数、模型输出等）在每次回放间都会变化，所以对已有用例重跑脚本后需要再次同步其 `ResponseModel`。提交时始终使用 `-RedactAuth`，确保刷新后的 `request.header.txt` 中是脱敏 token 而不是真实密钥。

有些流式响应会返回数百个携带大段 base64 的 chunk。这类用例加 `-TrimAudioDeltas`：脚本保留音频之外的全部 chunk，每段连续的音频 chunk 只保留首尾两个，并把 base64 载荷替换为 `<base64>`：

```bash
pwsh scripts/Update-Snapshots.ps1 -Case openai-compatible-livetranslate-sse -RedactAuth -TrimAudioDeltas
```

部分 API 只在 workspace 子域名（`{WorkspaceId}.{region}.maas.aliyuncs.com`）上提供服务。这类用例的请求行使用 `{WorkspaceId}` 占位符书写，与百炼文档保持一致；请求头的值里也可以用同一个占位符（`X-DashScope-WorkSpace: {WorkspaceId}`）：

```
POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer
```

脚本从 `-WorkspaceId` 或 `$env:DASHSCOPE_WORKSPACE_ID` 解析占位符（业务空间须与 API Key 同地域），并在重新生成 `request.header.txt` 时写回占位符，确保提交的夹具中不包含真实的 workspace id。

没有 `.request.body.json` 的用例不论是什么方法都不带请求体重放（`get-task-*` 任务查询这类 GET 用例，以及不带 body 的 `POST`/`DELETE` 用例）。脚本会按记录的 URL 原样重放。任务查询只在服务端的任务保留期内有效，且每次轮询都会返回新的 request id，因此重放任务查询用例后同样需要同步其 `ResponseModel` 的 `RequestId`。

### 回放已有用例

回放是一次真实调用。对已有用例运行脚本之前，先弄清它会对账号和夹具做什么：

- 计费用例：回放会创建计费资源的用例，脚本会先询问（用例名前缀列在脚本的 `$paidCases` 里，`-Yes` 跳过询问）。抓包同步完成后，删除回放创建的资源。
- 残留：回放也可能在账号里留下别的东西，例如上传的文件，或者一个任务及其训练、导入出的模型。抓包同步完成后同样删除。
- 账号内的资源：很多请求行和请求体里写着 id，它们只存在于抓包时所用的账号里（文件、任务、部署、应用等）。换一个 Key 回放，这些用例会返回 404 或被拒绝。要重新抓取这类用例，先在你使用的账号里创建资源，把它的 id 换进请求行或请求体，回放后再删除资源。
- 状态：查询类夹具记录的是抓取当时资源的状态，回放得到的是当前状态。这类用例只在要抓新状态时才重放，并随即同步 `ResponseModel`。
- 限流：部分路由对连发请求返回 429（`Throttling.RateQuota`、`QuotaLimit`）。同一路由的用例分批、稍作间隔地回放，返回 429 的用例单独重跑。
- 应用调用：重放 `application-workflow-*` 用例后，同步它们的 `ResponseModel`，并运行 `pwsh scripts/Update-ApplicationWorkflowMessages.ps1` 从夹具回填 `Snapshots.Application.cs` 里的两个 workflow message 列表。

模型限流和模型授权接口的业务空间由 API Key 决定，默认业务空间既不能更新限流，也不能查询或更新模型授权，所以这类用例要用子业务空间里创建的 Key（`-ApiKey`）抓取。每个接口的用例是一条有序流程，按下面的顺序回放：

```bash
# 模型限流：只设用量限制的拒绝需要模型没有请求限制，with-workspace-limit 查询需要先完成覆盖
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case update-model-limits-usage-limit-only-nosse,update-model-limits-nosse,list-model-limits-with-workspace-limit-nosse,update-model-limits-delete-nosse

# 模型授权：前两个查询是在一键授权打开时抓的，CLOSE 关闭它，逐模型的修改从此才生效，OPEN 重新打开
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case list-model-permissions-nosse,list-model-permissions-by-name-nosse,update-model-permissions-close-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case update-model-permissions-nosse,list-model-permissions-authorized-nosse,update-model-permissions-fine-tune-nosse,list-model-permissions-fine-tune-nosse,update-model-permissions-revoke-fine-tune-nosse,update-model-permissions-revoke-nosse,list-model-permissions-not-authorized-nosse,update-model-permissions-unknown-model-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case update-model-permissions-open-nosse
```

请把流程跑完：最后一组跑完之前，子业务空间处于没有任何推理授权的状态。`update-model-limits-default-workspace-nosse`、`list-model-permissions-default-workspace-nosse` 和其余 `list-model-limits-*` 查询用普通的 `$env:DASHSCOPE_API_KEY` 回放。

这些调用中查明的服务端行为（接受什么、拒绝什么、返回什么）记录在 [docs/probe-notes.md](docs/probe-notes.md) 里，不写进本指南；新的探测结论也请记到那里。

## 刷新 socket 快照

WebSocket 用例（`socket-<group>.<message>.json`，如语音合成）用同一脚本加 `-Socket` 回放。三个请求消息（`run-task`、`continue-task`、`finish-task`）手工维护；脚本会连接 `wss://dashscope.aliyuncs.com/api-ws/v1/inference/`，用它们驱动一次真实会话，把捕获的服务端事件按原始报文写入 `socket-<group>.<event>.json`，音频流写入 `socket-<group>.audio.<format>`（format 取自 run-task 参数）。之后按上面的 HTTP 流程，把 `Snapshots.SocketRequests.cs` 中对应的 `SocketMessageSnapshot` 模型与捕获值同步。

语音识别（ASR）组的音频方向相反：把手工维护的输入音频放到请求消息旁边，命名为 `socket-<group>.input.<format>`，脚本会在 `task-started` 之后、`finish-task` 之前，把它按二进制帧（3200 字节分片）发送出去。重复出现的服务端事件会按到达顺序保留为 `socket-<group>.<event>.json`、`socket-<group>.<event>-2.json`……同一句的中间与最终 `result-generated` 事件就是这样落到不同夹具里的。

```bash
pwsh scripts/Update-Snapshots.ps1 -Socket -Case speech-synthesizer
```

TTS realtime 组（qwen3-tts-*-realtime 模型）使用另一套事件协议，用 `-RealtimeTts -Model <model>` 回放：四个客户端事件（`session-update`、`append-text`、`commit-text`、`finish-session`）手工维护；脚本连接 `wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=<model>`，驱动一次真实会话，服务端事件按原始报文写入 `socket-<group>.<type>.json`（type 含点号，如 `response.audio.delta.json`；重复事件编号 `-2`……），base64 解码后的音频写入 `socket-<group>.audio.<format>`（format 取自 session-update）。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeTts -Model qwen3-tts-flash-realtime -Case qwen-tts-realtime
```

如果收到 `task-failed` 事件，错误报文同样会被捕获——在 `run-task` 里故意填一个无效模型是（重新）捕获 `task-failed` 夹具的简便方法。音频相关参数可用 `ffprobe` 验证（例如 `ffprobe -show_entries stream=bit_rate` 的结果应与 `bit_rate` 参数一致，单位 bps）。

ASR realtime 组（qwen3-asr-*-realtime 模型，2027-03-01 下线，这个会话接口没有公布后继模型）用 `-RealtimeAsr -Model <model>` 回放：客户端事件（`session-update`、可选的 `commit-audio`、`finish-session`）手工维护，输入音频放在 `socket-<group>.input.<format>`（format 取自 session-update）；脚本连接 `wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=<model>`，把音频按 3200 字节分块 base64 发送，服务端事件按原始报文写入 `socket-<group>.<type>.json`（重复事件编号 `-2`……）。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAsr -Model qwen3-asr-flash-realtime -Case qwen-asr-realtime
```

语音对话 / 实时翻译组（qwen-audio-*-realtime、qwen*-livetranslate-*-realtime 模型）用 `-RealtimeAudio -Model <model>` 回放：组文件与 `-RealtimeAsr` 相同，另加可选的 `response-create`（在 `input_audio_buffer.committed` 之后发送，用于 push-to-talk 模式）。会话在 `session.finished` 或 `response.done`（先到者）处结束；由于这类会话会产生数百个 delta 事件，重复的 delta 流（response.audio.delta、`*`.transcription 的 delta / text……）写入前会修剪为首尾两个。实时翻译 VAD 组请把 `finish-session` 一并放好 —— 服务端需要在音频发完之后立刻收到它来冲刷剩余翻译（否则响应流会超时）。smart_turn / smart_turn_v2 组的输入音频必须在语音之后带一段静音（`qwen-audio-realtime-smart-turn-v2` 的夹具追加了 4 秒）：服务端只根据语音之后收到的音频判断一轮结束，语音发完就停止追加的回放等不到轮次结束，会一直超时。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAudio -Model qwen-audio-3.0-realtime-flash -Case qwen-audio-realtime,qwen-audio-realtime-manual
pwsh scripts/Update-Snapshots.ps1 -RealtimeAudio -Model qwen-audio-3.1-realtime-plus -Case qwen-audio-realtime-smart-turn-v2
```

回放没有产生的事件文件不会被改动（例如只捕获过一次、特意保留的 `error`），脚本会提示 `kept socket-<group>.<event>.json: not produced by this run` —— 不是有意保留的就删掉。

Omni realtime groups (qwen3.8-omni-flash-realtime, qwen3.5-omni-*-realtime) are replayed with `-RealtimeOmni -Model <model>`. The script connects to the workspace domain of the region (`-Region`, cn-beijing by default) when `DASHSCOPE_WORKSPACE_ID` is set and to the shared domain otherwise; a custom `-SocketUri` may carry a `{WorkspaceId}` placeholder, which is resolved the same way and never persisted. The hand-maintained files of a group drive one session:

- `socket-<group>.session-update.json` (required) is sent on `session.created`.
- `socket-<group>.input.pcm` is appended as base64 chunks of 3200 bytes once the session was updated, followed by two seconds of silence when the VAD stays on - the server only ends a turn after some silence. An optional `socket-<group>.image.jpg` is appended right after the audio.
- `socket-<group>.commit-audio.json` (manual mode) is sent after the appends, `socket-<group>.response-create.json` after `input_audio_buffer.committed`.
- `socket-<group>.item-create.json` holding a message item (text input) is sent once the session is configured, the `response.create` follows its confirmation.
- A `response.done` carrying `function_call` items is answered with `socket-<group>.item-create.json` (a `function_call_output` whose `{call_id}` is replaced by the live call id and written back into the file), then `response.create` again once the output was confirmed.
- A `mcp_approval_request` item is answered with `socket-<group>.mcp-approval-response.json` (`{approval_request_id}` replaced likewise); a `response.done` carrying `mcp_call` items is followed by `socket-<group>.response-create-after-mcp.json` once.
- `socket-<group>.response-cancel.json` is sent when the first content part of a response starts.

The session ends at the `response.done` that needed no follow-up. Server events are written back verbatim as `socket-<group>.<type>.json` (repeated events numbered `-2`, ...), the delta streams are trimmed to their first and last occurrences; afterwards sync the typed `SocketMessageSnapshot<OmniRealtimeServerEvent>` models in `Snapshots.OmniRealtime.cs` with the captured values. Whether the model calls a function or an MCP tool at all is its own decision: when a tool group ends without the tool events, delete the server events of the group and replay it.

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeOmni -Model qwen3.8-omni-flash-realtime -Case qwen-omni-realtime,qwen-omni-realtime-manual
```

The realtime replay modes mirror the handshake of the SDK's realtime sessions: next to a `-WorkspaceId` they connect to the workspace domain and send its `X-DashScope-WorkSpace` header, which the service validates (a wrong id fails the handshake with 400). A model the gateway does not serve - an unknown name, or a retired one such as `qwen3-omni-flash-realtime` - is answered with the error body of the HTTP api (`code`, `message`, `request_id`) instead of an event: an unknown one right after the handshake, before `session.created`; a retired one to every event after it. Such an answer carries no event type, the script captures it as `socket-<group>.gateway-error.json` and ends the group (`qwen-omni-realtime-unknown-model` and `qwen-omni-realtime-retired-model` were captured this way). The SDK delivers the answer as an error event.

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeOmni -Model no-such-model -Case qwen-omni-realtime-unknown-model
```

Qwen-Audio-Live groups (qwen-audio-3.1-live) are replayed with `-RealtimeLive -Model qwen-audio-3.1-live`. The endpoint only exists on the workspace domain of cn-beijing (`/api-ws/v1/live`), so `DASHSCOPE_WORKSPACE_ID` (or `-WorkspaceId`) is required. The hand-maintained files of a group drive one session:

- `socket-<group>.session-update.json` (required) is sent on `session.created`.
- `socket-<group>.response-item-create.json` and `socket-<group>.response-create.json` (both or none) start a backend generation the app initiates itself once the session was updated; the capture waits for the inner `response.completed`.
- `socket-<group>.item-create.json` (optional): an item of the `message` type is sent once the session was updated, a text input to talk in text (a server_vad session answers it, a duplex one does not). An item of the `function_call_output` type answers the frontend function call of a `session.event` event instead - `{call_id}` (or the id of the previous capture) is replaced by the live one and written back, so the fixture holds what was sent. The answer waits for the complete arguments of the call: qwen-audio-4.0-realtime-preview sends them with the `response.output_item.added` event already, qwen-audio-3.1-realtime-flash sends them empty there and streams them in `response.function_call_arguments.delta` events, and a result written back before they are complete is rejected with an `invalid_value` error event (`qwen-audio-live-function-call-flash`).
- `socket-<group>.mute-unmute.json` is a jsonl file (one client event per line), each event is sent and its acknowledgement is received right away: a session closed without them arriving flushed none of the pending acknowledgements out, so they have to be read before the close goes out.
- `socket-<group>.input.pcm` is sent as base64 chunks of 3200 bytes at real time pace - the server consumes the stream in real time and a burst is dropped - followed by two seconds of silence, which lets a server_vad finish the turn. The events of the time are read in between the frames: one receive stays in flight and is never cancelled (a cancelled `ReceiveAsync` aborts the connection). The first `session.delegation.created` of the session is answered right away with `socket-<group>.thinking-append.json`, `socket-<group>.instruction-append.json` and `socket-<group>.commentary-append.json` in this order, each one present followed by its acknowledgement (`{delegation_id}` or the id of the previous capture is replaced likewise). The duplex frontend model keeps streaming audio while a task is pending, there is no idle window to wait for; a later delegation event of the session is recorded only (the append files carry the event_ids of the fixtures, which the server rejects a second time).
- `socket-<group>.session-close.json` (optional) is sent after a ten second answer window; without it the connection is dropped instead. The session answers the close with `session.closed` (a session that carries no active reply may drop the connection without it - that is what the immediate acknowledgement reads above work around).

The session runs at most four minutes (the overall cts), the repeated delta streams and the five second usage updates are trimmed to their first and last occurrences, and so are the inner delta streams of the `response.event` events (`response.output_text.delta`, `response.reasoning_text.delta`, ...; every other inner event stays, their shapes differ). The reply audio is decoded into `socket-<group>.audio.pcm` for a listen while probing, the audio of the live groups is not committed (git-ignored). Afterwards sync the typed `SocketMessageSnapshot<AudioLiveServerEvent>` models in `Snapshots.AudioLive.cs` with the captured values, every captured event has one (the `ServerEvents_CapturedEvents_DeserializeIntoSnapshotsAsync` theory reads them all). A rejected `session.update` is answered with an error event while the connection stays up (and keeps the usage heartbeat going), the capture ends right there (`qwen-audio-live-error` was captured with an invalid `turn_detection.type`, which the server validates immediately; the backend model of a responses delegation is not validated at update time). `qwen-audio-live-unknown-model` is captured with `-Model no-such-model`: the gateway answers the handshake with the error body of the HTTP api.

Whether the frontend model delegates a task, or asks for a function call, is up to the model: run a group again when it captured no `session.delegation.created` (or no `session.event`). The prompt audio of the groups was synthesized with the speech synthesis api (16 kHz mono pcm).

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeLive -Model qwen-audio-3.1-live -Case qwen-audio-live,qwen-audio-live-delegation,qwen-audio-live-function-call,qwen-audio-live-function-call-flash,qwen-audio-live-responses
pwsh scripts/Update-Snapshots.ps1 -RealtimeLive -Model no-such-model -Case qwen-audio-live-unknown-model
```

# Syncing upstream Bailian API docs

The Markdown source of the Bailian (Model Studio) API docs is tracked under `docs/bailian/` so upstream API changes can be reviewed with plain `git diff`. Requires PowerShell 7+ (`pwsh`) and `curl.exe`.

- `scripts/Update-BailianDocs.ps1` downloads the site index (`llms.txt`), pulls the pages of the API reference tree into `docs/bailian/`, and regenerates `docs/bailian/index.md`. Changes in `index.md` mean pages were added, removed, or renamed upstream.
- Unchanged files are never rewritten, so whatever shows up in `git status` after a run is a real upstream edit.
- Language-SDK pages (Java/Python/Android/...) are excluded by default; add `-IncludeSdkPages` to include them, and `-Prune` to delete local files that disappeared from the index.
- Next to the API reference tree the script pulls the pages named by `-ExtraPage` (the default is `model-depreciation`, the model retirement mechanism) whatever their section of the index: `docs/bailian/model-depreciation.md` describes the process (announcement on day T, sales stop at T+30 days, retirement at T+3 months), the lists of retiring models with their recommended replacements live in the Aliyun notices it links to, e.g. [118434](https://www.aliyun.com/notice/118434) (retired on 2026-10-10) and [118917](https://www.aliyun.com/notice/118917) (retiring on 2027-03-01).

```bash
pwsh scripts/Update-BailianDocs.ps1                    # or: -Prune
git diff --stat docs/bailian                           # which pages changed upstream
git diff docs/bailian/qwen-api-via-dashscope.md        # e.g. text generation API parameters
```

When a diff reveals an API/parameter the SDK is missing or that got deprecated, file an issue with the "API 缺失" (`[API Sync]`) template and link the doc page, then commit the refreshed `docs/bailian/` snapshot alongside (or before) the SDK changes that react to it.

The retirement plan sets the priority of the API sync work. A model that is already retired leaves the samples and the README right away, and the parameters, types and methods only it used go away in the next sync after the retirement. A model with a published retirement date is replaced in the samples and the README by the recommended successor of its notice (or kept with the date when there is none), and what only it reads is a removal candidate for that date. The current models come first: before a sample moves to a model, check it against the retirement list and verify the endpoint on the real service, the endpoint does not follow the model version (qwen3.7-max is served by the text generation endpoint only, qwen3.7-plus / qwen3.8 / qwen4 by the multimodal one, see `docs/probe-notes.md`). The current removal candidates are listed in AGENTS.md.

Omni realtime 组（qwen3.8-omni-flash-realtime、qwen3.5-omni-*-realtime）用 `-RealtimeOmni -Model <model>` 回放。设置了 `DASHSCOPE_WORKSPACE_ID` 时脚本连接对应地域（`-Region`，默认 cn-beijing）的业务空间专属域名，否则连接公共域名；自定义的 `-SocketUri` 里可以带 `{WorkspaceId}` 占位符，解析方式相同，且不会被写入文件。一组的这些手工维护的文件驱动一次会话：

- `socket-<group>.session-update.json`（必需），在 `session.created` 时发送。
- `socket-<group>.input.pcm`，会话更新完成后按 3200 字节的 base64 分块追加；VAD 开着时随后追加两秒静音——服务端要在一段静音之后才结束一轮对话。可选的 `socket-<group>.image.jpg` 紧跟在音频之后追加。
- `socket-<group>.commit-audio.json`（手动模式）在追加完成后发送，`socket-<group>.response-create.json` 在 `input_audio_buffer.committed` 之后发送。
- 内容是消息项（文本输入）的 `socket-<group>.item-create.json` 在会话配置完成后发送，确认后再发送 `response.create`。
- `response.done` 里带有 `function_call` 项时，用 `socket-<group>.item-create.json` 回应（一个 `function_call_output`，其中的 `{call_id}` 会被替换成真实的调用 id 并写回文件），输出得到确认后再发一次 `response.create`。
- `mcp_approval_request` 项用 `socket-<group>.mcp-approval-response.json` 回应（`{approval_request_id}` 同样被替换）；`response.done` 里带有 `mcp_call` 项时，再发送一次 `socket-<group>.response-create-after-mcp.json`。
- `socket-<group>.response-cancel.json` 在响应的第一个内容部分开始时发送。

会话在不需要后续动作的那个 `response.done` 处结束。服务端事件按原始报文写入 `socket-<group>.<type>.json`（重复事件编号 `-2`……），delta 流修剪为首尾两个；之后把 `Snapshots.OmniRealtime.cs` 中类型化的 `SocketMessageSnapshot<OmniRealtimeServerEvent>` 模型与捕获值同步。模型是否调用函数或 MCP 工具由它自己决定：如果工具组结束时没有出现工具相关的事件，删掉该组的服务端事件后重新回放。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeOmni -Model qwen3.8-omni-flash-realtime -Case qwen-omni-realtime,qwen-omni-realtime-manual
```

实时回放模式与 SDK 实时会话的握手保持一致：有 `-WorkspaceId` 时连接业务空间专属域名，并发送对应的 `X-DashScope-WorkSpace` 请求头（服务端会校验它，ID 不对时握手以 400 失败）。网关不提供服务的模型——不存在的名字，或 `qwen3-omni-flash-realtime` 这类已下线的名字——会被以 HTTP API 的错误体（`code`、`message`、`request_id`）回应，而不是事件：不存在的模型在握手后立刻收到，早于 `session.created`；已下线的模型则在 `session.created` 之后对每个事件都收到。这种回应没有事件类型，脚本把它捕获为 `socket-<group>.gateway-error.json` 并结束该组（`qwen-omni-realtime-unknown-model` 和 `qwen-omni-realtime-retired-model` 就是这样捕获的）。SDK 把这种回应作为 error 事件交付。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeOmni -Model no-such-model -Case qwen-omni-realtime-unknown-model
```

Qwen-Audio-Live 组（qwen-audio-3.1-live）用 `-RealtimeLive -Model qwen-audio-3.1-live` 回放。端点只存在于 cn-beijing 的业务空间专属域名（`/api-ws/v1/live`），因此必须设置 `DASHSCOPE_WORKSPACE_ID`（或 `-WorkspaceId`）。一组的这些手工维护的文件驱动一次会话：

- `socket-<group>.session-update.json`（必需），在 `session.created` 时发送。
- `socket-<group>.response-item-create.json` 和 `socket-<group>.response-create.json`（要么都有要么都没有），会话更新完成后发起一次应用主动的后台生成；捕获会等待内层的 `response.completed`。
- `socket-<group>.item-create.json`（可选）：`message` 类型的项在会话更新完成后发送，是文本输入的消息项（server_vad 会话会回应它，duplex 不会）。`function_call_output` 类型的项则用来回应 `session.event` 事件里的前台函数调用——`{call_id}`（或上一次捕获的 id）会被替换为真实值并写回文件，夹具保存的就是实际发送的内容。回传会等到调用的参数完整：qwen-audio-4.0-realtime-preview 在 `response.output_item.added` 事件里就带着完整参数，qwen-audio-3.1-realtime-flash 在该事件里参数为空、随后经 `response.function_call_arguments.delta` 事件流出，参数完整之前回传的结果会被拒绝（`invalid_value` error 事件，见 `qwen-audio-live-function-call-flash`）。
- `socket-<group>.mute-unmute.json` 是 jsonl 文件（每行一个客户端事件），每个事件发送后立即接收对应回执：没有收到回执就关闭会话时，服务端不会把待发的回执刷出来，所以必须在 close 之前读走。
- `socket-<group>.input.pcm` 按 3200 字节的 base64 分块以实时节奏发送——服务端按实时消费音频流，一次性突发会被丢弃——随后追加两秒静音，让 server_vad 结束这一轮。音频帧之间会顺带读取这段时间的事件：始终有一个接收挂起且从不取消（取消 `ReceiveAsync` 会中止连接）。会话里的第一个 `session.delegation.created` 会被立即回应：依次发送 `socket-<group>.thinking-append.json`、`socket-<group>.instruction-append.json`、`socket-<group>.commentary-append.json`，存在的每个文件发送后等待对应回执（`{delegation_id}` 或上一次捕获的 id 同样被替换）。双工前台模型在任务挂着期间持续推送音频，不存在可以等待的空闲窗口；会话里后续的委派事件只记录不回应（回传文件里是夹具的 event_id，服务端会拒绝第二次使用）。
- `socket-<group>.session-close.json`（可选）在十秒的应答窗口之后发送；没有这个文件时直接断开连接。会话用 `session.closed` 回应 close（没有活跃回复的会话可能不回就断开连接——上面的立即读回执就是在规避这一点）。

会话整体最多运行四分钟（全局 cts），重复的 delta 流和五秒一次的用量事件修剪为首尾两个，`response.event` 事件的内层 delta 流（`response.output_text.delta`、`response.reasoning_text.delta` 等）同理；其余内层事件全部保留，它们的形状各不相同。回复音频解码后写入 `socket-<group>.audio.pcm` 供探测时试听，live 各组的音频不提交（已加入 gitignore）。之后把 `Snapshots.AudioLive.cs` 中类型化的 `SocketMessageSnapshot<AudioLiveServerEvent>` 模型与捕获值同步，每个捕获的事件都有一个（`ServerEvents_CapturedEvents_DeserializeIntoSnapshotsAsync` 这个 Theory 会全部读到）。被拒绝的 `session.update` 会收到 error 事件且连接保持（用量心跳继续），捕获就地结束（`qwen-audio-live-error` 用的是非法的 `turn_detection.type`，服务端会立即校验它；responses 委托的后台模型在 update 时不会被校验）。`qwen-audio-live-unknown-model` 用 `-Model no-such-model` 捕获：网关用 HTTP API 的错误体回应握手。

前台模型是否委派任务、是否请求函数调用由模型自己决定：某一组没有抓到 `session.delegation.created`（或 `session.event`）时重跑即可。各组的提示音频用语音合成 API 生成（16 kHz 单声道 pcm）。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeLive -Model qwen-audio-3.1-live -Case qwen-audio-live,qwen-audio-live-delegation,qwen-audio-live-function-call,qwen-audio-live-function-call-flash,qwen-audio-live-responses
pwsh scripts/Update-Snapshots.ps1 -RealtimeLive -Model no-such-model -Case qwen-audio-live-unknown-model
```

# 同步百炼官方文档

百炼 API 文档的 Markdown 原文存放在 `docs/bailian/`，用于通过 `git diff` 跟踪官方 API 的变更。需要 PowerShell 7+（`pwsh`）和 `curl.exe`。

- `scripts/Update-BailianDocs.ps1` 会下载全站索引（`llms.txt`），将「API 参考」树的页面拉取到 `docs/bailian/`，并重新生成 `docs/bailian/index.md`；`index.md` 出现变化即表示官方新增、下线或改名了页面。
- 内容未变化的文件不会被重写，运行后 `git status` 里出现的都是官方真实改动。
- 默认排除各语言 SDK 文档（Java/Python/Android/...），可用 `-IncludeSdkPages` 包含；官方下线页面后可用 `-Prune` 清理本地残留文件。
- 「API 参考」树之外，脚本还会抓取 `-ExtraPage` 指定的页面（默认是「模型下线机制说明」`model-depreciation`），不管它在索引里属于哪个分区：`docs/bailian/model-depreciation.md` 讲的是流程（T 日公告 → T+30 天停止售卖 → T+3 个月下线），下线清单和推荐替代模型在它链接的阿里云公告里，如 [118434](https://www.aliyun.com/notice/118434)（2026-10-10 已下线）和 [118917](https://www.aliyun.com/notice/118917)（2027-03-01 下线）。

```bash
pwsh scripts/Update-BailianDocs.ps1                    # 或加 -Prune
git diff --stat docs/bailian                           # 官方改动了哪些页面
git diff docs/bailian/qwen-api-via-dashscope.md        # 例如文本生成 API 的参数变更
```

如果 diff 中发现 SDK 缺失的 API/参数或已废弃项，请使用「API 缺失」（`[API Sync]`）模板提 Issue 并附上文档链接；随后把刷新后的 `docs/bailian/` 快照与响应这些变更的 SDK 代码一起提交（或先提交快照）。

下线计划决定 API 同步的优先级。已下线的模型立即从示例和 README 中移除，只被它使用的参数、类型和方法在下线后的下一次同步里删除。已公布下线日期的模型，在示例和 README 里换成公告推荐的替代模型（没有替代的保留并注明日期），只被它使用的成员记为该日期的删除候选。现行模型优先：示例换模型前先对照下线清单，并真机确认端点——端点和模型版本没有对应规律（`qwen3.7-max` 只在文本生成端点，`qwen3.7-plus` / `qwen3.8` / `qwen4` 只再多模态端点，见 `docs/probe-notes.md`）。当前的删除候选清单在 AGENTS.md 里。
