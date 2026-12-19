> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Agent

> 根据 Agent ID 返回完整的 Agent 配置。

<meta property="og:title" content="获取 Agent" />

## 接口 <span id="h-oa-agent-get-endpoint" />

成功返回 `200` 和完整 Agent 对象。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/{agent_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-agent-get-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Agent ID，按不透明字符串使用

          本接口没有 Query 参数。`agent_id` 格式错误、不存在、已删除或属于其他工作空间时返回 `404`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-agent-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/agent_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        agent = client.beta.agents.retrieve("agent_xxx")
        print(agent.id, agent.model)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-agent-get-response" />

        未设置的可选字段可能返回 `null`。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Agent ID，按不透明字符串使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Agent 对象类型，固定为 `agent`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间的 Unix 秒时间戳
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近修改时间的 Unix 秒时间戳，不是版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span></div>

          元数据，保存的字符串键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

          保存的模型 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span></div>

          推理配置。两项均可为 `null`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span></div>

              推理强度：`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span></div>

              推理摘要：`concise`、`detailed`、`auto` 或 `null`；`null` 关闭摘要
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span></div>

          文本输出配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object</span></div>

              输出格式。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string / null</span></div>

                  输出格式类型：`text` 或 `json_schema`；`json_schema` 时包含 `schema`
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>verbosity</code><span className="rkb-api-type">string / null</span></div>

              输出详细程度，`low`、`medium`、`high`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span></div>

          保存的自定义指令
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array / null</span></div>

          保存的工具配置；每个分支只返回本分支字段

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>function</code><span className="rkb-api-type">object</span></div>

              Function 工具配置，返回 `name`、`description`、`parameters`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mcp</code><span className="rkb-api-type">object</span></div>

              MCP 工具配置，返回 `server_label`、`transport`、`allowed_tools`、`required`、`connection_origin`；`transport` 为 `http` 或 `stdio`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>web\_search</code><span className="rkb-api-type">object</span></div>

              Web Search 工具配置，返回 `type` 和已保存的配置
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>multi\_agent</code><span className="rkb-api-type">object / null</span></div>

          子 Agent 配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span></div>

              是否启用子 Agent 工具
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_concurrent\_subagents</code><span className="rkb-api-type">integer / null</span></div>

              最大并发子 Agent 数；不补默认值
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-agent-get-resp" />

      ```json
      {
        "id": "agent_xxx",
        "object": "agent",
        "created_at": 1794117521,
        "updated_at": 1794117521,
        "name": "quickstart-agent",
        "metadata": null,
        "model": "qwen3.8-max",
        "reasoning": null,
        "text": null,
        "instructions": "回答简洁，只输出必要信息。",
        "tools": null,
        "multi_agent": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-agent-get-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在且未删除的 Agent ID                            |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
