> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Agent

> 更新 Agent 配置；省略的顶层字段保持原值，传入的对象或数组整体替换。

<meta property="og:title" content="更新 Agent" />

## 接口 <span id="h-oa-agent-update-endpoint" />

成功返回 `200` 和更新后的完整 Agent 对象。更新采用顶层字段替换语义：省略的字段保持原值，显式传入的对象或数组整体替换，`null` 清除可空字段。更新不是递归 JSON Merge Patch；`metadata:{"a":"new"}` 会删除未出现在新对象中的旧 key。

`model` 可以省略，但显式 `null` 返回 `400`。更新冲突时服务端会重新读取并合并，最多尝试 3 次；耗尽返回 `500`；不提供公开的 `version` 或 ETag 条件更新字段。`{}` 不修改业务字段，也不保证 `updated_at` 一定变化。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/{agent_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-oa-agent-update-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Agent ID，格式 `agent_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-agent-update-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模型 ID；省略保持原值，显式 `null` 返回 `400`；修改后必须属于当前工作空间可用的模型，否则返回 `404 model_not_found`。可选模型见[创建 Agent 的可选模型](/zh/model-studio/openai-compatible-agents-api-agent-create#h-oa-agent-create-models)。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          展示名称，最多 128 字符；`null` 清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          自定义指令，最多 1,048,576 字符；`null` 清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          元数据，字符串键值对，整体替换，`null` 清空，`{}` 替换为空对象
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reasoning</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          推理配置，整体替换；`null` 清空。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              推理强度：`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              推理摘要：`concise`、`detailed`、`auto` 或 `null`；`null` 关闭摘要
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          文本配置，整体替换；`null` 清空。只支持固定 `text` 输出
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array / null</span><span className="rkb-api-optional">可选</span></div>

          工具列表，整体替换；`null` 清空，`[]` 替换为空列表。

          <Accordion title="属性">
            <Accordion title="function">
              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  函数名称，同一 Agent 内不能重复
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

                  MCP 服务标识，同一 Agent 内不能重复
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

          多 Agent 配置，整体替换；`null` 清空，不补默认并发值

          工具字段：每个工具必须提供 `type`，当前支持 `function`、`mcp`、`web_search`、`automations`。更新只保存配置，不代表工具可执行。

          未知顶层字段不会报错，可能被过滤并记录，不能以请求未报错判断字段已经生效。

          更新先校验 patch，再查询资源；非法 patch 与资源不存在同时发生时，可能先返回 `400`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-agent-update-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents/agent_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "example-agent",
            "metadata": {"purpose": "qa"},
            "reasoning": {"effort": "medium", "summary": "auto"},
            "tools": [{"type": "web_search"}]
          }'
        ```

        ```python Python
        agent = client.beta.agents.update(
            "agent_xxx",
            name="example-agent",
            metadata={"purpose": "qa"},
            reasoning={"effort": "medium", "summary": "auto"},
            tools=[{"type": "web_search"}],
        )
        print(agent.updated_at)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-agent-update-response" />

        返回更新后的完整 Agent 对象。 未设置的可选字段可能返回 `null`。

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
      ## 响应示例 <span id="h-oa-agent-update-resp" />

      ```json
      {
        "id": "agent_xxx",
        "object": "agent",
        "created_at": 1794117521,
        "updated_at": 1794117600,
        "name": "example-agent",
        "metadata": {"purpose": "qa"},
        "model": "qwen3.8-max",
        "reasoning": {"effort": "medium", "summary": "auto"},
        "text": null,
        "instructions": "回答简洁，必要时给出操作步骤。",
        "tools": [
          {
            "type": "web_search"
          }
        ],
        "multi_agent": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-agent-update-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                          | 解决方案                                                 |
| -------- | --------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`   | 按请求体字段说明修正类型、枚举、长度和跨字段约束；省略 `model`，不要传 `null`       |
| `400`    | `invalid_request_error` / `string_above_max_length` | 将 `instructions` 缩短到 1,048,576 字符以内                  |
| `401`    | `authentication_error` / `invalid_api_key`          | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `invalid_request_error` / `model_not_found`         | 改为当前工作空间可用的模型 ID                                     |
| `404`    | `not_found_error` / `not_found_error`               | 使用当前工作空间中存在且未删除的 Agent ID                            |
| `500`    | `server_error` / `server_error`                     | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
