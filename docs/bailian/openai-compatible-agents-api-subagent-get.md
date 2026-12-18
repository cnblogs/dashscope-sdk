> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Subagent

> 获取单个子 Agent 的详情，查看父 Agent、公开指令和生命周期状态。

<meta property="og:title" content="获取 Subagent" />

## 接口 <span id="h-oa-subagent-get-endpoint" />

成功返回 `200`，响应体是单个 Subagent。查询不启动或恢复子 Agent，也不创建资源。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}/subagents/{subagent_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-subagent-get-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，例如 `sess_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>subagent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          稳定的子 Agent ID，例如 `subagent_xxx`

          路径上下级必须匹配。子 Agent 不属于该 Session，或跨工作空间时不会返回数据。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-subagent-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$BASE_URL/agents/sessions/sess_xxx/subagents/subagent_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        subagent = client.beta.agents.sessions.subagents.retrieve(
            "subagent_xxx", session_id="sess_xxx"
        )
        print(subagent.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-subagent-get-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          稳定的子 Agent ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Subagent 对象类型，固定为 `agent.session.subagent`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span></div>

          所属 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>parent\_agent\_id</code><span className="rkb-api-type">string</span></div>

          父 Agent
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          展示名
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">array / null</span></div>

          公开指令内容
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Subagent 状态：`active` 或 `closed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>opened\_at</code><span className="rkb-api-type">integer</span></div>

          打开时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>closed\_at</code><span className="rkb-api-type">integer / null</span></div>

          关闭时间，Unix 秒；未关闭时为 `null`

          `active` 可以空闲等待，不表示持续运行。`closed_at` 在未关闭时为 `null`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-subagent-get-resp" />

      ```json
      {
        "id": "subagent_xxx",
        "object": "agent.session.subagent",
        "session_id": "sess_xxx",
        "parent_agent_id": "agent_xxx",
        "name": "researcher",
        "instructions": null,
        "status": "active",
        "opened_at": 1794118835,
        "closed_at": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-subagent-get-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                         | 解决方案                                       |
| -------- | -------------------------------------------------- | ------------------------------------------ |
| `404`    | `not_found_error` / `not_found_error`              | 确认 Session、Subagent 存在且属于同一工作空间，并使用匹配的路径层级 |
| `502`    | `server_error` / `agents_api_upstream_unavailable` | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`      |
