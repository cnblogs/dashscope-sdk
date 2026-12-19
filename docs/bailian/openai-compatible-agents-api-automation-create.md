> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Automation

> 保存周期或一次性计划，触发时向 Session 交付输入。

<meta property="og:title" content="创建 Automation" />

## 接口

<strong>POST</strong> `/agents/automations`

保存处于 `active` 状态的计划。成功返回 `201` 和 Automation 对象；不会立即启动 Session。相同请求再次提交会创建新的 Automation，不提供请求级幂等。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/automations</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `periodic` 或 `once`；创建后不可修改
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          展示名称，1–256 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          交付目标，见下文
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          字符串键值对；省略返回 `{}`，不接受 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>expression</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          五字段 cron，依次为分、时、日、月、星期；1–256 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>timezone</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          IANA 时区，例如 `Asia/Shanghai`；1–256 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>run\_at</code><span className="rkb-api-type">integer</span><span className="rkb-api-required">条件必填</span></div>

          将来时间的 Unix 秒时间戳，不能使用毫秒
        </div>

        `periodic` 不接收 `run_at`；`once` 不接收 `expression` 或 `timezone`。创建和更新时，未知字段会被拒绝。

        ### target：已有 Session

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          固定为 `existing_session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          当前工作空间中已存在且有权限访问的 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.instructions</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          每次交付的通知内容
        </div>

        创建时校验 Session 是否可见；触发时仍可能因目标被删除或失败而交付失败。通知作为 Automations 输入，不会作为普通 user 消息出现在公开消息列表中。

        ### target：新建 Session

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          固定为 `new_session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          已保存的 Agent ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.agent</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

          内联 Agent 配置，必须显式填写 `model`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.environment</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          运行环境，支持 `none` 和 `openai_hosted`；`self_hosted` 不支持
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.input</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

          初始消息，最多 16,384 条；至少包含一段非空文本或一个非空图片 URL
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.vault\_ids</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

          每个新 Session 可用的 Vault；省略或 `null` 返回 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target.metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          新 Session 的字符串元数据；省略或 `null` 返回 `{}`
        </div>

        `agent_id` 与 `agent` 必须且只能提供一个。`target.input` 中每条消息的 `role` 固定为 `user`，`content[].type` 为 `input_text` 或 `input_image`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      周期计划，通知已有 Session：

      ```bash
      curl -sS -X POST "$BASE_URL/agents/automations" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1" \
        -H "Content-Type: application/json" \
        -d '{
          "type": "periodic",
          "name": "每日项目进展",
          "expression": "0 9 * * *",
          "timezone": "Asia/Shanghai",
          "target": {
            "type": "existing_session",
            "session_id": "sess_xxx",
            "instructions": "汇总项目进展，并列出需要关注的问题。"
          }
        }'
      ```

      周期计划，每次新建 Session：

      ```bash
      curl -sS -X POST "$BASE_URL/agents/automations" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1" \
        -H "Content-Type: application/json" \
        -d '{
          "type": "periodic",
          "name": "每日新建会话生成报告",
          "expression": "0 9 * * *",
          "timezone": "Asia/Shanghai",
          "target": {
            "type": "new_session",
            "agent": {"model": "qwen3.8-max", "instructions": "简洁输出项目报告。"},
            "environment": {"type": "none"},
            "input": [
              {"role": "user", "content": [{"type": "input_text", "text": "生成今日项目报告。"}]}
            ]
          }
        }'
      ```

      一次性计划：

      ```bash
      curl -sS -X POST "$BASE_URL/agents/automations" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1" \
        -H "Content-Type: application/json" \
        -d '{
          "type": "once",
          "name": "一次性项目提醒",
          "run_at": 1893456000,
          "target": {
            "type": "existing_session",
            "session_id": "sess_xxx",
            "instructions": "汇总项目进展。"
          }
        }'
      ```

      使用 OpenAI Python SDK：

      ```python
      automation = client.beta.agents.automations.create(
          type="periodic",
          name="每日项目进展",
          expression="0 9 * * *",
          timezone="Asia/Shanghai",
          target={
              "type": "existing_session",
              "session_id": "sess_xxx",
              "instructions": "汇总项目进展。",
          },
      )
      print(automation.id, automation.status)
      ```
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段

        成功返回 `201` 和完整 Automation 对象，字段说明见 [Automations](/zh/model-studio/openai-compatible-agents-api-automation-overview#h-oa-automation-object)。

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
          "instructions": "汇总项目进展，并列出需要关注的问题。"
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

| HTTP 状态码 | 错误类型 / 错误码                                                        | 说明                         |
| -------- | ----------------------------------------------------------------- | -------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`、`invalid_value` | 参数不合法、能力不支持或计划格式错误         |
| `404`    | `not_found_error` / `not_found_error`                             | 目标 Session 或 Agent 不存在或不可见 |
| `404`    | `invalid_request_error` / `model_not_found`                       | 模型不存在或不可用                  |
| `429`    | `rate_limit_error` / `rate_limit_exceeded`                        | 生效的 Automation 达到配额        |
| `500`    | `server_error` / `server_error`                                   | 内部或下游错误                    |
