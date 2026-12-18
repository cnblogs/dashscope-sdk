> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Session

> 创建 Session，绑定 Agent 与运行环境，并可提交首轮输入。

<meta property="og:title" content="创建 Session" />

## 接口 <span id="h-oa-session-create-endpoint" />

非流式请求返回 `201` JSON；`stream=true` 时返回 `201 text/event-stream`。创建返回 `201` 表示 Session 和首轮输入已受理，不表示 Turn 已执行完成。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/sessions</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-session-create-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          运行环境，见下文
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string / null</span><span className="rkb-api-required">条件必填</span></div>

          已保存 Agent ID，最多 64 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

          内联 Agent 配置；与 `agent_id` 同时提供时作为会话级覆盖，未覆盖字段沿用已保存值

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

              模型 ID；内联创建必填；引用已保存 Agent 时可继承。创建预检最多 256 字符，必须命中当前工作空间可用的模型。可选模型见[创建 Agent 的可选模型](/zh/model-studio/openai-compatible-agents-api-agent-create#h-oa-agent-create-models)。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              系统指令，最多 1,048,576 Unicode 字符；执行时合并到系统提示词
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

              展示名称，不参与执行配置

              <Accordion title="reasoning">
                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>effort</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                    推理强度，`none`、`minimal`、`low`、`medium`、`high`、`xhigh`、`max`、`ultra`；未指定时返回 `none`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>summary</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                    推理摘要类型，`auto`、`concise`、`detailed` 或 `null`；`null` 关闭摘要。旧值 `"none"` 仍可传入，按 `null` 存储；未指定时返回 `null`，不回填 `auto`
                  </div>
                </div>
              </Accordion>

              <Accordion title="text">
                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>format</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

                    文本格式配置，`type` 为 `text` 或 `json_schema`；`json_schema` 时需提供 `schema`（JSON Schema 对象），最终输出遵循该 schema，工具调用不受影响。缺失或 `null` 为 `{"type":"text"}`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>verbosity</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                    输出详细程度，只接受 `medium`，缺失或 `null` 为 `medium`
                  </div>
                </div>
              </Accordion>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

              工具列表，缺失为空列表，显式 `null` 不接受。`function` 最多 32 个，MCP 最多 16 个

              <Accordion title="属性">
                <Accordion title="function">
                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      工具类型，固定为 `function`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      函数名称，1..64 字节，字符集 `A-Za-z0-9_.:-`；同一 Agent 内不能重复
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      函数说明，去除空白后非空，不超过 1024 字节
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>parameters</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                      参数定义；必须是 `type: object` 的 JSON Schema
                    </div>
                  </div>
                </Accordion>

                <Accordion title="mcp">
                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      工具类型，固定为 `mcp`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>server\_label</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      MCP 服务标识，1..64 字节，同一 Agent 内唯一
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>transport</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                      HTTP 或 stdio 传输配置

                      <div className="rkb-api-children">
                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                          传输类型，`http` 或 `stdio`
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>server\_url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                          MCP 服务地址；`service` 只接受百炼定位 URL（`/api/v1/mcps/{code}/mcp`）；`environment` 接受环境可达的普通 HTTP 地址
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>headers</code><span className="rkb-api-type">object\<string,string> / null</span><span className="rkb-api-optional">可选</span></div>

                          附加 HTTP 请求头
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>authorization</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

                          只用于 `connection_origin=environment` 的 HTTP 分支
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>command</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                          启动命令
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>cwd</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                          绝对路径；stdio 必须有环境
                        </div>

                        <div className="rkb-api-field">
                          <div className="rkb-api-field-head"><code>args</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

                          命令参数
                        </div>
                      </div>
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>allowed\_tools</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

                      允许调用的工具名列表；`null` 表示不过滤
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>connection\_origin</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                      连接来源，`service` 或 `environment`，默认 `service`
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                      是否要求 MCP 初始化成功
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

              多 Agent 配置，缺失或 `null` 为禁用；对象存在时 `enabled` 可省略，默认 `false`，显式 `null` 拒绝

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>max\_concurrent\_subagents</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

                  最大并发 Subagent 数，显式值要求 `enabled=true` 且为 `1..32`，显式 `null` 拒绝；启用时缺失默认 6，禁用时返回 `null`
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">string 或 array / null</span><span className="rkb-api-required">条件必填</span></div>

          首轮输入。字符串是单条 user 文本消息的简写；空字符串会被拒绝

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              消息角色，固定为 `user`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              消息类型，显式值只能是 `message`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

              消息内容，不能为空

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  内容片段类型；`input_text` 或 `input_image`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  文本内容，最多 1,048,576 字符；同一项不能同时包含 `image_url`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>image\_url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  图片 URL，最多 1,048,576 字符；同一项不能同时包含 `text`；不保证 URL 可访问
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          元数据，字符串键值对，最多 16 项；key 最多 64 字符，value 最多 512 字符；value 不接受 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>stream</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否返回 SSE 流，`true` 时创建响应直接返回 SSE 流，Session 进入 `idle` 或 `failed` 后结束，缺失为 `false`，`null` 不合法
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

          挂载的 Vault，最多 10 个，缺失或 `null` 为 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>prompt\_cache\_options</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          提示词缓存配置。缺失或 `null` 表示不设置；`{}` 按 `5m` 处理。只支持 `ttl`，传入其他字段返回 `400 unknown_parameter`。需要在消息内容块中设置 `prompt_cache_breakpoint` 配合使用，详见[显式缓存（Qwen4）](/zh/model-studio/explicit-cache-qwen4)。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>ttl</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              缓存时长，`5m` 或 `1h`，缺失为 `5m`；其他值返回 `400 invalid_value`
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-session-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents/sessions" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "agent": {
              "model": "qwen3.8-max",
              "instructions": "回答简洁。"
            },
            "environment": {"type": "none"},
            "input": "你好"
          }'
        ```

        ```python Python
        session = client.beta.agents.sessions.create(
            agent={
                "model": "qwen3.8-max",
                "instructions": "回答简洁。",
            },
            environment={"type": "none"},
            input="你好",
        )
        print(session.id, session.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

### Environment <span id="h-oa-session-create-environment" />

| 写法                                                | 说明                                   |
| ------------------------------------------------- | ------------------------------------ |
| `{"type":"none"}`                                 | 不创建沙箱，不提供 Shell、文件读写等内置工具            |
| `{"type":"openai_hosted"}`                        | 按请求内联配置创建托管环境                        |
| `{"type":"openai_hosted","environment_id":"..."}` | 引用已创建的环境；不能同时追加 `files`、`skills` 等配置 |

`openai_hosted` 支持的字段、限制和异步准备行为见[环境](/zh/model-studio/openai-compatible-agents-api-environment)。`self_hosted` 当前不支持。准备完成前引用该环境的 Session 可能创建失败；使用环境前先确认状态为 `ready`。

<Note>
  引用已有环境时，`vault_ids` 必须与环境创建时的 `vault_ids` 一致；不能在 Session 上追加新的 Vault。
</Note>

### Agent 配置 <span id="h-oa-session-create-agent" />

`agent` 用于内联创建或覆盖已保存 Agent。同时提供 `agent_id` 时按顶层字段替换：省略的字段保持已保存值，显式 `null` 按字段规则处理；最终有效配置会再次执行与内联配置相同的预检。

同时提供的示例：`{"agent_id":"agent_xxx","agent":{"instructions":"只回复 OK"},"environment":{"type":"none"},"input":"只回复 OK"}`。

`agent.id` 由响应生成或来自已保存 Agent，不能在内联配置中指定。`agent.metadata`、`compaction`、`experimental` 等未知字段会被拒绝。不同类型的工具不得夹带其他分支字段；布尔字段的 `null` 不等价于缺失。

### Message 与 Content <span id="h-oa-session-create-message" />

`input` 为数组时，每项是一条 user 消息。`message` 和 `content` 的未知字段会被拒绝。

未知顶层字段会被拒绝。`spend_control` 当前不支持配置，传入返回 `400`（`unknown_parameter`）。请求体上限 16 MiB；删除 `instructions` 后的 `agent` + `metadata` + `environment` 紧凑 JSON 上限 1,310,720 字节。

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-session-create-response" />

        字段不齐时为 `null`。 创建响应的 `status` 可以是 `in_progress`。HTTP `201` 表示 Session 和首轮输入已受理，不证明 Turn 成功；以 Turn 终态或 SSE 的 `agent.session.idle` 判断本轮结束。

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

          创建时记录的 Vault ID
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
      ## 响应示例 <span id="h-oa-session-create-resp" />

      ```json
      {
        "id": "sess_xxx",
        "object": "agent.session",
        "created_at": 1794118835,
        "last_active_at": 1794118835,
        "status": "in_progress",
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
          "input_tokens": 0,
          "input_tokens_details": {"cached_tokens": 0},
          "output_tokens": 0,
          "output_tokens_details": {"reasoning_tokens": 0},
          "total_tokens": 0
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-session-create-errors" />

业务错误返回 `error` 对象，包含 `type`、`code`、`message` 和 `param`。常见错误如下：

| HTTP 状态码 | 错误类型 / 错误码                                                                                  | 解决方案                                                               |
| -------- | ------------------------------------------------------------------------------------------- | ------------------------------------------------------------------ |
| `400`    | `invalid_request_error` / `missing_required_parameter`                                      | 传入 `environment`，例如 `{"type":"none"}` 或 `{"type":"openai_hosted"}` |
| `400`    | `invalid_request_error` / 具体 code 依字段而定                                                     | 按条件补齐 `input`；没有 `agent_id` 时补齐 `agent.model`                      |
| `400`    | `invalid_request_error` / `invalid_type`、`invalid_value`、`unknown_parameter`、`invalid_json` | 删除未知字段，修正字段类型和枚举值，并发送合法 JSON                                       |
| `400`    | `invalid_request_error` / 具体 code 依字段而定                                                     | 按字段说明缩短 `metadata`、`vault_ids` 或字符串字段                              |
| `401`    | `authentication_error` / `invalid_api_key`                                                  | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY`               |
| `404`    | `not_found_error` / `not_found_error`                                                       | 使用当前工作空间中存在的资源 ID                                                  |
| `502`    | `server_error` / `agents_api_upstream_unavailable`                                          | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`                              |
| `503`    | `server_error` / 具体服务错误码                                                                    | 稍后重试；持续失败时提交工单并提供 `x-request-id`                                   |
