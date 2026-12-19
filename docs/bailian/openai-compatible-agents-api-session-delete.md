> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Session

> 删除 Session，停止执行并清理公开历史；清理未完成时返回 409。

<meta property="og:title" content="删除 Session" />

## 接口 <span id="h-oa-session-delete-endpoint" />

成功返回 `200` 和删除信封。删除会停止该 Session 的执行，关闭输入接纳并清理公开历史；

清理尚未完成时返回 `409 conflict_error`，使用同一请求重试。删除成功后再次 DELETE 仍返回 `200` 删除信封；再次 GET 返回 `404`。未知 Session ID 或跨工作空间的 DELETE 返回 `404`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/agents/sessions/{session_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-session-delete-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，按不透明字符串使用

          本接口没有请求体和 Query 参数。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-session-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X DELETE "$BASE_URL/agents/sessions/sess_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        client.beta.agents.sessions.delete("sess_xxx")
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-session-delete-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的 Session ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Session 删除结果对象类型，固定为 `agent.session.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          是否删除成功，删除成功时为 `true`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-session-delete-resp" />

      ```json
      {
        "id": "sess_xxx",
        "object": "agent.session.deleted",
        "deleted": true
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-session-delete-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                         | 解决方案                                                 |
| -------- | -------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`  | 按 Session ID 格式传入有效值                                 |
| `401`    | `authentication_error` / `invalid_api_key`         | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`              | 使用当前工作空间中未归档的 Session ID                             |
| `409`    | `conflict_error` / `conflict_error`                | 使用同一请求重试                                             |
| `503`    | `server_error` / `agents_api_upstream_unavailable` | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
