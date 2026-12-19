> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Session

> 更新 Session 的 metadata、模型、推理强度与服务档位，只影响后续 Turn。

<meta property="og:title" content="更新 Session" />

## 接口 <span id="h-oa-session-update-endpoint" />

成功返回 `200` 和更新后的完整 Session。更新只支持 `metadata`、`prompt_cache_options`、`agent.model` 和 `agent.reasoning.effort`。

更新只影响后续 Turn，不改变正在执行的 Turn，也不回写已保存的 Agent。并发更新冲突时返回 `409 conflict_error`，重新读取后重试。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/sessions/{session_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-oa-session-update-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-session-update-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          元数据，整体替换，缺失保持原值，`null` 或 `{}` 清空。最多 16 项，key 非空且不超过 64 字符，value 为字符串且不超过 512 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>prompt\_cache\_options</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          提示词缓存配置。缺失保持原值；`null` 清除配置；`{}` 按 `5m` 处理。只支持 `ttl`，传入其他字段返回 `400 unknown_parameter`。需要在消息内容块中设置 `prompt_cache_breakpoint` 配合使用，详见[显式缓存（Qwen4）](/zh/model-studio/explicit-cache-qwen4)。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>ttl</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              缓存时长，`5m` 或 `1h`，缺失为 `5m`；其他值返回 `400 invalid_value`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          会话级设置，缺失保持原值，`null` 拒绝，`{}` 合法但不修改设置。未知字段拒绝

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              后续 Turn 使用的模型，缺失保持原值，`null` 或全空白拒绝。更新入口上限 1,048,576 字符，模型变更必须属于当前工作空间可用的模型
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              只能包含 `effort`，不能传 `summary`，缺失保持原值，`null` 拒绝

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                  推理强度，`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`、`ultra`；`null` 重置为模型默认值
                </div>
              </div>
            </div>
          </div>

          `metadata`、`prompt_cache_options` 和 `agent` 至少出现一个。`spend_control` 当前不支持配置，传入返回 `400`（`unknown_parameter`）。空请求体、JSON `null` 或整个请求体为 `{}` 时返回 `400`。

          `agent: {}` 本身合法，但不会修改任何设置。更新先校验设置，再读取和合并资源；非法设置与资源不存在同时发生时，可能先返回 `400`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-session-update-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents/sessions/sess_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "metadata": {"source": "updated"},
            "agent": {
              "model": "qwen3.8-max",
              "reasoning": {"effort": "medium"}
            }
          }'
        ```

        ```python Python
        session = client.beta.agents.sessions.update(
            "sess_xxx",
            metadata={"source": "updated"},
            agent={
                "model": "qwen3.8-max",
                "reasoning": {"effort": "medium"},
            },
        )
        print(session.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-session-update-response" />

        返回更新后的完整 Session 对象。 字段不齐时为 `null`。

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
      ## 响应示例 <span id="h-oa-session-update-resp" />

      ```json
      {
        "id": "sess_xxx",
        "object": "agent.session",
        "created_at": 1794118835,
        "last_active_at": 1794119300,
        "status": "idle",
        "agent": {
          "id": "agent_xxx",
          "model": "qwen3.8-max",
          "instructions": "回答简洁。",
          "reasoning": {"effort": "medium", "summary": "auto"},
          "text": {"format": {"type": "text"}, "verbosity": "medium"},
          "tools": [],
          "multi_agent": {"enabled": false, "max_concurrent_subagents": null},
          "name": null
        },
        "environment": {"type": "none"},
        "metadata": {"source": "updated"},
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

## 错误码 <span id="h-oa-session-update-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                                                                                                               | 解决方案                                                              |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`                                                                                        | 至少传入 `metadata`、`prompt_cache_options` 或 `agent` 之一，并发送合法 JSON 对象 |
| `400`    | `invalid_request_error` / `unknown_parameter`、`invalid_type`、`invalid_value`                                                             | 删除未知字段，按字段说明修正类型和枚举值                                              |
| `400`    | `invalid_request_error` / `object_above_max_properties`、`empty_property_name`、`property_name_above_max_length`、`string_above_max_length` | 按字段说明缩短 `metadata` 或字符串字段                                         |
| `401`    | `authentication_error` / `invalid_api_key`                                                                                               | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY`              |
| `404`    | `not_found_error` / `not_found_error`                                                                                                    | 使用当前工作空间中未归档且格式正确的 Session ID                                     |
| `409`    | `conflict_error` / `conflict_error`                                                                                                      | 重新读取 Session 后重试                                                  |
| `502`    | `server_error` / `agents_api_upstream_unavailable`                                                                                       | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`                             |
