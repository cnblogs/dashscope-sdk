> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 知识问答

> 基于知识库的智能问答接口，通过 SSE 流式输出，依次返回规划、工具调用、生成三个阶段。

<meta property="og:title" content="知识问答" />

## 接口说明 <span id="section-interface-description-title" />

- <strong>权限要求</strong>：调用本接口需提供阿里云百炼 API Key及业务空间。在控制台 [API Key 页面](https://bailian.console.aliyun.com/?tab=model#/api-key)及[业务空间管理](https://bailian.console.aliyun.com/cn-beijing?tab=globalset#/efm/business_management)获取。
- <strong>调用方式</strong>：HTTP REST，`POST` + `application/json`。Base URL 为 `https://{workspaceId}.cn-beijing.maas.aliyuncs.com`，其中 `{workspaceId}` 为业务空间 ID。
- <strong>前置条件</strong>：调用前须在百炼控制台 [知识问答服务页面](https://bailian.console.aliyun.com/cn-beijing/rag/qa/list) 创建并发布知识问答服务，获取应用 ID（`agent_id`），否则报 Agent 未发布。
- <strong>多轮上下文</strong>：平台不保存对话状态，每次请求需传入完整 `messages` 历史。建议限制历史长度（如最近 10 轮），避免超出模型上下文窗口。响应不返回 `session_id`。
- <strong>流式要求</strong>：`stream` 必须为 `true`，当前版本仅支持流式响应；若为 `false` 或为空将导致请求失败。
- <strong>临时文件</strong>：在控制台开启文件预解析，或在本次请求中设置 `enable_session_file: true` 后，可通过 `parameters.agent_options.session_files` 临时传入最多 10 个文件。若本次请求未启用文件预解析，`session_files` 不生效。文件 ID 通过[添加文件](/zh/model-studio/api-bailian-2023-12-29-addfile)接口获取。
- <strong>限流</strong>：按实例绑定的知识库（pipeline）维度限流；绑定多个知识库时，取其中最低并发能力。标准版固定为 1 QPS（每 10 秒最多 10 次请求）；旗舰版和企业版均可配置 1–200 RCU，1 RCU = 50 QPS。触发限流返回 HTTP 429，错误码 `THROTTLING.pipelineQPSLimit`，请稍后重试。完整规则见[限流](/zh/model-studio/rag-api-rate-limits)。

## 请求语法 <span id="section-request-syntax-title" />

```plaintext
POST /api/v2/apps/knowledge/chat HTTP/1.1
Host: {workspaceId}.cn-beijing.maas.aliyuncs.com
Authorization: Bearer <API-Key>
Content-Type: application/json
Accept: text/event-stream
```

## 在线参数干预 <span id="section-online-param-override" />

无需修改和重新发布控制台配置，即可在单次请求的 `parameters.agent_options` 中动态覆盖模型推理、生成规则开关、自定义提示词、临时会话文件配置以及单库检索调优参数。

| 参数类型                                                                  | 合并语义                | 说明                                                         |
| --------------------------------------------------------------------- | ------------------- | ---------------------------------------------------------- |
| **顶层开放字段**（模型、推理参数、生成开关、提示词、会话文件配置、混排等）                               | **Replace（覆盖）**     | 优先级：**本次请求显式传入（非 `null`） > 服务已发布配置 > 平台默认值**。未传时沿用服务配置。    |
| **单库检索调优字段**（`kb_search_configs[]` 内除 `id`、`search_filters` 外的开放调优字段） | **Replace（字段级覆盖）**  | 按已绑定知识库 `id` 精确匹配后覆盖对应字段；未提及的知识库或未传的字段自动保留服务配置，非开放字段静默忽略。  |
| **单库过滤条件**（`kb_search_configs[].search_filters`）                      | **AND-merge（追加收窄）** | 在服务预设过滤条件基础上追加本次过滤条件，只能收窄范围；传入 `[]` 或 `null` 不会清空服务预设过滤条件。 |

<Note>
  - **安全边界**：`kb_search_configs[].id` 必须属于当前问答服务已绑定的知识库，不可在线新增未绑定知识库，且同一请求中不可重复；单库覆盖走全量预校验，任一元素非法即整体返回 HTTP 400 / `ParamValue.Error`。
  - **空值（`null`）约定**：如需沿用已发布服务配置，建议**直接省略对应字段，不要传 `null`**。布尔开关字段（如 `enable_thinking`、`enable_temperature` 等）、提示词字符串及 `max_num_llm_calls` / `max_chat_token` 传入 `null` 会直接触发 HTTP 400 / `ParamField.Error`；其余可选字段（如 `agent_model`、`temperature`、`max_completion_tokens`、`hybrid_rerank`、`rerank_top_n`、`session_file_*`、`kb_search_configs`）传 `null` 视为未传、沿用服务配置。
  - **开关联动**：在线修改 `temperature` 或 `max_completion_tokens` 时，必须同时传入 `enable_temperature: true` 或 `enable_max_completion_tokens: true`，单独传数值不会生效。
</Note>

支持在线干预的完整字段清单与约束见下方[智能体参数](#section-agent-options)中的 `parameters.agent_options` 参数表。

## 请求参数 <span id="section-request-parameters-title" />

请求体为 `input` / `parameters` / `stream` 三部分。嵌套字段在下表中以缩进表示层级。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "26%" }} />

    <col style={{ width: "14%" }} />

    <col style={{ width: "10%" }} />

    <col style={{ width: "40%" }} />

    <col style={{ width: "10%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p>input</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>输入参数。</p></td><td style={{ verticalAlign: "top" }} /></tr>
    <tr><td style={{ verticalAlign: "top" }}><p>input.messages</p></td><td style={{ verticalAlign: "top" }}><p>array\<object></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>对话消息列表，DashScope 标准格式。</p></td><td style={{ verticalAlign: "top" }} /></tr>
    <tr><td style={{ verticalAlign: "top" }}><p>messages\[].role</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>消息角色：<code>user</code> 或 <code>assistant</code>。</p></td><td style={{ verticalAlign: "top" }}><p>user</p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p>messages\[].content</p></td><td style={{ verticalAlign: "top" }}><p>string\\|array</p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>消息内容，支持纯文本或多模态数组。纯文本传字符串；多模态传数组，元素为 ContentPart（如 <code>\[\{"type":"text","text":"..."},\{"type":"image\_url","image\_url":\{"url":"..."}}]</code>）。</p></td><td style={{ verticalAlign: "top" }} /></tr>
    <tr><td style={{ verticalAlign: "top" }}><p>input.request\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>业务侧自定义请求 ID。</p></td><td style={{ verticalAlign: "top" }} /></tr>
    <tr><td style={{ verticalAlign: "top" }}><p>parameters</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>配置参数字段。</p></td><td style={{ verticalAlign: "top" }} /></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>parameters.agent\_options</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>问答服务配置。详见<a href="/zh/model-studio/knowledgechat#section-agent-options">智能体参数</a>。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"agent\_id":"aid-xxxxxxxxxxxxxxxx"}</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p>stream</p></td><td style={{ verticalAlign: "top" }}><p>boolean</p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>是否开启流式输出。必须填 <code>true</code>，当前版本仅支持流式响应；填 <code>false</code> 或不填请求将失败。</p></td><td style={{ verticalAlign: "top" }}><p>true</p></td></tr>
  </tbody>
</table>

### 智能体参数 <span id="section-agent-options" />

在 `parameters.agent_options` 中传入以下字段。

<strong>服务与推理参数</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>agent\_id</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>问答服务（agent）应用 ID，在控制台知识问答页面创建并发布后获取。</p></td><td style={{ verticalAlign: "top" }}><p><code>aid-xxxxxxxxxxxxxxxx</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>agent\_model</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>动态切换本次问答使用的主模型（如 <code>qwen3.8-max</code>、<code>qwen3.8-flash</code>、<code>qwen4-max</code>、<code>qwen3.7-plus</code>、<code>qwen3.6-plus</code> 等，以平台支持列表为准）；不在支持列表内返回 HTTP 400 / <code>ParamValue.Error</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>qwen3.8-flash</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_thinking</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启深度思考（思维链推理）。关闭可显著降低首包与总耗时。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>false</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_temperature</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否启用自定义采样温度。<strong>覆写 `temperature` 时须同时设为 `true`</strong>。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>temperature</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>模型采样温度，范围 <code>\[0.0, 2.0]</code>。仅在 <code>enable\_temperature: true</code> 时生效；越界返回 HTTP 400 / <code>ParamField.Error</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>0.2</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_max\_completion\_tokens</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否启用最大输出 Token 限制。<strong>覆写 `max_completion_tokens` 时须同时设为 `true`</strong>。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>max\_completion\_tokens</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>限制本次响应最大输出 Token 数（含思维链），须 <code>> 0</code>。仅在 <code>enable\_max\_completion\_tokens: true</code> 时生效；<code>\<= 0</code> 返回 HTTP 400 / <code>ParamField.Error</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>1024</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>max\_chat\_token</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>本次对话上下文最大 Token 预算（正整数，受当前模型上下文上限约束；非正或超上限时自动回退至模型上限）。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>30000</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>max\_num\_llm\_calls</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单次问答中 Agent 最多执行的模型调用轮次（正整数，上限 <code>30</code>；非正或超上限时自动按上限约束）。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>10</code></p></td></tr>
  </tbody>
</table>

<strong>生成开关与提示词</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>user\_system\_prompt</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>自定义系统指令（角色设定、回答格式与约束等），覆盖服务提示词。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>请用条目化方式简洁作答。</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_citation</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否在回答中输出引用角标。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>citation\_format</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>自定义引用角标格式说明（如 <code>\[\<number>]</code>、<code>\[ref\_\<number>]</code>）。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[\<number>]</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_doc\_url</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否在回答/引用中输出文档链接。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>false</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_rich\_text</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启多模态/富文本图文混排回复。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>false</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_refusal</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启无依据时拒答。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>refusal\_prompt</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>开启拒答时的自定义拒答话术。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_anti\_leak</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启防知识库原文/内部信息泄漏。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>false</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>anti\_leak\_prompt</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>开启防泄漏时的自定义防护提示词。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_credibility</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启知识可信度策略。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>false</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>credibility\_prompt</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>开启可信度策略时的自定义提示词。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
  </tbody>
</table>

<strong>临时会话文件</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_session\_file</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否启用临时会话文件问答能力。沿用服务配置时请省略，不要传 <code>null</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>session\_files</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<string></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件 ID 列表，最多 10 个。须在控制台开启文件预解析或在线传 <code>enable\_session\_file: true</code> 后生效；文件 ID 通过 <a href="/zh/model-studio/api-bailian-2023-12-29-addfile">addFile（注册文件）</a> 接口获取。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>session\_file\_parse\_mode</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>临时会话文件解析模式：<code>full\_text\_reference</code>（全文引用）或 <code>chunk\_search</code>（切片检索）。</p></td><td style={{ verticalAlign: "top" }}><p><code>chunk\_search</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>session\_file\_max\_parse\_length</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>临时会话文件最大解析长度，须 <code>> 0</code>；<code>\<= 0</code> 返回 HTTP 400 / <code>ParamField.Error</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>20000</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>session\_file\_search\_config</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>临时会话文件在切片检索模式下的检索配置对象。子字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"dense\_similarity\_top\_k":50,"rerank\_top\_n":5}</code></p></td></tr>
  </tbody>
</table>

<strong>混排、单库调优与缓存</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>hybrid\_rerank</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>多知识库混合重排模型配置对象。子字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"model\_name":"qwen3-rerank","rerank\_mode":"qa"}</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_top\_n</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>多知识库混排后最终返回的切片总数量（正整数）。</p></td><td style={{ verticalAlign: "top" }}><p><code>5</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>kb\_search\_configs</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<object></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库级过滤条件与检索调优配置数组，每个元素对应一个已绑定到当前问答服务的知识库。<br /><code>search\_filters</code> 走 AND-merge（追加收窄），其余开放调优字段走 Replace（字段级覆盖）。<br />元素字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[\{"id":"kb\_xxxxxxxx","rerank\_top\_n":3,"search\_filters":\[\{"tags":\["标签A"]}]}]</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_cache\_control</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启显式上下文缓存（KV Cache）。<br /><code>true</code> 时请求打下缓存断点，前缀一致且缓存有效时确定性命中，命中部分的输入 Token 按折扣计费且首包延迟降低；<br /><code>false</code>（默认）时不打断点，是否命中取决于模型侧的隐式缓存能力。<br />同一请求只生效一种缓存模式。<br />qwen3.8-max（当前默认）、qwen3.8-flash、qwen4-max、qwen3.7-plus、qwen3.6-plus 均支持显式缓存，其中仅 qwen3.6-plus 不支持隐式缓存。<br />详见<a href="/zh/model-studio/knowledgechat#section-context-cache-title">上下文缓存</a>。</p></td><td style={{ verticalAlign: "top" }}><p><code>false</code></p></td></tr>
  </tbody>
</table>

### `session_file_search_config` 子字段 <span id="section-session-file-search-config" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>weight</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件融合权重。</p></td><td style={{ verticalAlign: "top" }}><p><code>1.0</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>dense\_similarity\_top\_k</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件向量（稠密）检索召回数。 须为非负整数。</p></td><td style={{ verticalAlign: "top" }}><p><code>50</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>sparse\_similarity\_top\_k</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件关键词（稀疏）检索召回数。 须为非负整数。</p></td><td style={{ verticalAlign: "top" }}><p><code>0</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件重排模型配置（<code>model\_name</code>、<code>rerank\_mode</code>、<code>rerank\_instruct</code>）。 字段见<a href="/zh/model-studio/knowledgechat#section-rerank-settings">重排模型配置</a>。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"model\_name":"qwen3-rerank","rerank\_mode":"qa"}</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_min\_score</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件重排最低分数阈值，范围 <code>\[0, 1]</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>0.2</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_top\_n</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>会话文件重排后保留的切片数量。 须为正整数。</p></td><td style={{ verticalAlign: "top" }}><p><code>5</code></p></td></tr>
  </tbody>
</table>

### `kb_search_configs[]` 元素 <span id="section-kb-search-configs" />

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>id</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>当前问答服务已绑定的知识库 ID。每个元素必须传入且不可重复；未绑定或重复时返回 HTTP 400 / <code>ParamValue.Error</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>kb\_xxxxxxxx</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>search\_filters</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<object></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>请求时检索过滤条件（<strong>AND-merge</strong>），每个知识库最多 20 个，超出返回 HTTP 400 / <code>ParamValue.Error</code>。<br />非结构化知识库仅支持 <code>tags</code> 和 <code>meta</code> 键。<br />多个条件为 AND，与服务预设条件也为 AND，只能进一步收窄范围；<br />空数组或 <code>null</code> 不追加条件，也不清除预设条件。<br />元素字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[\{"tags":\["标签A","标签B"]}]</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>dense\_similarity\_top\_k</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库向量（稠密）检索初筛召回数（Replace）。 须为非负整数。</p></td><td style={{ verticalAlign: "top" }}><p><code>50</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>sparse\_similarity\_top\_k</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库关键词（稀疏）检索初筛召回数（Replace）。 须为非负整数。</p></td><td style={{ verticalAlign: "top" }}><p><code>30</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库重排模型配置（Replace），支持 <code>model\_name</code>、<code>rerank\_mode</code>、<code>rerank\_instruct</code>。 字段见<a href="/zh/model-studio/knowledgechat#section-rerank-settings">重排模型配置</a>。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"model\_name":"qwen3.7-text-rerank","rerank\_mode":"qa"}</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_min\_score</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>重排相似度最低分数阈值（Replace），范围 <code>\[0, 1]</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>0.3</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_top\_n</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库重排后保留的切片数量（Replace）。 须为正整数。</p></td><td style={{ verticalAlign: "top" }}><p><code>5</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>weight</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>多库融合时该知识库的权重（Replace）。 须大于 <code>0</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>1.0</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>credibility\_level</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>知识库可信度等级（Replace），取值 <code>low</code> / <code>medium</code> / <code>high</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>high</code></p></td></tr>
  </tbody>
</table>

### 重排模型配置 <span id="section-rerank-settings" />

以下字段适用于 `parameters.agent_options` 下的 `hybrid_rerank`、`session_file_search_config.rerank` 和 `kb_search_configs[].rerank`。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "27%" }} />

    <col style={{ width: "12%" }} />

    <col style={{ width: "9%" }} />

    <col style={{ width: "43%" }} />

    <col style={{ width: "9%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>model\_name</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>多库混排模型名称（如 <code>qwen3.7-text-rerank</code>、<code>qwen3-rerank</code>、<code>qwen3-vl-rerank</code> 等）。</p></td><td style={{ verticalAlign: "top" }}><p><code>qwen3-rerank</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_mode</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>混排模式：<code>qa</code>（问答模式）/ <code>similar</code>（相似模式）/ <code>custom</code>（自定义指令）。</p></td><td style={{ verticalAlign: "top" }}><p><code>qa</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_instruct</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>自定义混排指令，仅在 <code>rerank\_mode</code> 为 <code>custom</code> 时生效。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
  </tbody>
</table>

### 按文档标签过滤 <span id="section-tag-filtering" />

在 `parameters.agent_options.kb_search_configs` 中为指定知识库传入 `search_filters`，可在问答时按文档标签动态收窄检索范围。

字段定义见 [`kb_search_configs[]`](#section-kb-search-configs)。

以下仅展示 `parameters` 片段，`input` 和 `stream` 按完整示例传入。将 `agent_id` 替换为问答服务 ID，`id` 替换为该服务已绑定的知识库 ID：

```json
{
  "parameters": {
    "agent_options": {
      "agent_id": "aid-xxxxxxxxxxxxxxxx",
      "kb_search_configs": [
        {
          "id": "kb_xxxxxxxx",
          "search_filters": [
            {"tags": ["标签A", "标签B"]}
          ]
        }
      ]
    }
  }
}
```

<Note>
  - `search_filters` 必须放在 `kb_search_configs` 元素内，不能放在请求顶层；顶层传入会被忽略。`id` 对应的知识库未绑定到当前问答服务时，请求返回 HTTP 400，错误码为 `ParamValue.Error`。
  - 文档搜索等非结构化知识库仅支持 `tags` 和 `meta` 键。`tags` 的值必须为数组，不能传入标量；传入标量时可能返回空检索结果，不能依赖接口报错发现该问题。每个知识库的 `search_filters` 最多包含 20 个过滤条件。
  - 同一条件中的多个标签为 OR 关系，切片命中任意一个标签即可通过；多个过滤条件之间为 AND 关系。例如，`[{"tags": ["标签A", "标签B"]}]` 表示命中任意一个标签，`[{"tags": ["标签A"]}, {"tags": ["标签B"]}]` 表示同时包含两个标签。
  - 问答服务中预设的过滤条件与本次 chat 请求传入的过滤条件按 AND 关系共同生效，请求时条件只能进一步收窄检索范围。预设条件可通过控制台或 Agent 创建、更新 API 配置。请求时传入 `search_filters: []` 或 `search_filters: null` 等同于不追加条件，不会清除服务预设条件。
</Note>

## 响应参数 <span id="section-response-parameters-title" />

<strong>顶层字段</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "28%" }} /><col style={{ width: "15%" }} /><col style={{ width: "57%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>output</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>模型输出。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>output.request\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>业务侧自定义请求 ID（与请求 <code>input.request\_id</code> 对应）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>output.choices</p></td><td style={{ verticalAlign: "top" }}><p>array\<object></p></td><td style={{ verticalAlign: "top" }}><p>模型输出信息，长度恒为 1。结构见下表。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>code</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>状态码，成功为 <code>200</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>状态信息，成功为 <code>Success</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>request\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>请求 ID（DashScope 平台级，全流不变）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>usage</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>用量统计（<code>input\_tokens</code> / <code>output\_tokens</code> / <code>total\_tokens</code> / <code>cached\_tokens</code>）。仅出现在 <code>tool\_calling</code> 与 <code>generation\_end</code> 等结算帧，普通流式片段不携带。<code>cached\_tokens</code> 为本次请求命中上下文缓存的输入 tokens，是多轮模型调用的累计值，开启方式见<a href="/zh/model-studio/knowledgechat#section-context-cache-title">上下文缓存</a>。</p></td></tr></tbody></table>

<strong>output.choices\[] 结构</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "28%" }} /><col style={{ width: "15%" }} /><col style={{ width: "57%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>message</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>一条消息，包含模型回复的内容、工具调用信息和当前所处阶段。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.role</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>角色：<code>user</code>、<code>assistant</code>、<code>tool</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.content</p></td><td style={{ verticalAlign: "top" }}><p>string\\|array</p></td><td style={{ verticalAlign: "top" }}><p>生成内容/工具返回内容。<code>planning</code> 阶段为规划文本流，<code>generating</code> 阶段为回答文本流，边界帧可为空字符串。也可是多模态数组。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>本次 run 的唯一 ID（如 <code>run--xxxx</code>），同一轮内不变。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.type</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>消息类型：<code>ai</code>（assistant 帧，含思考/planning/生成）、<code>tool</code>（工具返回帧）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.tool\_calls</p></td><td style={{ verticalAlign: "top" }}><p>array\<object></p></td><td style={{ verticalAlign: "top" }}><p>工具调用信息。仅 <code>tool\_calling</code> 帧携带，其余为 <code>\[]</code>。每个元素含 <code>index</code> / <code>id</code> / <code>type</code>(固定 <code>function</code>) / <code>function.name</code> / <code>function.arguments</code>（JSON 字符串，需二次解析）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.tool\_call\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>工具返回帧：对应 <code>tool\_calls\[].id</code>，用于关联触发帧与返回帧。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.additional\_kwargs</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>附加参数。assistant 帧为 <code>\{}</code>；tool 帧携带 <code>extra\_json</code>，为工具返回的结构化结果（检索类工具为 <code>docs</code> 切片数组）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.extra</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>步骤状态信息。见下表。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message.response\_metadata</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>请求模型调用详细信息。边界帧携带 <code>agent\_name</code>、<code>request\_id</code>，有时含 <code>model\_name</code>、<code>finish\_reason</code>；普通片段为 <code>\{}</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>finish\_reason</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>生成结束原因，仅尾包输出 <code>stop</code>；流式片段为 <code>""</code>。</p></td></tr></tbody></table>

<strong>message.extra 结构</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "25%" }} /><col style={{ width: "15%" }} /><col style={{ width: "60%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>group</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>大阶段：<code>planning</code>（规划阶段，包含开始和结束事件）、<code>generating</code>（生成阶段，包含开始和结束事件）。工具调用时大阶段还是 <code>planning</code>，只是细分步骤变成 <code>tool\_calling</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>step</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>当前步骤：<code>planning</code>、<code>tool\_calling</code>、<code>generating</code>。<code>step\_change</code> 有时可能不返回，建议以 <code>step</code> 为准。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>step\_change</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>步骤变化事件：<code>plan\_start</code> / <code>plan\_end</code> / <code>tool\_calling</code> / <code>tool\_return</code> / <code>generation\_start</code> / <code>generation\_end</code>，或空（进行中）。空包时可能不存在。</p></td></tr></tbody></table>

<strong>执行阶段（group）</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "30%" }} /><col style={{ width: "70%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>group</p></th><th style={{ verticalAlign: "top" }}><p>说明</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>planning</p></td><td style={{ verticalAlign: "top" }}><p>规划中，包含 start 和 end 事件。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>generating</p></td><td style={{ verticalAlign: "top" }}><p>生成中，包含 start 和 end 事件。</p></td></tr></tbody></table>

<strong>当前步骤（step）</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "30%" }} /><col style={{ width: "70%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>step</p></th><th style={{ verticalAlign: "top" }}><p>说明</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>planning</p></td><td style={{ verticalAlign: "top" }}><p>规划中。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>tool\_calling</p></td><td style={{ verticalAlign: "top" }}><p>工具调用中（此时 <code>group</code> 仍为 <code>planning</code>）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>generating</p></td><td style={{ verticalAlign: "top" }}><p>生成中。</p></td></tr></tbody></table>

<strong>步骤变化事件（step\_change）</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "18%" }} /><col style={{ width: "18%" }} /><col style={{ width: "18%" }} /><col style={{ width: "46%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>step</p></th><th style={{ verticalAlign: "top" }}><p>step\_change</p></th><th style={{ verticalAlign: "top" }}><p>事件</p></th><th style={{ verticalAlign: "top" }}><p>说明</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>planning</p></td><td style={{ verticalAlign: "top" }}><p>plan\_start</p></td><td style={{ verticalAlign: "top" }}><p>开始规划</p></td><td style={{ verticalAlign: "top" }}><p><code>step</code> 变为 <code>planning</code>，后续 <code>content</code> 为规划内容。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>planning</p></td><td style={{ verticalAlign: "top" }}><p>空</p></td><td style={{ verticalAlign: "top" }}><p>规划中</p></td><td style={{ verticalAlign: "top" }}><p><code>content</code> 为规划文本流。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>planning</p></td><td style={{ verticalAlign: "top" }}><p>plan\_end</p></td><td style={{ verticalAlign: "top" }}><p>结束规划</p></td><td style={{ verticalAlign: "top" }}><p><code>step</code> 即将变化，事件发生时仍为 <code>planning</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>tool\_calling</p></td><td style={{ verticalAlign: "top" }}><p>tool\_calling</p></td><td style={{ verticalAlign: "top" }}><p>工具调用</p></td><td style={{ verticalAlign: "top" }}><p>抛出完整 <code>tool\_calls</code>（含工具名与参数），携带本轮 <code>usage</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>tool\_calling</p></td><td style={{ verticalAlign: "top" }}><p>tool\_return</p></td><td style={{ verticalAlign: "top" }}><p>工具返回</p></td><td style={{ verticalAlign: "top" }}><p><code>role</code> 为 <code>tool</code>，<code>content</code> 为返回摘要，<code>additional\_kwargs.extra\_json</code> 为结构化返回（检索类即 <code>docs</code>）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>generating</p></td><td style={{ verticalAlign: "top" }}><p>generation\_start</p></td><td style={{ verticalAlign: "top" }}><p>开始生成</p></td><td style={{ verticalAlign: "top" }}><p>后续 <code>content</code> 为最终回答文本流。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>generating</p></td><td style={{ verticalAlign: "top" }}><p>空</p></td><td style={{ verticalAlign: "top" }}><p>生成中</p></td><td style={{ verticalAlign: "top" }}><p><code>content</code> 为回答文本流。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>generating</p></td><td style={{ verticalAlign: "top" }}><p>generation\_end</p></td><td style={{ verticalAlign: "top" }}><p>结束生成</p></td><td style={{ verticalAlign: "top" }}><p><code>finish\_reason</code> 为 <code>stop</code>，携带最终 <code>usage</code>。</p></td></tr></tbody></table>

<strong>工具清单</strong>

模型在工具调用阶段会从以下工具里选用，工具名放在 `tool_calls[].function.name`。`arguments` 是一段 JSON 字符串，需要再解析一次才能拿到具体参数；工具的返回结果放在 `tool_return` 帧的 `additional_kwargs.extra_json.docs` 里。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "22%" }} /><col style={{ width: "22%" }} /><col style={{ width: "26%" }} /><col style={{ width: "30%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>function.name</p></th><th style={{ verticalAlign: "top" }}><p>工具</p></th><th style={{ verticalAlign: "top" }}><p>arguments</p></th><th style={{ verticalAlign: "top" }}><p>返回 docs\[]</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>semantic\_search</p></td><td style={{ verticalAlign: "top" }}><p>知识库搜索</p></td><td style={{ verticalAlign: "top" }}><p>\{"query", "target\_ids"}</p></td><td style={{ verticalAlign: "top" }}><p>命中切片数组，含正文与多维得分。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>obtain\_file</p></td><td style={{ verticalAlign: "top" }}><p>获取文件完整内容</p></td><td style={{ verticalAlign: "top" }}><p>\{"file\_id", "max\_tokens"}</p></td><td style={{ verticalAlign: "top" }}><p>文件级信息（含 Markdown 预签 URL），全文在 <code>message.content</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>execute\_sql</p></td><td style={{ verticalAlign: "top" }}><p>执行 SQL 查询（NL2SQL）</p></td><td style={{ verticalAlign: "top" }}><p>\{"sql", "knowledge\_base\_id"}</p></td><td style={{ verticalAlign: "top" }}><p>SQL 结果行，每行 = <code>\_citation\_index</code> + 查询列字段。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>section\_browse</p></td><td style={{ verticalAlign: "top" }}><p>章节检索</p></td><td style={{ verticalAlign: "top" }}><p>\{"knowledge\_base\_id", "file\_id", "section\_path"}</p></td><td style={{ verticalAlign: "top" }}><p>章节预览（前 300 字）。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>section\_peruse</p></td><td style={{ verticalAlign: "top" }}><p>章节精读</p></td><td style={{ verticalAlign: "top" }}><p>\{"knowledge\_base\_id", "file\_id", "section\_path", "max\_tokens"}</p></td><td style={{ verticalAlign: "top" }}><p>章节完整内容。</p></td></tr></tbody></table>

<Note>
  `max_tokens`（`obtain_file` / `section_peruse`）为字符串形式的数字，如 `"989482"`。`target_ids` / `knowledge_base_id` 即知识库（pipeline）ID；`section_path` 由`>` 分隔层级，例如：`开放接口文档>接口调用说明`。一次请求中多个工具可串联调用（如 `semantic_search` 定位文件 → `obtain_file` 取全文）。
</Note>

## 上下文缓存 <span id="section-context-cache-title" />

问答链路已适配模型侧的上下文缓存（KV Cache）：多轮对话与多轮工具调用中请求前缀保持稳定，命中部分的输入 Token 按折扣价计费，且首包延迟降低。缓存分为隐式、显式两种模式，<strong>同一请求只生效一种</strong>：

|         | 隐式缓存                 | 显式缓存                              |
| ------- | -------------------- | --------------------------------- |
| 如何启用    | 模型支持则默认生效，无需配置，也无法关闭 | 请求中传 `enable_cache_control: true` |
| 命中确定性   | 不确定，由系统自动识别公共前缀      | 确定性命中（前缀一致即命中）                    |
| 创建缓存计费  | 输入单价 100%（无额外开销）     | 输入单价 125%                         |
| 命中缓存计费  | 输入单价 20%             | 输入单价 10%                          |
| 缓存有效期   | 不确定，系统定期清理           | 5 分钟，每次命中后重置                      |
| 最小可缓存长度 | 1024 Token           | 1024 Token                        |

<Note>
  计费比例与有效期以百炼官方文档[上下文缓存](https://help.aliyun.com/zh/model-studio/context-cache)、[显式缓存最佳实践](https://help.aliyun.com/zh/model-studio/explicit-cache-guide)及控制台账单为准。内部实测隐式缓存命中率约为显式缓存的 75%，仅供参考，非官方指标。
</Note>

### 开启显式缓存 <span id="section-context-cache-enable-explicit" />

在 `parameters.agent_options` 中增加 `enable_cache_control` 即可，默认 `false`，其余参数保持不变：

```bash
curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/knowledge/chat" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "input": {
      "messages": [
        {"role": "user", "content": "这几款酒的产区分别是什么？"}
      ]
    },
    "parameters": {
      "agent_options": {
        "agent_id": "aid-xxxxxxxxxxxxxxxx",
        "enable_cache_control": true
      }
    },
    "stream": true
  }'
```

### 模型支持 <span id="section-context-cache-model-support" />

两种缓存的模型支持范围不同。默认使用服务已配置的模型，也支持通过 `parameters.agent_options.agent_model` 在线切换，能用哪种缓存取决于本次请求实际使用的模型：

| 模型                | 显式缓存 | 隐式缓存 |
| ----------------- | ---- | ---- |
| qwen3.8-max（当前默认） | 支持   | 支持   |
| qwen3.8-flash     | 支持   | 支持   |
| qwen4-max         | 支持   | 支持   |
| qwen3.7-plus      | 支持   | 支持   |
| qwen3.6-plus      | 支持   | 不支持  |

<Warning>
  可选模型中仅 qwen3.6-plus **不支持隐式缓存**：服务运行在该模型上时，不传 `enable_cache_control` 没有任何缓存生效，`cached_tokens` 会一直为 0，这是模型侧能力限制而非接口异常。要获得缓存收益（降本 + 降首包延迟）需开启显式缓存；服务运行在其他模型上时，不开启才有隐式缓存兜底。模型支持列表以[显式缓存官方文档](https://help.aliyun.com/zh/model-studio/explicit-cache-guide)的“支持的模型”章节为准。
</Warning>

### 适用场景 <span id="section-context-cache-scenarios" />

缓存收益分两类场景，**单请求内的收益比跨请求更稳定、更显著**。

**强烈推荐：单请求内多次检索与思考**。一次提问触发多轮工具调用（多次 `semantic_search` / `execute_sql` / 章节浏览 + 中间思考）时，缓存断点会随每轮新增的工具结果向后移动，上一轮的完整上下文（含检索结果）成为下一轮的稳定前缀。问题越复杂、检索轮次越多、检索结果越长，节省越明显，且不受 5 分钟有效期和跨请求前缀变化的影响。

**推荐：跨请求复用**：

| 场景                       | 原因                                             |
| ------------------------ | ---------------------------------------------- |
| 多轮连续对话                   | 从第二轮起可命中上一轮的完整历史前缀，对话越长收益越大                    |
| 长 System Prompt / 大表结构场景 | 结构化知识库的表结构会拼进 system prompt，体积大且会话内稳定，是理想的缓存内容 |
| 同一份长文档 / 会话文件的反复追问       | 稳定前缀占比高，一次创建多次命中                               |
| 对延迟敏感、要求命中确定性的业务         | 显式缓存是确定性命中，不受后端资源调度影响                          |

成本盈亏判断：显式缓存首次写入多付 25%，之后每次命中省 90%，**只要发生至少一次命中，总成本就低于不用缓存**。

**不建议开启（开了也没收益，甚至更贵）**：

| 场景                  | 原因                                            |
| ------------------- | --------------------------------------------- |
| 一次性单轮短问答            | 只创建、不命中，白付 25% 创建溢价                           |
| 前缀不足 1024 Token     | 达不到最小缓存长度，不会产生缓存                              |
| 请求间隔超过 5 分钟的低频调用    | 显式缓存 5 分钟过期，下次请求必然重新创建                        |
| 多模态文档场景的跨请求复用       | 图片内容块参与前缀计算，跨请求容易因图片块变化而缓存失效；此类场景建议只指望单请求内的收益 |
| 每次会话都换知识库 / 换问答服务配置 | 前缀（含表结构、知识库信息）不同，无法复用                         |

<Note>
  上述“不建议”仅指显式缓存收益不划算。若服务运行在 qwen3.6-plus 上（不支持隐式缓存），不开启 `enable_cache_control` 并不会退化成隐式缓存兜底，而是完全没有缓存。若这些场景仍希望有一定缓存收益，可评估后照常开启。
</Note>

### 查看缓存命中 <span id="section-context-cache-observe" />

响应终结帧 `usage` 中的 `cached_tokens` 即本次请求命中缓存的输入 Token 数：

```json
{
  "usage": {
    "input_tokens": 12345,
    "output_tokens": 678,
    "total_tokens": 13023,
    "cached_tokens": 9800
  }
}
```

- `cached_tokens` 是本次请求内**多轮模型调用的累计值**；
- 会话首次请求 `cached_tokens` 必然为 0：首次只创建缓存，尚无可命中的内容，属预期行为；
- 从第二轮起应观察到 `cached_tokens` 大于 0，且随对话历史增长而增大。

### 注意事项 <span id="section-context-cache-notes" />

1. **两种缓存互斥**：传了 `enable_cache_control: true` 即走显式缓存，不再走隐式缓存。qwen3.6-plus 上不存在隐式缓存，服务运行在该模型上时不开启就是无缓存，而非“退化成隐式”。
2. **首轮无命中是正常的**：任何缓存首次都需要先创建，`cached_tokens=0` 不代表功能异常。
3. **显式缓存 5 分钟有效期**：每次命中会重置为 5 分钟；用户长时间不发问，下一次请求会重新创建缓存。
4. **工具定义变化会导致缓存失效**：工具定义作为 system prompt 的一部分参与缓存计算。结构化知识库携带 `search_filters` 时会屏蔽 `execute_sql` 工具——同一会话中 filter 时有时无会改变工具列表，进而导致 system 前缀无法命中。建议同一会话内保持 `kb_search_configs` 稳定。
5. **前缀必须逐字节稳定**：修改知识库绑定、变更问答服务配置（如自定义指令、会话文件开关），或在多轮会话中通过在线参数干预频繁切换 `agent_model`、`user_system_prompt`、`kb_search_configs` 等，都会改变前缀，缓存需重新创建。建议在同一开启显式缓存的多轮会话内保持这些参数稳定。
6. **多模态场景跨请求命中不稳定**：带图片输入时图片内容块参与前缀计算，跨请求前缀容易不一致导致缓存失效；这类场景的收益主要来自单请求内的多轮检索，不应按跨请求命中来估算。
7. **超长多轮存在回溯上限**：缓存匹配从断点向前回溯最多 20 个 content 块，单轮产生大量消息（多次工具调用 + 图片块）的极端情况下可能超出回溯范围而无法命中。
8. **缓存按账号与模型隔离**：不同账号之间、同账号不同模型之间的缓存均不共享。
9. **`input_tokens` ≠ 创建 + 命中**：后端会在提示词之后追加少量 Token（通常 10 以内），计入总输入但不计入缓存统计。

### 验证缓存效果 <span id="section-context-cache-verify" />

1. 在请求中加上 `enable_cache_control: true`，用一个会触发多轮检索的复杂问题跑一次，观察终结帧 `cached_tokens` 是否大于 0；
2. 再用同一会话连续追问 2-3 轮（间隔控制在 5 分钟内），观察 `cached_tokens` 是否随历史增长而增大，并对比首包延迟；
3. 与不传该参数的同样请求做 A/B 对比（默认模型下基线应为 `cached_tokens=0`），按“适用场景”的判据决定是否常态开启。

## 企业版知识库 ACL <span id="h-ragapi-knowledge-chat-acl" />

企业版知识库（`enterprise-pro`）支持文档级权限过滤。通过请求头 `X-DashScope-Rag-IdentityTags` 传入用户身份标签，值为 JSON 数组字符串，例如 `["u:dtalk:10086","d:dtalk:4521"]`。Agent 在问答过程中每次检索都按同一身份过滤，无权文档不会进入模型上下文。

- 身份标签必须由业务服务端构造并注入，不能由终端拼接。
- 不传身份标签时按公开身份处理，只能命中公开文档。
- 对非企业版知识库传入身份标签会返回 `AclNotEnabled`。

将 `{workspaceId}` 替换为业务空间 ID，`parameters.agent_options.agent_id` 替换为已发布的问答服务 ID。以下示例以钉钉用户 `10086` 和所属部门 `4521` 的身份发起问答，使用 `-N` 逐帧查看 SSE 响应：

```bash
curl -N -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/knowledge/chat" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
  -H "Content-Type: application/json" \
  -H "Accept: text/event-stream" \
  -H 'X-DashScope-Rag-IdentityTags: ["u:dtalk:10086","d:dtalk:4521"]' \
  -d '{
    "input": {
      "messages": [{"role": "user", "content": "项目报销由谁审批？"}]
    },
    "parameters": {
      "agent_options": {"agent_id": "aid-xxxxxxxxxxxxxxxx"}
    },
    "stream": true
  }'
```

详见[企业版知识库 ACL](/zh/model-studio/rag-acl)和[ACL 端到端实践](/zh/model-studio/rag/acl-best-practice)。

## 错误码 <span id="section-error-codes-title" />

SSE 流式响应中，错误以 `event: error` 帧返回（`data:` 后为错误 JSON，含 `code` / `message` / `request_id`）。鉴权失败在 HTTP 层返回。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "12%" }} /><col style={{ width: "28%" }} /><col style={{ width: "60%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>HTTP 状态码</p></th><th style={{ verticalAlign: "top" }}><p>错误码</p></th><th style={{ verticalAlign: "top" }}><p>说明</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>400</p></td><td style={{ verticalAlign: "top" }}><p><code>ParamField.Error</code></p></td><td style={{ verticalAlign: "top" }}><p>字段类型不匹配或超出范围，例如 <code>temperature</code> 不在 <code>\[0.0, 2.0]</code>、<code>max\_completion\_tokens \<= 0</code>、<code>session\_file\_max\_parse\_length \<= 0</code>，或向布尔开关、提示词等非空字段传入了 <code>null</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>400</p></td><td style={{ verticalAlign: "top" }}><p><code>ParamValue.Error</code></p></td><td style={{ verticalAlign: "top" }}><p>请求参数业务校验失败，例如 <code>agent\_model</code> 不在支持列表、知识库未绑定到当前问答服务、<code>kb\_search\_configs\[].id</code> 重复、单库调优字段值非法，或单个知识库的 <code>search\_filters</code> 超过 20 个过滤条件。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>401</p></td><td style={{ verticalAlign: "top" }}><p>InvalidApiKey</p></td><td style={{ verticalAlign: "top" }}><p>鉴权失败，API Key 无效或缺失。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>500</p></td><td style={{ verticalAlign: "top" }}><p>AgentApp.NotFound</p></td><td style={{ verticalAlign: "top" }}><p>Agent 不存在或未发布等服务端错误，以 SSE error 帧返回。</p></td></tr></tbody></table>

## 示例 <span id="section-examples-title" />

以下示例向已发布的知识问答服务提问“什么是百炼知识库？”，`agent_id` 替换为实际问答服务 ID。

### cURL <span id="section-examples-curl" />

```bash
curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/knowledge/chat" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
  -H "Content-Type: application/json" \
  -H "Accept: text/event-stream" \
  -d '{
    "input": {
      "messages": [
        {"role": "user", "content": [{"type": "text", "text": "什么是百炼知识库？"}]}
      ]
    },
    "parameters": {
      "agent_options": {
        "agent_id": "aid-xxxxxxxxxxxxxxxx"
      }
    },
    "stream": true
  }'
```

### 在线干预模型、推理参数与单库检索调优

```bash
curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/knowledge/chat" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
  -H "Content-Type: application/json" \
  -H "Accept: text/event-stream" \
  -d '{
    "input": {
      "messages": [
        {"role": "user", "content": "总结 2026 年差旅报销标准"}
      ]
    },
    "parameters": {
      "agent_options": {
        "agent_id": "aid-xxxxxxxxxxxxxxxx",
        "agent_model": "qwen3.8-flash",
        "enable_thinking": false,
        "enable_temperature": true,
        "temperature": 0.1,
        "enable_max_completion_tokens": true,
        "max_completion_tokens": 512,
        "user_system_prompt": "请使用简洁的条目化 Markdown 回复。",
        "enable_citation": true,
        "rerank_top_n": 5,
        "kb_search_configs": [
          {
            "id": "kb_xxxxxxxx",
            "dense_similarity_top_k": 30,
            "rerank_min_score": 0.3,
            "rerank_top_n": 3,
            "search_filters": [
              {"tags": ["2026版", "财务制度"]}
            ]
          }
        ]
      }
    },
    "stream": true
  }'
```

### Python <span id="section-examples-python" />

```python expandable
import os
import requests

resp = requests.post(
    "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/knowledge/chat",
    headers={
        "Authorization": f"Bearer {os.getenv('DASHSCOPE_API_KEY')}",
        "Content-Type": "application/json",
        "Accept": "text/event-stream",
    },
    json={
        "input": {
            "messages": [
                {"role": "user", "content": [{"type": "text", "text": "什么是百炼知识库？"}]}
            ]
        },
        "parameters": {
            "agent_options": {
                "agent_id": "aid-xxxxxxxxxxxxxxxx"
            }
        },
        "stream": True,
    },
    stream=True,
)
for line in resp.iter_lines():
    if line:
        print(line.decode())
```
