> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Automation

> 更新计划的名称、元数据、目标或调度配置。

<meta property="og:title" content="更新 Automation" />

## 接口

<strong>POST</strong> `/agents/automations/{automation_id}`

只修改请求中提供的顶层字段。`target` 和 `metadata` 整体替换，不做嵌套合并；省略的字段保持不变。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/automations/{automation_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>automation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Automation ID
        </div>

        ## 请求体

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          展示名称，1–256 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          整体替换，`{}` 清空；不接受 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          完整的新目标；必须保持原 `target.type`，不能切换 existing\_session 和 new\_session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>expression`、`timezone</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          仅 `periodic` 可修改
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>run\_at</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          仅尚未产生定时 invocation 的 `once` 可修改，且必须在未来
        </div>

        不得传入创建时的 `type`、`status` 或 `created_by`。Agent 工具创建的计划更新后必须仍指向其创建 Session。已产生一次性定时 invocation 后修改 `run_at` 返回 `409`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash
      curl -sS -X POST "$BASE_URL/agents/automations/auto_xxx" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1" \
        -H "Content-Type: application/json" \
        -d '{
          "name": "每日上午项目进展",
          "expression": "0 10 * * *"
        }'
      ```
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段

        返回完整 Automation 对象，字段说明见 [Automations](/zh/model-studio/openai-compatible-agents-api-automation-overview#h-oa-automation-object)。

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
        "name": "每日上午项目进展",
        "expression": "0 10 * * *",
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

| HTTP 状态码 | 错误类型 / 错误码                                        | 说明                      |
| -------- | ------------------------------------------------- | ----------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 字段不合法或切换了目标类型           |
| `404`    | `not_found_error` / `not_found_error`             | Automation 不存在或不可见      |
| `409`    | `conflict_error` / `conflict_error`               | 已消费 once 的状态或时间修改，或并发冲突 |
