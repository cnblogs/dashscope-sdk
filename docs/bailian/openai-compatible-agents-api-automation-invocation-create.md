> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 手动创建 Invocation

> 为指定计划立即创建一次交付记录。

<meta property="og:title" content="手动创建 Invocation" />

## 接口

<strong>POST</strong> `/agents/automations/{automation_id}/invocations`

为指定计划创建一次独立交付记录，不改变原计划，不消费 once 的定时触发机会；暂停期间也可以调用。每次请求都会产生新的 invocation，不提供自动去重。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/automations/{automation_id}/invocations</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>automation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Automation ID
        </div>

        本接口没有请求体和 Query 参数。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash
      curl -sS -X POST "$BASE_URL/agents/automations/auto_xxx/invocations" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1"
      ```
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段

        返回 Invocation 对象。字段说明见 [Automations](/zh/model-studio/openai-compatible-agents-api-automation-overview#h-oa-automation-invocation-object)。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Invocation ID，`ainv_` 前缀
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `agent.automation.invocation`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>automation\_id</code><span className="rkb-api-type">string</span></div>

          所属 Automation ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">object</span></div>

          触发来源；手动为 `manual`，定时为 `automation`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>scheduled\_at</code><span className="rkb-api-type">integer / null</span></div>

          计划触发时间，Unix 秒；手动为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string / null</span></div>

          目标或新建的 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Invocation 状态：`queued`、`completed`、`failed` 或 `skipped`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skip\_reason</code><span className="rkb-api-type">string / null</span></div>

          跳过原因
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object / null</span></div>

          交付错误，包含 `code` 和 `message`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例

      ```json
      {
        "id": "ainv_xxx",
        "object": "agent.automation.invocation",
        "automation_id": "auto_xxx",
        "created_at": 1796000060,
        "source": {"type": "manual"},
        "scheduled_at": null,
        "session_id": "sess_xxx",
        "status": "completed",
        "skip_reason": null,
        "error": null
      }
      ```

      手动触发返回的 `status` 可能已经是 `completed` 或 `failed`，按返回对象和后续查询结果处理。
    </div>
  </div>
</div>

## 错误码

| HTTP 状态码 | 错误类型 / 错误码                            | 说明                 |
| -------- | ------------------------------------- | ------------------ |
| `404`    | `not_found_error` / `not_found_error` | Automation 不存在或不可见 |
| `409`    | `conflict_error` / `conflict_error`   | 生命周期或并发冲突          |
