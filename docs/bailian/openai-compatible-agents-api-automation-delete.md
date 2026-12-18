> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Automation

> 删除计划并停止后续触发。

<meta property="og:title" content="删除 Automation" />

## 接口

<strong>DELETE</strong> `/agents/automations/{automation_id}`

删除计划，停止后续触发。删除计划不会删除目标 Session，也不等于取消已经交付的 Agent 推理。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/agents/automations/{automation_id}</code></div>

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
      curl -sS -X DELETE "$BASE_URL/agents/automations/auto_xxx" \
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
        ## 响应字段字段

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          被删除的 Automation ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          固定为 `agent.automation.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          成功时为 `true`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的 Automation ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `agent.automation.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          成功时为 `true`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例

      ```json
      {
        "id": "auto_xxx",
        "object": "agent.automation.deleted",
        "deleted": true
      }
      ```

      删除后，计划及其 invocation 不再通过公开资源接口查询。
    </div>
  </div>
</div>

## 错误码

| HTTP 状态码 | 错误类型 / 错误码                            | 说明                 |
| -------- | ------------------------------------- | ------------------ |
| `404`    | `not_found_error` / `not_found_error` | Automation 不存在或不可见 |
