> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Session

> 修改会话的 title、metadata、environment_variables、vault_ids、会话级智能体配置与会话级 MCP 请求头。会话更新是唯一会触发 session.updated 事件的操作。

<meta property="og:title" content="更新 Session" />

## 前提 <span id="h-su-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-su-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions/{session_id}</code></div>

  支持修改 `title`、`metadata`、`environment_variables`、`vault_ids`、会话级智能体配置（`agent`）与会话级 MCP 请求头（`mcp_configs`）。数组与对象字段整体替换，空值清空。`resources` 不能在更新接口中修改；Git 仓库凭据使用[更新 Git 仓库凭据](/zh/model-studio/session-resource-update)接口。<strong>会话更新是唯一会触发</strong>`session.updated`<strong>事件的操作</strong>。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-su-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-su-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>title</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          会话标题。省略保持原值，`null` 不执行更新
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值。整体替换；省略保持原值，`null` 不执行更新
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取。整体替换；空对象清空，省略保持原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array of string</span><span className="rkb-api-optional">可选</span></div>

          整体替换 Vault 绑定；空数组清空，省略保持原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          会话级智能体配置 patch，只能携带 `system` / `tools` / `mcp_servers` / `skills` 覆盖字段，携带其他字段（如 `type` / `id` / `version` / `model`）返回 invalid\_parameter。见[会话级配置 patch](#h-su-agent)

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID，格式 `agent_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

              要锁定的版本号；不传使用最新版本
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_configs</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          整体替换会话级 MCP 请求头，结构与[创建 Session](/zh/model-studio/session-create)一致；空数组清空，省略保持原值，`null` 非法。按会话动态传值的接入方法见[动态传入 MCP 鉴权 Header](/zh/model-studio/managed-agents-custom-mcp-skills#h-cm-dynamic-header)

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">string</span></div>

              `default` 或 `agentstudio_memory`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>entity\_id</code><span className="rkb-api-type">string</span></div>

              百炼记忆的挂载绑定实体 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>project\_ids</code><span className="rkb-api-type">array\<string></span></div>

              百炼记忆项目 ID；省略或为空时使用默认规则
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>profile\_schema</code><span className="rkb-api-type">string</span></div>

              用户画像模板 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span></div>

              记忆库 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>access</code><span className="rkb-api-type">string</span></div>

              记忆库访问权限
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string</span></div>

              记忆使用说明
            </div>
          </div>
        </div>
      </div>

      ## 会话级配置 patch <span id="h-su-agent" />

      `agent` patch 只修改本会话的配置快照，不生成智能体新版本。子字段取值语义（与创建 Session 的覆盖语义一致）：

| 取值               | 效果                 |
| ---------------- | ------------------ |
| 省略               | 保留已有覆盖             |
| `null`           | 删除该字段覆盖，重新继承智能体源配置 |
| `[]`（数组字段）       | 明确覆盖为空             |
| `""`（仅 `system`） | 明确使用空提示词           |
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-su-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions/sesn_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "title": "Q3 销售复盘",
            "metadata": {"biz_ticket_id": "1234", "status": "done"},
            "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"},
            "agent": {
              "system": "你是本会话专用的项目分析助手。",
              "skills": []
            },
            "mcp_configs": [
              {"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}
            ]
          }'
        ```

        ```python Python
        session = client.sessions.update(
            "sesn_xxx",
            title="Q3 销售复盘",
            metadata={"biz_ticket_id": "1234", "status": "done"},
            environment_variables={"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"},
            agent={"system": "你是本会话专用的项目分析助手。", "skills": []},
            mcp_configs=[{"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}],
        )
        ```

        ```java Java
        Map<String, String> metadata = new HashMap<>();
        metadata.put("biz_ticket_id", "1234");
        metadata.put("status", "done");

        Map<String, String> environmentVariables = new HashMap<>();
        environmentVariables.put("API_BASE_URL", "https://api.example.com");
        environmentVariables.put("LOG_LEVEL", "info");

        Map<String, Object> agentPatch = Map.of(
            "system", "你是本会话专用的项目分析助手。",
            "skills", List.of());
        Map<String, String> headers = Map.of("X-Tenant-Id", "tenant-demo");

        Session updated = client.sessions().update("sesn_xxx",
            SessionUpdateParam.builder()
                .title("Q3 销售复盘")
                .metadata(metadata)
                .environmentVariables(environmentVariables)
                .agent(agentPatch)
                .mcpConfigs(List.of(Map.of(
                    "mcp_server_name", "crm",
                    "headers", headers)))
                .build());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-su-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          会话 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          当前会话状态（更新不改变状态）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>title</code><span className="rkb-api-type">string</span></div>

          会话标题
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span></div>

          会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          更新后的智能体配置快照，会话级覆盖已并入。字段同[获取 Session](/zh/model-studio/session-get)

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID，格式 `agent_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

              要锁定的版本号；不传使用最新版本
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array of string</span></div>

          更新后的 Vault 绑定
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_configs</code><span className="rkb-api-type">array of object</span></div>

          更新后的会话级 MCP 请求头，每项含 `mcp_server_name` 与 `headers`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">string</span></div>

              `default` 或 `agentstudio_memory`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>entity\_id</code><span className="rkb-api-type">string</span></div>

              百炼记忆的挂载绑定实体 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>project\_ids</code><span className="rkb-api-type">array\<string></span></div>

              百炼记忆项目 ID；省略或为空时使用默认规则
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>profile\_schema</code><span className="rkb-api-type">string</span></div>

              用户画像模板 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span></div>

              记忆库 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>access</code><span className="rkb-api-type">string</span></div>

              记忆库访问权限
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">string</span></div>

              记忆使用说明
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-su-resp" />

      返回更新后的会话详情：`title` / `metadata` 等覆盖后的新值、`agent`（覆盖已并入的完整快照）、`mcp_configs`、`vault_ids`、`updated_at` 与 `request_id`。

      ```json
      {
        "id": "sesn_xxx",
        "type": "session",
        "status": "idle",
        "title": "Q3 销售复盘",
        "metadata": {"biz_ticket_id": "1234", "status": "done"},
        "updated_at": "2026-05-28T09:30:00Z",
        "request_id": "xxx",
        "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"},
        "agent": {
          "id": "agent_xxx",
          "type": "agent",
          "version": 1,
          "name": "data-analyst",
          "system": "你是本会话专用的项目分析助手。",
          "tools": [],
          "mcp_servers": [],
          "skills": []
        },
        "vault_ids": ["vlt_xxx"],
        "mcp_configs": [{"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}]
      }
      ```
    </div>
  </div>
</div>
