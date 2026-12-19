> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Agent

> 采用全量替换语义：请求体须包含 version（当前版本号，用于乐观锁）以及完整的智能体配置，缺省的字段视为清空；不传 multiagent 时保留原多智能体配置。若 version 与服务端不一致返回 409 冲突；成功后 version 自动递增，已绑定旧版本的会话不受影响。

<meta property="og:title" content="更新 Agent" />

## 前提 <span id="h-update-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-update-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/{agent_id}</code></div>

  ## 语义 <span id="h-update-semantic" />

  采用<strong>全量替换</strong>：请求体须包含 `version`（当前版本号，用于乐观锁）以及完整的 `name`、`model`、`system`、`tools` 等字段，缺省的字段视为清空。`multiagent` 例外：不传时保留历史配置（含 `advisor`）；传入时按整体替换处理，其中省略 `advisor` 键时保留历史 Advisor 配置。成功后响应中 `version` 自动递增；已绑定旧版本的会话不受影响。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-update-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Agent ID，格式 `agent_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-update-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">int</span><span className="rkb-api-required">必填</span></div>

          当前版本号，用于乐观锁。若与服务端不一致返回 409 冲突
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          智能体名称，缺省视为清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          模型配置，结构 `{"id": "qwen3.7-max"}`，必填子字段 `id`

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
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          智能体用途说明，缺省视为清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>system</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          系统提示词，缺省视为清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          工具包列表，按类型分组。`builtin_toolkit` 至多一项，`mcp_toolkit` 可多项，缺省视为清空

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
          <div className="rkb-api-field-head"><code>mcp\_servers</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          MCP Server 引用列表，缺省视为清空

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
          <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          挂载的技能列表，缺省视为清空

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
          <div className="rkb-api-field-head"><code>multiagent</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          多智能体协作配置。不传 `multiagent` 表示保留历史配置（含 `advisor`）；传入时按整体替换处理，并在 `multiagent` 内省略 `advisor` 键时保留历史 Advisor 配置，显式传 `null` 才清空。传入时一并发送需要保留的 `agents`、`workflows` 与 `reuse_workflows`，不要依赖服务端逐字段合并嵌套对象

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

              Advisor 同步咨询配置。省略该键表示保留历史配置；传入与当前一致的配置视为未变更，不重新触发准入校验；传 `null` 表示清空；提供对象时 `type` 与 `model` 均必填
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值，缺省视为清空
        </div>

        以上字段为完整请求体；未传字段视为清空，`multiagent` 与 `multiagent.advisor` 除外：不传 `multiagent` 时保留原配置，`multiagent` 内省略 `advisor` 时保留历史 Advisor 配置。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-update-eg" />

      以下示例包含可选字段，实际使用时按需保留；`agent_researcher`、`wf_xxxxxxxx`、`aid-xxxxxxxx`、`skill_xxx` 需替换为真实值。

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/agents/agent_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "version": 1,
            "name": "data-analyst",
            "description": "数据分析助手",
            "model": {"id": "qwen3.8-max"},
            "system": "你是资深数据分析师，输出结论时附带置信度。",
            "tools": [
              {
                "type": "builtin_toolkit",
                "default_config": {"enabled": false, "permission_policy": {"type": "always_allow"}},
                "configs": [
                  {"name": "bash", "enabled": true, "permission_policy": {"type": "always_ask"}},
                  {"name": "read", "enabled": true},
                  {"name": "write", "enabled": true},
                  {"name": "search_knowledgebases", "enabled": true, "params": {"knowledge_application_id": "aid-xxxxxxxx"}}
                ]
              }
            ],
            "mcp_servers": [],
            "skills": [
              {"type": "customer", "skill_id": "skill_xxx", "version": "1.0"}
            ],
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
                  {"id": "wf_xxxxxxxx", "version": 1}
                ]
              }
            },
            "metadata": {"team": "data"}
          }'
        ```

        ```python Python
        current = client.agents.retrieve("agent_xxx")
        agent = client.agents.update(
            "agent_xxx",
            version=current.version,
            name="data-analyst",
            model="qwen3.8-max",
            description="数据分析助手",
            system_prompt="你是资深数据分析师，输出结论时附带置信度。",
            tools=[
                {"type": "builtin_toolkit",
                 "default_config": {"enabled": False},
                 "configs": [
                     {"name": "bash", "enabled": True},
                     {"name": "read", "enabled": True},
                     {"name": "write", "enabled": True},
                     {"name": "search_knowledgebases", "enabled": True,
                      "params": {"knowledge_application_id": "aid-xxxxxxxx"}},
                 ]}
            ],
            mcp_servers=[],
            skills=[{"type": "customer", "skill_id": "skill_xxx", "version": "1.0"}],
            multiagent={
                "type": "coordinator",
                "agents": [
                    {"type": "self"},
                    {"type": "agent", "id": "agent_researcher", "version": 3},
                ],
                "advisor": {"type": "enabled", "model": "qwen3.8-max"},
                "workflows": {
                    "type": "enabled",
                    "inline_agents": {"type": "enabled"},
                    "predefined_agents": [],
                },
                "reuse_workflows": {
                    "type": "enabled",
                    "workflows": [{"id": "wf_xxxxxxxx", "version": 1}],
                },
            },
            metadata={"team": "data"},
        )
        ```

        ```java
        Agent current = client.agents().retrieve("agent_xxx");

        RosterEntry self = new RosterEntry();
        self.setType("self");

        RosterEntry researcher = new RosterEntry();
        researcher.setType("agent");
        researcher.setId("agent_researcher");
        researcher.setVersion(3);

        WorkflowInlineAgentsConfig inlineAgents = new WorkflowInlineAgentsConfig();
        inlineAgents.setType(WorkflowPermissionType.ENABLED);

        WorkflowConfig workflows = new WorkflowConfig();
        workflows.setType(WorkflowPermissionType.ENABLED);
        workflows.setInlineAgents(inlineAgents);
        workflows.setPredefinedAgents(List.of());

        WorkflowResourceReference workflow = new WorkflowResourceReference();
        workflow.setId("wf_xxxxxxxx");
        workflow.setVersion(1);

        ReuseWorkflowsConfig reuseWorkflows = new ReuseWorkflowsConfig();
        reuseWorkflows.setType(WorkflowPermissionType.ENABLED);
        reuseWorkflows.setWorkflows(List.of(workflow));

        MultiAgentConfig multiagent = new MultiAgentConfig();
        multiagent.setType("coordinator");
        multiagent.setAgents(List.of(self, researcher));
        multiagent.setWorkflows(workflows);
        multiagent.setReuseWorkflows(reuseWorkflows);

        PermissionPolicy defaultPolicy = new PermissionPolicy();
        defaultPolicy.setType("always_allow");

        DefaultConfig defaultConfig = new DefaultConfig();
        defaultConfig.setEnabled(false);
        defaultConfig.setPermissionPolicy(defaultPolicy);

        PerToolConfig bash = new PerToolConfig();
        bash.setName("bash");
        bash.setEnabled(true);
        PermissionPolicy ask = new PermissionPolicy();
        ask.setType("always_ask");
        bash.setPermissionPolicy(ask);

        PerToolConfig read = new PerToolConfig();
        read.setName("read");
        read.setEnabled(true);

        PerToolConfig write = new PerToolConfig();
        write.setName("write");
        write.setEnabled(true);

        PerToolConfig knowledge = new PerToolConfig();
        knowledge.setName("search_knowledgebases");
        knowledge.setEnabled(true);
        knowledge.setParams(Map.of("knowledge_application_id", "aid-xxxxxxxx"));

        ToolConfig toolkit = new ToolConfig();
        toolkit.setType("builtin_toolkit");
        toolkit.setDefaultConfig(defaultConfig);
        toolkit.setConfigs(List.of(bash, read, write, knowledge));

        SkillConfig skill = new SkillConfig();
        skill.setType("customer");
        skill.setSkillId("skill_xxx");
        skill.setVersion("1.0");

        Agent updated = client.agents().update("agent_xxx", AgentUpdateParam.builder()
            .version(current.getVersion())
            .name("data-analyst")
            .model("qwen3.8-max")
            .description("数据分析助手")
            .systemPrompt("你是资深数据分析师，输出结论时附带置信度。")
            .tools(List.of(toolkit))
            .mcpServers(List.of())
            .skills(List.of(skill))
            .multiagent(multiagent)
            .metadata(Map.of("team", "data"))
            .build());
        System.out.println(updated.getVersion());
        ```
      </CodeGroup>

      关闭 Advisor 时显式传 `null`：

      ```json
      {
        "version": 2,
        "multiagent": {
          "type": "coordinator",
          "agents": [],
          "advisor": null
        }
      }
      ```
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-update-dto" />

        响应为更新后的 Agent 对象，`version` 自动递增。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          智能体 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `agent`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">int</span></div>

          新版本号（自动递增）；已绑定旧版本的会话不受影响
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          请求体覆盖后的新值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          请求体覆盖后的新值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>system</code><span className="rkb-api-type">string</span></div>

          请求体覆盖后的新值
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

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间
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
      ## 响应示例 <span id="h-update-resp" />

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
        "tools": [
          {
            "type": "builtin_toolkit",
            "default_config": {"enabled": false, "permission_policy": {"type": "always_allow"}},
            "configs": [
              {"name": "bash", "enabled": true, "permission_policy": {"type": "always_ask"}},
              {"name": "read", "enabled": true},
              {"name": "write", "enabled": true},
              {"name": "search_knowledgebases", "enabled": true, "params": {"knowledge_application_id": "aid-xxxxxxxx"}}
            ]
          }
        ],
        "mcp_servers": [],
        "skills": [
          {"type": "customer", "skill_id": "skill_xxx", "version": "1.0"}
        ],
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
              {"id": "wf_xxxxxxxx", "version": 1}
            ]
          }
        },
        "metadata": {"team": "data"},
        "version": 2,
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
