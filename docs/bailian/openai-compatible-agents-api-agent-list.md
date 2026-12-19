> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Agent

> 分页列出当前工作空间中的 Agent。

<meta property="og:title" content="列出 Agent" />

## 接口 <span id="h-oa-agent-list-endpoint" />

成功返回 `200` 和列表信封，`data` 为 Agent 对象数组。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-agent-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20；建议使用 `1..100`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`；不包含游标项
        </div>

        翻页时首次不传 `after`，后续传上一页的 `last_id`。`has_more` 表示是否还有下一页。列表按 Agent ID 字典序排序，不保证按 `created_at` 稳定排序，也不提供并发写入下的快照隔离。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-agent-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents?limit=20&order=desc" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        page = client.beta.agents.list(limit=20, order="desc")
        for agent in page.data:
            print(agent.id, agent.name)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-agent-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当页 Agent 对象，空时为 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当页末项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          当前扫描方向是否还有下一页

          ### Agent 字段 <span id="h-oa-agent-list-fields" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Agent ID，按不透明字符串使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Agent 对象类型，固定为 `agent`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间的 Unix 秒时间戳
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近修改时间的 Unix 秒时间戳，不是版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span></div>

          元数据，保存的字符串键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

          保存的模型 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span></div>

          推理配置。两项均可为 `null`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span></div>

              推理强度：`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span></div>

              推理摘要：`concise`、`detailed`、`auto` 或 `null`；`null` 关闭摘要
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span></div>

          文本输出配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

              输出格式。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string / null</span></div>

                  输出格式类型：`text` 或 `json_schema`；`json_schema` 时包含 `schema`
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>verbosity</code><span className="rkb-api-type">string / null</span></div>

              输出详细程度，`low`、`medium`、`high`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span></div>

          保存的自定义指令
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array / null</span></div>

          保存的工具配置；每个分支只返回本分支字段

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>function</code><span className="rkb-api-type">object</span></div>

              Function 工具配置，返回 `name`、`description`、`parameters`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mcp</code><span className="rkb-api-type">object</span></div>

              MCP 工具配置，返回 `server_label`、`transport`、`allowed_tools`、`required`、`connection_origin`；`transport` 为 `http` 或 `stdio`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>web\_search</code><span className="rkb-api-type">object</span></div>

              Web Search 工具配置，返回 `type` 和已保存的配置
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>multi\_agent</code><span className="rkb-api-type">object / null</span></div>

          子 Agent 配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span></div>

              是否启用子 Agent 工具
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_concurrent\_subagents</code><span className="rkb-api-type">integer / null</span></div>

              最大并发子 Agent 数；不补默认值
            </div>
          </div>

          未设置的可选字段可能返回 `null`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-agent-list-resp" />

      ```json
      {
        "object": "list",
        "data": [],
        "first_id": null,
        "last_id": null,
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-agent-list-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按查询参数说明修正 `limit`、`order`                            |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`             | 使用本集合上一页返回的 `last_id` 作为 `after`                     |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
