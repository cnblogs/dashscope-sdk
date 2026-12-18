> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Session

> 返回会话元数据、嵌入的智能体快照与资源列表。事件历史与消息内容通过事件 API 获取。

<meta property="og:title" content="获取 Session" />

## 前提 <span id="h-sg-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-sg-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/{session_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sg-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-sg-dto" />

        响应为 Session 对象。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          会话 ID，格式 `sesn_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          会话状态：`idle` / `running` / `terminated`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>stop\_reason</code><span className="rkb-api-type">object / null</span></div>

          会话回到 `idle` 的原因，判别联合。`null`（`running`，或 `idle` 刚创建尚未产生结束原因）/ `{"type":"end_turn"}`（模型主动结束）/ `{"type":"retries_exhausted"}`（重试耗尽）/ `{"type":"requires_action","pending_batch_id":"...","pending_call_ids":[...]}`（等待工具审批，`pending_call_ids` 为待裁决调用列表）。仅在 `status=idle` 时用于判断交互状态；`running` 时为 `null`；`terminated` 是终态，客户端不应依赖其 `stop_reason`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `end_turn` / `requires_action` / `retries_exhausted`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>pending\_batch\_id</code><span className="rkb-api-type">string</span></div>

              待处理的工具审批批次 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>pending\_call\_ids</code><span className="rkb-api-type">array\<string></span></div>

              待裁决的工具调用 ID 列表
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          智能体配置完整快照，含 `id` / `version` / `name` / `model` / `system` / `tools` 等；会话级覆盖（若已设置）已并入快照

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID，格式 `agent_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

              要锁定的版本号；不传使用最新版本
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>multiagent.advisor</code><span className="rkb-api-type">object</span></div>

              当前 Session 生效的 Advisor 快照，仅返回 `type` 与 `model`；未配置或已降级关闭时不返回或为 `null`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>capabilities.advisor</code><span className="rkb-api-type">object</span></div>

          Advisor 冻结状态，包含 `configured`（是否配置有效 Advisor）、`enabled`（是否启用）与 `reason`（未启用或降级原因，正常为 `null`，声明不可用时为 `invalid_declared`）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

          绑定的运行环境 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandbox</code><span className="rkb-api-type">object</span></div>

          沙箱快照持久化配置与当前快照状态；未配置时省略

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enable\_snapshot</code><span className="rkb-api-type">boolean</span></div>

              当前 Session 是否开启快照持久化
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>snapshot\_persistent\_seconds</code><span className="rkb-api-type">integer</span></div>

              单份快照配置的保留时间，单位秒；未配置时不返回
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>is\_persisting</code><span className="rkb-api-type">boolean</span></div>

              当前 Session 是否正在保留可用快照；尚未取得统计时可能不返回
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>predict\_release\_time</code><span className="rkb-api-type">string / null</span></div>

              当前快照预计释放时间，ISO 8601 UTC；没有当前快照时为 `null`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage</code><span className="rkb-api-type">object</span></div>

          会话 token 用量统计，包含 `input_tokens`、`output_tokens`、`cache_read_input_tokens` 与 `cache_creation_input_tokens`。启用 Advisor 时，Advisor 咨询产生的 Token 计入同一组总用量字段，不新增独立的顶层字段，也不修改 `stats.active_seconds`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>usage.sandbox</code><span className="rkb-api-type">object</span></div>

          沙箱快照时长统计。创建响应中可能省略；已开启快照但尚未生成快照时，内部时长字段为 `null`。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>session\_total\_persisted\_hours</code><span className="rkb-api-type">integer / null</span></div>

              历史快照累计保留小时数；尚无统计时为 `null`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>latest\_snapshot\_persisted\_hours</code><span className="rkb-api-type">integer / null</span></div>

              当前最新快照已保留小时数；没有当前快照时为 `null`
            </div>
          </div>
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
          <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array of object</span></div>

          挂载的资源列表。按 `type` 区分文件、记忆库和 Git 仓库；Git 仓库不返回 `authorization_token`。

          - `id`：资源 ID，格式 `sesrsc_<ULID>`
          - `type`：`file` / `memory_store` / `git_repository`
          - `file_id`：文件资源返回内部副本 ID；记忆库资源为 `null`
          - `memory_store_id` / `name` / `access` / `instructions`：记忆库资源的元数据与挂载配置
          - `url`：Git 仓库的 HTTPS 地址，不含凭据
          - `mount_path`：挂载路径。文件带 `/mnt/session/uploads` 前缀；Git 仓库为实际检出路径，例如 `/workspace/project`
          - `checkout`：Git 仓库创建时指定的检出目标，包含 `type` 与 `name`（分支）或 `sha`（提交）；省略时为 `null`
          - `created_at` / `updated_at`：资源创建与最近更新时间，ISO 8601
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
          <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span></div>

          会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array of string</span></div>

          绑定的 Vault ID 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_configs</code><span className="rkb-api-type">array of object</span></div>

          会话级 MCP 请求头，每项含 `mcp_server_name` 与 `headers`；未配置时为空数组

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
      ## 请求示例 <span id="h-sg-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions/sesn_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        session = client.sessions.retrieve("sesn_xxx")
        print(session.id, session.status, session.title)
        ```

        ```java Java
        Session session = client.sessions().retrieve("sesn_xxx");
        System.out.println(session.getId() + " " + session.getStatus() + " " + session.getTitle());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sg-resp" />

      ```json
      {
        "id": "sesn_xxx",
        "type": "session",
        "status": "idle",
        "stop_reason": {
          "type": "requires_action",
          "pending_batch_id": "response_xxx:9f2c...",
          "pending_call_ids": [
            "call_xxx"
          ]
        },
        "agent": {
          "id": "agent_xxx",
          "type": "agent",
          "version": 1,
          "name": "data-analyst",
          "description": null,
          "model": {"id": "qwen3.7-max"},
          "system": "你是数据分析专家，使用 pandas 处理 CSV 文件。",
          "tools": [],
          "multiagent": {
            "type": "coordinator",
            "agents": [],
            "advisor": {
              "type": "enabled",
              "model": "qwen3.8-max"
            }
          }
        },
        "capabilities": {
          "advisor": {
            "configured": true,
            "enabled": true,
            "reason": null
          }
        },
        "environment_id": "env_xxx",
        "title": "Q3 销售数据分析",
        "resources": [
          {
            "id": "sesrsc_zzz",
            "type": "git_repository",
            "url": "https://gitlab.com/group/project",
            "mount_path": "/workspace/project",
            "checkout": {"type": "branch", "name": "main"},
            "created_at": "2026-11-28T02:00:55Z",
            "updated_at": "2026-11-28T02:00:55Z"
          }
        ],
        "metadata": {"biz_ticket_id": "1234"},
        "archived_at": null,
        "created_at": "2026-05-28T08:23:11Z",
        "updated_at": "2026-05-28T08:23:25Z",
        "request_id": "xxx",
        "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"},
        "vault_ids": ["vlt_xxx"],
        "mcp_configs": [{"mcp_server_name": "crm", "headers": {"X-Tenant-Id": "tenant-demo"}}]
      }
      ```
    </div>
  </div>
</div>

### 沙箱快照响应示例

当前存在可用快照时：

```json
{
  "sandbox": {
    "enable_snapshot": true,
    "snapshot_persistent_seconds": 172800,
    "is_persisting": true,
    "predict_release_time": "2026-11-17T06:09:50Z"
  },
  "usage": {
    "sandbox": {
      "session_total_persisted_hours": 3,
      "latest_snapshot_persisted_hours": 1
    }
  }
}
```

已开启快照但尚未生成快照时：

```json
{
  "sandbox": {
    "enable_snapshot": true,
    "snapshot_persistent_seconds": 172800,
    "is_persisting": false,
    "predict_release_time": null
  },
  "usage": {
    "sandbox": {
      "session_total_persisted_hours": null,
      "latest_snapshot_persisted_hours": null
    }
  }
}
```
