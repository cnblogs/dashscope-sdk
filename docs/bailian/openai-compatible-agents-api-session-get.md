> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Session

> 根据 Session ID 返回会话状态、Agent 快照、环境摘要与 Token 用量。

<meta property="og:title" content="获取 Session" />

## 接口 <span id="h-oa-session-get-endpoint" />

成功返回 `200` 和完整 Session 对象。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-session-get-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，按不透明字符串使用

          本接口没有 Query 参数。`session_id` 格式错误、不存在、已归档或属于其他工作空间时返回 `404`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-session-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/sessions/sess_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        session = client.beta.agents.sessions.retrieve("sess_xxx")
        print(session.id, session.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-session-get-response" />

        字段不齐时为 `null`。 `status=idle` 或 HTTP `200` 不充分证明上一轮 Turn 成功；需要结合 Turn 终态判断。`usage` 要求相关计数齐全，否则整个字段为 `null`。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Session ID，继续对话时复用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>prompt\_cache\_options</code><span className="rkb-api-type">object</span></div>

          提示词缓存配置；未设置时省略

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>ttl</code><span className="rkb-api-type">string</span></div>

              缓存时长，`5m` 或 `1h`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Session 对象类型，固定为 `agent.session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_active\_at</code><span className="rkb-api-type">integer</span></div>

          最近活动时间，Unix 秒；不是版本号或锁
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Session 状态：`idle`、`in_progress`、`requires_action`、`failed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          当前生效的 Agent 快照。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID；内联配置生成的是会话快照 ID，不是可复用的已保存 Agent，不能通过 Agent GET 查询
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

              模型 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span></div>

              自定义指令
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

              展示名称
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span></div>

              推理配置，包含 `effort`、`summary`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span></div>

              文本输出配置；包含 `format` 和 `verbosity`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array</span></div>

              工具配置
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>multi\_agent</code><span className="rkb-api-type">object / null</span></div>

              子 Agent 配置；包含 `enabled`、`max_concurrent_subagents`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment</code><span className="rkb-api-type">object</span></div>

          环境安全摘要；`type=none` 时只有 `type`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              环境类型；`none` 或 `openai_hosted`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              环境 ID，无权威来源时省略
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              环境状态：无权威来源时省略
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>environment\_template\_id</code><span className="rkb-api-type">string</span></div>

              环境模板 ID；无权威来源时省略
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>workspace\_directory</code><span className="rkb-api-type">string</span></div>

              工作目录；无权威来源时省略
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">string / null</span></div>

              环境错误说明；无权威来源时省略
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>desktop</code><span className="rkb-api-type">object / null</span></div>

              桌面配置；包含 `enabled`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>capability\_directories</code><span className="rkb-api-type">array\<string> / null</span></div>

              能力发现目录
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">object / null</span></div>

              网络策略；包含 `access`、`allowed_domains`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>packages</code><span className="rkb-api-type">object / null</span></div>

              包列表；包含 `npm`、`python`、`system`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>files</code><span className="rkb-api-type">array</span></div>

              环境文件安全元数据
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array</span></div>

              Skill 安全元数据
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>plugins</code><span className="rkb-api-type">array</span></div>

              插件信息，当前托管环境为 `[]`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          Session 元数据，空值为 `{}`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array\<string></span></div>

          创建时记录的 Vault ID，不代表挂载已完成
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>required\_actions</code><span className="rkb-api-type">array</span></div>

          需要客户端处理的 Function 调用；空时为 `[]`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              Item 类型，固定为 `function_call`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>turn\_id</code><span className="rkb-api-type">string</span></div>

              公开 Turn ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span></div>

              Function 调用 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

              函数名
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>arguments</code><span className="rkb-api-type">object</span></div>

              已解析的调用参数
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">string / null</span></div>

          Session 级错误说明，与 Turn 的结构化 error 不同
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
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-session-get-resp" />

      ```json
      {
        "id": "sess_xxx",
        "object": "agent.session",
        "created_at": 1794118835,
        "last_active_at": 1794118900,
        "status": "idle",
        "agent": {
          "id": "agent_xxx",
          "model": "qwen3.8-max",
          "instructions": "回答简洁。",
          "reasoning": {"effort": "none", "summary": "auto"},
          "text": {"format": {"type": "text"}, "verbosity": "medium"},
          "tools": [],
          "multi_agent": {"enabled": false, "max_concurrent_subagents": null},
          "name": null
        },
        "environment": {"type": "none"},
        "metadata": {},
        "required_actions": [],
        "vault_ids": [],
        "error": null,
        "usage": {
          "input_tokens": 12,
          "input_tokens_details": {"cached_tokens": 0},
          "output_tokens": 8,
          "output_tokens_details": {"reasoning_tokens": 0},
          "total_tokens": 20
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-session-get-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                         | 解决方案                                                 |
| -------- | -------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`  | 按路径参数格式传入有效值                                         |
| `401`    | `authentication_error` / `invalid_api_key`         | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`              | 使用当前工作空间中未归档且格式正确的 Session ID                        |
| `502`    | `server_error` / `agents_api_upstream_unavailable` | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`                |
