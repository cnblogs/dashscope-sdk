> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Agent

> 创建一个可复用的 Agent 配置，保存模型、指令、工具与多 Agent 设置。

<meta property="og:title" content="创建 Agent" />

## 接口 <span id="h-oa-agent-create-endpoint" />

成功返回 `201` 和完整 Agent 对象。创建只保存配置，不启动 Session、模型或 MCP 服务；相同请求体重复提交会创建新资源。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-agent-create-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模型 ID，必须命中当前工作空间可用的模型，否则返回 `404 model_not_found`。可选模型见[可选模型](#h-oa-agent-create-models)。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          展示名称，最多 128 字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          追加到 Agent 默认指令的自定义指令，最多 1,048,576 字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          元数据，字符串键值对；建议最多 16 项，key 建议最多 64 字符，value 建议最多 512 字符。全部值必须是字符串。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          推理配置，包含以下字段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              推理强度：`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              推理摘要：`concise`、`detailed`、`auto` 或 `null`；`null` 关闭摘要。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          文本输出配置，包含以下字段。

          <div className="rkb-api-children">
            <Accordion title="format">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  输出格式类型，`text` 或 `json_schema`。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>schema</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

                  `json_schema` 时的 JSON Schema 对象；最终输出遵循该 schema，Function 调用不受影响。
                </div>
              </div>
            </Accordion>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>verbosity</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              输出详细程度，`low`、`medium`、`high`；Session 执行侧当前只接受 `medium`。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array / null</span><span className="rkb-api-optional">可选</span></div>

          工具配置。每个工具必须提供 `type`，当前支持 `function`、`mcp`、`web_search`、`automations`。创建只保存配置，不代表工具可执行。

          <Accordion title="属性">
            <Accordion title="function">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  函数名称
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string / null</span><span className="rkb-api-required">必填</span></div>

                  函数说明，可以传 `null`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                  函数入参 JSON Schema，必须声明 `type: object`
                </div>
              </div>
            </Accordion>

            <Accordion title="mcp">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>server\_label</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  MCP 服务标识
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>transport</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                  传输配置，见下方分支

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      传输类型，`http` 或 `stdio`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>server\_url</code><span className="rkb-api-type">string / null</span><span className="rkb-api-required">条件必填</span></div>

                      MCP 服务地址
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>headers</code><span className="rkb-api-type">object\<string,string> / null</span><span className="rkb-api-optional">可选</span></div>

                      附加 HTTP 请求头，不要放密钥
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>command</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                      启动命令
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>cwd</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                      工作目录，必须是绝对路径，路径段不能是 `.` 或 `..`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>args</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

                      命令参数
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_tools</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

                  允许调用的工具名列表；`null` 表示不过滤
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                  是否要求 MCP 初始化成功
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>connection\_origin</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                  连接来源，`service` 或 `environment`，默认 `service`
                </div>
              </div>
            </Accordion>

            <Accordion title="web_search">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  工具类型，固定为 `web_search`
                </div>
              </div>
            </Accordion>

            <Accordion title="automations">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  工具类型，固定为 `automations`
                </div>
              </div>
            </Accordion>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>multi\_agent</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          子 Agent 配置，包含以下字段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-required">必填</span></div>

              是否启用子 Agent 工具；父对象存在时必填。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_concurrent\_subagents</code><span className="rkb-api-type">integer / null</span><span className="rkb-api-optional">可选</span></div>

              并发子 Agent 上限；执行侧当前支持 `1..32`，默认 6。
            </div>
          </div>

          未知顶层字段不会报错，可能被过滤并记录，不能以请求未报错判断字段已经生效。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-agent-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "model": "qwen3.8-max",
            "name": "support-agent",
            "instructions": "回答简洁，必要时给出操作步骤。",
            "metadata": {"team": "support"}
          }'
        ```

        ```python Python
        agent = client.beta.agents.create(
            model="qwen3.8-max",
            name="support-agent",
            instructions="回答简洁，必要时给出操作步骤。",
            metadata={"team": "support"},
        )
        print(agent.id)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-agent-create-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Agent ID，按不透明字符串使用。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Agent 对象类型，固定为 `agent`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间的 Unix 秒时间戳。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近修改时间的 Unix 秒时间戳，不是版本号。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          展示名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span></div>

          元数据，保存的字符串键值对。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

          保存的模型 ID。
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

          保存的自定义指令。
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
      ## 响应示例 <span id="h-oa-agent-create-resp" />

      ```json
      {
        "id": "agent_xxx",
        "object": "agent",
        "created_at": 1794117521,
        "updated_at": 1794117521,
        "name": "support-agent",
        "metadata": {"team": "support"},
        "model": "qwen3.8-max",
        "reasoning": null,
        "text": null,
        "instructions": "回答简洁，必要时给出操作步骤。",
        "tools": null,
        "multi_agent": null
      }
      ```
    </div>
  </div>
</div>

## 可选模型 <span id="h-oa-agent-create-models" />

`model` 支持以下模型：

| **品牌**   | **模型 ID**                | **模型能力**       |
| -------- | ------------------------ | -------------- |
| 千问       | qwen4-max                | 推理模型、视觉理解、文本生成 |
| 千问       | qwen3.8-max              | 推理模型、视觉理解、文本生成 |
| 千问       | qwen3.7-max              | 推理模型、文本生成      |
| 千问       | qwen3.7-plus             | 推理模型、视觉理解、文本生成 |
| 千问       | qwen3.6-plus             | 推理模型、视觉理解、文本生成 |
| DeepSeek | deepseek-v4.1-flash-1214 | 推理模型、视觉理解、文本生成 |
| DeepSeek | deepseek-v4-pro          | 推理模型、文本生成      |
| 智谱 AI    | glm-5.3                  | 推理模型、文本生成      |
| 智谱 AI    | glm-5.2                  | 推理模型、文本生成      |
| 月之暗面     | kimi-k3                  | 推理模型、视觉理解、文本生成 |

具备视觉理解能力的模型可处理创建会话时传入的图片，详见[创建会话](/zh/model-studio/openai-compatible-agents-api-session-create)。

<Note>
  模型列表持续更新，以控制台创建 Agent 时的下拉列表为准。
</Note>

## 错误码 <span id="h-oa-agent-create-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                          | 解决方案                                                 |
| -------- | --------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`   | 按请求体说明补齐 `model`、修正字段类型和枚举、满足工具跨字段约束，并发送合法 JSON      |
| `400`    | `invalid_request_error` / `string_above_max_length` | 将 `instructions` 缩短到 1,048,576 字符以内                  |
| `401`    | `authentication_error` / `invalid_api_key`          | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `invalid_request_error` / `model_not_found`         | 改为当前工作空间可用的模型 ID                                     |
| `500`    | `server_error` / `server_error`                     | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |

鉴权、工作空间路由和限流错误可能由网关直接返回，结构可能与业务错误不同。
