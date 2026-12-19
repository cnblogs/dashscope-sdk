> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Agent 版本

> 分页列出某智能体的全部历史版本，按版本号倒序返回。会话创建时锁定当时 version，会话详情中也会嵌入该版本的完整智能体快照。

<meta property="og:title" content="列出 Agent 版本" />

## 前提 <span id="h-ver-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-ver-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/{agent_id}/versions</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-ver-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Agent ID，格式 `agent_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-ver-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">可选</span></div>

          单页条数，默认 20，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标。首次不传，后续传上一次响应的 `next_page` 翻下一页
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-ver-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/agents/agent_xxx/versions" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for version in client.agents.list_versions("agent_xxx", limit=10):
            print(version.version, version.created_at)
        ```

        ```java Java
        CursorPage<AgentVersion> versions = client.agents().listVersions(
            "agent_xxx", AgentListParam.builder().limit(10).build());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-ver-dto" />

        响应包含 `data`（Agent 对象数组，每项为一个版本摘要对象，按版本号倒序排列）、`next_page`（下一页游标，无更多数据时为 `null`）与 `request_id`。版本对象为摘要，沿用既有版本历史字段，不保证包含 `multiagent.workflows` 与 `multiagent.reuse_workflows` 的完整配置。需要完整配置时，调用获取 Agent 接口并传入 `version` 参数读取固定版本。字段说明如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          版本记录数组。每项为以下结构：

          <Accordion title="data[] 版本记录">
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

                版本号
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span></div>

                Agent ID
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

                版本创建时间，ISO 8601
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>config</code><span className="rkb-api-type">object</span></div>

                该版本摘要中的模型、工具包、MCP 引用、技能、多智能体协作配置、业务元数据；版本摘要可能不包含 Workflow 配置。包含以下子字段：

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                    Agent ID
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                    Agent 名称
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">object</span></div>

                    来源信息，包含 `apiType`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>system</code><span className="rkb-api-type">string</span></div>

                    系统提示词
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">object</span></div>

                    模型配置，包含 `id`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array\<object></span></div>

                    工具包快照
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>mcpServers</code><span className="rkb-api-type">array\<object></span></div>

                    MCP Server 快照
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array\<object></span></div>

                    技能快照
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>multiagent</code><span className="rkb-api-type">object / null</span></div>

                    该版本的多智能体协作配置摘要；启用 Advisor 时包含 `advisor` 对象，仅返回 `type` 与 `model`。未配置时为 `null`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

                    业务元数据
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

                    该快照对应的版本号
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>gmtCreate</code><span className="rkb-api-type">string</span></div>

                    创建时间
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>gmtModified</code><span className="rkb-api-type">string</span></div>

                    修改时间
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>userId</code><span className="rkb-api-type">string</span></div>

                    用户 ID
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>workspaceId</code><span className="rkb-api-type">string</span></div>

                    工作空间 ID
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

                    状态
                  </div>
                </div>
              </div>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

          下一页游标；无更多数据时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string / null</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-ver-resp" />

      ```json
      {
        "data": [
          {
            "version": 2,
            "agent_id": "agent_xxx",
            "created_at": "2026-05-28T16:30:00+08:00",
            "config": {
              "id": "agent_xxx",
              "name": "data-analyst",
              "source": {
                "apiType": "dash"
              },
              "system": "你是数据分析专家。",
              "model": {
                "id": "qwen3.8-max"
              },
              "tools": [],
              "mcpServers": [],
              "skills": [],
              "multiagent": {
                "type": "coordinator",
                "agents": [],
                "advisor": {
                  "type": "enabled",
                  "model": "qwen3.8-max"
                }
              },
              "metadata": {},
              "version": 2,
              "gmtCreate": "2026-05-28T16:23:11+08:00",
              "gmtModified": "2026-05-28T16:30:00+08:00",
              "userId": "user_xxx",
              "workspaceId": "ws_xxx",
              "status": "active"
            }
          }
        ],
        "next_page": "1",
        "request_id": null
      }
      ```
    </div>
  </div>
</div>
