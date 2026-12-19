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

### 思维链摘要与加密

用例：`multimodal-generation-thinking-display-sse`（第一轮，流式）、`multimodal-generation-thinking-display-multi-turn-nosse`（第二轮，密文回传）。

2026-12-06 探测，qwen4-max，多模态端点（它只在这里服务）。`thinking_display` 的合法值是 `summarized` 和 `full`，文档只写了前者（默认返回完整明文），其他值返回 `400 InvalidParameter: Input should be 'summarized' or 'full': parameters.thinking_display`。非流式响应的 `message` 上同时有 `reasoning_content`（摘要）、`encrypted_content`（密文）和 `content`。流式的顺序是：摘要以 `reasoning_content` 增量流出（`content: []`）→ 密文独立一帧，`content` 是空数组、`reasoning_content` 是空串、`encrypted_content` 一次给齐 → 正文增量 → 结束帧。密文帧的 `finish_reason` 同样是字符串 `"null"`，流里没有 `content: null` 的帧。多轮对话把密文放回历史 assistant 消息的 `encrypted_content` 即可：摘要加密文、只带密文都返回 200 并恢复思考（`input_tokens` 158；不带任何思考内容是 104，只带摘要是 134），摘要可以省略。密文被篡改（改一个字符）时服务端不报错，静默丢弃它（200，`input_tokens` 回到 104），所以多轮用例带着过期的密文重放也不会失败。qwen4-max 不传 `preserve_thinking` 时密文同样生效（用例的请求体里没有它，文档写它对该模型默认开启）。

### 图片 `detail`、`frequency_penalty` 与思考参数的互斥

用例：`multimodal-generation-image-detail-sse`、`multimodal-generation-frequency-penalty-sse`。

2026-12-06 探测，qwen4-max，多模态端点。这三处的约束都由服务端校验，SDK 不做校验：

- `detail` 只接受 `high` / `low` / `auto`，其他值返回 `400 InvalidParameter: Input should be 'high', 'low' or 'auto'`。它确实生效：2048×1365 的图片不传时是 2754 个 image token，`low` 是 2503。qwen3.7-plus 传 `detail: low` 不报错，image token 与不传时一样是 2503，看不出是被忽略，还是它的默认上限（2621440 像素）恰好与 `low` 相同。
- `frequency_penalty` 的范围是 `[-2.0, 2.0]`（文档没写范围），`5.0` 返回 `400 InvalidParameter: Frequency_penalty should be in [-2.0, 2.0]`。
- `thinking_budget` 与 `reasoning_effort` 同时设置返回 `400 InvalidParameter: 'reasoning_effort' and 'thinking_budget' cannot be set simultaneously`，与文档一致。

### 显式缓存的有效期

用例：`multimodal-generation-cache-control-ttl-sse`。

2026-12-06 探测，多模态端点，kimi-k3.1-pro 与 qwen4-max：`cache_control.ttl` 只接受 `5m` / `1h`（`2h` 返回 `400 InvalidParameter: Input should be '5m' or '1h'`）。文档写只有 kimi-k3.1-pro、kimi-k3 支持设置有效期，qwen4-max 同样接受 `1h` 并把它记作 1 小时的创建；缓存是否真的保留一小时没有验证。两个模型的响应都在 `usage.prompt_tokens_details` 里带着两个文档没有的字段（DashScope 协议的响应参数里只有 `cache_creation.ephemeral_5m_input_tokens`、`cache_creation_input_tokens` 和 `cache_type`）：创建时 `cache_write_tokens` 与 `cache_creation_input_tokens` 相等，`cache_creation.ephemeral_1h_input_tokens` 是按 1 小时创建的 Token 数（`ephemeral_5m_input_tokens` 为 0）；命中时三者都是 0，`cached_tokens` 是命中数。`cache_write_tokens` 是 #476 里 OpenAI 兼容端点的字段名，这里是 DashScope 协议上的同名字段。qwen-plus 在文本生成端点上的旧抓包（`single-generation-message-with-cache-control-nosse`）里没有这两个字段，kimi-k3.1-pro 即使 `ttl` 是 `5m` 或不传也返回它们（值为 0），所以它们随模型而定。同一前缀在有效期内重复请求会命中（`5m` 和不传 `ttl` 的两次探测都命中了 `1h` 那次创建的缓存），用例的缓存有效期是一小时：一小时内重放时创建相关的值变成 0、`cached_tokens` 变成命中数。

### 历史里的思考内容与 `thinking_display` 的模型范围

用例：`single-generation-message-preserve-thinking-sse`（qwen3.7-max，历史的 assistant 消息带 `reasoning_content`，显式开启 `preserve_thinking`）；密文的回传见上文「思维链摘要与加密」。

2026-12-06 至 12-07 探测，共享域名 + 默认业务空间的 Key。历史的 assistant 消息带一段藏了暗号的 `reasoning_content`，追问暗号，看状态码、`input_tokens` 和回答。`IChatClient` 据此回传 `TextReasoningContent`、只给 `qwen4-max` 发送 `ReasoningOutput.Summary`。

- **没有模型拒绝历史里的 `reasoning_content`**，思考开着、关着都一样，全部 200：qwen3.8-flash、qwen4-max、qwen3.7-plus、kimi-k3.1-pro（多模态端点），qwen3.7-max、deepseek-v4-pro、glm-5.3、qwen-plus、qwen-long、qwen-doc-turbo（文本生成端点）。不读它的模型直接忽略。两个 400 与它无关：glm-5.3 不能关思考（`The value of the enable_thinking parameter is restricted to True`），qwen-mt-plus 只接受一条消息。
- **是否注入看 `input_tokens`**。让模型说出暗号不可靠（qwen3.7 系列和 kimi 会说，qwen3.8-flash、qwen4-max 看到了也回答「不知道」），同一段历史带与不带 `reasoning_content` 的输入 Token 差才是证据：

  | 模型 | 不带 | 默认 | 显式开关 |
  |---|---|---|---|
  | qwen3.8-flash | 106 | 130 | `preserve_thinking: false` → 102 |
  | qwen4-max | 65 | 88 | `preserve_thinking: false` → 65 |
  | kimi-k3.1-pro | 150 | 169 | `preserve_thinking: true` → 169 |
  | qwen3.7-plus、qwen3.7-max | 51 | 51 | `preserve_thinking: true` → 79 |
  | glm-5.3 | 49 | 73 | `clear_thinking: false` → 73 |
  | deepseek-v4-pro | 40 | 40 | `preserve_thinking: true` → 40 |
  | qwen-plus（思考开、关都试了） | 51 | 51 | `preserve_thinking: true` → 51 |

  qwen-long、qwen-doc-turbo 只探测了接受与否（200，`input_tokens` 33），没有量注入。
- **与文档的出入**：kimi-k3.1-pro 文档写 `preserve_thinking` 默认关闭，实测默认就已计入输入；glm-5.3 文档写默认忽略历史里的思考内容（`clear_thinking` 默认 `true`），实测默认就把它计入输入 Token（模型是否读它从外部判断不了）。
- **工具调用的轮次**：assistant 消息同时带 `tool_calls` 和 `reasoning_content`，全部 200，回答正常。qwen3.8-flash 426 → 453；qwen3.7-max 显式开启时 375 → 453，**不显式开启也注入**（385 → 489），与纯对话里默认不注入不一样。
- **`thinking_display` 不是在所有模型上都被忽略**。`summarized` 和 `full` 在 qwen3.8-flash、qwen3.7-plus、qwen3.7-max、qwen-plus、qwen-long、qwen-doc-turbo、deepseek-v4-pro、glm-5.3 上都被接受，只有 qwen4-max 生效并返回 `encrypted_content`；kimi-k3.1-pro 对 `summarized` 返回 `400 InvalidParameter: 'thinking_display=summarized' is not supported by this model`（`full` 接受）。qwen4-max 关闭思考时 `summarized` 被忽略（200，没有思考内容）。所以 `ReasoningOutput.Summary` 只发给白名单里的模型（`ThinkingSummaryModelPrefixes`，目前是 `qwen4-max` 前缀），raw 参数里的 `ThinkingDisplay` 则照发给任何模型。

### `reasoning_effort` 的档位因模型而异

用例：`single-generation-message-reasoning-effort-nosse`（deepseek-v4-pro，`xhigh`）。

2026-12-07 探测，共享域名 + 默认业务空间的 Key。Microsoft.Extensions.AI 的 `ReasoningEffort` 只有 `Low` / `Medium` / `High` / `ExtraHigh`，各模型认识的值却不一样，`IChatClient` 据此按模型映射（`DashScopeChatClient.ModelReasoningEfforts`）：`ExtraHigh` 取模型的最高档（有 `max` 的发 `max`，其余发 `xhigh`），没有 `medium` 的模型（glm-5.3）的 `Medium` 发 `high`，其余照名字发。此前的映射对所有模型都发 `xhigh`：glm-5.3 上 `Medium`、`ExtraHigh` 都会 400，deepseek-v4-pro-0813 / deepseek-v4-flash-0731 上 `ExtraHigh` 被服务端降成 `high`。

**怎么判断档位是否生效**（回答本身看不出区别）：

- 先发一个非法值（`ultra`）：400 说明模型校验这个参数；200 说明不校验（可能忽略，也可能把不认识的值当默认）。
- **`input_tokens` 是档位的指纹**。服务端按档位给模型换系统提示词，同一个问题在各档位下的输入 Token 数是定值，与思考多长无关，一次请求就能看出落到了哪一档。qwen3.8 系列、qwen4-max、deepseek-v4-pro 系列、kimi-k3 系列有指纹，glm、MiniMax、deepseek-v4.1-flash 没有。
- 没有指纹的模型比较 `reasoning_tokens`，题目得是**没有唯一答案的开放式问题**（方案、分析类）。有唯一答案的题不行：23 个提示数的数独上，glm-5.3 `low` 想了 29232 个 Token、默认档 18723 个，deepseek-v4.1-flash 各档位都在 13K–24K 之间，看不出差别甚至倒挂。
- qwen3.8 系列和 qwen4-max 的档位就是 `thinking_budget`，可以直接量出来：数独题上 qwen3.8-flash `low` 的 `reasoning_tokens` 正好 4096、`medium` 正好 16384，qwen4-max `low` 正好 4096（`finish_reason` 都是 `stop`），与文档的换算一致。

| 模型 | 端点 | 校验 | 认识的值 | `input_tokens` 指纹（不传 → 各值） |
|---|---|---|---|---|
| qwen4-max | 多模态 | ✓ | minimal、low、medium、high、xhigh、max、none | 33 → low / medium / high 33，xhigh / max 34 |
| qwen3.8-max / flash / 27b、qwen3.8-omni-flash | 多模态 | ✓ | 同上 | 72 → low / minimal 60，medium 34，high / xhigh / max 72（omni：63 → 51 / 21 / 63） |
| kimi-k3.1-pro、kimi-k3 | 多模态 | ✗ | low、medium、high、max，不认识的值按默认处理 | 96 → low / medium / high 97，xhigh / max / none / ultra 96 |
| deepseek-v4-pro | 文本生成 | ✓ | low、medium、high、xhigh、max | 15 → low / medium / high 15，xhigh / max 94 |
| deepseek-v4-pro-0813、deepseek-v4-flash-0731 | 文本生成 | ✓ | minimal、low、medium、high、xhigh、max、none | 94 → minimal / low 15，medium / high / xhigh 94，max 107 |
| glm-5.3 | 文本生成 | ✓ | low、high、max | 无（都是 25） |
| glm-5.2 | 文本生成 | ✓ | minimal、low、medium、high、xhigh、max、none | 无（25；minimal、none 关闭思考 → 19） |
| MiniMax-M2.5 | 文本生成 | ✓ | low、medium、high、xhigh、max | 无（都是 49） |
| deepseek-v4.1-flash | 多模态 | ✗ | 文档：low、high、max，ultra 也映射为 max | 无（都是 41） |
| ZHIPU/GLM-5.3、ZHIPU/GLM-5.3-Flash、ZHIPU/GLM-5.3-FlashX | 文本生成 | ✗ | 未知（文档：low、high、max） | 响应不带 usage |
| qwen3.7-max（含 2026-06-08 快照）、qwen3.7-plus、qwen3.7-flash、qwen3.6-plus、qwen3.6-flash、qwen3.5-plus、qwen3.5-flash、qwen-plus、qwen-long、glm-5.1、kimi-k2.7-code、kimi-k2.6 | — | ✗ | 忽略（`ultra` 也返回 200，各值的 `reasoning_tokens` 与不传时一样，`none` 也关不掉默认开启的思考） | — |

「校验」指对 `ultra` 是否返回 `400 InvalidParameter: Invalid value for parameter reasoning_effort.`。改完映射后又通过 `DashScopeChatClient` 把 `Low` / `Medium` / `High` / `ExtraHigh` 各发了一遍，全部 200，指纹与上表一致（deepseek-v4-pro-0813 的 `ExtraHigh` 落在 107 而不是 94）。

指纹只说明落到了哪一组，组内的差别和没有指纹的模型要看思考长度：琐碎问题「1+1 等于几」各跑 5 次的 `reasoning_tokens`（均值 [最小..最大]），题目简单，只能看出大体的梯度：

| 模型 | 不传 | low | medium | high | max | 备注 |
|---|---|---|---|---|---|---|
| glm-5.3 | 52 [40..57] | 0 [0..1] | — | 1 [0..3] | 66 [52..88] | 开放式问题（团建方案）上跑过一次：low / high / 不传 = 0 / 790 / 9878 |
| glm-5.2 | 143 [119..155] | 117 [63..155] | 109 [97..135] | 116 [103..138] | 139 [125..146] | xhigh 135 [118..154]，与 max 一组 |
| kimi-k3.1-pro | 40 [29..55] | 22 [9..35] | 34 [25..43] | 34 [15..52] | 43 [28..65] | xhigh 36 [27..49] |
| qwen3.8-flash（3 次） | 37 [28..42] | 14 [13..15] | 29 [19..49] | 43 [30..62] | 31 [25..42] | xhigh 40 [23..59] |
| qwen4-max（3 次） | 10 [7..11] | 17 [5..24] | 13 [8..20] | 15 [11..20] | 30 [20..42] | xhigh 42 [40..46]，题目太简单，只是大体趋势 |
| MiniMax-M2.5 | 79 [61..125] | 91 [55..132] | 87 [59..116] | 89 [56..123] | 121 [72..155] | xhigh 77 [53..106]，看不出梯度 |
| deepseek-v4.1-flash | 23 [16..29] | 33 [30..37] | 21 [17..29] | 22 [18..31] | 22 [16..27] | xhigh 22 [12..30]、ultra 27 [24..29]，看不出梯度 |

- **与文档的出入**：qwen3.6-flash 在 OpenAI 兼容文档里属于 xhigh 一组，在 DashScope 端点上忽略这个参数；glm-5.1 文档里与 glm-5.2 同组，实测忽略；kimi-k3 文档只列 low / high / max，`medium` 也被认识（指纹与 low / high 相同）；kimi-k3.1-pro 不拒绝 `xhigh`，而是按默认处理；deepseek-v4-pro 对 `none` 返回 400（文档只写了 qwen4-max 和 qwen3.8 系列的 `none`）。glm-5.2 与文档一致：low / medium / high 三档的思考长度一组，xhigh 与 max 一组，它没有更低的 low。deepseek-v4.1-flash 的档位没能验证：数独题和琐碎问题上各档位的思考长度都没有差别，SDK 按文档（`xhigh` 映射为 `high`）处理。MiniMax-M4 不在账号可用的模型里（两个端点都返回 `url error`），MiniMax 一行的档位顺序来自文档，MiniMax-M2.5 只验证了接受这五个值、拒绝 minimal / none / ultra；`MiniMax/MiniMax-M3.1-Flash`（文本生成端点）什么都接受，响应不带 usage。
- **月之暗面直供的 `kimi/kimi-k3.1-pro`、`kimi/kimi-k3`**：在多模态端点上服务，但只接受字符串形式的 `content`，数组形式（`[{"text": ...}]`，`IChatClient` 在多模态端点上一律这么发）返回 `400 The requested message type is not supported`；文本生成端点返回 `url error`。它们接受任何 `reasoning_effort`，响应不带 usage。`ZHIPU/GLM-5.4` 返回 `400 SystemError`。

### base64 data uri 形式的音频、额度校验与端点校验

用例：`multimodal-generation-omni-audio-input-base64-sse`，字节放在用例旁的 `<name>.input.mp3` 里，请求体里是 `data:audio/mpeg;base64,...`。

2026-11-30 探测：qwen3.8-omni-flash 对 `audio/wav` 和 `audio/mpeg` 都接受带媒体类型的 data uri，而百炼文档里的写法不带媒体类型（`data:;base64,...`），这种写法 Microsoft.Extensions.AI 的 `DataContent` 只有在调用方传入媒体类型时才会被映射；额度校验先于端点校验，免费额度用完的模型（`qwen-audio-turbo`，已不在模型列表接口中）在多模态端点和文本生成端点上都返回 `403 Throttling.AllocationQuota`，这说明模型仍然存在（已下线的模型返回 `400 Model not exist`，如 `qwen-audio-plus`），但不能说明它由哪个端点提供服务。

## 文件存储

用例：`upload-file-compatible`、`get-file-compatible`、`list-files-compatible`、`delete-file-compatible`、`get-file-content-compatible`、`get-file-content-compatible-not-batch-output`、`get-file-content-compatible-unknown`。

2026-11-30 探测：兼容上传必须带 purpose（400 `'purpose' is a required property`），小文件上传后立即是 `status: processed`；列表最新的文件在前，`after` 是上一页最后一个文件的 id，`limit` 最大 2000（列表路由不认识的 purpose 返回 400 `The request parameters is in a wrong format`）；内容接口只提供 `batch_output` 文件，其他 purpose 一律 400 `file purpose must be batch_output`，这类文件要从原生详情（`GET /api/v1/files/{file_id}`，仅北京地域开放）的 `url` 下载，那是服务端以 `http://` 写出的 OSS 签名链接，换成 `https://` 同样可用（GET 和 Range 可用，HEAD 返回 403 `SignatureDoesNotMatch`）；不存在的 id 在兼容路由上返回 404 `No such File object`，在原生路由上返回 400 `InvalidParameter` `File not found`；两套接口共用同一个存储（兼容接口的列表和删除也能看到原生上传的文件，它们的 id 是 UUID，没有 `purpose`），但只有兼容上传得到的 id（`file-fe-…`）能作为聊天消息里的 `fileid://`（原生 id 返回 400 `Invalid file [id:…]`）；上传路由限流 3 QPS，查询、列表和删除路由共用 10 QPS（连发会返回 429 `Too many requests in route`）。

### SDK 的文件存储客户端

`IDashScopeClient.DownloadFileAsync` 对批量任务的输出走内容接口，对其他文件走其详情里的下载链接；`DownloadFileSerializationTests` 用上面的拒绝抓包、`get-file` 抓包和一个模拟的下载链接覆盖这三次请求（抓包里的链接提交时早已过期；无论服务端写成什么 scheme，链接都以 `https` 请求，GET 和 Range 可用，HEAD 不可用）。无论以哪种方式创建客户端，与百炼通信的 HttpClient 都把 API Key 放在默认请求头里，而默认请求头无法针对单个请求去掉：下载链接和临时上传都属于文件存储（`dashscope-file-mgr.oss-cn-beijing.aliyuncs.com`），它靠签名链接或授权字段校验请求，所以它们走 `DashScopeClientCore` 的第三个参数，一个单独的、不带 Key 的客户端。`DashScopeClient` 的所有实例共用一个，DI 下是命名客户端 `Cnblogs.DashScope.FileStorage`。`IDashScopeClient.DownloadFromUrlAsync` 用它下载服务端给出的任意签名 URL（生成图片的 URL 在 `dashscope-result-*.oss-*.aliyuncs.com`、kling / vidu 自己的 CDN 上，不属于文件存储，但同样是签名链接、同样不能带 Key），`IImageGenerator` 取 `DataContent` 时走的就是它。它返回 `DashScopeDownloadStream`：一个 `Stream`，`MediaType` 取自响应头的 `Content-Type`（去掉参数）；2026-12-03 实测 qwen-image-3.0 和 wanx2.1-t2i-turbo 生成的图片（`dashscope-a717.oss-accelerate.aliyuncs.com` 与 `dashscope-5859.oss-cn-wulanchabu-acdr-1.aliyuncs.com` 两个 bucket）都返回 `Content-Type: image/png`，所以 `IImageGenerator` 下载后的媒体类型以响应头为准，响应头不是图片类型时退回 URL 的扩展名，再没有就按文档默认 png。跟进下载链接（`DownloadFileAsync`）以前把链接一律改写成 `https` 加 443 端口，现在只在链接写的是 `http` 时改写，显式的 80 端口换成 443，其他端口保持不变；入口还要求 URL 是绝对的 http / https 地址，`UriBuilder` 会把 `--nologo` 这样的字符串当成主机名去连接。`UploadTemporaryFileAsync` 以前用主客户端把表单提交到该主机，会带上 Key；`Upload_SubmitFileForm_SendsNoApiKeyAsync` 防止这个问题回来。

## 批量向量化

用例：`batch-text-embedding-nosse`（提交）、`get-task-batch-text-embedding-success-nosse`（查询）。

2026-12-06 探测（#481）：百炼文档「文本向量-批量调用」页响应参数里的 `result_url` 是 Python SDK 2.0 的 Job 对象字段口径（那一节开头写明「`client.embeddings.jobs.create / wait / fetch` 返回 Job 对象，以下为其字段口径」，示例 JSON 也是 `status` / `result_url` 顶层平铺的 Job 形状，不是 raw wire format），同一页 HTTP 部分的响应参数表和示例仍写 `output.url`。真机提交 `text-embedding-async-v2` 任务并查询（默认业务空间 Key），`GET /api/v1/tasks/{task_id}` 的 `output` 里返回的仍是 `url`，没有 `result_url`，所以 `BatchGetEmbeddingsOutput.Url` 不需要改名。该模型的批次（`text-embedding-async-v1 / v2`）2027-03-01 下线，届时整个批量向量化 API 是删除候选。

任务查询响应还有一个顶层 `model` 字段：2026 年以来的抓包里普遍存在（pixverse-t2v 是 `pixverse/pixverse-c1-t2v`、kling-t2v 是 `kling/kling-v3-video-generation`、MiniMax 是 `MiniMax/MiniMax-H3`、Tripo 是 `Tripo/Tripo-P1.0` 这类厂商前缀名），2024 年的旧抓包（image-synthesis、image-generation、running、unknown、batch-text-embedding、background-generation）没有。#481 之前它没有被建模，反序列化时被 STJ 静默忽略；同日补了 `DashScopeTask<,>` 的 `Model` 构造参数（可选，旧响应读出 null），52 个带该字段的类型化快照按夹具真实值同步。

## 文本向量的单次条数上限

2026-12-06 探测（#461）：同步文本向量接口会校验 `input.texts` 的条数，与百炼文档一致。`text-embedding-v4` 传 11 条返回 `400`，`code` 是 `InvalidParameter`，`message` 是 `<400> InternalError.Algo.InvalidParameter: Value error, batch size is invalid, it should not be larger than 10.: input.contents`；传 10 条正常。`qwen3.7-text-embedding` 传 11 条正常（文档写的是 20 条）。同一条文本单独请求和在批量请求里得到的向量一致（抽样 4 条，覆盖跨批次边界和最后一个不满的批次，余弦相似度均为 1.000000），`usage.total_tokens` 也与分批方式无关（25 条文本分 3 个请求合计 330，逐条请求合计也是 330）。`AsEmbeddingGenerator` 据此默认按 10 条分批，模型允许更多条数时用 `maxBatchSize` 调大。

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

用例：`multimodal-generation-image`、`multimodal-generation-image-edit`、`multimodal-generation-wan26-t2i`、`multimodal-generation-wan26-image-edit`、`multimodal-generation-wan27-t2i`、`multimodal-generation-z-image`（同步接口）；`image-generation-wan26-t2i-task`、`image-generation-kling-t2i-task`、`image-generation-kling-omni-series-task`、`image-generation-kling-v4-task`、`image-generation-kling-v4-series-auto-task`、`image-generation-kling-long-ecommerce-task`、`image-generation-kling-long-webpage-task`、`image-generation-vidu-r2i-task`、`image-generation-vidu-i25-edit-task` 及其 `get-task-*`（新版异步接口）；`image-synthesis`、`image-edit-instruction`、`image-edit-function` 及其 `get-task-*`（旧版异步接口）；`ImageGeneratorTests`（`IImageGenerator` 的映射，Mock `IDashScopeClient`）。

- **模型到接口的归属**（来自 `docs/bailian/` 快照：`qwen-image-generation-and-editing-api-reference.md`、`text-to-image-v2-api-reference.md`、`wan-image-generation-api-reference.md`、`wan-image-generation-and-editing-api-reference.md`、`kling-image-generation-api-reference.md`、`vidu-image-generation-api-reference.md`、`wanx-image-edit-api-reference.md`、`wan2-5-image-edit-api-reference.md`，2026-12-03 核对）：同步接口 `services/aigc/multimodal-generation/generation` 服务 qwen-image 全系（2.0 / 2.1 / 3.0 及编辑模型）、`wan2.6-t2i`、`wan2.6-image`、`wan2.7-image(-pro)` 和 z-image，文生图和编辑共用同一个请求体（单条 user 消息，`content` 里是 `image` 加一个 `text`）。qwen-image 2.1 / 3.0 和 wan2.6 / wan2.7 另有异步接口，但 URL 不同：是 `services/aigc/image-generation/generation` 加 `X-DashScope-Async: enable`，缺请求头报 `current user api does not support synchronous calls`；kling / vidu 的图像模型只有这个异步接口（结果在 `choices[].message.content[].image`，风格重绘模型 wanx-style-repaint-v1 在 `results[].url`）。wan2.5 及以下的文生图模型（wanx-v1、wanx2.0 / wanx2.1、wan2.2、wan2.5-t2i-preview）只有旧版的 `services/aigc/text2image/image-synthesis`（`input.prompt`、`input.negative_prompt`，反向提示词不在 `parameters` 里），编辑模型 wan2.5-i2i-preview（`images` + `prompt`）和 wanx2.1-imageedit（`function` + `base_image_url`，`function` 必填）只有 `services/aigc/image2image/image-synthesis`；两个旧版接口的结果都在 `output.results[].url`，多图任务部分失败时任务状态仍是 SUCCEEDED，失败的子项带 `code` / `message` 而没有 `url`。`IImageGenerator` 据此按模型前缀选择接口，未命中的模型走同步接口，由服务端拒绝。
- **`usage` 的形状随模型不同**：qwen-image-3.0 是 `input_image_count` / `input_image_type` / `output_image_count` / `output_image_type` / `output_width` / `output_height`（没有 `image_count`，也没有 token），qwen-image-2.x 和 z-image 是 `image_count` / `width` / `height`，wan2.6 是 `image_count` / `size`（`1280*1280`）加恒为 0 的 token，wan2.7 的 token 不为 0（104 / 2），kling / vidu 是 `image_count` / `size` / `SR`。vidu-i2.5 在此基础上返回完整 token 数（`input_tokens` / `output_tokens` / `total_tokens`，`input_tokens_details` / `output_tokens_details` 都带 `image_tokens` + `text_tokens`）和 `credits_consumed`（按 `(image_tokens*54 + text_tokens*34 + output_tokens*200) / 31250` 向上取整到两位小数，2048*2048 一次编辑实测 93.15）。`MultimodalTokenUsage` 补上了 qwen-image-3.0 的六个成员；`IImageGenerator` 把宽高在这些写法之间归一，`size` 是 `width*height` 时解析出宽高。
- 2026-12-08 vidu-i2.5 新参数真机确认（`vidu/vidu-i2.5-solis_reference2image`）：`quality` / `background` / `output_format` / `mask` 四个参数可以组合传（`quality: Ultra` + `background: transparent` + `output_format: png` + 参考图 + `mask`），任务正常创建并成功出图；`background: transparent` 下输出 PNG 带透明通道。
- 2026-12-10 可灵 v4 图像与长图真机确认（#474，用例 `image-generation-kling-v4-task`、`image-generation-kling-v4-series-auto-task`、`image-generation-kling-long-ecommerce-task`、`image-generation-kling-long-webpage-task` 及其 `get-task-*`）：
  - `kling/kling-v4-image-generation` 开 `watermark: true` 后，每个 `content` 项多一个 `watermark_image`（与 `image` 并列，`type` 仍是 `image`）；usage 是 `image_count` / `SR` / `size` / `input_image_count` / `credits_consumed`，积分实测 2k 单图带 1 张参考图 16.8，2k 组图 4 张（16:9，`2720*1536`）64。
  - `series_amount` 接受字符串 `"auto"`：任务正常提交，张数在提交时定下，实测 4 张（`usage.image_count` 为 4），耗时约 4 分钟。文档里「对应的数字字符串」写法（如 `"4"`）没有单独验证，SDK 原样发送。
  - `kling/kling-v4-long-image-generation` 的 usage 在 v4 的基础上多一个 `skill`，电商场景再带 `length`（网页设计没有这个字段）：1k 电商 `short`（`1024*6876`，1 张商品参考图）60.8，1k 网页设计（`1024*8342`，`image_type` 为 `style` / `subject` 的参考图各 1 张）141.6，耗时约 2 分钟；两个场景都只返回一个 `content` 项。
- **z-image 会把提示词一起返回**：`content` 里除了 `image` 还有一个 `text`，映射时只取带 `image` 的内容。
- 2026-12-03 用 qwen-image-3.0 和 wanx2.1-t2i-turbo 真机验证 `IImageGenerator`：文生图（`size: 1024*1024`）由同步接口一次返回；用返回的签名 URL 作为原图做编辑可用，不需要先下载；**编辑时不传 `size`，模型自己选了 2048\*2048**（5.5 MB，按像素面积落在 2K 计费档），要控制价格就显式传 `ImageSize`。wanx2.1-t2i-turbo 带 `input.negative_prompt` 的任务被接受并成功出图。查询间隔默认 5 秒（文档建议 10 秒左右，查询接口默认 20 RPS）。

## 视频生成

2026-12-09 的探测（#472），用例 `video-synthesis-kling-v4-t2v-nosse` / `get-task-*`（kling/kling-v4-video-generation）和 `video-synthesis-wan3-prime-t2v-nosse` / `get-task-*`（wan3.0-video-prime）：

- **可灵 4.0 的 `voice_list` 在 `input` 层**，不在 `parameters`：每项只有必填的 `voice_id`（官方音色库）。非 Omni 的 `kling/kling-v4-video-generation` 也接受 prompt 里的 `<<<voice_1>>>` 引用——文档把该标记写在 Omni 模型的引用格式小节里，但 voice_list 的说明（同样只标注「4.0 模型」）明确 prompt 可按顺序引用。
- **可灵 4.0 固定生成有声视频并按积分计费**：`usage` 带 `credits_consumed`（5 秒 720P 实测 5，整数），百炼视频文档快照没有该字段（可灵图像 / Vidu 图像的文档里有，且有两位小数），`VideoSynthesisUsage.CreditsConsumed` 用 `double` 承接。帧图输入时不传 `aspect_ratio`，`size` 实测 `1164*776`（跟随首帧比例），`SR` 是字符串 `"720"`、`audio` 恒为 `true`、无 `orig_prompt`。
- **wan3 Prime 的 `served_model`**：`wan3.0-video-prime` 任务成功后 `usage.served_model` 回 `"wan3.0-video-prime"`（未降级）。非 Prime 的 `wan3.0-video` 抓包（2026-11-18）不带该字段，而 wan3 文档示例里普通模型也写了它——以真机为准，它是 Prime 请求的标志；降级时按 issue 说法回 `"wan3.0-video"` 并按此计费（未实测降级）。
- `wan3.0-video-prime` 接受 `resolution: 480P` + `duration: 5` + `audio: false`，实测 27 秒完成（普通版同参数 61 秒）。

## 限流与配额

- 调优路由：一秒内连发 7 个请求，第 7 个被返回 429 `Throttling.RateQuota`（已留存为 `create-fine-tune-rate-limited-nosse`），约两分钟后同一请求正常通过。
- 部署：部署路由的写操作受账号配额限制（`429 QuotaLimit`，`Deployments quota limit`）：连续购买容量的请求被这样拒绝，一分钟后的重试也是。相关抓包保留为 `*-rate-limited-nosse`。
- 模型授权的更新接口：连续更新遇到过一次 429 `Throttling.RateQuota`，20 秒后重试成功。
- 模型压缩路由：连发 6 个请求，第 6 个被限流，已留存为 `delete-model-compression-job-rate-limited-nosse`。
- 文件存储各路由的限流见上文「文件存储」。

## 部署

只要请求带着 `template_id`，创建模型单元部署就会被以一条关于模型的消息拒绝，请改传 `deploy_spec`（`create-deployment-mu-template-id-nosse`）。

模型单元部署的生命周期用例（`get-deployment-mu-*`、`list-deployments-mu-nosse`、`update-deployment-*-mu-nosse`、`scale-deployment-mu-*`、`stop-deployment-mu-nosse`、`start-deployment-mu-nosse`、`delete-deployment-mu-nosse`）依赖一个已创建的部署，要在部署创建后按这个顺序回放：查询、更新限流、扩缩容（是否被接受取决于地域库存）、停止、已停止查询、启动、重新运行查询、删除。

智能路由（`plan=mr`，`*-mr-nosse` 用例）的回放顺序与模型单元不同：versions 列举独立，创建后的服务立即 `RUNNING`，详情、`plan=mr` 列举、编辑、删除按这个顺序回放即可，删除可以从 `RUNNING` 直接做。编辑请求体的 `candidate_model_ids` 顺序要和 `Snapshots.Deployments.cs` 里的 `MrRoutingConfig` 一致（请求等价断言对数组顺序敏感，服务端回显的顺序无路由含义，不保证与提交一致）。

创建智能路由时带 `"model_name": ""` 服务端也接受（2026-12-12 探测，创建成功），但文档约定 `plan=mr` 不传该字段，所以 `DashScopeCreateDeploymentRequest.ModelName` 为此改成了可空（v2.0.0 破坏性变更）；抓取时不要带它。

## 吞吐预留

已停止预留的第一次删除可能不会完成（代码又带着零容量运行），这时先停止代码再删除一次。

## 模型导入

模型导入需要一个百炼服务关联角色可以读取的 OSS Bucket：给它打上 `bailian-datahub-access=read` 标签（控制台的导入页有一键授权的入口），并把一个 LoRA 适配器（rank 为 8、16、32 或 64，张量键保持 PEFT 保存时的形式，带 `base_model.model.` 前缀）的 `adapter_model.safetensors`、`adapter_config.json` 和 `config.json` 放进一个子目录。抓包用的是 `qwen3-8b` 的一个无操作适配器（rank 16，`lora_B` 全零），放在 Bucket 的 `models/qwen3-8b-lora/`，以及一个没有权重的目录 `models/qwen3-8b-missing/`。`create-model-import-nosse` 每次重放都会创建一个任务，并会在账号里留下一个导入的模型；其余创建用例在创建任务前就被拒绝。服务端拒绝删除未结束的导入任务；`get-model-import-job-invalid-lora-nosse` 需要一个张量键不带 `base_model.model.` 前缀的适配器。

## 模型压缩

压缩路由需要 workspace 请求头（`X-DashScope-WorkSpace`）：带上请求头时才返回业务空间里的自定义模型，不带时一个都不返回，并且把每次创建都拒绝为「未就绪」，`*-no-workspace*` 用例保留的就是这种回应。

## 应用调用

用例：`application-*`。

2026-11-30 的探测结论：`workflow_message` 只在流式响应中返回，非流式调用无论 `flow_stream_mode` 传什么都没有，所以 workflow message 用例只有 `-sse` 变体；`file_list` 里不是 URL 的条目同样被以 `Model not exist` 拒绝；`flow_stream_mode=agent_format` 虽已不在文档中，服务端仍然接受；工作流应用的 `thoughts` 项只有 `response`（节点结果的 JSON 字符串），`full_thoughts` 模式下每个 chunk 都重复完整列表，大模型节点的思考内容出现在这些 JSON 字符串里，以及 `message_format_plus` 模式的 `message.content` 里，键名是 camelCase 的 `reasoningContent`，从未作为 `thoughts` 项的成员出现；主画布上大模型节点的 `message.content` 是携带增量、需要拼接的 JSON 包装，而文档把它描述为完整快照（循环节点内的节点确实每次迭代返回一份完整快照）。

## 浏览器（WebAssembly）直连

2026-12-05 的探测结论，北京地域，网页版示例（`sample/Cnblogs.DashScope.WebSample`）的基础：

- **CORS**：共享域名上预检回显 Origin 的路径：`/api/v1/services/...`（文本生成、多模态生成、向量、重排、图像与视频生成、语音识别与合成的各个端点）、`/api/v1/tasks/{id}`、`/api/v1/apps/{app_id}/completion`、`/api/v2/...`（HappyOyster）、`/compatible-mode/v1/chat/completions` 和 `/compatible-mode/v1/files`，页面可以直连。预检返回 403、实际响应也不带 `access-control-allow-origin` 的路径：`GET /api/v1/models`、`GET /api/v1/uploads`（临时上传策略）、`POST /api/v1/tokenizer`、`/compatible-mode/v1/batches`。前三个在业务空间专属域名 `{workspaceId}.cn-beijing.maas.aliyuncs.com` 上预检同样回显 Origin，带 Key 的实际响应也带 `access-control-allow-origin`，所以模型列表、分词和依赖临时上传策略的调用只能在页面里配置了业务空间之后使用。文件存储 `dashscope-file-mgr.oss-cn-beijing.aliyuncs.com` 对带 Origin 的表单 POST 回 `access-control-allow-origin: *`。
- **WebSocket 鉴权**：浏览器的握手带不了自定义请求头。`/api-ws/v1/inference/` 和 `/api-ws/v1/realtime` 都接受查询参数 `api_key`（下划线）；`api-key`、`token`、`Authorization` 作为查询参数返回 401；不带 Key 的握手被断开。`workspace_id` 查询参数服务端不校验（填任意值同样收到 `session.created`），业务空间由连接地址的域名区分。
- **不开放跨域的端点**：`/compatible-mode/v1/systemone`（决策模型）的 OPTIONS 预检返回 401，带 `Authorization` 的 OPTIONS 返回 400，实际响应也不带 `access-control-allow-origin`，查询参数带 Key 同样读不到响应。浏览器无法直连。

## 语音合成（cosyvoice HTTP API）

用例：`speech-synthesizer-*`。

- 系统音色与模型版本绑定，不能混用。`cosyvoice-v3-flash` 接受 `longanyang`、`longanhuan`、`longanhuan_v3` 和 `longxiaochun_v3`、`longxiaoxia_v3`、`longwan_v3`、`loongbella_v3`、`longanrou_v3`、`longyumi_v3` 等 `*_v3` 音色；`cosyvoice-v3-plus` 只接受 `longanyang`、`longanhuan`（`longanhuan_v3` 被拒）；`cosyvoice-v2` 接受 `longxiaochun_v2`、`longxiaoxia_v2`、`longwan_v2`、`longcheng_v2`、`longhua_v2`、`loongbella_v2`、`longanrou`（`longanrou_v2` 被拒）。不匹配时返回 `InvalidParameter: [cosyvoice:]Engine error [418]: Invalid voice, SetVoice failed`，把 v1 音色（`longwan`、`longshu` 等）用于 v3 模型也是同一个 418。
- `qwen-tts-flash-realtime`、`qwen3-tts-flash-realtime` 是 WebSocket 模型，走 HTTP TTS 端点分别返回 `Model not exist` 和 `url error`。
- 该 API 只在业务空间专属域名提供，共享域名返回 `UnsupportedDomain`。

## Omni 实时对话

- `input_audio_transcription` 不设置时沿用会话默认的转录，`session.created` 回显为 `gummy-realtime-v1`；qwen3.8 的文档写明固定为 `qwen3-asr-flash-realtime`。给 qwen3.8 传 `no-such-model` 这样的值不会被拒绝，`session.updated` 照常返回。
- 音色同样按模型区分。`qwen3.8-omni-flash-realtime` 上 `Tina`、`Serena`、`Dylan`、`Jennifer`、`Aiden` 可用，`Ethan` 在响应阶段报 `COMMON_ERROR: <400> InternalError.Algo.InvalidParameter: Voice 'Ethan' is not supported.`——`session.update` 不校验音色。
- 视频输入配置 `session.video` 只有 `qwen3.8-omni-flash-realtime` 支持。图像帧走 `input_image_buffer.append`（JPEG，base64 后不超过 256 KB，约 1 帧/秒），要排在至少一次音频事件之后；实测 qwen3.8 在浏览器下接受这样的帧。
- 文档要求 `qwen3.8-omni-flash-realtime` 使用业务空间专属域名，实测共享域名 + 默认业务空间的 Key 也能完成一轮对话（2026-12-05）。
- 非法的 `session.update` 取值（如 `modalities: ["audio"]`、未知事件类型）返回的是协议里的 `error` 事件；发非 JSON 文本时连接被以 1009 关闭。

## Qwen-Audio 实时对话

2026-12-09 对 `wss://dashscope.aliyuncs.com/api-ws/v1/realtime` 的探测。`qwen-audio-3.1-realtime-plus` / `flash`、`qwen-audio-3.0-realtime-plus` / `flash` 四个模型行为一致（校验矩阵只在 3.0-flash、3.0-plus、3.1-plus 上跑过）。

- **回显**：`speech_rate`、`input_audio_transcription.corpus.vocabulary` 和 `turn_detection.type: smart_turn_v2` 都被接受，并在 `session.updated` 里原样回显。`turn_detection.silence_duration_ms` 的回显由类型决定：发 `smart_turn` 回显 2000，发 `smart_turn_v2` 回显 3000（3.0-flash 上给 `smart_turn` 显式传 500 也回显 2000）；`threshold` 按发送值回显。
- **校验**：非法值以协议里的 `error` 事件拒绝，形状是 `{"type":"invalid_request_error","code":"invalid_value","message":"…","param":"session.update"}`。
  - `speech_rate` 必须是 [0.5, 2.0] 内的数字，如 `speech_rate must be between 0.5 and 2.0, got 2.5.`。
  - `vocabulary` 的权重必须是 1–5 的整数或 50（6、0、49、51、5.5、`"5"` 都被拒绝），权重 50 的词条最多 50 个，词条最多 2000 个。传 `{}` 被接受，回显为 `"corpus":{}`（没有 `vocabulary` 成员）。
  - 未知的 `turn_detection.type` 被拒绝，报错里列出受支持的值：`Supported values: server_vad, smart_turn, smart_turn_v2. Use turn_detection: null for push-to-talk mode.`
  - `threshold`（传 5）和 `silence_duration_ms`（传 100）超出文档范围时不校验，server_vad 原样回显。
  - 模型范围也不校验：`input_audio_transcription.language`、`output_audio.language`、`max_history_turns` 在 3.0-flash、3.0-plus、3.1-flash 上都被接受并原样回显。文档只把前两者列给 3.1 的两个模型（`max_history_turns` 没有限制），它们在其他模型上是否生效没有验证。
  - 被拒绝的 `session.update` 不会断开连接，改正后重发会被接受。这一点与 Omni 实时对话相反，那边服务端拒绝后立即关闭连接。
- **smart_turn 只看语音之后的音频**：服务端根据语音之后收到的音频判断一轮结束，语音发完就停止追加的回放拿不到轮次。一次性突发追加时连 `input_audio_buffer.speech_started` 都不触发（3.0-flash、3.1-flash、3.1-plus 上都复现）；按说话节奏（每 100 ms 一个 3200 字节分块）追加时有 `speech_started` 和转写，但等不到 `speech_stopped`。在语音后追加 4 秒静音，突发和实时节奏都能跑完整流程，server_vad 不需要这样做。实时节奏下 `speech_stopped.audio_end_ms` 是 4700，而 server_vad 对同一段语音报 3620，语义判断把结束点往后推了约 1.1 秒；突发追加时 `audio_end_ms` 是整段追加音频的末尾。
- **声纹注册**：带 `voiceprint_audio_urls` 的 `session.update` 先由 `voiceprint_audio_list.in_progress`（`item_id` 形如 `vp_…`）应答，然后才是 `session.updated`，最后是同一 `item_id` 的 `voiceprint_audio_list.completed`。在 `session.updated` 到达时就开始追加音频（早于 `completed`）可以正常对话。`qwen-audio-realtime-smart-turn-v2` 组用录音文件识别文档的示例音频 `https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav`（16kHz 单声道 pcm wav）同时作声纹和输入音频（同一个说话人），输入音频在录音之后追加了 4 秒静音。声纹与输入不是同一个说话人时是否被忽略，没有验证。
- **热词效果验证不出来**：`qwen-audio-realtime-params` 组带着 `{"博客园": 5, "代码改变世界": 50}`，最终转写是「博客园成立于2004年，代码改变世界。」，与不带热词的 `qwen-audio-realtime` 组相同，中间结果的 stash 两边都出现过「代码改编世界」。要验证热词，得换成容易识别错的词。
- **用例**：`qwen-audio-realtime-params`（server_vad + `speech_rate` + 热词，3.0-flash）、`qwen-audio-realtime-smart-turn-v2`（smart_turn_v2 + 声纹，3.1-plus）、`qwen-audio-realtime-invalid-speech-rate`（`speech_rate: 2.5` 被拒绝，只产出 `session.created` 和 `error` 两个事件；该组的 `input.pcm` 是占位文件，回放脚本要求它存在，但不会发送）。转写 delta 事件不带 `emotion`（旧夹具里也没有），SDK 类型无需改动。

## Qwen-Audio-Live 实时交互

2026-12-12 对 `wss://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api-ws/v1/live` 的探测（默认业务空间的 Key 可用；Responses 模式例外，见下文「Responses 模式依赖业务空间」）。入口模型 `qwen-audio-3.1-live`，前台模型经 `session.update.session.model` 切换（`qwen-audio-4.0-realtime-preview` / `qwen-audio-3.1-realtime-flash` 都实测）。官方主页面（快速开始、任务委派与工具、排查接入问题）不在 `docs/bailian/` 快照里：<https://docs.bailian.console.aliyun.com/zh/model-studio/qwen-audio-live>。

- **回显与默认值**：`session.created` 的默认配置是 `input_audio_format`/`output_audio_format` = `pcm16`、`turn_detection.type` = `duplex`、`voice` = `yunshu`（文档写 created 默认 `server_vad`，实测是 `duplex`）。`session.updated` 会额外回显文档未列的 `instructions`（空串）、`tts`（空对象）、`tools`（空数组）、`transport`（`{"type":"websocket"}`）和 `revision`（首次 update 后为 1，第二次为 2）；发什么模型回显什么模型，`turn_detection` 没发就不回显。`session.closed` 的会话快照带 `debug_stats`、`audio_processing`（uplink_buffer / downlink / prewarm）等未文档化的字段，`status` 仍为 `active`（以事件判断关闭）。
- **音频必须实时节奏**：一次性突发追加（burst）会被服务端丢弃——duplex 模式下模型要么沉默要么只回静音帧，server_vad 连 `session.input_transcript.delta` 都不触发。按实时节奏（每 100 ms 一个 3200 字节分块，模拟麦克风）追加后 duplex 正常回复语音。与 Qwen-Audio 实时对话一样，server_vad 判停需要语音之后的持续音频流：语音后追加 2 秒静音帧（而非空转等待）才能拿到转写和回复。
- **转写**：flash + server_vad 下 `session.input_transcript.delta` / `session.output_transcript.delta` 各整段一条（不是逐句多条）。duplex（4.0-preview）下实测模型说了话（输出音频有真实波形）但没有 transcript 事件，且 burst 模式下模型可能只回静音；`session.item.create` 的文本消息在 duplex 下不触发回复，flash + server_vad 下会触发（字幕 + 音频回复）。
- **回执与 close**：`session.input_audio.mute`/`unmute` 的回执（`muted`/`unmuted`）即时到达，带 `client_event_id`。`session.usage.updated` 每 5 秒一条（连接建立后取 3 秒与实际时长的较大值起跳）。`session.close` 的回执 `session.closed` 带 `reason=close_requested`、最终 `usage.seconds` 和 `client_event_id`。**注意：没有活跃回复的会话（例如静音后直接 close），服务端可能直接断开连接且不 flush 待发的回执**——回执必须在 close 之前读走。
- **校验**：非法的 `turn_detection.type` 立即被协议内 `error` 事件拒绝（`invalid_request_error` / `invalid_value`，带请求的 `event_id`），连接保持、用量心跳继续。`delegation.type=responses` 缺 `responses` 对象、或后台模型名不存在，在 `session.update` 时都不校验（照常 `session.updated`）；搁置不管的会话在约 3 分钟后收到 `InternalError: An internal error has occurred`，随后断开。
- **`session.update` 只收可配置成员**：把 `session.updated` 回显的 session 原样改完再发回去会被拒（`invalid_value`）。逐个试下来，`id`、`object`、`status`、`model_inference`、`tts`、`revision` 每一个都会被拒；只带可配置成员（model、modalities、voice、tools、input/output_audio_format、transport）则被接受，`turn_detection.type = server_vad` 也被接受。同一会话可以多次 update（`revision` 递增，`instructions` 回显新值）。SDK 的 `UpdateSessionAsync` 因此剔除只读成员。未知模型（`-Model no-such-model`）握手成功后网关直接回 HTTP API 的错误体（`InvalidParameter: Model not exist.`，无 `type`）并断开，与 Omni 实时端点一致。
- **委派（Client 模式）**：前台模型发 `session.delegation.created`，`delegation_id` 形如 `delegate_<32 位 hex>`；`context.messages` 的 `seq` / `audio_start_ms` / `audio_end_ms` 是整数（assistant 消息没有 `audio_start_ms`，`playback` 为 `unknown`），`arguments` 是 `{"request": "..."}`，没有文档里的 `task_id`。服务端**校验 `delegation_id`**：编造的 id 立即被拒（`invalid_value`）。回传 `session.thinking.append` / `session.instruction.append` / `session.commentary.append` 都有回执（`*.appended`），**请求带 `event_id` 时回执回显 `client_event_id`，不带时回执里也没有**；每个回执后跟一帧 `response.event`，内层是未文档化的 `execution.updated`（`stage: feedback.written`，`kind: thinking` / `instruction` / `commentary`）。前台模型可能对同一请求**连发两个** `session.delegation.created`（第二个是新的 `delegation_id`，上下文多一条 assistant 消息），实测十余次里出现过一次；对第二个委派复用同一个 `event_id` 追加被拒（`invalid_value`，未区分是 event_id 重复还是任务状态所致）。追问（`instruction.append`）之后，用户的回答触发的是一次新的 `session.delegation.created`（新的 id，上下文更全），**没有出现文档里的 `supplements`**。
- **回传结果后前台不播报（4.0-preview）**：Client 模式下回传 `commentary.append` 后，6 次实测前台都没有播报结果（音频在此之后全是静音），无论是音频发完再回传（晚约 1.7 秒）还是收到委派立即回传、无论带不带 thinking。对比之下，前台函数调用回传结果后前台会播报（「有的，黑色折叠伞还有 7 把库存。」）。未找到让它播报的条件。
- **duplex 持续推音频**：只要有委派任务挂着，前台就持续推送 `session.output_audio.delta`（每 160 ms 一帧 7680 字节，内容是静音），直到会话结束，所以不存在「空闲窗口」可等；约 120 秒未回传结果时，服务端推送 `response.event`，内层为 `delegation.completed` 和 `execution.updated`。
- **前台函数调用**：`session.event` 对同一次调用推 `response.output_item.added` 和 `response.output_item.done` 两帧，`item` 带 `call_id`（4.0-preview 形如 `f0:call_1`，flash 形如 `f0:call_<24 位 hex>`），不带 `client_event_id`；应用按 `call_id` 去重、只执行一次。**两个前台模型的参数到达时机不同**：4.0-preview 两帧的 `item.arguments` 都完整；flash（3.1-realtime-flash）的 `added` 帧里 `arguments` 是空串（`status: in_progress`，`item` 多一个未文档化的 `object: realtime.item`），参数随后经内层 `response.function_call_arguments.delta`（带 `call_id`、`delta` 和未文档化的 `obfuscation`）流出，到 `response.function_call_arguments.done` 和 `output_item.done` 才完整。**参数完整前回传 `function_call_output` 会被拒**：在 `added` 帧后立即回传，服务端回 `error`（`invalid_value`，`error.event_id` 指向那条 `session.item.create`）；要等参数完整（以 `output_item.done` 为准）再执行和回传。
- **Responses 模式**：`session.updated` 的 `delegation` 回显未文档化的 `task_control: backend`，`session.delegation.created` 也带。`response.event` 的内层事件除了 Responses API 的流式事件（含 `response.reasoning_text.delta/done`、`response.function_call_arguments.delta/done`）外，还有未文档化的任务生命周期事件：`task.updated`（`task_status` running/completed、`summary`、`waiting_for_input`、`progress`，完成后带字符串 `result`）、`execution.updated`（`tool.started` 带 `call_id` / `name`，或 `feedback.written` 带 `kind: control_receipt` 等）、`delegation.completed`（`status`、对象 `result{status, delegation_id, content}`）。应用主动发起（`response.item.create` + `response.create`）时，这些事件的 `client_event_id` 回显 `response.create` 的 `event_id`，`delegation_id` 也是它，第一个 `task.updated` 的 `delegation_id` 是另一个 `task_<hex>`；前台自动委派的事件只带 `delegation_id`（`control_…` / `task_…`），不带 `client_event_id`。后台 `qwen4-max` 实测可用。
- **后台函数调用**：后台模型请求函数时，这次生成以 `response.output_item.done`（`item.type = function_call`，`call_id` 形如 `call_<32 位 hex>`）和它自己的 `response.completed` 结束，中间是 `execution.updated`（`stage: tool.started`）。用 `response.item.create` 回传 `function_call_output`（output 为字符串、content parts、带 status 三种形状，completed 之后 0 / 3 / 6 秒三个时机）**全部被拒**（`invalid_value`），回传 `message` 则被接受；未找到被接受的回传方式。
- **用例**：`qwen-audio-live`（flash + server_vad，语音完整往返）、`qwen-audio-live-duplex`（4.0 duplex）、`qwen-audio-live-mute`（mute/unmute 回执）、`qwen-audio-live-text`（文本输入，flash）、`qwen-audio-live-error`（非法 `turn_detection.type`）、`qwen-audio-live-delegation`（Client 委派，三种回传各一条回执）、`qwen-audio-live-function-call`（前台函数调用，4.0）、`qwen-audio-live-function-call-flash`（前台函数调用，flash 的参数流式形状）、`qwen-audio-live-responses`（应用主动的后台生成）、`qwen-audio-live-responses-auto`（前台自动委派，Responses 模式）、`qwen-audio-live-backend-tool-call`（后台模型请求函数）、`qwen-audio-live-unknown-model`（未知模型）。捕获流程 `-RealtimeLive` 的注意事项（实时节奏、挂起不取消的接收、close 前读走回执、函数结果等参数完整后回传）见 CONTRIBUTING「刷新 RawHttpData 快照」。
- **浏览器里实测（2026-12-12 晚，示例站 `audio-live` 页，无头 Chrome + 假麦克风）**：
  - **握手**：浏览器发不了自定义请求头，SDK 在 WASM 里把 Key 放进 URL 的 `api_key` 查询参数。curl 原始握手（带 `Origin`、`Sec-Fetch-*`、Chrome UA）和真实页面都确认网关接受（`101` + `session.created`）；不带凭据是 `401 InvalidApiKey: No API-key provided.`；业务空间 ID 不存在时握手 `400`（浏览器里的 .NET 只报资源键名 `net_webstatus_ConnectFailure`，拿不到状态码）。
  - **Responses 模式依赖业务空间**：默认业务空间的 Key 连业务空间域名时，委派任务立即失败——内层 `delegation.completed` 带 `status: failed`，`result{code: InternalError, message: An internal error has occurred, please try again later., retryable: false, outcome: rejected}`，前台模型随即说「刚才处理出错了」（页面 3 次、探针 3 次全部复现）。同一份 `session.update` 和录音做四格对照：`Authorization` 头 / `api_key` 查询参数 × 有无 `X-DashScope-WorkSpace` 头，有头都成功、没头都失败；换成该业务空间自己的 Key 后不带头也成功（两种鉴权都可以），浏览器里完整跑通（后台算出 4251 元并播报）。音色与此无关（`yunshu` 同样失败）。浏览器发不了这个头，所以 WebAssembly 应用里 Responses 模式要用业务空间自己的 Key。
  - **音色**：`zhixia`、`yunshu`、`xiaoman`、`wanfeng`、`qingyou`、`poxiao`、`maiya`、`wulong`、`xuesong` 九个音色 × 两个前台模型各建一次会话，`session.updated` 全部回显所选拷音色、无 error。官方文档推荐 `zhixia`，默认 `yunshu`。
  - **静音**：`mute` 的回执到达后页面停止上行音频约 10 秒，duplex 会话保持连接，期间说的话不会被转写；`unmute` 回执后恢复上行，之后对话正常（与官方「静音期间会话仍保持连接」一致）。
  - **转写时间线**：全双工下前台会在用户说话期间应声（「嗯」「好的」，其 `start_ms` 落在用户语音的 `[start_ms, end_ms]` 内），而用户转写到说完之后才到（`start_ms`/`end_ms` 是整段语音的区间，每个事件一条）；flash + server_vad 下输出转写是整段一条。界面排对话轮次要按 `start_ms` 分段，按事件到达顺序会把模型的应声排到用户的话前面。麦克风块攒成 3200 字节（100 ms）一帧上行（每秒 10 帧）转写正常。
  - **Client 模式回传后前台不播报**：又复现一次（天气查询，回传进度和结果均有回执，前台只说「嗯好，我来查一下明天」），累计 7 次。

## HappyOyster

- 创建 Adventure World 时 `firstFrameImage` 和 `perspective` 都是必填：首帧须为横版图片（宽高比 1.5–2.0，小于 6 MB），缺 `perspective` 返回 `400000`。
- 异步创建约 3 秒返回 `generating`，实测约 10 秒（两次轮询之间）进入 `ready`；世界名为模型生成（提示词是雪地摩托骑行，世界名「雪境疾驰」）。旅行凭证有效期 1800 秒。

## 实时 API 网关的错误体

2026-12-05 的探测，`/api-ws/v1/realtime`，各系列模型行为一致：

- 网关对「它不提供服务的模型名」握手照样成功，但用 HTTP API 的错误体回应：`{"code":"InvalidParameter","message":"Model not exist.","request_id":"..."}`，没有 `type` 字段，不是协议里的 `error` 事件，随后连接以 1006 断开。
- 两种形态：**不存在的模型名**（`no-such-model`、`qwen3-tts-flash-realtime-nope` 等）在握手后立刻收到，早于 `session.created`；**已下线的模型名**（`qwen3-omni-flash-realtime`、`qwen-omni-turbo-realtime`）照常收到 `session.created`，之后发任何事件——合法的 `session.update`、未知事件、甚至非 JSON 文本——都得到同一个回应。带日期的 `qwen3-omni-flash-realtime-2025-09-15` 仍在线。
- 用例：`socket-qwen-omni-realtime-unknown-model`（形态一，`-RealtimeOmni -Model no-such-model`）和 `socket-qwen-omni-realtime-retired-model`（形态二，`-Model qwen3-omni-flash-realtime`），回应按原始报文存为 `gateway-error.json`。SDK 把这种回应作为 `error` 事件交付，等待确认的方法抛出带原始 code / message / request id 的 `DashScopeException`。

## WebSocket 握手的工作空间请求头

2026-12-05，用 curl 做原始握手（北京）：

- `/api-ws/v1/realtime` 和 `/api-ws/v1/inference/` 校验的是 `X-DashScope-WorkSpace`（与 HTTP 接口一致，官方文档也只有这一个拼写）：填不存在的 ID 时 realtime 握手返回 400，填真实 ID 返回 101，共享域名和业务空间专属域名都是如此。
- `X-DashScope-WorkspaceId` 服务端不校验：填任意值都返回 101，等于没发。SDK 的 WebSocket 代码在 2025-03 到 2026-12 之间发的是这个名字——它来自首次支持工作空间的提交（`47a42d5`）里按请求设置工作空间那一处的笔误，HTTP 侧次日（`6b6d2d2`）改正，两个月后新建 `DashScopeClientWebSocket`（`a259145`）时把旧拼写抄了进去，之后实时连接工厂（`b1d0e77`）又抄了一遍。
- 那段时间业务空间专属域名还没进 SDK（`bfa5b5e`，2026-10），WebSocket 只能靠这个请求头区分业务空间，而它一直没生效。域名方案上线后业务空间由 `{workspaceId}.{regionId}.maas.aliyuncs.com` 区分，请求头才变得无关紧要。

## 网页版示例补全时的模型与端点探测

2026-12-05，给网页版交互示例补页面时在共享域名 + 默认业务空间的 Key 上探测；只在业务空间域名上验证过的另注明。

### 视觉理解、文字提取（OCR）与图像生成

- 多模态消息里的图片成员只能是 `image`（公网 URL 或 `data:<mediaType>;base64,...`），`image_base64` + `media_type` 的写法返回 `The item of 'content' should be a message of a certain modal`；`messages` 只有图片、没有文本时返回 `Either "prompt" or "messages" must exist`。实测 116 KB 的 PNG 和 base64 的 JPEG 编辑输入都可用。
- 视觉理解模型：`qwen3-vl-plus` 可用；`qwen-vl-plus`、`qwen3-vl-max`、`qwen3.5-vl-plus`、`qwen3-vl-flash`、`qwen3-vl-235b-a22b`、`qwen3-vl-32b`、`qwen3-vl-8b-instruct` 返回 `Model not exist`，`qwen-vl-max-latest` 存在但返回 Access denied。
- OCR：`qwen-vl-ocr-latest` 返回 `Model not exist`，可用的是 `qwen3.5-ocr`、`qwen-vl-ocr-2025-11-20`、`qwen-vl-ocr`。`ocr_options.task` 的六种任务（`text_recognition`、`advanced_recognition`、`table_parsing`、`formula_recognition`、`document_parsing`、`key_information_extraction`）都支持流式，流式文本里就是完整结果（JSON / HTML / LaTeX 代码块）；带坐标的结构化结果仍要非流式。
- `qwen-image-3.0` 做编辑时 `size: "auto"` 被拒绝（`Expected format: '<width>*<height>'`），显式的 `1024*1024` 可用。`z-image-turbo` 接受文档里的最小尺寸 `512*512`。`qwen-image-2.1-turbo` 接受 base64 data URI 作为编辑输入，显式给 `1024*1024` 可以避免模型在省略 `size` 时选到 2K 的计费档。
- 图像的用量因模型而异：z-image 和 qwen-image-2.x 只有 `image_count`，3.0 系列是输出图片的相关字段，wan2.7 则是非零的 token 数。

### 语音识别、语音合成与实时语音

- 录音文件识别的端点接受 `file_url` / `file_urls` 里放 base64 data URI（`qwen3-asr-flash-filetrans` 和 `paraformer-v2` 实测），服务端会把上传镜像到自己的 OSS 并在结果文件里回显那个地址。结果文件在 `dashscope-result-bj.oss-cn-beijing.aliyuncs.com` 上，预检和 GET 都回 `Access-Control-Allow-Origin: *`。结果 JSON 因模型族而异：qwen3 系列是 `{ transcripts: [{ channel_id, text, sentences: [{ language, emotion }] }] }`，paraformer / fun-asr / qwen-audio 系列的 `sentences` 里是 `words`，并带 `usage`；用量字段 qwen3 是 `seconds`，paraformer / fun-asr 是 `duration`。`qwen3-asr-flash-filetrans` 只接受单个 `file_url`，其余模型族用 `file_urls`。
- `qwen3-tts-flash-realtime` 在共享域名上可用（cosyvoice 的 HTTP 接口只在业务空间域名）。音色 Cherry、Serena、Ethan、Chelsie、Jada、Ryan、Nofish、Jennifer、Elias 都能合成，Sunshine 返回 `not licensed for use`（和不存在的音色是同一个错误）；`session.update` 不校验音色，到合成时才报。pcm 在 8000 / 16000 / 24000 / 48000 Hz 都验证过，wav（48000）和 mp3（8000）也可用。
- `qwen-audio-3.1-realtime-plus` / `flash`、`qwen-audio-3.0-realtime-plus` / `flash` 和 `qwen3.5` / `qwen3.8-livetranslate-flash-realtime` 在共享域名上都能完成会话。`longanqian` 四个 qwen-audio 实时模型都接受（3.1 plus 文档写的默认值是 `longanqian_v3.1`）。
- 四个 qwen-audio 实时模型都会发 `conversation.item.input_audio_transcription.*` 事件，虽然文档只在 3.1 plus 上描述了配置它的能力。server_vad 下，一段语音之后的持续静音会让它反复触发响应（16 秒语音加静音实测出了 4 轮）。
- 同传的事件形状因模型而异：3.5 的中间译文走 `response.audio_transcript.text`（`Text` + `Stash`），3.8 走 `.delta`；原文转写同理。`LiveTranslateTranscription.Model` 为 null 会关掉 3.5 的原文转写（不再有任何 `input_audio_transcription.*` 事件），3.8 的原文转写始终开启；3.5 必须显式写 ASR 模型名（如 `qwen3-asr-flash-realtime`）才有原文。译文音频是 24 kHz 的 PCM。

### 全模态与 OpenAI 兼容端点

- `qwen3.5-omni-flash`、`qwen3.5-omni-plus`、`qwen3-omni-flash` 在共享域名的多模态端点上都可用，`qwen3.5-omni-flash` 接受 `data:image/jpeg;base64,...`。
- OpenAI 兼容端点上 `deepseek-v3` 已不存在（`invalid_request_error: Model not exist`），可用的是 `deepseek-v4-pro`（思考模型，流式返回 `reasoning_content`）和 `deepseek-v4.1-flash`。
- `qwen3.5-omni-flash` 的语音输出（`modalities: ["text","audio"]`，音色 Tina）无论 `audio.format` 写什么，增量都是裸 PCM（24 kHz、16 位、单声道），文本分段到达，每段后面紧跟读出它的音频；第一个 chunk 的 `delta` 只带 `role`。

### 文本生成：结构化输出、前缀续写、联网搜索、工具调用与代码解释器

- 流式分片里模型没有输出的部分是整个键都不出现：开启思考时 `content` 和 `reasoning_content` 都在，只是其一为空串；关闭思考（`enable_thinking: false`）时分片里没有 `reasoning_content` 键，SDK 读成 null。示例站的 bridge 把它序列化成 JSON `null`（`JsonSerializerDefaults.Web` 不忽略 null），页面上要用真值判断而不是 `!== undefined`。
- `response_format` 用 `json_object` 时 qwen-plus 可以流式（`incremental_output`），提示词里仍要说明要输出 JSON；`json_schema` 按 README 只有 qwen3.7 / 3.8 系列支持，未实测。
- 前缀续写（assistant 消息 `partial: true`）在 qwen-plus / qwen-turbo 上可用，这种模式下不返回思考内容。多模态端点上 qwen3-vl-plus 同样支持（partial-mode 文档的多模态支持列表）：assistant 前缀消息的 `content` 写成数组（`[{"text": "…"}]`，即 SDK 的序列化形状）服务端接受，不要求按文档示例写成纯字符串；`messages` 里不带图片的纯文本输入也能前缀续写。
- 联网搜索：`SearchStrategy = "standard"` 与 turbo / max 并列可用，一次问答返回约 4 条来源；一行问题的输入 token 会涨到约 2900（搜索结果前置进了上下文），`usage.plugins.search.count` 每轮记 1。
- 工具调用的流式：第一个分片带 `index`、`id`、`name`，`arguments` 分片增量到达；`parallel_tool_calls = true` 实测可用（一轮里同时调用天气和计算两个工具）。
- 代码解释器：`qwen-plus` 在文本生成端点上支持 `enable_code_interpreter`，关闭思考时也支持；`ToolInfo[].codeInterpreter.code` 在每个流式分片里重复整段代码（要去重），`usage.plugins.codeInterpreter.count` 是解释器的运行次数（模型重试时会大于 1）。`qwen-max` 接受这个参数但会忽略它，直接给近似答案。`qwen3-max-preview`、`qwen3-max` 在文本生成端点上返回 `Model not exist`（README 的代码解释器一节仍在用 `qwen3-max-preview`），`qwen3.8-max`、`qwen3.8-flash` 在这个端点上返回 `url error`。
- `qwen-turbo` 在共享 Key 上多次触发 `Requests rate limit exceeded`（当时有多个页面并行探测），qwen-plus 同时正常。
- 模型目录（`GET /api/v1/models`，业务空间域名）里百炼托管的 deepseek 文本模型是 `deepseek-v4.1-flash`、`deepseek-v4.1-flash-1017`、`deepseek-v4-pro`、`deepseek-v4-pro-0813`、`deepseek-v4-flash-0731`，没有 `deepseek-v3`。文本生成端点上实测：`deepseek-v3` 返回 `Model not exist`，`deepseek-v4.1-flash` 和 `deepseek-v4.1-flash-1017` 返回 `url error`，`deepseek-v4-pro` 和 `deepseek-v4-flash-0731` 正常；OpenAI 兼容端点上 `deepseek-v4-pro` 正常。目录里名称含 `vl`、能力为 `VU` 的只有 `qwen3-vl-plus` 和两个 `qwen-vl-ocr` 模型。

### 应用调用

- 仓库夹具里的智能体应用 `010aa085…` 不带 `model_id` 时返回 `400 Model not exist`，带 `model_id: qwen-plus` 后正常，且只在共享域名的请求线上正常：换成业务空间域名时流在没有 done 的情况下结束。工作流应用 `debbb624…` 以 `flow_stream_mode: message_format_plus` 调用会流式返回约 21 条节点消息（约 23 个 chunk），最后的 `Output.Text` 是结束节点模板产出的固定文本，不是大模型的回答。

### 翻译

- `qwen-mt-turbo` 已下线（`Model not exist`），DashScope 接口上的 Qwen-MT 模型是 `qwen-mt-plus`、`qwen-mt-flash`、`qwen-mt-lite`。流式由 `X-DashScope-SSE: enable` 请求头触发，body 里的 `stream` 不起作用；`qwen-mt-plus` 即使流式调用也忽略 `incremental_output`，返回的是累积快照，flash / lite 则按增量返回。
- `qwen3-livetranslate-flash` 的 `translation_options` 是必填的，而且语言要写代码（`zh` / `en`）：按文档写英文全名（`Chinese` / `English`）或者不传都会返回 `The input translation_options is not supported`。wav 音频和 mp4 视频输入都能翻译，开启音频输出（Cherry、wav）实测返回 32 个 base64 的 wav 增量，用量里区分 `audio_tokens` 和文本。

## 模型下线计划与现行模型

2026-12-06，按下线计划把示例换到现行模型时探测；共享域名 + 默认业务空间的 Key，业务空间域名上验证的另注明。

### 下线清单与公告

- `docs/bailian/model-depreciation.md`（`Update-BailianDocs.ps1` 用 `-ExtraPage` 抓取）只讲流程：T 日公告 → T+30 天停止售卖 → T+3 个月下线。下线清单和推荐替代模型在它链接的阿里云公告里，正文由 JS 渲染，要用无头浏览器读。
- 2026-10-10 已下线（[118177](https://www.aliyun.com/notice/118177)、[118331](https://www.aliyun.com/notice/118331)、[118332](https://www.aliyun.com/notice/118332)、[118344](https://www.aliyun.com/notice/118344)、[118345](https://www.aliyun.com/notice/118345)，[118420](https://www.aliyun.com/notice/118420) 把这一批统一延期到了这一天；[118434](https://www.aliyun.com/notice/118434)）：qwen-turbo、qwen-vl-max / plus、qwq-plus、qvq-max / plus、qwen-math-turbo、qwen-coder-turbo / plus、qwen3-max 与 qwen3-max-preview、qwen3-vl-flash、qwen3 的开源版（8b / 14b / 30b / 32b / 235b / next）、qwen-vl-ocr-latest 及 2025 年的快照、qwen-image / qwen-image-edit-* / qwen-image-max / qwen-image-plus、qwen-mt-turbo、qwen3-omni-30b-a3b-captioner、qwen3-omni-flash（含 realtime）的两个快照、qwen3-tts 的快照与 instruct / vc / vd 版本、qwen3-asr-flash 的快照、qwen3-livetranslate-flash-realtime、qwen-tts / qwen-tts-realtime / qwen-voice-design / qwen-voice-enrollment、cosyvoice-v1 / v3 / clone-v1、paraformer 的 v1 系列、sensevoice-v1、facechain-generation、wanx-background-generation-v2。
- 2027-01-19 下线（[118728](https://www.aliyun.com/notice/118728)）：qwen3.5-plus 及两个快照、qwen3.5-397b-a17b，替代 qwen3.8-flash。2026-12-14 下线（[118907](https://www.aliyun.com/notice/118907)）：decision-model-preview，2026-12-19 在业务空间域名上用业务空间 Key 确认已下线（`404 Model not exist`）。
- 2027-03-01 下线、2026-12-30 停售（[118917](https://www.aliyun.com/notice/118917)，表里有推荐替代模型；第二张表只涉及美东地域的 qwen3.6-flash 和 wan2.6-i2v）：qwen-plus、qwen-max、qwen-flash、qwen-long、qwen3.5-flash / 27b / 35b-a3b / 122b-a10b、qwen3-vl-plus、qwen3-omni-flash、qwen3-asr-flash / -filetrans / -realtime、qwen3-tts-flash / -realtime、qwen-tts-flash、qwen3-livetranslate-flash、sambert-*-v1、cosyvoice-v3-plus、kimi-k2.5、MiniMax-M2.5、glm-5、multimodal-embedding-v1、qwen2.5-vl-embedding、text-embedding-v1 / v2 / async-v1 / async-v2、qwen-mt-image、facechain-facedetect、wan2.1-* 与 wan2.2-*（含 kf2v、animate、s2v、s2v-detect、vace）、wan2.5-*、wan2.6-*（image / t2i / i2v / r2v / t2v）、wan2.7-t2v / r2v / videoedit / image-realtime、wanx2.0 / 2.1-t2i-*、wanx-sketch-to-image-lite、wanx-style-repaint-v1、wanx-v1 / lite / x-painting 等、happyhorse-1.0-*、video-style-transform、videoretalk、image-erase-completion。
- 不在下线清单里、仍在服务的旧模型：wanx2.1-imageedit、qwen-image-2.0-pro / 2.0 / 2.1-*（清单里只有快照 `qwen-image-2.0-pro-2026-03-03`）、wan2.7-image / -pro、wan2.7-i2v-2026-04-25、cosyvoice-v2、paraformer-realtime-v2 / paraformer-v2、qwen-vl-ocr、qwen-vl-ocr-2025-11-20（2026-12-06 仍返回 200）。
- 公告与真机的出入：公告已下线的 `qwen-turbo` 在文本生成端点上返回的是 `429 Throttling.RateQuota`，在分词接口上仍返回 `tokens=2`，都不是 `Model not exist`（118907 写明待下线模型从公告起会逐步下调限流，直到正式下线）。这两个返回不能用来判断模型是否下线。用默认业务空间的 Key 请求业务空间域名得到的是 `403 Workspace endpoint access denied`（换成 `decision-model` 也一样），它发生在模型路由之前，同样不能用来判断；业务空间域名上的调用要用该业务空间的 Key。

### 文本生成端点与多模态端点

| 模型 | 端点 | 图片输入 | 思考开关 / thinking_budget / reasoning_effort | json_object / json_schema | 前缀续写（`partial`） | 工具调用 | 联网搜索 | 代码解释器 |
|---|---|---|---|---|---|---|---|---|
| qwen3.7-max | 文本生成 | ✗（`only supports text modality`） | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| qwen3.7-plus、qwen3.7-flash | 多模态 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| qwen3.8-flash、qwen3.8-max、qwen4-max | 多模态 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ |

- 这些模型默认开启思考。调错端点返回 `400 InvalidParameter: url error`：qwen3.7-plus / flash、qwen3.8-flash / max、qwen4-max 在文本生成端点上，qwen3.7-max 在多模态端点上。
- `qwen3.7-max` 在文本生成端点上读取 `max_completion_tokens`（限 16 时 `reasoning_tokens` 为 16、`finish_reason` 为 `length`），SDK 的 `MaxCompletionTokenModelPrefixes` 里的 `qwen3.7` 已覆盖它。
- 代码解释器只在流式下可用（非流式返回 `Non-streaming mode does not support Code interpreter`）；qwen3.8-flash、qwen3.8-max、qwen4-max 返回 `does not support the code_interpreter tool`。`qwen3.7-max` 关闭思考时不调用解释器，直接给出错误答案（示例站 E2E：`123` 的 `21` 次方答成 30 位数，`reasoning_tokens` 为 0），所以代码解释器的示例都要开着思考。
- 多模态端点接受 assistant 消息上的 `partial: true`（qwen3.7-plus 续写了 `public int Fibonacci(int n)`），但 SDK 的 `MultimodalMessage` 没有这个成员，前缀续写目前只能走文本端点上的 qwen3.7-max。
- 分词接口（`/api/v1/tokenizer`）：只有 `qwen-plus`、`qwen-max`、`qwen-turbo` 返回 `tokens=2`；qwen3.7-max / plus / flash、qwen3.8-max、qwen3.5-ocr 等返回 `Model not supported`，qwen3.8-flash、qwen4-max、deepseek-v4.1-flash 返回 404 `IllegalEndpoint`，qwen-flash、qwen-long、qwen3.5-flash、deepseek-v4-pro、qwen-mt-plus、qwen-doc-turbo、qwen-deep-research 也不支持。下线计划里没有给它安排替代模型，2027-03-01 之后没有模型可用。
- OpenAI 兼容端点：`/compatible-mode/v1/chat/completions` 上 qwen3.7-plus、qwen3.8-flash 可用；业务空间域名上的 Responses API 接受 qwen3.7-plus 和 qwen4-max。
- 智能体应用 `010aa085…` 的 `model_id` 接受 `qwen3.7-plus` 和 `qwen3.8-flash`（都回答了 17×23）。
- `qwen-mt-flash` 在文本生成端点上接受 `translation_options`（`domains`、`source_lang`、`target_lang`、`terms`、`tm_list`），术语表的「博客园 → Cnblogs.com」出现在译文里。
- 托管文件：`qwen-doc-turbo` 每次请求只读一个文件，两个 `fileid://` 返回 `Too many files provided`（qwen-long 可以多个），上下文 262,144 Token；文件 id 放在 system 消息里、前面再放一条普通 system 消息的写法可用。

### 视觉

- OCR：`qwen3.5-ocr` 接受 `qwen-vl-ocr-latest` 的全部调用方式——不带 `ocr_options` 的基础调用（含图片成员上的 `enableRotate`）和 `ocr_options.task` 的六种任务，带坐标的结构化结果（`words_info`、`kv_result`）照常返回；`UploadTemporaryFileAsync("qwen3.5-ocr", …)` 可用。
- qwen-image-3.0：同步的文生图、单图编辑、多图编辑都接受 `NegativePrompt`、`N`、`PromptExtend`、`Watermark`、`Seed`、`Size`（`2048*2048`、`1328*1328`）和 `PromptExtendMode = "direct"`；用 `CreateImageGenerationTaskAsync`（`X-DashScope-Async`）提交同一组消息也可用。用量是 `input_image_count`、`input_image_type`、`output_image_count`、`output_image_type`、`output_width` / `output_height`，`image_count`、`width`、`height` 不出现（wan2.7-image 仍是 `image_count`）。官方文档：异步调用与同步调用共用请求参数，`n` 取 1～6，`size` 的像素面积在 512*512 到 2048*2048 之间、宽高比 1:8 到 8:1。
- qwen-image-3.0 的 `parameters.response_format = "b64_json"`（2026-12-11 真机确认）：同步调用（`multimodal-generation/generation`）生效，`message.content[].image` 返回 `data:image/png;base64,…` 的 Data URL（1024*1024 解码后是 1.5 MB 的合法 PNG，ffprobe 验证），响应不回显 `response_format`；异步任务传它时提交仍成功（`image-generation/generation` 返回 PENDING），任务执行后 FAILED，错误码 `InvalidParameter`，message 为 "response_format=b64_json is not supported for asynchronous requests. Use response_format=url or the synchronous API."。SDK 侧 `DashScopeResponseFormat.Url` / `B64Json` 两个静态实例序列化为字符串，其余实例（含结构化输出的 text / json_object / json_schema 和调用方自己 `new("url")` 的实例）保持对象形态，读取兼容两种形态。

- 价目：qwen-image-3.0 0.18 元/张、qwen-image-3.0-pro 0.25、wan2.7-image 0.20、wan2.7-image-pro 0.50、qwen-mt-image-2.0 0.004；wan3.0-video 480P 0.3 元/秒（prime 0.45），happyhorse-1.1 480P 0.45 元/秒。
- wan3.0-video：`media: [{ type: "first_frame", url }]` 的图生视频加 `resolution: "480P"`、`duration: 5`、`ratio: "16:9"` 可用，用量是 `{ duration: 5, SR: 480, ratio: "16:9", video_count: 1, fps: 30 }`；媒体项的字段名是 `type` + `url`（写成 `role` + `image` 返回 `Field required: input.media.0.type`）。`wan2.7-i2v-2026-04-25` 拒绝 480P（`Input should be '1080P' or '720P'`）。

### 语音

- `qwen-audio-3.1-tts-flash`：音色 `longanhuan_v3.6` 返回 `[cosyvoice:]Engine error [411]`，换 `longanhuan_v3.1` 正常（字级时间戳、音频 url，用量 12 + 61 tokens）；`voice-enrollment` 的 `target_model` 设为它也能复刻音色（与 cosyvoice-v3.5-plus 的设计音色一样，审核状态 DEPLOYING 时可以删除）。
- `qwen-audio-3.1-asr-flash-filetrans`：`file_urls` 加 `language_hints: ["zh", "en"]`、`diarization_enabled: true`、`speaker_count: 2` 可用。结果文件是 `{ file_url, properties: { audio_format, channels, original_sampling_rate, original_duration_in_milliseconds }, transcripts: [{ channel_id, content_duration_in_milliseconds, text, sentences: [{ begin_time, end_time, text, sentence_id, speaker_id, words: [{ begin_time, end_time, text, punctuation, confidence }] }] }], usage: { input_tokens, output_tokens, total_Tokens } }`（`total_Tokens` 是服务端的拼写）。文档要求 `parameters` 必传（空对象也行），实测省略同样成功。帮助文档里的 `…/20250923/hbiayh/从农行.mp3` 作为输入返回 `FILE_DOWNLOAD_FAILED`，录音文件识别文档示例的 `https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/zh/audios/6a4b3c2d1e0f9093.wav` 可用。
- `qwen-audio-3.1-captioner`（音频打标，复用 `services/audio/asr/transcription` 异步端点）：输入单个 `file_url`（录音文件识别文档示例的 `6a4b3c2d1e0f9093.wav` 可用），`channel_id: [0]` + `audio_separation_enabled: true` + `audio_separation_max_spk: 3` 实测可用；6 秒音频带音轨分离约 3.5 秒完成，用量 39 + 401 tokens，轮询的 usage 另带 `duration: 6`。轮询输出是扁平的 `file_url` / `subtask_status` / `transcription_url`，没有 `result` / `results` 嵌套（qwen-audio-3.x-asr-flash-filetrans 同时给出嵌套 `output.output.results` 和扁平重复成员，fun-asr / paraformer-v2 只在 `results[]` 里带这些成员）。结果文件在常规形状外多一个 `audio_files[]`（分离音轨的下载地址）：单说话人单声道音频分离出 `n_stems: 2`（1 条人声 + 1 条背景），`audio_files` 里是一个 2 声道 16kHz pcm wav（ffprobe 确认），地址与标注 JSON 里的 `stems_wav` 相同；实测 `sentences[]` 不带 `speaker_id`（文档标注「如返回」），`transcripts[].text` 和 `sentences[].text` 都是标注结果 JSON 字符串。人数超限时服务端返回 `separated: false` + `reason`（文档示例），跳过分离时 `audio_files` 是否仍出现未验证。
- `qwen3.8-livetranslate-flash-realtime` 接受 3.5 形状的会话配置（`turn_detection` 加 `translation.language` / `corpus.phrases`，原文转写模型 `qwen3-asr-flash-realtime`），输出原文转写和译文。
- 音频理解：`qwen3.8-omni-flash`、`qwen3.5-omni-plus`（公告里 captioner 的推荐替代）在非流式多模态调用里接受「音频 URL + 文字问题」。omni 模型是对话模型，只给音频时它不会主动描述内容，要像控制台示例那样加一条文字指令。

## Qwen 本地分词器与词表

`QWenTokenizer` 内嵌两代词表，带 `modelId` 的重载按模型名选择：`qwen3.5`、`qwen3.6`、`qwen3.7`、`qwen3.8`、`qwen4` 前缀用 Qwen4 词表，其余（含空和 null）用旧词表。两套词表都是首次用到时才加载（`Lazy<T>`）。2026-12-06 实测冷进程首次调用的分配量：只用旧词表 net6.0 48.6 MB / net10.0 54.3 MB，只用 Qwen4 词表 84.7 MB / 105.4 MB，两套都用 133.1 MB / 159.6 MB（旧词表改为按需加载之前，只用 Qwen4 词表的调用也是 133.0 MB / 159.6 MB：那时它是静态字段，类型初始化就加载）。为此 `QWenTokenizer.Tokenizer` 从静态字段变成了静态属性，源码兼容，对 net6.0 的已编译调用方是二进制不兼容。net8.0 及以上基于 Microsoft.ML.Tokenizers 3.0.0，net6.0 保留 Microsoft.DeepDev.TokenizerLib 1.3.3（原因见本节末尾），两套实现在下面的差分样例上输出相同。`IDashScopeClient.TokenizeAsync` 已标记 Obsolete，调用点在接口下线前保留。

词表来源（`Internals/` 下的嵌入资源）：

- `qwen.tiktoken`：Qwen2 世代（Qwen2/2.5/3 与商业模型 qwen-plus/max/turbo），151,643 条基础 BPE。代码里注册 208 个特殊 token 用于解码（`<|endoftext|>`/`<|im_start|>`/`<|im_end|>` + `<|extra_0..204|>`，从 151643 起）。
- `qwen4.tiktoken`：Qwen3.5+ 世代（Qwen3.5/3.6/3.8/4 同一词表），取自 HF `Qwen/Qwen4-35B-A3B` 的 `tiktoken.model`，248,044 条基础 BPE（id 连续 0..248043）。HF 原文件是 CRLF 行尾，入库前已转 LF（ASCII、无 BOM）。
- Qwen4 特殊 token 共 33 个 added tokens（id 248044 起）：`<|endoftext|>`、`<|im_start|>`、`<|im_end|>`、`<|object_ref_start|>`、`<|object_ref_end|>`、`<|box_start|>`、`<|box_end|>`、`<|quad_start|>`、`<|quad_end|>`、`<|vision_start|>`、`<|vision_end|>`、`<|vision_pad|>`、`<|image_pad|>`、`<|video_pad|>`、`<tool_call>`、`</tool_call>`、`<|fim_prefix|>`、`<|fim_middle|>`、`<|fim_suffix|>`、`<|fim_pad|>`、`<|repo_name|>`、`<|file_sep|>`、`<tool_response>`、`</tool_response>`、`<think>`、`</think>`、`<|audio_start|>`、`<|audio_end|>`、`<tts_pad>`、`<tts_text_bos>`、`<tts_text_eod>`、`<tts_text_bos_single>`、`<|audio_pad|>`（到 248076）。剩余 243 个保留槽（248077..248319）在 HF 配置里不出现（官方源码用 `<|reserved_token_N|>` 占位）。

词表归属（2026-12-06 实测）：

- `/api/v1/tokenizer`：qwen-plus / qwen-max / qwen-turbo 对同一 703 字中英文语料返回完全相同的 467 个 id，与 `qwen.tiktoken` + cl100k 正则逐 id 一致（夹具 `tokenization-qwen-plus`、`-qwen-max`、`-qwen-turbo`）。messages 输入只对 content 分词（不含模板包装）。接口 2027-03-01 下线，这些夹具是本地词表与商业模型对齐的最后基线。
- 接口不服务 qwen3.5 及之后的模型，改用 logprobs 判定：带 `logprobs: true`、`top_logprobs: 5`、`enable_thinking: false` 调用模型，统计返回 token（含每个位置的候选）的 `bytes` 只存在于哪套词表。qwen-plus 的 440 个候选里 5 个仅旧词表、0 个仅新词表；qwen4-max（428 个，仅新词表 89）、qwen3.7-plus（390，52）、qwen3.7-max（262，33）、qwen3.8-flash（303，47）都是 0 个仅旧词表。文档写 logprobs 只支持 qwen4-max 等，实测这几个都返回。qwen3.5/3.6 没有可探的在线模型，依据是开源权重与 Qwen4 词表字节级一致。
- 端点：qwen3.7-plus、qwen3.8-flash、qwen4-max 在多模态生成，qwen3.7-max、qwen-plus 在文本生成，调错返回 `400 url error`。

特殊 token：分词接口把特殊 token 的文本当普通文本编码，三个模型一致——`a<|im_start|>b` → `64,27,91,318,4906,91,29,65`，`<|endoftext|>` → `27,91,8691,723,427,91,29`，`<think>` → `13708,766,29`，`<|extra_0|>`、`<tool_call>`、`<|box_start|>` 等同理（夹具 `tokenization-qwen-plus-special-tokens`，46 个 id 没有一个 ≥ 151643）。SDK 与此一致：编码时当普通文本，`Decode` 仍把特殊 id 还原成字符串；Qwen4 词表的模型没有接口可查，按同样方式处理。接口限流很紧，连续十次调用即 `429 Throttling.RateQuota`，批量探测要隔开。

Microsoft.ML.Tokenizers 3.0.0 的接法：`TiktokenTokenizer.Create` 没有 regex 参数，用 `new RegexPreTokenizer(regex, specialTokens)` 显式传入。特殊 token 的提取发生在 pre-tokenizer 里，给它传空字典就是「编码时不识别特殊 token」，解码用的特殊 token 字典另外传给 `TiktokenTokenizer.Create`；不传 pre-tokenizer 时 `<|im_start|>` 会被编码成 151644，与线上不符。DeepDev.TokenizerLib 用 `Encode(text, false)`，同样是普通文本。

pre-tokenizer 正则：Qwen4（含 3.5 系）的 `pretokenize_regex` 是带 `\p{M}` 的变体——`\p{L}` → `[\p{L}\p{M}]`、标点分支排除 `\p{M}`（`(?i:'s|'t|'re|'ve|'m|'ll|'d)|[^\r\n\p{L}\p{N}]?[\p{L}\p{M}]+|\p{N}| ?[^\s\p{L}\p{M}\p{N}]+[\r\n]*|\s*[\r\n]+|\s+(?!\S)|\s+`），组合记号跟在字母后面归同一个词（泰语 `ที่ทา` 2 个 token，cl100k 是 3 个）；旧词表用 cl100k。

与官方 tiktoken 的差分（python tiktoken 0.14.0 对 3991 个样例编码，两套词表共约 22 万个 token，.NET 逐 id 对比，net6.0 的 DeepDev 与 net8.0/net10.0 的 ML.Tokenizers 结果相同）：

- 唯一的差异是非 BMP 字母。.NET 正则的 `\p{L}`/`\p{N}`/`\p{M}` 不覆盖 BMP 之外的码点，代理对被归为 Cs 类别，非 BMP 字母（现实里是 CJK 扩展 B 及以后的罕用汉字）于是落进标点分支，吞并相邻的标点或缩写：`𐐀'Re` 被切成 `[𐐀'][Re]`，tiktoken 是 `[𐐀]['Re]`。受影响的样例旧词表 9 个、新词表 11 个，其余逐 id 一致。这是迁移前就有的差异（两个库都基于 .NET 正则）。要修得在 `PreTokenizer` 子类里先把非 BMP 的字母/数字/记号换成同长度的 BMP 占位符再跑正则，目前没做。
- 逐 token 解码成字符串时，切在字符 UTF-8 字节中间的 token 解码出 U+FFFD，线上返回的 `tokens` 是同样的形态（`"好", " ", "�", "�", "装"`），`GetTokensStatic` 与线上逐项一致，所以拼接字符串 token 还原不了原文。

net6.0 不能升级到 Microsoft.ML.Tokenizers 3.0.0（2026-12-06 实测）：文档说它支持 netstandard2.0，但包里只有 net8.0 和 netstandard2.0 两套资产，net6.0 走 netstandard2.0 依赖组，把 System.Text.Json 带到 9.0.4（Core 得跟着从 8.0.6 提上去，否则 NU1605 包降级），而 9.0.4 在 net6.0 上把 float 写成 `0.800000012`（原先是 `0.8`，`temperature`、`top_p`、`repetition_penalty` 都受影响），Sdk.UnitTests 在 net6.0 上因此挂 43 个序列化用例。同时还带入 Microsoft.Bcl.HashCode 6.0.0、Microsoft.Bcl.Memory 9.0.14、Microsoft.Bcl.AsyncInterfaces 9.0.4、System.Buffers 4.6.1、System.IO.Pipelines 9.0.4、System.Memory 4.6.3、System.Runtime.CompilerServices.Unsafe 6.1.2、System.Text.Encodings.Web 9.0.4，其中 9.0.x 的五个包在 net6.0 构建时各报一条「doesn't support net6.0 and has not been tested with it」，仓库内 5 个项目共 25 条，net6.0 消费方的构建里同样会出现。所以 net6.0 保留 DeepDev.TokenizerLib，只有 net8.0 及以上用 ML.Tokenizers（那边没有额外依赖）。
