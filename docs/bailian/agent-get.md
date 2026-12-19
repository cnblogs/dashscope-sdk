> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Agent

> 根据智能体 ID 返回完整配置。默认返回最新版本，可通过 version 参数指定历史版本。

<meta property="og:title" content="获取 Agent" />

## 前提 <span id="h-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/{agent_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-get-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Agent ID，格式 `agent_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-get-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          版本号（大于等于 1 的整数字符串）或 `latest`；不传时返回最新版本，传正整数字符串时读取固定版本快照
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-get-eg" />

      <CodeGroup>
        ```bash curl
        # 默认返回最新版本
        curl "$AGENTSTUDIO_URL/agents/agent_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"

        # 指定版本
        curl "$AGENTSTUDIO_URL/agents/agent_xxx?version=3" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        # 默认返回最新版本
        agent = client.agents.retrieve("agent_xxx")

        # 指定版本
        agent = client.agents.retrieve("agent_xxx", version=3)
        ```

        ```java Java
        // 默认返回最新版本
        Agent agent = client.agents().retrieve("agent_xxx");

        // 指定版本
        Agent agentV2 = client.agents().retrieve("agent_xxx", 2);
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-get-dto" />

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

          当前版本号，每次更新自动递增；会话创建时锁定该值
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

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-get-resp" />

      ```json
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
        "multiagent": {
          "type": "coordinator",
          "agents": [
            {"type": "self"},
            {"type": "agent", "id": "agent_researcher", "version": 3}
          ],
          "advisor": {
            "type": "enabled",
            "model": "qwen3.8-max"
          },
          "workflows": {
            "type": "enabled",
            "inline_agents": {"type": "enabled"},
            "predefined_agents": []
          },
          "reuse_workflows": {
            "type": "enabled",
            "workflows": [
              {"id": "wf_01M7RMD9PRNVEPY2QKW1MA36TE", "version": 1}
            ]
          }
        },
        "metadata": {},
        "version": 1,
        "created_at": "2026-05-28T16:23:11.456+08:00",
        "updated_at": "2026-05-28T16:30:00.000+08:00",
        "archived_at": null,
        "workspace_id": "ws_xxx",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>
