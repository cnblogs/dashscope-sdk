> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Agent

> 创建一个智能体。请求体包含模型、系统提示词、工具包与技能配置；响应返回完整的 Agent 对象，初始 version 为 1。

<meta property="og:title" content="创建 Agent" />

## 前提 <span id="h-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-create-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          智能体名称，用于在控制台与列表中辨识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          智能体用途说明
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          模型配置。包含以下子字段：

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
          <div className="rkb-api-field-head"><code>system</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          系统提示词，定义角色与行为约束
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tools</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          工具包列表，按类型分组。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `builtin_toolkit` 或 `mcp_toolkit`；`builtin_toolkit` 至多一项，`mcp_toolkit` 可多项
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>default\_config</code><span className="rkb-api-type">object</span></div>

              该工具包下全部内置工具的默认配置，包含以下字段：

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span></div>

                  是否默认启用该工具包下的工具。`enabled: true` 时，未在 `configs` 中单独配置的内置工具默认启用；`false` 时，仅启用 `configs` 中显式设为 `enabled: true` 的工具
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>permission\_policy</code><span className="rkb-api-type">object</span></div>

                  该工具包的默认审批策略，包含 `type` 子字段。工具审批仅支持主智能体，不支持在子智能体中使用。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                      `always_allow`（直接执行）或 `always_ask`（每次调用前暂停等待人工确认）
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>configs</code><span className="rkb-api-type">array\<object></span></div>

              逐工具配置，覆盖 `default_config`。每项包含以下字段：

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

                  工具名称。内置工具包括 `bash`、`write`、`read`、`edit`、`glob`、`grep`、`web_search`、`web_fetch`、`todo_write`、`mark_artifacts`；`search_knowledgebases` 未配置时不启用检索
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span></div>

                  是否启用该工具
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>permission\_policy</code><span className="rkb-api-type">object</span></div>

                  该工具的审批策略，覆盖 `default_config.permission_policy`，包含 `type` 子字段。工具审批仅支持主智能体，不支持在子智能体中使用。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                      `always_allow`（直接执行）或 `always_ask`（每次调用前暂停等待人工确认）
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>params</code><span className="rkb-api-type">object</span></div>

                  工具专属参数。`search_knowledgebases` 需包含以下字段：

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>knowledge\_application\_id</code><span className="rkb-api-type">string</span></div>

                      知识检索服务 ID（形如 `aid-...`，不是单个知识库 ID）；缺少或为空时创建 Agent 返回 400。一个智能体最多配置一个 `search_knowledgebases` 工具
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mcp\_server\_name</code><span className="rkb-api-type">string</span></div>

              MCP 类工具需指定。MCP 工具的审批策略配置在本工具项的 `default_config` / `configs` 中，不在 `mcp_servers[]` 中设置
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_servers</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          MCP Server 引用列表。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `official` 或 `customer`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

              MCP Server 名称，可在百炼控制台 **MCP 管理**菜单的服务卡片上查看（自定义服务在创建时指定）
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          挂载的技能列表。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `official` 或 `customer`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

              Skill ID，在百炼控制台 **技能管理**菜单的技能详情页查看
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

              必须锁定到具体版本号
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>multiagent</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          多智能体协作配置。不传或为空表示单智能体。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              当前仅 `coordinator`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agents</code><span className="rkb-api-type">array\<object></span></div>

              编队条目列表，1-20 个；传空数组表示清空编队。每项包含以下字段：

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  `agent`（引用另一个 Agent）或 `self`（coordinator 自身，编队中最多一个）
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                  被引用的 Agent ID。`type=agent` 时必填，最长 64 字符；`type=self` 时不可传
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

                  被引用的 Agent 版本号。`type=agent` 时可选，>=1，不传取最新；`type=self` 时不可传
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>advisor</code><span className="rkb-api-type">object / null</span></div>

              Advisor 同步咨询配置。不传或为 `null` 表示不启用；启用时 `type` 与 `model` 均必填。详见 [多智能体协作](/zh/model-studio/managed-agents-multiagent)。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  当前仅 `enabled`；关闭 Advisor 时传 `null`，不支持 `disabled`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>model</code><span className="rkb-api-type">string</span></div>

                  精确固定模型 ID，须为平台允许的 Advisor 模型且当前账号可用
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>workflows</code><span className="rkb-api-type">object</span></div>

              内联脚本配置。不传表示关闭；与 `reuse_workflows` 可以独立开启，只复用时可以省略。配置后主 Agent 可生成并提交 JavaScript 脚本。包含以下字段：

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  `enabled` 或 `disabled`；提供该对象时必填
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>inline\_agents</code><span className="rkb-api-type">object</span></div>

                  内联脚本调用 Agent 的权限配置，包含 `type` 子字段。`type=disabled` 时禁止内联脚本使用 Session 默认 Agent，只能调用 `predefined_agents` 中的固定 Agent；`type=enabled` 时允许使用默认 Agent，`predefined_agents` 可以为空。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                      `enabled` 或 `disabled`，缺省 `disabled`
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>predefined\_agents</code><span className="rkb-api-type">array\<object></span></div>

                  内联脚本可调用的固定 Agent 版本列表，最多 20 项，同一列表中的 `id` 不能重复；每项含 `id` 与 `version`
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>reuse\_workflows</code><span className="rkb-api-type">object</span></div>

              已发布动态工作流复用配置。包含以下字段：

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  `enabled` 或 `disabled`，缺省 `disabled`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>workflows</code><span className="rkb-api-type">array\<object></span></div>

                  固定发布版本引用列表，最多 20 项，同一工作流 ID 不能重复；`id` 需替换为已绑定的工作流 ID，不能原样运行。每项含 `id` 与 `version`
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值，不影响模型行为
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-create-eg" />

      以下示例包含可选字段，实际使用时按需保留；`agent_researcher`、`wf_xxxxxxxx`、`aid-xxxxxxxx`、`skill_xxx` 需替换为真实值。

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/agents" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "data-analyst",
            "description": "数据分析助手",
            "model": {"id": "qwen3.8-max"},
            "system": "你是数据分析专家，使用 pandas 处理 CSV 文件。",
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
        agent = client.agents.create(
            name="data-analyst",
            model="qwen3.8-max",
            description="数据分析助手",
            system_prompt="你是数据分析专家，使用 pandas 处理 CSV 文件。",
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
        print(agent.id)       # "agent_xxx"
        print(agent.version)  # 1
        ```

        ```java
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

        Agent agent = client.agents().create(AgentCreateParam.builder()
            .name("data-analyst")
            .model("qwen3.8-max")
            .description("数据分析助手")
            .systemPrompt("你是数据分析专家，使用 pandas 处理 CSV 文件。")
            .tools(List.of(toolkit))
            .mcpServers(List.of())
            .skills(List.of(skill))
            .multiagent(multiagent)
            .metadata(Map.of("team", "data"))
            .build());
        System.out.println(agent.getId());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-create-dto" />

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

          智能体用途说明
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

              该工具包下全部内置工具的默认配置，包含 `enabled` 与 `permission_policy`；`configs` 按工具覆盖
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

          本次请求的唯一标识，排查问题时附带
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-create-resp" />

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
