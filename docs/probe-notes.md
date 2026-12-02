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

`IDashScopeClient.DownloadFileAsync` 对批量任务的输出走内容接口，对其他文件走其详情里的下载链接；`DownloadFileSerializationTests` 用上面的拒绝抓包、`get-file` 抓包和一个模拟的下载链接覆盖这三次请求（抓包里的链接提交时早已过期；无论服务端写成什么 scheme，链接都以 `https` 请求，GET 和 Range 可用，HEAD 不可用）。无论以哪种方式创建客户端，与百炼通信的 HttpClient 都把 API Key 放在默认请求头里，而默认请求头无法针对单个请求去掉：下载链接和临时上传都属于文件存储（`dashscope-file-mgr.oss-cn-beijing.aliyuncs.com`），它靠签名链接或授权字段校验请求，所以它们走 `DashScopeClientCore` 的第三个参数，一个单独的、不带 Key 的客户端。`DashScopeClient` 的所有实例共用一个，DI 下是命名客户端 `Cnblogs.DashScope.FileStorage`。`UploadTemporaryFileAsync` 以前用主客户端把表单提交到该主机，会带上 Key；`Upload_SubmitFileForm_SendsNoApiKeyAsync` 防止这个问题回来。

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
