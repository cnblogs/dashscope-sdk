> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Agent

> 删除 Agent 配置；已有 Session 使用创建时的快照，不受影响。

<meta property="og:title" content="删除 Agent" />

## 接口 <span id="h-oa-agent-delete-endpoint" />

成功返回 `200` 和删除信封。删除为软归档：Agent 标记为已删除并记录删除时间，之后获取或再次删除返回 `404`。

删除只归档 Agent，不停止已有 Session，也不清理环境。已有 Session 使用创建时的 Agent 快照，不受后续删除影响。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/agents/{agent_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-agent-delete-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Agent ID，按不透明字符串使用

          本接口没有请求体和 Query 参数。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-agent-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X DELETE "$BASE_URL/agents/agent_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        client.beta.agents.delete("agent_xxx")
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-agent-delete-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的 Agent ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Agent 删除结果对象类型，固定为 `agent.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          是否删除成功，删除成功时为 `true`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-agent-delete-resp" />

      ```json
      {
        "id": "agent_xxx",
        "object": "agent.deleted",
        "deleted": true
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-agent-delete-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在且未删除的 Agent ID                            |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
