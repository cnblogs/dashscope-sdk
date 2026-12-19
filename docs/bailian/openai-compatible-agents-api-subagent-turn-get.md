> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Subagent 的 Turn

> 获取指定子 Agent 的单个 Turn，查看状态、时间边界、错误和 Token 用量。

<meta property="og:title" content="获取 Subagent 的 Turn" />

## 接口 <span id="h-oa-subagent-turn-get-endpoint" />

成功返回 `200`，响应体是单个 Turn。查询不启动或恢复子 Agent，也不创建资源。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}/subagents/{subagent_id}/turns/{turn_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-subagent-turn-get-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，例如 `sess_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>subagent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          稳定的子 Agent ID，例如 `subagent_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>turn\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          公开 Turn ID，例如 `turn_xxx`

          路径上下级必须匹配。Turn 不属于该子 Agent 或该 Session 时不返回数据。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-subagent-turn-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$BASE_URL/agents/sessions/sess_xxx/subagents/subagent_xxx/turns/turn_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        turn = client.beta.agents.sessions.subagents.turns.retrieve(
            "turn_xxx",
            session_id="sess_xxx",
            subagent_id="subagent_xxx",
        )
        print(turn.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-subagent-turn-get-response" />

        `usage` 包含 `input_tokens`、`input_tokens_details.cached_tokens`、`output_tokens`、`output_tokens_details.reasoning_tokens` 和 `total_tokens`。相关计数不齐时，整个 `usage` 为 `null`。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          公开 Turn ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Turn 对象类型，固定为 `agent.session.turn`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span></div>

          所属 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span></div>

          执行 Agent
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>subagent\_id</code><span className="rkb-api-type">string / null</span></div>

          子 Agent Turn 为对应子 Agent ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Turn 状态：`in_progress`、`waiting`、`completed`、`failed`、`cancelled`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>started\_at</code><span className="rkb-api-type">integer / null</span></div>

          开始时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>completed\_at</code><span className="rkb-api-type">integer / null</span></div>

          完成时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object / null</span></div>

          Turn 级错误。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>code</code><span className="rkb-api-type">string</span></div>

              错误码
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">string</span></div>

              错误说明
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object / null</span></div>

          Token 用量。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_tokens</code><span className="rkb-api-type">integer</span></div>

              输入 Token 数
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>input\_tokens\_details</code><span className="rkb-api-type">object</span></div>

              输入 Token 明细。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>cached\_tokens</code><span className="rkb-api-type">integer</span></div>

                  命中缓存的输入 Token 数
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_tokens</code><span className="rkb-api-type">integer</span></div>

              输出 Token 数
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output\_tokens\_details</code><span className="rkb-api-type">object</span></div>

              输出 Token 明细。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>reasoning\_tokens</code><span className="rkb-api-type">integer</span></div>

                  推理 Token 数
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>total\_tokens</code><span className="rkb-api-type">integer</span></div>

              总 Token 数
            </div>
          </div>

          `waiting` 不是成功终态。`completed`、`failed`、`cancelled` 才是终态。Turn 的 `status` 包含 `queued`、`in_progress`、`completed`、`failed`、`cancelled`；新建 Turn 在开始执行前为 `queued`，可通过 Turns 列表、Turn 详情和 SSE 读取。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-subagent-turn-get-resp" />

      ```json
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
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-subagent-turn-get-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                         | 解决方案                                            |
| -------- | -------------------------------------------------- | ----------------------------------------------- |
| `404`    | `not_found_error` / `not_found_error`              | 确认 Session、Subagent、Turn 存在且属于同一工作空间，并使用匹配的路径层级 |
| `502`    | `server_error` / `agents_api_upstream_unavailable` | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`           |
