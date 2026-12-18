> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Subagent 的 Turn

> 分页查询指定子 Agent 的 Turn 列表，核对状态、时间边界和 Token 用量。

<meta property="og:title" content="列出 Subagent 的 Turn" />

## 接口 <span id="h-oa-subagent-turn-list-endpoint" />

返回指定子 Agent 的 Turn 列表。成功返回 `200`。查询不启动或恢复子 Agent，也不创建资源。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}/subagents/{subagent_id}/turns</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-subagent-turn-list-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，例如 `sess_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>subagent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          稳定的子 Agent ID，例如 `subagent_xxx`

          路径上下级必须匹配。子 Agent 不属于该 Session 时不返回数据。

          ## 查询参数 <span id="h-oa-subagent-turn-list-query" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，范围 1–100，默认 20
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`；结果不包含游标项

          `before` 会被忽略，不用于反向分页。使用 `order` 和 `after` 翻页。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-subagent-turn-list-eg" />

      <CodeGroup>
        ```bash curl
        curl --get "$BASE_URL/agents/sessions/sess_xxx/subagents/subagent_xxx/turns" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --data-urlencode "limit=20" \
          --data-urlencode "order=asc"
        ```

        ```python Python
        turns = client.beta.agents.sessions.subagents.turns.list(
            "subagent_xxx",
            session_id="sess_xxx",
            limit=20,
            order="asc",
        )
        for turn in turns.data:
            print(turn.id, turn.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-subagent-turn-list-response" />

        列表信封： `usage` 包含 `input_tokens`、`input_tokens_details.cached_tokens`、`output_tokens`、`output_tokens_details.reasoning_tokens` 和 `total_tokens`。相关计数不齐时，整个 `usage` 为 `null`。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Turn></span></div>

          当页 Turn；空时为 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当页末项 ID。空页为 `null`。后续 `after` 使用该值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>started\_at</code><span className="rkb-api-type">integer / null</span></div>

          开始时间，Unix 秒；未到边界时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>completed\_at</code><span className="rkb-api-type">integer / null</span></div>

          完成时间，Unix 秒；未到边界时为 `null`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-subagent-turn-list-resp" />

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "turn_xxx",
            "object": "agent.session.turn",
            "session_id": "sess_xxx",
            "agent_id": "agent_xxx",
            "subagent_id": "subagent_xxx",
            "status": "completed",
            "created_at": 1794118835,
            "started_at": 1794118836,
            "completed_at": 1794118840,
            "error": null,
            "usage": {
              "input_tokens": 512,
              "input_tokens_details": {"cached_tokens": 0},
              "output_tokens": 128,
              "output_tokens_details": {"reasoning_tokens": 32},
              "total_tokens": 640
            }
          }
        ],
        "first_id": "turn_xxx",
        "last_id": "turn_xxx",
        "has_more": false
      }
      ```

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

## 错误码 <span id="h-oa-subagent-turn-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                         | 解决方案                                                       |
| -------- | -------------------------------------------------- | ---------------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`  | 按查询参数说明修正 `limit`、`order`；使用本集合上一页返回的 `last_id` 作为 `after` |
| `404`    | `not_found_error` / `not_found_error`              | 确认 Session、Subagent 存在且属于同一工作空间，并使用匹配的路径层级                 |
| `502`    | `server_error` / `agents_api_upstream_unavailable` | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`                      |
