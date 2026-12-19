> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 恢复 Automation

> 恢复计划的后续定时触发。

<meta property="og:title" content="恢复 Automation" />

## 接口

<strong>POST</strong> `/agents/automations/{automation_id}/resume`

恢复后续定时触发。尚未产生定时 invocation 的 once，恢复时要求 `run_at` 仍在将来；可以先更新为将来的时间再恢复。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/automations/{automation_id}/resume</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>automation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Automation ID
        </div>

        本接口没有请求体和 Query 参数。已 `completed` 的 once 不可恢复，返回 `409`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash
      curl -sS -X POST "$BASE_URL/agents/automations/auto_xxx/resume" \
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

        返回完整 Automation 对象，`status` 为 `active`。字段说明见 [Automations](/zh/model-studio/openai-compatible-agents-api-automation-overview#h-oa-automation-object)。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Automation ID，`auto_` 前缀
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `agent.automation`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          `periodic` 或 `once`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          字符串元数据
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_by</code><span className="rkb-api-type">object</span></div>

          创建者信息，包含 `type`；Agent 工具创建时含 `session_id` 和 `tool_call_id`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target</code><span className="rkb-api-type">object</span></div>

          保存的公开目标配置
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Automation 状态：`active`、`paused` 或 `completed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pause\_reason</code><span className="rkb-api-type">string / null</span></div>

          暂停原因
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>expression</code><span className="rkb-api-type">string</span></div>

          cron 表达式，仅 `periodic`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>timezone</code><span className="rkb-api-type">string</span></div>

          IANA 时区，仅 `periodic`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>run\_at</code><span className="rkb-api-type">integer</span></div>

          一次性计划时间，Unix 秒，仅 `once`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例

      ```json
      {
        "id": "auto_xxx",
        "object": "agent.automation",
        "type": "periodic",
        "created_at": 1796000000,
        "name": "每日项目进展",
        "expression": "0 9 * * *",
        "timezone": "Asia/Shanghai",
        "target": {
          "type": "existing_session",
          "session_id": "sess_xxx",
          "instructions": "汇总项目进展。"
        },
        "metadata": {},
        "created_by": {"type": "developer"},
        "pause_reason": null,
        "status": "active"
      }
      ```
    </div>
  </div>
</div>

## 错误码

| HTTP 状态码 | 错误类型 / 错误码                                 | 说明                     |
| -------- | ------------------------------------------ | ---------------------- |
| `404`    | `not_found_error` / `not_found_error`      | Automation 不存在或不可见     |
| `409`    | `conflict_error` / `conflict_error`        | once 已完成或 `run_at` 已过期 |
| `429`    | `rate_limit_error` / `rate_limit_exceeded` | 恢复后生效数量达到配额            |
