> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 知识检索

> 跨多个知识库执行联合语义检索，返回按相关性排序的切片。

<meta property="og:title" content="知识检索" />

## 接口说明 <span id="section-interface-description-title" />

- <strong>权限要求</strong>：调用本接口需提供阿里云百炼 API Key及业务空间。在控制台 [API Key 页面](https://bailian.console.aliyun.com/?tab=model#/api-key)及[业务空间管理](https://bailian.console.aliyun.com/cn-beijing?tab=globalset#/efm/business_management)获取。
- <strong>调用方式</strong>：HTTP REST，`POST` + `application/json`。Base URL 为 `https://{workspaceId}.cn-beijing.maas.aliyuncs.com`，其中 `{workspaceId}` 为业务空间 ID。
- <strong>前置条件</strong>：调用前须在百炼控制台[知识检索服务页面](https://bailian.console.aliyun.com/cn-beijing/rag/retrieval/list)创建并发布[知识检索](/zh/model-studio/rag-knowledge-retrieval)服务，获取 `agent_id`。调用默认沿用已发布服务配置；如需按请求调整，见[在线参数干预](#section-online-param-override)。未发布的服务返回 `RagAgentNotExist`。
- <strong>限流</strong>：按实例绑定的知识库（pipeline）维度限流；绑定多个知识库时，取其中最低并发能力。标准版固定为 1 QPS（每 10 秒最多 10 次请求）；旗舰版和企业版均可配置 1–200 RCU，1 RCU = 50 QPS。触发限流返回 HTTP 429，错误码 `THROTTLING.pipelineQPSLimit`，请稍后重试。完整规则见[限流](/zh/model-studio/rag-api-rate-limits)。

## 请求语法 <span id="section-request-syntax-title" />

```plaintext
POST /api/v1/indices/knowledge/search HTTP/1.1
Host: {workspaceId}.cn-beijing.maas.aliyuncs.com
Authorization: Bearer <API-Key>
Content-Type: application/json
```

## 在线参数干预 <span id="section-online-param-override" />

调用已发布的知识检索服务（传入 `agent_id`）时，无需重新编辑和发布服务配置，即可在单次请求中动态调整检索与重排策略。

| 参数类型                                                                                            | 合并语义                | 说明                                                              |
| ----------------------------------------------------------------------------------------------- | ------------------- | --------------------------------------------------------------- |
| **顶层策略参数**（`enable_kb_router`、`kb_router_model`、`intent_prompt`、`hybrid_rerank`、`rerank_top_n`） | **Replace（覆盖）**     | 优先级：**本次请求传入（非 `null`） > 服务已发布配置 > 平台默认值**。未传或传 `null` 时沿用服务配置。 |
| **单库检索调优参数**（`kb_search_configs[]` 内除 `id`、`search_filters` 外的调优字段）                             | **Replace（字段级覆盖）**  | 按已绑定知识库 `id` 精确匹配后覆盖对应字段；未提及的知识库或未传/传 `null` 的字段自动保留服务配置。       |
| **单库过滤条件**（`kb_search_configs[].search_filters`）                                                | **AND-merge（追加收窄）** | 追加到服务已配置过滤条件末尾共同生效，只能收窄范围；传入 `[]` 或 `null` 不会清空服务预设过滤条件。        |

<Note>
  - **适用范围**：Wiki 检索以 `search_filters`（`page_type` / `folder_id` / `category_path`）过滤为主，向量切片调优参数不适用于 Wiki 检索。
  - **安全边界**：`kb_search_configs[].id` 必须属于服务已绑定的知识库，不可在线新增未绑定知识库，且同一请求中不可重复；`name`、`desc` 等元信息字段传入会被忽略。
  - **全局 `hybrid_rerank` 联动**：当生效的 `hybrid_rerank` 包含非空 `model_name` 时，全局混排模型会统一覆盖各单库的 `rerank` 配置（单库传入的 `rerank` 不生效），且各知识库的单库 `rerank_top_n` 自动不超过有效顶层 `rerank_top_n`（取二者较小值）。
  - **`kb_router_model` 校验**：在线指定 `kb_router_model` 须为非空字符串且在平台路由模型白名单内，否则返回 `InvalidParameter`。
  - **`null` 值约定**：上述在线覆盖字段显式传 `null` 均视为未传，沿用服务已发布配置，不会清空离线值。
</Note>

## 请求参数 <span id="section-request-parameters-title" />

- **服务检索与在线干预**：`agent_id` 必填，默认沿用控制台已发布服务的检索策略；未发布时返回 `RagAgentNotExist`。`agent_version` 不传时使用当前已发布版本。支持在单次请求中动态覆盖路由、混排、单库召回与重排等参数，详见[在线参数干预](#section-online-param-override)。
- **查询意图**：向量检索的 `query` 与 `images` 至少传入一个。`query` 不超过 4500 UTF-8 字节；`images` 最多 10 项，检索时使用第一张图片，纯图片检索仅支持已开启图片抽取的知识库。
- **多轮对话历史**：支持传入 `query_history` 辅助多轮 Query 改写（默认最多 60 条消息 / 30 轮对话），每项仅允许 `role`（`user` / `assistant`）和 `content` 两个字段；在知识库开启 Query 改写（`enable_rewrite: true`）时生效。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "22.64%" }} />

    <col style={{ width: "11.82%" }} />

    <col style={{ width: "10.84%" }} />

    <col style={{ width: "40.47%" }} />

    <col style={{ width: "14.23%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>agent\_id</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>知识检索服务 ID，不是知识库 ID，可通过<a href="/zh/model-studio/rag-api-agent-list">查询 Agent 列表</a>获取。<br />使用该服务的检索策略；<br />检索类型在创建时确定，调用时不可切换。<br />Wiki 服务须用 <code>agent\_scene=search</code> + <code>search\_type=wiki</code> 查询，不能使用普通 <code>chunk</code> 检索服务 ID 代替。</p></td><td style={{ verticalAlign: "top" }}><p><code>aid-xxxxxxxxxxxxxxxx</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>query</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>条件必填</p></td><td style={{ verticalAlign: "top" }}><p>用于检索的文本。长度不超过 4500 UTF-8 字节。默认 <code>""</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>推荐一件适合秋冬的运动夹克</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>query\_history</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<object></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>多轮对话历史，用于辅助多轮 Query 改写；在知识库开启 Query 改写（<code>enable\_rewrite: true</code>）时生效。默认最多 60 条消息（30 轮对话）。元素字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[\{"role":"user","content":"推荐运动夹克"}]</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>images</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<string></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>图片 URL 数组，图片须可通过公网访问。最多 10 项，检索时使用第一张图片。默认 <code>\[]</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[]</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>agent\_version</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>知识检索服务的版本。与 <code>agent\_id</code> 配合使用；不传时使用当前已发布版本。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_kb\_router</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启知识库路由（Replace 覆盖服务配置；传 <code>null</code> 沿用服务配置）。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>kb\_router\_model</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>知识库路由模型名称（Replace）。须为非空字符串且在平台白名单内，否则返回 <code>InvalidParameter</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>qwen3.7-plus</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>intent\_prompt</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>自定义知识库路由意图识别提示词（Replace；传 <code>null</code> 沿用服务配置）。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>hybrid\_rerank</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>全局多库混合重排配置（Replace；传 <code>null</code> 沿用服务配置）。<code>model\_name</code> 非空时覆盖各单库 <code>rerank</code>。子字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"model\_name":"qwen3.7-text-rerank","rerank\_mode":"qa"}</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_top\_n</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>混排后最终返回的切片总数量（Replace）。默认范围 <code>\[1, 20]</code>（以平台配额上限为准）。全局 <code>hybrid\_rerank</code> 生效时，各单库 <code>rerank\_top\_n</code> 同步受此上限约束。</p></td><td style={{ verticalAlign: "top" }}><p><code>10</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>kb\_search\_configs</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<object></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库级过滤条件与检索调优配置。每个元素对应一个已绑定知识库。元素字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[\{"id":"kb\_product\_001","rerank\_top\_n":5,"search\_filters":\[\{"tags":\["秋冬","…</code></p></td></tr>
  </tbody>
</table>

<strong>`query_history[]` 元素</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "22.64%" }} />

    <col style={{ width: "11.82%" }} />

    <col style={{ width: "10.84%" }} />

    <col style={{ width: "40.47%" }} />

    <col style={{ width: "14.23%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>role</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>消息角色，仅允许 <code>user</code> 或 <code>assistant</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>user</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>content</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>消息文本内容。元素仅允许包含 <code>role</code> 和 <code>content</code> 两个字段，传入其他字段返回 <code>InvalidParameter</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>推荐一件运动夹克</code></p></td></tr>
  </tbody>
</table>

<strong>`hybrid_rerank` 子字段</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "22.64%" }} />

    <col style={{ width: "11.82%" }} />

    <col style={{ width: "10.84%" }} />

    <col style={{ width: "40.47%" }} />

    <col style={{ width: "14.23%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>model\_name</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>全局混排模型名称（如 <code>qwen3.7-text-rerank</code>、<code>qwen3-rerank</code>、<code>qwen3-rerank-hybrid</code>、<code>qwen3-vl-rerank</code>）。传入非空值时覆盖各知识库的单库 <code>rerank</code> 配置；传空串表示关闭全局混排，改由各单库独立排序。</p></td><td style={{ verticalAlign: "top" }}><p><code>qwen3.7-text-rerank</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_mode</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>混排模式取值：<br />1. <code>qa</code>（问答模式）<br />2. <code>similar</code>（相似模式）<br />3. <code>custom</code>（自定义高级模式）</p></td><td style={{ verticalAlign: "top" }}><p><code>qa</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_instruct</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>自定义混排指令，仅在 <code>rerank\_mode</code> 为 <code>custom</code> 时生效，最长 500 字符。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
  </tbody>
</table>

### kb\_search\_configs <span id="section-kb-search-configs" />

通过 `kb_search_configs` 为每个已绑定的知识库收窄检索范围或调整检索参数。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "22.64%" }} />

    <col style={{ width: "11.82%" }} />

    <col style={{ width: "10.84%" }} />

    <col style={{ width: "40.47%" }} />

    <col style={{ width: "14.23%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>id</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>是</p></td><td style={{ verticalAlign: "top" }}><p>知识库 ID，必填且非空，须属于该服务绑定的知识库。同一请求的 <code>kb\_search\_configs</code> 中不可重复。</p></td><td style={{ verticalAlign: "top" }}><p><code>kb\_product\_001</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>search\_filters</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<object></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>过滤条件数组（<strong>AND-merge</strong>），每个元素是一个 JSON 条件对象，各元素按 AND 组合。<br />请求中的条件追加到服务配置的条件之后，不替换已有条件；传入 <code>\[]</code> 或 <code>null</code> 不清空服务预设条件。<br />每个知识库合并后的数组序列化长度不超过 80000 UTF-8 字节。<br />过滤语法见下文。</p></td><td style={{ verticalAlign: "top" }}><p><code>\[\{"tags":\["秋冬","运动"]}]</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>enable\_rewrite</code></p></td><td style={{ verticalAlign: "top" }}><p><code>boolean</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>是否开启该知识库的 Query 改写（Replace），常与 <code>query\_history</code> 配合使用。</p></td><td style={{ verticalAlign: "top" }}><p><code>true</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>dense\_similarity\_top\_k</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>初步向量（稠密）检索召回数量（Replace），默认范围 <code>\[0, 100]</code>（上限以平台/账号配置为准）。</p></td><td style={{ verticalAlign: "top" }}><p><code>50</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>sparse\_similarity\_top\_k</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>初步关键词（稀疏）检索召回数量（Replace），默认范围 <code>\[0, 100]</code>（上限以平台/账号配置为准）。</p></td><td style={{ verticalAlign: "top" }}><p><code>50</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank</code></p></td><td style={{ verticalAlign: "top" }}><p><code>object</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库重排模型配置（Replace）。当全局 <code>hybrid\_rerank</code> 生效（<code>model\_name</code> 非空）时该字段被忽略。子字段见下表。</p></td><td style={{ verticalAlign: "top" }}><p><code>\{"model\_name":"qwen3.7-text-rerank","rerank\_mode":"qa"}</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_min\_score</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>重排相似度最低分数阈值（Replace），范围 <code>\[0, 1]</code>，低于该阈值的切片将被过滤。</p></td><td style={{ verticalAlign: "top" }}><p><code>0.3</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_top\_n</code></p></td><td style={{ verticalAlign: "top" }}><p><code>integer</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库重排后保留的切片数量（Replace），默认范围 <code>\[1, 20]</code>；全局 <code>hybrid\_rerank</code> 生效时不超过顶层 <code>rerank\_top\_n</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>5</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>weight</code></p></td><td style={{ verticalAlign: "top" }}><p><code>number</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>多库融合时该知识库的权重（Replace），须大于 <code>0</code>（控制台通常配置 <code>0.5</code>～<code>2</code>，默认 <code>1</code>）。</p></td><td style={{ verticalAlign: "top" }}><p><code>1.5</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>credibility\_level</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>知识库可信度等级（Replace），取值 <code>low</code> / <code>medium</code> / <code>high</code>。</p></td><td style={{ verticalAlign: "top" }}><p><code>high</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>identity\_tags</code></p></td><td style={{ verticalAlign: "top" }}><p><code>array\<string></code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>该知识库的身份标签数组（Replace），用于按用户身份控制文档可见范围。<br />元素的取值与类型由知识库索引中已声明的字段确定；未为该知识库声明身份标签相关字段时，传入该参数不会生效。</p></td><td style={{ verticalAlign: "top" }}><p><code>\["engineering"]</code></p></td></tr>
  </tbody>
</table>

<strong>`kb_search_configs[].rerank` 子字段</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "22.64%" }} />

    <col style={{ width: "11.82%" }} />

    <col style={{ width: "10.84%" }} />

    <col style={{ width: "40.47%" }} />

    <col style={{ width: "14.23%" }} />
  </colgroup>

  <thead>
    <tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>必填</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th><th style={{ verticalAlign: "top" }}><p>示例</p></th></tr>
  </thead>

  <tbody>
    <tr><td style={{ verticalAlign: "top" }}><p><code>model\_name</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>单库重排模型名称（如 <code>qwen3.7-text-rerank</code>、<code>qwen3-rerank</code>、<code>qwen3-vl-rerank</code> 等）。</p></td><td style={{ verticalAlign: "top" }}><p><code>qwen3.7-text-rerank</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_mode</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>重排模式：<code>qa</code>（问答模式）/ <code>similar</code>（相似模式）/ <code>custom</code>（自定义指令）。</p></td><td style={{ verticalAlign: "top" }}><p><code>qa</code></p></td></tr>
    <tr><td style={{ verticalAlign: "top" }}><p><code>rerank\_instruct</code></p></td><td style={{ verticalAlign: "top" }}><p><code>string</code></p></td><td style={{ verticalAlign: "top" }}><p>否</p></td><td style={{ verticalAlign: "top" }}><p>自定义重排指令，仅在 <code>rerank\_mode</code> 为 <code>custom</code> 时生效，最长 500 字符。</p></td><td style={{ verticalAlign: "top" }}><p>—</p></td></tr>
  </tbody>
</table>

<Note>
  - `kb_search_configs[].id` 必须是 agent 离线配置中已绑定的知识库 ID，不能查询未绑定的知识库。
  - 同一请求中 `id` 不能重复。
  - 每个 `kb_search_configs` 元素必须包含 `id` 字段。
  - `search_filters` 总字节数不超过 80,000 bytes。非结构化知识库仅允许 `tags` 和 `meta` 两种 key，数组长度不超过 1,000。
  - 可过滤字段须在该知识库入卷时声明于 `index_config.fields`，否则过滤不生效。
</Note>

<Expandable title="search_filters 语法详情">
  `search_filters` 是一个 JSON 数组，每个元素是一个独立的过滤条件对象。支持三种过滤维度，每种维度用独立的 JSON 对象传入：

  ```json
  "search_filters": [
    // 按文档 ID 过滤（支持多值 IN）
    { "doc_id": "file_abc_123" },
    { "doc_id": ["file_abc_123", "file_def_456"] },

    // 按标签过滤
    { "tags": ["合同", "2024年"] },

    // 按自定义 Meta 字段过滤
    { "custom_field": "value" },

    // 高级：操作符（gte / lte / like 等）
    { "price": { "gte": 100, "lte": 500 } },
    { "name": { "like": "张%" } },

    // 高级：嵌套 OR 分组
    {
      "_operator": "OR",
      "_conditions": [
        { "status": "active" },
        { "priority": { "gte": 5 } }
      ]
    }
  ]
  ```

  **合并策略**：当 agent 离线配置中已有 `search_filters`，请求中传入的会追加到离线 filters 数组末尾，两者同时生效（AND 关系），而非替换。如果需要“只用在线条件”，离线配置中不要设置 search\_filters。
</Expandable>

## 响应参数 <span id="section-response-parameters-title" />

响应顶层是统一的结构，`data` 里包含三部分：`total` 是命中的切片总数，`nodes` 是结果列表，`cost_time` 是本次检索耗时（毫秒）。建议以 `success` 字段判断成功与否，用 `request_id` 关联日志排查。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "25%" }} /><col style={{ width: "15%" }} /><col style={{ width: "60%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>code</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>业务状态码，<code>Success</code> 表示成功；失败时为对应错误码字符串。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>status\_code</p></td><td style={{ verticalAlign: "top" }}><p>integer</p></td><td style={{ verticalAlign: "top" }}><p>语义状态码，成功为 200。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>status</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>状态枚举，成功 <code>SUCCESS</code>，失败 <code>ERROR</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>success</p></td><td style={{ verticalAlign: "top" }}><p>boolean</p></td><td style={{ verticalAlign: "top" }}><p>是否成功。<strong>调用方以此字段作为主判定。</strong></p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>message</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>状态描述。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>request\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>请求唯一标识，排查问题时请提供此 ID。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>data.total</p></td><td style={{ verticalAlign: "top" }}><p>integer</p></td><td style={{ verticalAlign: "top" }}><p>命中结果总数。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>data.nodes</p></td><td style={{ verticalAlign: "top" }}><p>array\<object></p></td><td style={{ verticalAlign: "top" }}><p>检索结果节点列表，按相关性排序。结构见下表。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>data.cost\_time</p></td><td style={{ verticalAlign: "top" }}><p>integer</p></td><td style={{ verticalAlign: "top" }}><p>本次检索耗时（毫秒）。</p></td></tr></tbody></table>

<strong>data.nodes\[] 结构</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "25%" }} /><col style={{ width: "15%" }} /><col style={{ width: "60%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>名称</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>描述</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>score</p></td><td style={{ verticalAlign: "top" }}><p>number</p></td><td style={{ verticalAlign: "top" }}><p>切片与查询的相关性分数，0 到 1 之间，越大越相关。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>text</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>拼接好的切片文本，按 <code>字段名: 值</code> 逐行拼成，默认包含文档名、标题、正文。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>metadata</p></td><td style={{ verticalAlign: "top" }}><p>object</p></td><td style={{ verticalAlign: "top" }}><p>切片元数据，字段因知识库类型而异，见下表。</p></td></tr></tbody></table>

<strong>data.nodes\[].metadata 字段</strong>

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "28%" }} /><col style={{ width: "15%" }} /><col style={{ width: "57%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>字段</p></th><th style={{ verticalAlign: "top" }}><p>类型</p></th><th style={{ verticalAlign: "top" }}><p>说明</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>doc\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>文档/数据行 ID。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>doc\_name</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>文档名称。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>title</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>切片标题。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>hier\_title</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>层级标题，按 <code>></code> 分隔。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>content</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>切片正文。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>image\_url</p></td><td style={{ verticalAlign: "top" }}><p>array\<string></p></td><td style={{ verticalAlign: "top" }}><p>切片包含的图片地址。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>audio\_url</p></td><td style={{ verticalAlign: "top" }}><p>array\<string></p></td><td style={{ verticalAlign: "top" }}><p>切片包含的音频地址。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>video\_url</p></td><td style={{ verticalAlign: "top" }}><p>array\<string></p></td><td style={{ verticalAlign: "top" }}><p>切片包含的视频地址。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_knowledge\_type</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>知识类型，如 <code>document</code>、<code>image</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_knowledge\_scene</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>知识场景，如 <code>basic\_document\_qa</code>、<code>image\_qa</code>。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>pipeline\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>所属知识库 ID。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>workspace\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>所属业务空间 ID。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_id</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>切片 ID。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>nid</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>文档解析 layout ID。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>page\_number</p></td><td style={{ verticalAlign: "top" }}><p>array\<integer></p></td><td style={{ verticalAlign: "top" }}><p>切片所属页码列表。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>doc\_url</p></td><td style={{ verticalAlign: "top" }}><p>string</p></td><td style={{ verticalAlign: "top" }}><p>原始文档 URL。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_score</p></td><td style={{ verticalAlign: "top" }}><p>number</p></td><td style={{ verticalAlign: "top" }}><p>相关性分数。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_rc\_v\_score</p></td><td style={{ verticalAlign: "top" }}><p>number</p></td><td style={{ verticalAlign: "top" }}><p>向量匹配分数。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_rc\_t\_score</p></td><td style={{ verticalAlign: "top" }}><p>number</p></td><td style={{ verticalAlign: "top" }}><p>关键词匹配分数。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_score\_with\_weight</p></td><td style={{ verticalAlign: "top" }}><p>number</p></td><td style={{ verticalAlign: "top" }}><p>加权相关性分数。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>\_rank\_weight</p></td><td style={{ verticalAlign: "top" }}><p>number</p></td><td style={{ verticalAlign: "top" }}><p>排序权重。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>is\_displayed\_chunk\_content</p></td><td style={{ verticalAlign: "top" }}><p>boolean</p></td><td style={{ verticalAlign: "top" }}><p>该切片内容是否用于展示。</p></td></tr></tbody></table>

<Note>
  以 `_` 开头的字段是内部打分用，版本间可能变，不要写进业务逻辑。表格型知识库还会额外返回用户表格里的业务字段（字段名因表结构而异，比如商品库可能返回 `product_id`、`product_name`、`category` 等），这些字段不在上表中。
</Note>

## 企业版知识库 ACL <span id="h-ragapi-knowledge-search-acl" />

企业版知识库（`enterprise-pro`）支持文档级权限过滤。通过请求头 `X-DashScope-Rag-IdentityTags` 传入用户身份标签，值为 JSON 数组字符串，例如 `["u:dtalk:10086","d:dtalk:4521"]`。

- 身份标签必须由业务服务端构造并注入，不能由终端拼接。
- 不传身份标签时按公开身份处理，只能命中公开文档。
- 对非企业版知识库传入身份标签会返回 `AclNotEnabled`。

将 `{workspaceId}` 替换为业务空间 ID，`agent_id` 替换为已发布的检索服务 ID。以下示例模拟钉钉用户 `10086`，该用户属于部门 `4521` 和群组 `cidABC`：

```bash
curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/indices/knowledge/search" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
  -H "Content-Type: application/json" \
  -H 'X-DashScope-Rag-IdentityTags: ["u:dtalk:10086","d:dtalk:4521","g:dtalk:cidABC"]' \
  -d '{
    "agent_id": "aid-xxxxxxxxxxxxxxxx",
    "query": "项目报销由谁审批？"
  }'
```

详见[企业版知识库 ACL](/zh/model-studio/rag-acl)和[ACL 端到端实践](/zh/model-studio/rag/acl-best-practice)。

## 错误码 <span id="section-error-codes-title" />

失败时 `success` 为 `false`、`status` 为 `ERROR`、`status_code` 为对应语义码、`code` 为错误码字符串、`message` 为描述，`request_id` 必返回。<strong>始终校验</strong>`success`<strong>，而非仅依赖 HTTP 状态码</strong>；排查问题提供 `request_id`。

<table style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}><colgroup><col style={{ width: "12%" }} /><col style={{ width: "28%" }} /><col style={{ width: "60%" }} /></colgroup><thead><tr><th style={{ verticalAlign: "top" }}><p>HTTP 状态码</p></th><th style={{ verticalAlign: "top" }}><p>错误码</p></th><th style={{ verticalAlign: "top" }}><p>说明</p></th></tr></thead><tbody><tr><td style={{ verticalAlign: "top" }}><p>400</p></td><td style={{ verticalAlign: "top" }}><p>InvalidParameter</p></td><td style={{ verticalAlign: "top" }}><p>请求参数无效。多种参数错误都返回此码，仅凭错误码无法精准定位错误原因，请参照 <code>message</code> 字段，常见场景见下表。</p></td></tr><tr><td style={{ verticalAlign: "top" }}><p>401</p></td><td style={{ verticalAlign: "top" }}><p>InvalidApiKey</p></td><td style={{ verticalAlign: "top" }}><p>鉴权失败，API Key 无效或缺失。</p></td></tr></tbody></table>

<strong>常见参数错误场景</strong>

| 场景                                  | 错误码                     | 错误信息                                                                                                         |
| ----------------------------------- | ----------------------- | ------------------------------------------------------------------------------------------------------------ |
| `agent_id` 缺失                       | `InvalidParameter`      | `agent_id is required`                                                                                       |
| `query` 缺失                          | `InvalidParameter`      | `query is required`                                                                                          |
| kb\_id 不属于 agent 绑定的知识库             | `InvalidParameter`      | `kb not bound to agent: {id}`                                                                                |
| kb\_id 重复                           | `InvalidParameter`      | `duplicate kb id in kb_search_configs: {id}`                                                                 |
| kb\_id 为空                           | `InvalidParameter`      | `kb_search_configs[{i}].id is required`                                                                      |
| search\_filters 总字节数超限              | `InvalidParameter`      | `search_filters total bytes must less than 80000`                                                            |
| 非结构化 filter 包含非法 key                | `InvalidParameter`      | `search_filters[{i}] contains invalid key '{key}'. Only 'tags' and 'meta' are allowed for unstructured data` |
| 非结构化 tags/meta 数组超限                 | `InvalidParameter`      | `search_filters[{i}].tags array size must not exceed 1000`                                                   |
| Wiki 检索 `query` 缺失或为空串              | `InvalidParameter`      | `Required parameter(query) missing or invalid ... Query is required for wiki retrieval.`                     |
| Wiki 检索使用不支持的过滤字段                   | `InvalidParameter`      | `... Wiki search_filters contains invalid key 'tags'. Allowed: [page_type, folder_id, category_path].`       |
| 绑定的知识库未全部开启 Wiki                    | `WikiNotEnabled`        | `wiki is not enabled, pipeline_id: kb_xxx`                                                                   |
| `agent_id` 传入知识库 ID 或服务不存在          | `RagAgentGroupNotExist` | `Agent application not found.`                                                                               |
| 知识检索 `query_history` 非数组或元素结构非法     | `InvalidParameter`      | `query_history must be an array` / `... Each element in query_history must be a JSON object.`                |
| 知识检索 `query_history` 超条数上限          | `InvalidParameter`      | `Parameter(query_history.size) exceeds the limit of (60)`                                                    |
| 知识检索在线 `enable_kb_router` 非布尔值      | `InvalidParameter`      | `enable_kb_router must be a boolean`                                                                         |
| 知识检索在线 `kb_router_model` 为空或不在平台白名单 | `InvalidParameter`      | `kb_router_model must be a non-blank string` / `kb_router_model is not supported: <model>`                   |
| 知识检索在线 `hybrid_rerank` 非 JSON 对象    | `InvalidParameter`      | `hybrid_rerank must be an object`                                                                            |
| 知识检索在线顶层 `rerank_top_n` 非整数或越界      | `InvalidParameter`      | `rerank_top_n must be an integer` / `rerank_top_n must in [1, 20]`                                           |

## Wiki 检索 <span id="section-wiki-retrieval" />

知识库开启 Wiki 后，系统会自动创建对应的 Wiki 检索服务。用[查询 Agent 列表](/zh/model-studio/rag-api-agent-list)（`agent_scene=search` + `search_type=wiki`）取得 Wiki 检索服务的 `agent_id`，传入本接口即可检索 Wiki 页面。检索类型在服务创建时确定，调用时不可切换。功能说明见[Wiki 与本体知识图谱](/zh/model-studio/rag-wiki)。

<Warning>
  `agent_id` 是知识检索服务 ID，**不是**知识库 ID（`pipeline_id`）；误传知识库 ID 会报 `RagAgentGroupNotExist`（`Agent application not found.`）。
</Warning>

Wiki 检索与向量检索的差异：

- `query` 必填，缺失或为空串返回 `InvalidParameter`。
- 不支持向量检索的 `doc_id`、`tags` 与自定义元数据过滤；`kb_search_configs[].search_filters` 仅支持 `page_type`、`folder_id`、`category_path`。
- 命中结果 `metadata.source_type` 为 `WIKI_PAGE`，返回 `wiki_page_id`、`title`、`summary`、`page_type`、`slug`、`wiki_path`、`category_path`、`source_doc_ids`、`version` 等页面元数据；`text` 默认由页面标题和摘要组成，不保证是完整正文，关键内容请核对来源文档（`source_doc_ids`）。

Wiki 过滤字段：

| 过滤字段            | 说明                                                                                               |
| --------------- | ------------------------------------------------------------------------------------------------ |
| `page_type`     | 页面类型，字符串或字符串数组，支持 `SUMMARY` / `ENTITY` / `CONCEPT` / `INDEX` / `SYNTHESIS` / `COMPARISON`，大小写不敏感 |
| `folder_id`     | 目录 ID，字符串，空串表示根目录                                                                                |
| `category_path` | 从根目录到当前目录的名称路径，字符串数组                                                                             |

<Note>
  过滤字段的**值**非法（如 `page_type` 拼写错误）不会报错，而是返回空结果，请以返回的 `page_type` 等枚举值为准。
</Note>

## 示例 <span id="section-examples-title" />

以下示例中 `agent_id` 替换为已发布的知识检索服务 ID。向量检索与 Wiki 检索使用同一接口，区别在于 `agent_id` 对应的服务类型与 `search_filters` 过滤字段。

### 向量检索 <span id="section-examples-vector" />

<CodeGroup>
  ```bash cURL
  curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/indices/knowledge/search" \
    -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
    -H "Content-Type: application/json" \
    -d '{
      "agent_id": "aid-xxxxxxxxxxxxxxxx",
      "query": "推荐一件适合秋冬的运动夹克",
      "kb_search_configs": [
        {
          "id": "kb_product_001",
          "search_filters": [
            {"tags": ["秋冬", "运动"]}
          ]
        }
      ]
    }'
  ```

  ```python Python
  import os
  import requests

  resp = requests.post(
      "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/indices/knowledge/search",
      headers={
          "Authorization": f"Bearer {os.getenv('DASHSCOPE_API_KEY')}",
          "Content-Type": "application/json",
      },
      json={
          "agent_id": "aid-xxxxxxxxxxxxxxxx",
          "query": "推荐一件适合秋冬的运动夹克",
          "kb_search_configs": [
              {
                  "id": "kb_product_001",
                  "search_filters": [
                      {"tags": ["秋冬", "运动"]}
                  ],
              }
          ],
      },
  )
  print(resp.json())
  ```
</CodeGroup>

### 在线参数干预与多轮改写

```bash
curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/indices/knowledge/search" \
  -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "agent_id": "aid-xxxxxxxxxxxxxxxx",
    "query": "它支持机洗吗？",
    "query_history": [
      {"role": "user", "content": "推荐一件适合秋冬的运动夹克"},
      {"role": "assistant", "content": "推荐防风保暖系列软壳运动夹克。"}
    ],
    "enable_kb_router": true,
    "kb_router_model": "qwen3.7-plus",
    "rerank_top_n": 5,
    "hybrid_rerank": {
      "model_name": "qwen3.7-text-rerank",
      "rerank_mode": "qa"
    },
    "kb_search_configs": [
      {
        "id": "kb_product_001",
        "enable_rewrite": true,
        "dense_similarity_top_k": 50,
        "sparse_similarity_top_k": 30,
        "rerank_min_score": 0.3,
        "rerank_top_n": 5,
        "weight": 1.2,
        "search_filters": [
          {"tags": ["秋冬", "运动"]}
        ]
      }
    ]
  }'
```

### Wiki 检索 <span id="section-examples-wiki" />

<CodeGroup>
  ```bash cURL
  # agent_id 换成 Wiki 类型的检索应用，即按 Wiki 页面召回
  curl -X POST "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/indices/knowledge/search" \
    -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
    -H "Content-Type: application/json" \
    -d '{
      "agent_id": "aid-wiki-xxxxxxxxxxxx",
      "query": "什么是混合检索",
      "kb_search_configs": [
        {
          "id": "kb_tech_001",
          "search_filters": [
            {"page_type": ["concept", "entity"]},
            {"category_path": ["技术", "检索"]}
          ]
        }
      ]
    }'
  ```

  ```python Python
  import os
  import requests

  # agent_id 换成 Wiki 类型的检索应用，即按 Wiki 页面召回
  resp = requests.post(
      "https://{workspaceId}.cn-beijing.maas.aliyuncs.com/api/v1/indices/knowledge/search",
      headers={
          "Authorization": f"Bearer {os.getenv('DASHSCOPE_API_KEY')}",
          "Content-Type": "application/json",
      },
      json={
          "agent_id": "aid-wiki-xxxxxxxxxxxx",
          "query": "什么是混合检索",
          "kb_search_configs": [
              {
                  "id": "kb_tech_001",
                  "search_filters": [
                      {"page_type": ["concept", "entity"]},
                      {"category_path": ["技术", "检索"]},
                  ],
              }
          ],
      },
  )
  print(resp.json())
  ```
</CodeGroup>
