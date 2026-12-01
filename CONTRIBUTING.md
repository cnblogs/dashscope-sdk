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
2. Put a minimal `request.header.txt` next to it — the script only reads the request line (`POST /api/v1/... HTTP/1.1`, or an absolute URL) plus the `Host` header for relative URLs. The file gets rewritten by the replay.
3. Set `$env:DASHSCOPE_API_KEY` and run the script:

   ```bash
   pwsh scripts/Update-Snapshots.ps1 -Case <name>-<nosse|sse> -RedactAuth
   # omit -Case to pick interactively from git-modified request bodies
   ```

4. Open the regenerated `response.body.txt` and copy the real values (request id, token counts, message content, ...) into the case's `ResponseModel` in `Snapshots.<Api>.cs`, then register the snapshot in the theory data.

Values the server computes (request ids, token counts, cache hits, model output) change between replays: re-running the script on an existing case means syncing its `ResponseModel` again. Always use `-RedactAuth` when committing, so the refreshed `request.header.txt` carries a redacted token instead of your real key.

Some streams answer with hundreds of chunks carrying large base64 payloads (e.g. qwen3-livetranslate-flash on the OpenAI compatible endpoint, about 1 MB of audio). Add `-TrimAudioDeltas` for such a case: the script keeps every chunk outside the audio and only the first and the last chunk of each run of audio chunks, with the base64 payload replaced by `<base64>`:

```bash
pwsh scripts/Update-Snapshots.ps1 -Case openai-compatible-livetranslate-sse -RedactAuth -TrimAudioDeltas
```

An audio of a multimodal case can travel as a base64 data uri instead of a url: the bytes of `multimodal-generation-omni-audio-input-base64-sse` sit next to the case as `<name>.input.mp3` (like the input of a socket group) and the body carries `data:audio/mpeg;base64,...`. Probed on 2026-11-30: qwen3.8-omni-flash accepts the data uri with its media type for `audio/wav` and `audio/mpeg` alike, while the Bailian documentation writes it without one (`data:;base64,...`), which the `DataContent` of Microsoft.Extensions.AI only maps with a media type passed by the caller; the quota check comes before the endpoint check, a model whose free quota is used up (`qwen-audio-turbo`, no longer listed by the model list API) answered `403 Throttling.AllocationQuota` on the multimodal and on the text generation endpoint alike, which tells that a model still exists (a retired one answers `400 Model not exist`, e.g. `qwen-audio-plus`) but not which endpoint serves it.

The web search cases (`single-generation-message-search-*`, `multimodal-generation-with-websearch-*`) need `search_options.enable_source: true` for the service to report anything in `search_info`: `enable_search` alone searches (`usage.plugins.search` counts it) but leaves `search_info` out. Probed on 2026-11-30: a stream repeats the complete `search_results` on every chunk unless `prepend_search_result` is `true`, then only the first chunk carries them and the rest answer empty lists; a thinking model streams hundreds of chunks with `content: []` on the multimodal endpoint (the reasoning comes first) before the first text, each of them carries the search results as well; `search_results[].title` can be `null`; with `enable_citation` the model puts `[1]` / `[ref_1]` markers into the text (the `index` of the result, and `[无]` for no source) and a marker is often split across chunks (`...[1` | `]...`); `tools: []`, and `tool_choice` / `parallel_tool_calls` without any tool, are accepted by both endpoints.

The file cases (`upload-file-compatible`, `get-file-compatible`, `list-files-compatible`, `delete-file-compatible`, `get-file-content-compatible`, `get-file-content-compatible-not-batch-output`, `get-file-content-compatible-unknown`) and `conversation-generation-message-with-files-sse` talk to the file storage of the account: every replay of an upload case leaves a file behind, delete it again once the capture is synced (the storage holds at most 10000 files and 100 GB), and a case whose request line names a deleted file answers 404 now (`get-file-compatible`, `delete-file-compatible` and `get-file-content-compatible-not-batch-output` do; the last one needs a `file-extract` file to be refused), so upload a file again and rename its id in the request line before replaying them. Probed on 2026-11-30: the compatible upload requires a purpose (400 `'purpose' is a required property`), answers `status: processed` right away for a small file, and lists the newest file first with `after` as the id of the last file of a page and `limit` up to 2000 (an unknown purpose on the list route answers 400 `The request parameters is in a wrong format`); the content endpoint serves `batch_output` files only and refuses every other purpose with 400 `file purpose must be batch_output`, such a file is downloaded from the `url` of its native detail (`GET /api/v1/files/{file_id}`, served in the Beijing region only), a signed OSS link the service writes with `http://` that answers over `https://` too (GET and Range work, HEAD answers 403 `SignatureDoesNotMatch`); an unknown id answers 404 `No such File object` on the compatible routes and 400 `InvalidParameter` `File not found` on the native ones; both APIs share one storage (the compatible list and delete also see a native upload, a UUID id without `purpose`), but only an id of the compatible upload (`file-fe-…`) passes as `fileid://` in a chat message (a native id answers 400 `Invalid file [id:…]`); the upload route is limited to 3 QPS, the get, list and delete routes share 10 QPS (a burst answers 429 `Too many requests in route`).

A `fileid://` is read from a system message of the text generation endpoint only, and only by qwen-long and qwen-doc-turbo (`conversation-generation-message-with-files-sse`, several ids may be joined by commas). Probed on 2026-11-30: in a user message the model sees the id as text and answers that it cannot access the file (status 200); the multimodal endpoint and qwen-plus accept the message and ignore the file; the text generation endpoint wants a string content (`400 Input error. Input should be a valid string: input.messages.0.content` for an array). The `IChatClient` maps a `HostedFileContent` accordingly and rejects what no endpoint can carry (see "Hosted files" in the README), and `AsHostedFileClient()` wraps the file routes of the SDK; both are covered by the mapping tests of `Cnblogs.DashScope.AI.UnitTests` on top of the wire captures above.

A PDF is the one document the multimodal generation endpoint reads inline (`multimodal-generation-pdf-url-sse`, `multimodal-generation-pdf-base64-sse`; the bytes of the latter sit next to the case as `<name>.input.pdf` and travel as a data uri). Every replay is billed per parsed page: 10 for the public sample pdf of the url case (about 0.2 CNY and 38k input tokens), 1 for the one page document of the base64 case. Probed on 2026-12-01: a pdf goes into a **user** message as `{"file_url": ...}` or `{"file_data": "data:application/pdf;base64,..."}` with `filename` (the documentation requires the name, the service also answers without it, and whatever media type the data uri names) and is read by qwen4-max, qwen3.8-max, qwen3.8-flash and kimi-k3.1-pro (qwen3.8-27b and qwen3.8-max-0902 are listed by the documentation and were not probed); in a system message it is refused with `400 An incorrect modal `file` was entered ... in the wrong position`, a non-pdf url with `400 Input file must be a valid PDF`, a `fileid://` id with `400 file_url must be a valid HTTP or HTTPS URL`; an `oss://` link of the temporary upload is resolved only with `X-DashScope-OssResourceResolve: enable`, which the SDK sends for a content with such a link; the signed download link of a stored file (`GetFileAsync`) passes as a url too; the parsed pages are reported as `usage.plugins.pdf_page_parser` (`count`, `strategy: normal`). The page lives in the user guide of the service, not in the `docs/bailian/` snapshot (the refresh script pulls the API reference tree only), and a pdf passed as an `image` is refused with `The image format is illegal and cannot be opened`, which is how it was mistaken for unsupported at first.

`IDashScopeClient.DownloadFileAsync` reads a batch output from the content endpoint and any other file from the download link of its detail; `DownloadFileSerializationTests` covers the three requests with the captured refusals above, the `get-file` capture and a mocked download link (the link of a capture has expired by the time it is committed; it is followed over `https` whatever scheme the service writes it with, GET and Range work, HEAD does not). The api key is a default header of the HttpClient that talks to DashScope whichever way a client is created, and a default header cannot be dropped for one request: the download links and the temporary uploads belong to the file storage (`dashscope-file-mgr.oss-cn-beijing.aliyuncs.com`), which authenticates a signed link or a form with its grant fields, so they go through a client of its own that carries no key, the third argument of `DashScopeClientCore`. `DashScopeClient` keeps one for all of its instances, the DI passes the named client `Cnblogs.DashScope.FileStorage`. `UploadTemporaryFileAsync` used to post its form to that host with the main client, key included; `Upload_SubmitFileForm_SendsNoApiKeyAsync` keeps it from coming back.

Some APIs (qwen-audio-tts speech synthesis / audio generation, voice customization) are only served on the workspace domain (`{WorkspaceId}.{region}.maas.aliyuncs.com`). For those cases write the request line with a `{WorkspaceId}` placeholder, mirroring the Bailian docs:

```
POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer
```

The script resolves the placeholder from `-WorkspaceId` or `$env:DASHSCOPE_WORKSPACE_ID` (the workspace must belong to the API key's region) and writes the placeholder back when regenerating `request.header.txt`, so committed fixtures never carry the real workspace subdomain.

A case without a `.request.body.json` is replayed without a body whatever its method: the GET cases (e.g. `get-task-*` task queries) and the bodyless `POST`/`DELETE` cases (e.g. `cancel-fine-tune-unknown-nosse`, `delete-fine-tune-unknown-nosse`). The script replays the recorded URL as-is. Task queries only work within the task retention window (24h), and each poll returns a fresh request id, so replaying a task query case also means syncing the `RequestId` of its `ResponseModel`.

The fine-tune cases split in two groups. The reads and the rejections cost nothing to replay as long as what they address exists: `list-fine-tunes-*` (the two facechain jobs `ft-202611211737-8a9a` and `ft-202611211731-c724`, the text jobs `ft-202611291620-0c17`, `ft-202611291620-3f11`, `ft-202611291700-cac5` and `ft-202611291803-8ffb`, the image job `ft-202611291639-892f`), the `get-fine-tune-*` lookups and `get-fine-tune-logs*` (the same jobs), the `*-unknown*` cases (a job that does not exist) and `create-fine-tune-unknown-dataset-nosse` (a dataset file that does not exist, the service rejects the job before any training starts). The states a job went through were captured at their moments: the request lines of one job share its id, so replaying e.g. `get-fine-tune-text-running-nosse` answers the final state of the job, not the running one the fixture holds. Replay these cases only to capture a new state, and sync the `ResponseModel` then.

The create cases train a model every time they are replayed and are billed for its tokens: `create-fine-tune-nosse` (a facechain portrait model, billed per run), `create-fine-tune-text-sft-nosse`, `create-fine-tune-text-lora-nosse`, `create-fine-tune-text-cancel-nosse` and `create-fine-tune-text-flash-nosse` (about 0.1 CNY each for the 100 sample dataset, which has to be in the file store of the account as `e19f1c02-7571-412e-8da6-91bdf672af67`; `create-fine-tune-text-flash-invalid-batch-size-nosse` is rejected and free), and `create-fine-tune-image-nosse` (about 4 CNY for the 24 image sample, the two zips `7ed05ae9-fd84-40bb-9e8f-a62bf8a5d09e` and `7a0e86ae-a534-48a3-b7e0-4235d52ca54e` in the file store). A replayed create leaves a new job and a new tuned model in the account: cancel the job of the cancel case right after its replay and delete the jobs again once their captures are synced.

The `fine-tunes` routes are rate limited: seven requests within a second were answered with 429 `Throttling.RateQuota` on the seventh (kept as `create-fine-tune-rate-limited-nosse`), about two minutes later the same request went through. Replay the cases of these routes in batches of a few with a pause in between, and re-run a case that answered 429.

The model management cases (`list-model-limits-*`, `update-model-limits-*`, `list-model-permissions-*`, `update-model-permissions-*`) pick the workspace from the API key: neither the workspace domain nor the `X-DashScope-WorkSpace` header switches it, so a `{WorkspaceId}` request line is of no use there. The default workspace of an API key cannot update the limits and cannot read or update the permissions at all, capture the other cases with a key created in a sub workspace (`-ApiKey`).

The model import cases need an OSS bucket the Bailian service linked role can read: tag it `bailian-datahub-access=read` (the import page of the console links to the one click authorization) and put `adapter_model.safetensors`, `adapter_config.json` and `config.json` of a LoRA adapter (rank 8, 16, 32 or 64, the tensors keyed the way PEFT saves them, with the `base_model.model.` prefix) into a sub directory. The captures were taken with a no-op adapter of `qwen3-8b` (rank 16, `lora_B` all zeros) in `models/qwen3-8b-lora/` of the bucket and with a directory without weights, `models/qwen3-8b-missing/`. `create-model-import-nosse` creates a job on every replay: it is free, but the import takes about seven minutes and leaves an imported model in the account, delete it again once its capture is synced. The other creation cases are rejected before a job is created. The jobs of the captures were deleted and the bucket emptied afterwards, so the `get-model-import-job-*` lookups answer 404 and the `list-model-import-jobs-*` cases an empty page now. The states were captured at their moments: to capture them again, create a job from the adapter and one from the directory without weights, rename their ids in the request lines, and capture `get-model-import-job-running-nosse` and `delete-model-import-job-running-nosse` (the service refuses to delete a job that did not finish) right after a creation while the job is running; `get-model-import-job-invalid-lora-nosse` needs an adapter whose tensors carry no `base_model.model.` prefix.

The cases of an endpoint are one ordered flow, replay them in this order:

```bash
# model limits: the usage limit only rejection needs a model without a request limit, the with-workspace-limit lookup needs the overlay
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case update-model-limits-usage-limit-only-nosse,update-model-limits-nosse,list-model-limits-with-workspace-limit-nosse,update-model-limits-delete-nosse

# model permissions: the first two lookups are taken with the one click authorization on, CLOSE turns it off, the per model changes only take effect then, OPEN turns it on again
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case list-model-permissions-nosse,list-model-permissions-by-name-nosse,update-model-permissions-close-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case update-model-permissions-nosse,list-model-permissions-authorized-nosse,update-model-permissions-fine-tune-nosse,list-model-permissions-fine-tune-nosse,update-model-permissions-revoke-fine-tune-nosse,update-model-permissions-revoke-nosse,list-model-permissions-not-authorized-nosse,update-model-permissions-unknown-model-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <sub workspace key> -RedactAuth -Case update-model-permissions-open-nosse
```

The deployment cases split by what a replay spends. The catalog (`list-deployable-models*`, a catalog that changes over time), the lookups and the `*-unknown*` rejections cost nothing, as do the rejections that need an activated commodity or a running reservation (`create-deployment-mu-not-activated-nosse`, `update-throughput-overflow-strategy-pending-nosse`). The LoRA deployment cases need a LoRA deployment that stays pending: `create-deployment-lora-nosse` creates one (free, a pending deployment bills nothing), and its lookup, the change route rejections and `delete-deployment-lora-nosse` were captured on one that stayed pending for three hours; replay them in that order, the lookups and the rejections answer 404 once the deployment is deleted. The states of a deployment were captured at their moments, a replay of a lookup answers the current state instead. `create-deployment-mu-not-activated-nosse` was captured before the activation of the model unit commodity and `create-deployment-mu-template-id-nosse` after it: the creation is refused with a message about the model as long as it carries `template_id`, pass `deploy_spec` instead. `create-deployment-mu-nosse` creates a billed deployment (21 CNY per MU5 and hour) on every replay, delete what it creates. The model unit lifecycle cases (`get-deployment-mu-*`, `list-deployments-mu-nosse`, `update-deployment-*-mu-nosse`, `scale-deployment-mu-*`, `stop-deployment-mu-nosse`, `start-deployment-mu-nosse`, `delete-deployment-mu-nosse`) were captured on a console-created deployment, one MU5 at 21 CNY an hour, that was deleted afterwards; their request lines name its model code, so the reads answer 404 now. To capture them again create a model unit deployment (in the console while the API refuses it), paste its model code into the request lines and replay in this order: the lookups, the rate limit updates, scale (the stock of the region decides whether it is accepted), stop, the stopped lookup, start, the restarted lookup, delete. The script asks before it replays a case that creates, starts or scales a model unit deployment; stop and delete what you created.

The throughput reservation cases need the reservation `qwen3.7-flash-2026-07-15-4e04bf3c9867` and its capacity instance `sfm_deployment_public_cn4e04bf3c9867`, both baked into their request lines; the account holds neither any more, so the reads answer 404 now. The lookups and the rejections are free to replay, the writes are not: `create-throughput-reservation-nosse` buys the minimum post-paid capacity (about 13.4 CNY per hour, billed from the creation), and the instance writers change a purchase. Replay them in one session and release the instance, then stop and delete the reservation at the end: the first deletion of a stopped reservation may not stick (the code runs again with no capacity), in which case stop the code and delete it again.

The writes on the deployments routes are limited by a quota of the account (`429 QuotaLimit`, `Deployments quota limit`): a burst of capacity purchases was answered with it, and a retry a minute later too. The captures of it are kept as `*-rate-limited-nosse`.

The update route of the permissions is rate limited (a burst of updates was once answered with 429 `Throttling.RateQuota`, a retry 20 seconds later succeeded), leave a few seconds between the three groups and re-run a case that answered 429. Until the last group ran, the sub workspace has no inference authorization left, so finish the flow.

The checkpoint cases (`list-fine-tune-checkpoints*`, `get-fine-tune-*-checkpoints*`, `export-fine-tune-checkpoint*`, the `*validation-results*` and `*validation-details*` cases) cost nothing to replay, with one exception: every replay of `export-fine-tune-checkpoint-nosse` publishes the checkpoint again. The model name of its request line has been taken since the capture, so the replay is rejected (status 200, `Conflict`) and the accepted export of the fixture cannot be reproduced under the same name. The checkpoint cases of the text jobs need the dataset file of the account in its file store (see the fine-tune cases), the validation cases the two image sample zips; the request lines name the jobs `ft-202611211737-8a9a`, `ft-202611291620-0c17`, `ft-202611291620-3f11`, `ft-202611291639-892f` and `ft-202611291803-8ffb`, which the account has to hold. The states of a checkpoint (pending, processing, succeeded) were captured at their moments: replaying a lookup answers the current state of the checkpoint, not the one the fixture holds.

`update-model-limits-default-workspace-nosse`, `list-model-permissions-default-workspace-nosse` and the other `list-model-limits-*` lookups replay with the plain `$env:DASHSCOPE_API_KEY`: the rejections because the default workspace is rejected, the lookups because the limits of the default workspace can be read.

The model compression cases need the workspace header: every request line but the two `*-no-workspace*` cases names the `{WorkspaceId}` domain and carries `X-DashScope-WorkSpace: {WorkspaceId}`, the script resolves both from `$env:DASHSCOPE_WORKSPACE_ID` (or `-WorkspaceId`). With the header the compression routes answer the custom models of the workspace, without it they answer none and reject every creation as not ready, which is what the two cases without it keep. The lookups, the logs, the `*-unknown*` rejections, `create-model-compression-job-base-model-nosse` and `delete-model-compression-job-running-nosse` cost nothing and change nothing. `create-model-compression-job-nosse` creates a compression job on every replay (free while the promotion lasts): cancel and delete what it creates once the captures are synced, the compressed model stays in the account. The states of a job (running, canceling, canceled, succeeded) and the logs were captured at their moments on jobs that were deleted since, so a replay of `get-model-compression-job-*` and `get-model-compression-job-logs-*` answers 404; capture a new state against a fresh job and sync the `ResponseModel` then. The compression routes are rate limited like the fine-tune routes (a burst of six requests was throttled on the sixth, kept as `delete-model-compression-job-rate-limited-nosse`), replay their cases in batches.

The application call cases (`application-*`) call two agent applications and one workflow application of the account, every replay spends the tokens of the model calls. The agent application `010aa085cc9943268731861c9511bb0c` was configured with a model that has been retired, so a call without `model_id` is rejected with `Model not exist`: the cases captured on it in 2025 without `model_id` (`application-single-generation-text-sse`, `application-single-generation-text-with-thought-nosse`, `application-conversation-generation-session-id-nosse`) cannot be replayed as captured, pass `model_id` in a new case (`qwen-turbo` is rate limited on the account and answered `Throttling.RateQuota`, `qwen-plus` works). The agent application `5ccc140108fd4b2ea5e6101fbada7583` still answers as captured, and `application-single-generation-text-with-memory-nosse` writes into the long-term memory it names. Since 2026-11 the workflow application `debbb624ccfd4ebdac605edc27f94f7a` runs an LLM node on the main canvas and one inside a loop node of three iterations, so every replay calls the model four times (about five seconds), `usage.models` holds four entries, and the token counts and the `nodeExecTime` inside the `workflow_message` contents change between replays: sync the `ResponseModel` of the `application-workflow-*` cases after a replay, and run `pwsh scripts/Update-ApplicationWorkflowMessages.ps1` to refill the two workflow message lists in `Snapshots.Application.cs` from the fixtures. Probed on 2026-11-30: `workflow_message` only comes in streaming responses, a non-streaming call gets none whatever `flow_stream_mode` it passes, so the workflow message cases only have an `-sse` variant; a `file_list` entry that is not a url is rejected with the same `Model not exist`; `flow_stream_mode=agent_format` is still accepted although the documentation no longer lists it; `thoughts` items of a workflow application only carry `response`, the node result as a JSON string, and in `full_thoughts` mode every chunk repeats the complete list, the reasoning content of an LLM node arrives inside those JSON strings and inside the `message.content` of `message_format_plus` mode under the camelCase key `reasoningContent`, never as a member of a `thoughts` item; the `message.content` of an LLM node on the main canvas is a JSON envelope carrying deltas to concatenate, while the documentation describes it as a complete snapshot (a node inside a loop does answer one complete snapshot per iteration).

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

ASR realtime groups (qwen3-asr-*-realtime models) are replayed with `-RealtimeAsr -Model <model>`: the client events (`session-update`, optional `commit-audio`, `finish-session`) are hand-maintained and the input audio is put in `socket-<group>.input.<format>` (format taken from the session-update); the script connects to `wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=<model>`, appends the audio as base64 chunks of 3200 bytes, and writes the server events verbatim as `socket-<group>.<type>.json` (repeated events numbered `-2`, ...).

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAsr -Model qwen3-asr-flash-realtime -Case qwen-asr-realtime
```

Audio chat / live translation groups (qwen-audio-*-realtime, qwen*-livetranslate-*-realtime models) are replayed with `-RealtimeAudio -Model <model>`: same group files as `-RealtimeAsr` plus an optional `response-create` (sent after `input_audio_buffer.committed`, for the push-to-talk mode). The session ends at `session.finished` or at `response.done` (whichever arrives); because these sessions fire hundreds of delta events, the repeated delta streams (response.audio.delta, `*`.transcription delta / text, ...) are trimmed to their first and last occurrences before being written. For live translation VAD groups, put the `finish-session` alongside - the server needs it right after the audio to flush the remaining translation (otherwise the response stream times out).

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAudio -Model qwen-audio-3.0-realtime-flash -Case qwen-audio-realtime,qwen-audio-realtime-manual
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
2. 在旁边放一个最小化的 `request.header.txt` —— 脚本只读取请求行（`POST /api/v1/... HTTP/1.1`，或绝对 URL）和相对 URL 时需要的 `Host` 头。该文件会被回放结果重写。
3. 设置 `$env:DASHSCOPE_API_KEY` 后运行脚本：

   ```bash
   pwsh scripts/Update-Snapshots.ps1 -Case <name>-<nosse|sse> -RedactAuth
   # 省略 -Case 可从 git 修改过的请求体中交互式选择
   ```

4. 打开重新生成的 `response.body.txt`，把真实值（request id、token 计数、消息内容等）同步到 `Snapshots.<Api>.cs` 中对应用例的 `ResponseModel`，然后将快照注册到 TheoryData。

服务端计算的值（request id、token 计数、缓存命中、模型输出）在每次回放间都会变化：对已有用例重跑脚本后需要再次同步其 `ResponseModel`。提交时始终使用 `-RedactAuth`，确保刷新后的 `request.header.txt` 中是脱敏 token 而不是真实密钥。

有些流式响应会返回数百个携带大段 base64 的 chunk（如 OpenAI 兼容端点上的 qwen3-livetranslate-flash，音频约 1 MB）。这类用例加 `-TrimAudioDeltas`：脚本保留音频之外的全部 chunk，每段连续的音频 chunk 只保留首尾两个，并把 base64 载荷替换为 `<base64>`：

```bash
pwsh scripts/Update-Snapshots.ps1 -Case openai-compatible-livetranslate-sse -RedactAuth -TrimAudioDeltas
```

多模态用例的音频也可以用 base64 data uri 而非 URL 传入：`multimodal-generation-omni-audio-input-base64-sse` 的字节放在用例旁的 `<name>.input.mp3` 里（与 socket 组的输入文件同一约定），请求体里是 `data:audio/mpeg;base64,...`。2026-11-30 探测：qwen3.8-omni-flash 对 `audio/wav` 和 `audio/mpeg` 都接受带媒体类型的 data uri，而百炼文档里的写法不带媒体类型（`data:;base64,...`），这种写法 Microsoft.Extensions.AI 的 `DataContent` 只有在调用方传入媒体类型时才会被映射；额度校验先于端点校验，免费额度用完的模型（`qwen-audio-turbo`，已不在模型列表接口中）在多模态端点和文本生成端点上都返回 `403 Throttling.AllocationQuota`，这说明模型仍然存在（已下线的模型返回 `400 Model not exist`，如 `qwen-audio-plus`），但不能说明它由哪个端点提供服务。

联网搜索用例（`single-generation-message-search-*`、`multimodal-generation-with-websearch-*`）需要 `search_options.enable_source: true`，服务端才会在 `search_info` 里返回来源：只传 `enable_search` 会搜索（`usage.plugins.search` 有计数），但没有 `search_info`。2026-11-30 探测：流式响应默认每个 chunk 都重复完整的 `search_results`，`prepend_search_result` 为 `true` 时只有第一个 chunk 带，其余 chunk 返回空列表；思考模型在多模态端点上会先流出几百个 `content: []` 的 chunk（先输出思考内容）才出现正文，这些 chunk 同样带着搜索结果；`search_results[].title` 可能为 `null`；开启 `enable_citation` 后模型会在文本里加 `[1]` / `[ref_1]` 角标（编号即结果的 `index`，也会出现表示“无来源”的 `[无]`），而且角标经常被切在两个 chunk 之间（`…[1` | `]…`）；`tools: []`，以及没有任何工具时的 `tool_choice` / `parallel_tool_calls`，两个端点都接受。

文件用例（`upload-file-compatible`、`get-file-compatible`、`list-files-compatible`、`delete-file-compatible`、`get-file-content-compatible`、`get-file-content-compatible-not-batch-output`、`get-file-content-compatible-unknown`）和 `conversation-generation-message-with-files-sse` 访问的是账号的文件存储：上传类用例每次重放都会留下一个文件，抓包同步完成后请把它删掉（存储最多容纳 10000 个文件、100 GB）；请求行里写着的文件已被删除的用例现在会返回 404（`get-file-compatible`、`delete-file-compatible` 和 `get-file-content-compatible-not-batch-output` 就是如此，最后一个需要存在一个 `file-extract` 文件才会被拒绝），重放前请重新上传一个文件并把它的 id 换进请求行。2026-11-30 探测：兼容上传必须带 purpose（400 `'purpose' is a required property`），小文件上传后立即是 `status: processed`；列表最新的文件在前，`after` 是上一页最后一个文件的 id，`limit` 最大 2000（列表路由不认识的 purpose 返回 400 `The request parameters is in a wrong format`）；内容接口只提供 `batch_output` 文件，其他 purpose 一律 400 `file purpose must be batch_output`，这类文件要从原生详情（`GET /api/v1/files/{file_id}`，仅北京地域开放）的 `url` 下载，那是服务端以 `http://` 写出的 OSS 签名链接，换成 `https://` 同样可用（GET 和 Range 可用，HEAD 返回 403 `SignatureDoesNotMatch`）；不存在的 id 在兼容路由上返回 404 `No such File object`，在原生路由上返回 400 `InvalidParameter` `File not found`；两套接口共用同一个存储（兼容接口的列表和删除也能看到原生上传的文件，它们的 id 是 UUID，没有 `purpose`），但只有兼容上传得到的 id（`file-fe-…`）能作为聊天消息里的 `fileid://`（原生 id 返回 400 `Invalid file [id:…]`）；上传路由限流 3 QPS，查询、列表和删除路由共用 10 QPS（连发会返回 429 `Too many requests in route`）。

`fileid://` 只在文本生成端点的 system 消息里被读取，且只有 qwen-long 和 qwen-doc-turbo 支持（`conversation-generation-message-with-files-sse`，多个 id 可以用逗号连接）。2026-11-30 探测：放在 user 消息里时模型只会把 id 当成文本，并回答无法访问文件（状态码 200）；多模态端点和 qwen-plus 会接受请求但忽略文件；文本生成端点要求 content 是字符串（数组形式返回 `400 Input error. Input should be a valid string: input.messages.0.content`）。`IChatClient` 据此映射 `HostedFileContent`，并拒绝两个端点都无法承载的内容（见 README 的「托管文件」）；`AsHostedFileClient()` 封装的是 SDK 的文件路由。两者都由 `Cnblogs.DashScope.AI.UnitTests` 里基于上述抓包的映射测试覆盖。

PDF 是唯一能被多模态端点内联读取的文档（`multimodal-generation-pdf-url-sse`、`multimodal-generation-pdf-base64-sse`；后者的字节放在用例旁的 `<name>.input.pdf` 里，以 data URI 发送）。每次重放都按解析页数计费：URL 用例用的是公开的示例 PDF，共 10 页（约 0.2 元和 38k 输入 Token）；base64 用例是只有一页的文档。2026-12-01 探测：PDF 放在 **user** 消息里，写成 `{"file_url": ...}` 或 `{"file_data": "data:application/pdf;base64,..."}` 并带 `filename`（文档要求带文件名，服务端不带也接受；data URI 里写什么媒体类型也都不影响），qwen4-max、qwen3.8-max、qwen3.8-flash、kimi-k3.1-pro 都能读取（qwen3.8-27b 和 qwen3.8-max-0902 在文档的支持列表里，未探测）；放在 system 消息里会被拒绝：`400 An incorrect modal `file` was entered ... in the wrong position`；非 PDF 的 URL 返回 `400 Input file must be a valid PDF`；`fileid://` 返回 `400 file_url must be a valid HTTP or HTTPS URL`；临时上传得到的 `oss://` 链接只有带上 `X-DashScope-OssResourceResolve: enable` 时才会被解析，SDK 会在内容里出现这种链接时发送该请求头；已存储文件的签名下载链接（`GetFileAsync`）同样可以作为 URL 传入；解析页数在 `usage.plugins.pdf_page_parser`（`count`、`strategy: normal`）里返回。这个功能的页面在服务端的用户指南里，不在 `docs/bailian/` 快照中（刷新脚本只拉 API 参考那棵树）；把 PDF 塞进 `image` 会被拒绝（`The image format is illegal and cannot be opened`），最初就是这样误判成不支持的。

`IDashScopeClient.DownloadFileAsync` 对批量任务的输出走内容接口，对其他文件走其详情里的下载链接；`DownloadFileSerializationTests` 用上面的拒绝抓包、`get-file` 抓包和一个模拟的下载链接覆盖这三次请求（抓包里的链接提交时早已过期；无论服务端写成什么 scheme，链接都以 `https` 请求，GET 和 Range 可用，HEAD 不可用）。无论以哪种方式创建客户端，与百炼通信的 HttpClient 都把 API Key 放在默认请求头里，而默认请求头无法针对单个请求去掉：下载链接和临时上传都属于文件存储（`dashscope-file-mgr.oss-cn-beijing.aliyuncs.com`），它靠签名链接或授权字段校验请求，所以它们走 `DashScopeClientCore` 的第三个参数，一个单独的、不带 Key 的客户端。`DashScopeClient` 的所有实例共用一个，DI 下是命名客户端 `Cnblogs.DashScope.FileStorage`。`UploadTemporaryFileAsync` 以前用主客户端把表单提交到该主机，会带上 Key；`Upload_SubmitFileForm_SendsNoApiKeyAsync` 防止这个问题回来。

部分 API（qwen-audio-tts 语音合成/音频生成、音色定制）只在 workspace 子域名（`{WorkspaceId}.{region}.maas.aliyuncs.com`）上提供服务。这类用例的请求行使用 `{WorkspaceId}` 占位符书写，与百炼文档保持一致：

```
POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/services/audio/tts/SpeechSynthesizer
```

脚本从 `-WorkspaceId` 或 `$env:DASHSCOPE_WORKSPACE_ID` 解析占位符（业务空间须与 API Key 同地域），并在重新生成 `request.header.txt` 时写回占位符，确保提交的夹具中不包含真实的 workspace 子域名。

没有 `.request.body.json` 的用例不论是什么方法都不带请求体重放：GET 用例（如 `get-task-*` 任务查询）和不带 body 的 `POST`/`DELETE` 用例（如 `cancel-fine-tune-unknown-nosse`、`delete-fine-tune-unknown-nosse`）。脚本会按记录的 URL 原样重放。任务查询只在任务保留期（24 小时）内有效，且每次轮询都会返回新的 request id，因此重放任务查询用例后同样需要同步其 `ResponseModel` 的 `RequestId`。

调优用例分成两组。读取和拒绝类用例只要它们访问的东西还在，重放就不产生费用：`list-fine-tunes-*`（两个 facechain 任务 `ft-202611211737-8a9a`、`ft-202611211731-c724`，文本任务 `ft-202611291620-0c17`、`ft-202611291620-3f11`、`ft-202611291700-cac5`、`ft-202611291803-8ffb` 和图像任务 `ft-202611291639-892f`）、`get-fine-tune-*` 查询和 `get-fine-tune-logs*`（同样的任务）、`*-unknown*` 用例（不存在的任务）以及 `create-fine-tune-unknown-dataset-nosse`（不存在的数据集文件，服务端会在训练开始前拒绝创建任务）。任务经历过的各个状态是按时刻抓的：同一个任务的请求行共用它的 id，所以重放 `get-fine-tune-text-running-nosse` 之类得到的是任务的终态，而不是夹具里的运行态。这些用例只在要抓新状态时才重放，并随即同步 `ResponseModel`。

创建类用例每次重放都会训练一个模型，并按 Token 计费：`create-fine-tune-nosse`（facechain 人物写真模型，按次计费），`create-fine-tune-text-sft-nosse`、`create-fine-tune-text-lora-nosse`、`create-fine-tune-text-cancel-nosse` 和 `create-fine-tune-text-flash-nosse`（100 条样本的数据集，每个约 0.1 元，文件须在账号的文件存储里：`e19f1c02-7571-412e-8da6-91bdf672af67`；`create-fine-tune-text-flash-invalid-batch-size-nosse` 会被拒绝，不产生费用），以及 `create-fine-tune-image-nosse`（24 张图的样例，约 4 元，两个 zip 须在文件存储里：`7ed05ae9-fd84-40bb-9e8f-a62bf8a5d09e`、`7a0e86ae-a534-48a3-b7e0-4235d52ca54e`）。重放创建用例会在账号里留下一个新任务和一个新模型：取消用例的任务在重放后要立刻取消，其余任务在抓包同步完成后也请删掉。

`fine-tunes` 相关路由有限流：一秒内连发 7 个请求，第 7 个被返回 429 `Throttling.RateQuota`（已留存为 `create-fine-tune-rate-limited-nosse`），约两分钟后同一请求正常通过。这些路由的用例请分批、每批几个并稍作间隔地回放，返回 429 的用例单独重跑。

模型管理用例（`list-model-limits-*`、`update-model-limits-*`、`list-model-permissions-*`、`update-model-permissions-*`）的业务空间由 API Key 决定：workspace 域名和 `X-DashScope-WorkSpace` 请求头都不会切换业务空间，`{WorkspaceId}` 请求行对这些接口不起作用。API Key 所属默认业务空间不能更新限流，模型授权的查询和更新则完全不被接受，其余用例都要用子业务空间里创建的 Key（`-ApiKey`）抓取。

模型导入用例需要一个百炼服务关联角色可以读取的 OSS Bucket：给它打上 `bailian-datahub-access=read` 标签（控制台的导入页有一键授权的入口），并把一个 LoRA 适配器（rank 为 8、16、32 或 64，张量键保持 PEFT 保存时的形式，带 `base_model.model.` 前缀）的 `adapter_model.safetensors`、`adapter_config.json` 和 `config.json` 放进一个子目录。抓包用的是 `qwen3-8b` 的一个无操作适配器（rank 16，`lora_B` 全零），放在 Bucket 的 `models/qwen3-8b-lora/`，以及一个没有权重的目录 `models/qwen3-8b-missing/`。`create-model-import-nosse` 每次重放都会创建一个任务：免费，但导入约需七分钟，并会在账号里留下一个导入的模型，抓包同步完成后请把它删掉。其余创建用例在创建任务前就被拒绝。抓包里的任务在抓完后都已删除，Bucket 也已清空，所以现在各 `get-model-import-job-*` 查询返回 404，各 `list-model-import-jobs-*` 用例返回空页。各个状态是按时刻抓的：要重新抓取，先用适配器创建一个任务，再用没有权重的目录创建一个，把请求行里的任务 id 换成新的，并在创建后任务还在运行时立刻抓 `get-model-import-job-running-nosse` 和 `delete-model-import-job-running-nosse`（服务端拒绝删除未结束的任务）；`get-model-import-job-invalid-lora-nosse` 需要一个张量键不带 `base_model.model.` 前缀的适配器。

每个接口的用例是一条有序流程，按下面的顺序回放：

```bash
# 模型限流：只设用量限制的拒绝需要模型没有请求限制，with-workspace-limit 查询需要先完成覆盖
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case update-model-limits-usage-limit-only-nosse,update-model-limits-nosse,list-model-limits-with-workspace-limit-nosse,update-model-limits-delete-nosse

# 模型授权：前两个查询是在一键授权打开时抓的，CLOSE 关闭它，逐模型的修改从此才生效，OPEN 重新打开
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case list-model-permissions-nosse,list-model-permissions-by-name-nosse,update-model-permissions-close-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case update-model-permissions-nosse,list-model-permissions-authorized-nosse,update-model-permissions-fine-tune-nosse,list-model-permissions-fine-tune-nosse,update-model-permissions-revoke-fine-tune-nosse,update-model-permissions-revoke-nosse,list-model-permissions-not-authorized-nosse,update-model-permissions-unknown-model-nosse
pwsh scripts/Update-Snapshots.ps1 -ApiKey <子业务空间的 Key> -RedactAuth -Case update-model-permissions-open-nosse
```

部署用例按重放的花费分成几类。目录（`list-deployable-models*`，目录会随时间变化）、查询和 `*-unknown*` 拒绝不产生费用；依赖未开通商品或未运行预留的拒绝（`create-deployment-mu-not-activated-nosse`、`update-throughput-overflow-strategy-pending-nosse`）同样免费。LoRA 部署用例需要一个一直处于待处理状态的 LoRA 部署：`create-deployment-lora-nosse` 会创建一个（免费，待处理的部署不计费），它的查询、各修改路由的拒绝和 `delete-deployment-lora-nosse` 是在一个待处理了三小时的部署上抓的；请按这个顺序回放，部署删除后这些查询和拒绝都会返回 404。部署的各个状态是按时刻抓的，重放查询得到的是当前状态。`create-deployment-mu-not-activated-nosse` 抓于开通模型单元商品之前，`create-deployment-mu-template-id-nosse` 抓于开通之后：只要请求带着 `template_id`，创建就会被以一条关于模型的消息拒绝，请改传 `deploy_spec`。`create-deployment-mu-nosse` 每次重放都会创建一个计费的部署（MU5 每小时 21 元），请删除它创建的部署。模型单元的生命周期用例（`get-deployment-mu-*`、`list-deployments-mu-nosse`、`update-deployment-*-mu-nosse`、`scale-deployment-mu-*`、`stop-deployment-mu-nosse`、`start-deployment-mu-nosse`、`delete-deployment-mu-nosse`）是在一个控制台创建的部署上抓的（MU5 × 1，每小时 21 元），该部署事后已删除；它们的请求行里写死了它的模型代码，所以现在读取类用例会返回 404。要重新抓取，请创建一个模型单元部署（API 拒绝时用控制台），把它的模型代码替换到请求行里，然后按这个顺序回放：查询、更新限流、扩缩容（是否被接受取决于地域库存）、停止、已停止查询、启动、重新运行查询、删除。脚本在回放会创建、启动或扩缩容模型单元部署的用例前会先询问；请把创建的部署停止并删除。

吞吐预留用例需要预留 `qwen3.7-flash-2026-07-15-4e04bf3c9867` 及其容量实例 `sfm_deployment_public_cn4e04bf3c9867`，两者都写死在请求行里；账号里已经没有它们了，所以现在重放读取类用例得到的是 404。查询和拒绝可以免费重放，写操作不行：`create-throughput-reservation-nosse` 会购买最小容量的后付费预留（约每小时 13.4 元，从创建起计费），实例写操作会改动购买。请在一个会话里回放并释放实例，最后停止并删除预留：已停止预留的第一次删除可能不会完成（代码又带着零容量运行），这时先停止代码再删除一次。

部署路由的写操作受账号配额限制（`429 QuotaLimit`，`Deployments quota limit`）：连续购买容量的请求被这样拒绝，一分钟后的重试也是。相关抓包保留为 `*-rate-limited-nosse`。

模型授权的更新接口有限流（连续更新遇到过一次 429 `Throttling.RateQuota`，20 秒后重试成功），三组之间隔几秒再跑，返回 429 的用例单独重跑。最后一组跑完之前，子业务空间处于没有任何推理授权的状态，请把流程跑完。

Checkpoint 用例（`list-fine-tune-checkpoints*`、`get-fine-tune-*-checkpoints*`、`export-fine-tune-checkpoint*`、各 `*validation-results*` 和 `*validation-details*` 用例）重放不产生费用，只有一个例外：每次重放 `export-fine-tune-checkpoint-nosse` 都会再次发布该 checkpoint。它请求行里的模型名自抓包以来已被占用，所以重放会被拒绝（200 `Conflict`），夹具里那次被接受的导出无法用同一个名字复现。文本任务的 checkpoint 用例需要账号文件存储里的数据集文件（见调优用例），验证类用例需要两个图像样例 zip；请求行里写死了任务 `ft-202611211737-8a9a`、`ft-202611291620-0c17`、`ft-202611291620-3f11`、`ft-202611291639-892f` 和 `ft-202611291803-8ffb`，账号里需要保有它们。checkpoint 的各个状态（待处理、处理中、成功）是按时刻抓的：重放查询得到的是 checkpoint 当前的状态，而不是夹具里的状态。

`update-model-limits-default-workspace-nosse`、`list-model-permissions-default-workspace-nosse` 和其余 `list-model-limits-*` 查询用普通的 `$env:DASHSCOPE_API_KEY` 回放：拒绝用例正是因为默认业务空间被拒绝，查询用例则是因为默认业务空间的限流可以读取。

模型压缩用例需要 workspace 请求头：除两个 `*-no-workspace*` 用例外，每个请求行都指向 `{WorkspaceId}` 域名并带有 `X-DashScope-WorkSpace: {WorkspaceId}`，脚本从 `$env:DASHSCOPE_WORKSPACE_ID`（或 `-WorkspaceId`）解析这两处占位符。带上请求头时压缩路由才返回业务空间里的自定义模型，不带时一个都不返回，并且把每次创建都拒绝为「未就绪」，两个不带头的用例保留的就是这种回应。查询、日志、`*-unknown*` 拒绝、`create-model-compression-job-base-model-nosse` 和 `delete-model-compression-job-running-nosse` 不产生费用也不改变任何东西。`create-model-compression-job-nosse` 每次重放都会创建一个压缩任务（限时免费期间不收费）：抓包同步完成后请取消并删除它创建的任务，压缩出的模型会留在账号里。任务的各个状态（运行中、取消中、已取消、已成功）和日志是按时刻抓的，对应的任务事后已删除，所以现在重放 `get-model-compression-job-*` 和 `get-model-compression-job-logs-*` 会返回 404；要抓新状态请对新任务重放并随即同步 `ResponseModel`。压缩路由和调优路由一样有限流（连发 6 个请求，第 6 个被限流，已留存为 `delete-model-compression-job-rate-limited-nosse`），请分批回放。

应用调用用例（`application-*`）调用账号里的两个智能体应用和一个工作流应用，每次重放都会消耗模型调用的 Token。智能体应用 `010aa085cc9943268731861c9511bb0c` 配置的模型已下线，不传 `model_id` 的调用会被以 `Model not exist` 拒绝：2025 年在它上面抓的、不带 `model_id` 的用例（`application-single-generation-text-sse`、`application-single-generation-text-with-thought-nosse`、`application-conversation-generation-session-id-nosse`）无法按原样重放，新用例请传 `model_id`（`qwen-turbo` 在该账号上被限流，返回 `Throttling.RateQuota`，`qwen-plus` 可用）。智能体应用 `5ccc140108fd4b2ea5e6101fbada7583` 仍能按原样重放，其中 `application-single-generation-text-with-memory-nosse` 会写入它指定的长期记忆。自 2026-11 起，工作流应用 `debbb624ccfd4ebdac605edc27f94f7a` 在主画布上有一个大模型节点，循环节点（迭代 3 次）的子画布里还有一个，所以每次重放调用模型 4 次（约 5 秒），`usage.models` 有 4 项，Token 计数和 `workflow_message` 内容里的 `nodeExecTime` 在每次重放间都会变化：重放后请同步 `application-workflow-*` 用例的 `ResponseModel`，并运行 `pwsh scripts/Update-ApplicationWorkflowMessages.ps1` 从夹具回填 `Snapshots.Application.cs` 里的两个 workflow message 列表。2026-11-30 的探测结论：`workflow_message` 只在流式响应中返回，非流式调用无论 `flow_stream_mode` 传什么都没有，所以 workflow message 用例只有 `-sse` 变体；`file_list` 里不是 URL 的条目同样被以 `Model not exist` 拒绝；`flow_stream_mode=agent_format` 虽已不在文档中，服务端仍然接受；工作流应用的 `thoughts` 项只有 `response`（节点结果的 JSON 字符串），`full_thoughts` 模式下每个 chunk 都重复完整列表，大模型节点的思考内容出现在这些 JSON 字符串里，以及 `message_format_plus` 模式的 `message.content` 里，键名是 camelCase 的 `reasoningContent`，从未作为 `thoughts` 项的成员出现；主画布上大模型节点的 `message.content` 是携带增量、需要拼接的 JSON 包装，而文档把它描述为完整快照（循环节点内的节点确实每次迭代返回一份完整快照）。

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

ASR realtime 组（qwen3-asr-*-realtime 模型）用 `-RealtimeAsr -Model <model>` 回放：客户端事件（`session-update`、可选的 `commit-audio`、`finish-session`）手工维护，输入音频放在 `socket-<group>.input.<format>`（format 取自 session-update）；脚本连接 `wss://dashscope.aliyuncs.com/api-ws/v1/realtime?model=<model>`，把音频按 3200 字节分块 base64 发送，服务端事件按原始报文写入 `socket-<group>.<type>.json`（重复事件编号 `-2`……）。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAsr -Model qwen3-asr-flash-realtime -Case qwen-asr-realtime
```

语音对话 / 实时翻译组（qwen-audio-*-realtime、qwen*-livetranslate-*-realtime 模型）用 `-RealtimeAudio -Model <model>` 回放：组文件与 `-RealtimeAsr` 相同，另加可选的 `response-create`（在 `input_audio_buffer.committed` 之后发送，用于 push-to-talk 模式）。会话在 `session.finished` 或 `response.done`（先到者）处结束；由于这类会话会产生数百个 delta 事件，重复的 delta 流（response.audio.delta、`*`.transcription 的 delta / text……）写入前会修剪为首尾两个。实时翻译 VAD 组请把 `finish-session` 一并放好 —— 服务端需要在音频发完之后立刻收到它来冲刷剩余翻译（否则响应流会超时）。

```bash
pwsh scripts/Update-Snapshots.ps1 -RealtimeAudio -Model qwen-audio-3.0-realtime-flash -Case qwen-audio-realtime,qwen-audio-realtime-manual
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

# Syncing upstream Bailian API docs

The Markdown source of the Bailian (Model Studio) API docs is tracked under `docs/bailian/` so upstream API changes can be reviewed with plain `git diff`. Requires PowerShell 7+ (`pwsh`) and `curl.exe`.

- `scripts/Update-BailianDocs.ps1` downloads the site index (`llms.txt`), pulls the pages of the API reference tree into `docs/bailian/`, and regenerates `docs/bailian/index.md`. Changes in `index.md` mean pages were added, removed, or renamed upstream.
- Unchanged files are never rewritten, so whatever shows up in `git status` after a run is a real upstream edit.
- Language-SDK pages (Java/Python/Android/...) are excluded by default; add `-IncludeSdkPages` to include them, and `-Prune` to delete local files that disappeared from the index.

```bash
pwsh scripts/Update-BailianDocs.ps1                    # or: -Prune
git diff --stat docs/bailian                           # which pages changed upstream
git diff docs/bailian/qwen-api-via-dashscope.md        # e.g. text generation API parameters
```

When a diff reveals an API/parameter the SDK is missing or that got deprecated, file an issue with the "API 缺失" (`[API Sync]`) template and link the doc page, then commit the refreshed `docs/bailian/` snapshot alongside (or before) the SDK changes that react to it.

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

# 同步百炼官方文档

百炼 API 文档的 Markdown 原文存放在 `docs/bailian/`，用于通过 `git diff` 跟踪官方 API 的变更。需要 PowerShell 7+（`pwsh`）和 `curl.exe`。

- `scripts/Update-BailianDocs.ps1` 会下载全站索引（`llms.txt`），将「API 参考」树的页面拉取到 `docs/bailian/`，并重新生成 `docs/bailian/index.md`；`index.md` 出现变化即表示官方新增、下线或改名了页面。
- 内容未变化的文件不会被重写，运行后 `git status` 里出现的都是官方真实改动。
- 默认排除各语言 SDK 文档（Java/Python/Android/...），可用 `-IncludeSdkPages` 包含；官方下线页面后可用 `-Prune` 清理本地残留文件。

```bash
pwsh scripts/Update-BailianDocs.ps1                    # 或加 -Prune
git diff --stat docs/bailian                           # 官方改动了哪些页面
git diff docs/bailian/qwen-api-via-dashscope.md        # 例如文本生成 API 的参数变更
```

如果 diff 中发现 SDK 缺失的 API/参数或已废弃项，请使用「API 缺失」（`[API Sync]`）模板提 Issue 并附上文档链接；随后把刷新后的 `docs/bailian/` 快照与响应这些变更的 SDK 代码一起提交（或先提交快照）。
