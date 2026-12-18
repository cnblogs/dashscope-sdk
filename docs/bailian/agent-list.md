> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Agent

> 分页列出当前工作空间下的智能体，按 created_at 倒序返回。默认不包含已归档项，传 include_archived=true 可包含。

<meta property="og:title" content="列出 Agent" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">可选</span></div>

          单页条数，默认 20，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标。首次不传，后续传上一次响应的 `next_page` 翻下一页
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>include\_archived</code><span className="rkb-api-type">bool</span><span className="rkb-api-optional">可选</span></div>

          是否包含已归档智能体，默认 `false`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/agents?limit=20&include_archived=true" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for agent in client.agents.list(limit=20, include_archived=True):
            print(agent.id, agent.name, agent.model['id'])
        ```

        ```java Java
        CursorPage<Agent> page = client.agents().list(AgentListParam.builder()
            .limit(20).includeArchived(true).build());
        for (Agent a : page.getData()) System.out.println(a.getId() + " " + a.getName());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-list-resp-2" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Agent></span></div>

          Agent 对象数组

          <Accordion title="data[] Agent 对象字段">
            <div className="rkb-api-children">
              <span id="h-list-dto" />

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                智能体 ID，格式 `agent_<ULID>`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                固定为 `agent`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">int</span></div>

                当前版本号，每次更新自动递增
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                智能体名称
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

                用途说明
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>system</code><span className="rkb-api-type">string</span></div>

                系统提示词
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">object</span></div>

                模型配置，包含 `id` 等模型参数

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                    模型 ID，如 `qwen3.7-max`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>enable\_thinking</code><span className="rkb-api-type">boolean</span></div>

                    是否启用思考模式
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>max\_tokens</code><span className="rkb-api-type">integer</span></div>

                    最大生成长度
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>temperature</code><span className="rkb-api-type">number</span></div>

                    温度参数，控制随机性
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>thinking\_budget</code><span className="rkb-api-type">integer</span></div>

                    思考预算长度
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array\<object></span></div>

                工具包列表，按类型分组

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    `builtin_toolkit` 或 `mcp_toolkit`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>default\_config</code><span className="rkb-api-type">object</span></div>

                    默认工具配置，包含 `enabled` 与 `permission_policy`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>configs</code><span className="rkb-api-type">array\<object></span></div>

                    逐工具配置，覆盖 `default_config`；支持 `params`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>mcp\_server\_name</code><span className="rkb-api-type">string</span></div>

                    MCP 类工具需指定
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>mcp\_servers</code><span className="rkb-api-type">array\<object></span></div>

                MCP Server 引用列表

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    `official` 或 `customer`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                    MCP Server 名称
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array\<object></span></div>

                挂载的技能列表

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    `official` 或 `customer`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

                    Skill ID
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

                    必须锁定到具体版本号
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>multiagent</code><span className="rkb-api-type">object</span></div>

                多智能体协作配置

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    当前仅 `coordinator`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>agents</code><span className="rkb-api-type">array\<object></span></div>

                    编队条目，1-20 个；每项含 `type`、`id`、`version`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>advisor</code><span className="rkb-api-type">object / null</span></div>

                    Advisor 同步咨询配置；仅返回 `type` 与 `model`。未配置或已关闭时不返回该字段；若 `multiagent` 下无其他协作配置，则整个 `multiagent` 为 `null`
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

                业务自定义键值，不影响模型行为
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string / null</span></div>

                归档时间，未归档时为 `null`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

                创建时间，ISO 8601
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

                最近更新时间，ISO 8601
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>workspace\_id</code><span className="rkb-api-type">string</span></div>

                所属工作空间 ID
              </div>
            </div>
          </Accordion>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              模型 ID，如 `qwen3.7-max`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_thinking</code><span className="rkb-api-type">boolean</span></div>

              是否启用思考模式
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>max\_tokens</code><span className="rkb-api-type">integer</span></div>

              最大生成长度
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>temperature</code><span className="rkb-api-type">number</span></div>

              温度参数，控制随机性
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>thinking\_budget</code><span className="rkb-api-type">integer</span></div>

              思考预算长度
            </div>
          </div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `builtin_toolkit` 或 `mcp_toolkit`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>default\_config</code><span className="rkb-api-type">object</span></div>

              默认工具配置，包含 `enabled` 与 `permission_policy`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>configs</code><span className="rkb-api-type">array\<object></span></div>

              逐工具配置，覆盖 `default_config`；支持 `params`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mcp\_server\_name</code><span className="rkb-api-type">string</span></div>

              MCP 类工具需指定
            </div>
          </div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `official` 或 `customer`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

              MCP Server 名称
            </div>
          </div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `official` 或 `customer`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

              Skill ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

              必须锁定到具体版本号
            </div>
          </div>

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              当前仅 `coordinator`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agents</code><span className="rkb-api-type">array\<object></span></div>

              编队条目，1-20 个；每项含 `type`、`id`、`version`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>advisor</code><span className="rkb-api-type">object / null</span></div>

              Advisor 同步咨询配置；仅返回 `type` 与 `model`。未配置或已关闭时不返回该字段；若 `multiagent` 下无其他协作配置，则整个 `multiagent` 为 `null`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

          下一页游标；无更多数据时不返回或为 `null`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-list-resp" />

      ```json
      {
        "data": [
          {
            "type": "agent",
            "id": "agent_xxx",
            "name": "data-analyst",
            "model": {
              "id": "qwen3.8-max",
              "temperature": null,
              "max_tokens": null,
              "enable_thinking": null,
              "thinking_budget": null
            },
            "system": "你是数据分析专家。",
            "description": "数据分析助手",
            "tools": [],
            "mcp_servers": [],
            "skills": [],
            "multiagent": null,
            "metadata": {},
            "version": 1,
            "created_at": "2026-05-28T16:23:11.456+08:00",
            "updated_at": "2026-05-28T16:30:00.000+08:00",
            "archived_at": null,
            "workspace_id": "ws_xxx",
            "request_id": "req_xxx"
          }
        ],
        "next_page": "agent_xxx",
        "request_id": null
      }
      ```
    </div>
  </div>
</div>
