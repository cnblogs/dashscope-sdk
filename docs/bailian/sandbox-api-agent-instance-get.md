> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询或重新取得 Agent Handle

> 查询 Agent 实例状态、默认会话、底层 Sandbox ID 和能力，对 READY 实例重新取得 Handle。

<meta property="og:title" content="查询或重新取得 Agent Handle" />

## 前提 <span id="h-sbxapi-agent-instance-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。SDK 使用客户端 `apiKey(...)` 自动设置 `Authorization`。

## 接口 <span id="h-sbxapi-agent-instance-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/instances/\{instanceId}</code></div>

  查询 Agent 状态、默认会话、底层 Sandbox ID 和能力；`connect` 对 `READY` 实例取得 Handle。

  SDK 的 `getInstance(instanceId)`、`getInfo()` 返回 `AgentInstanceInfo`；`connect(instanceId)` 查询同一路径，只有 `READY` 才返回 `AgentHandle`，不会创建新实例；`agent.get()`、`agent.getInfo()` 重新读取实例。Python 对应 `client.agents.get_instance()`、`client.agents.connect()` 和 `agent.get()`、`agent.get_info()`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-instance-get-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instanceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          托管 Agent 实例 ID，来自 `AgentHandle.id()` 或启动回执的 `instance_id`；不是普通 Sandbox ID。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-instance-get-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时返回 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">object</span></div>

          实例业务对象。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          托管 Agent 实例 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.state</code><span className="rkb-api-type">string</span></div>

          生命周期状态：`PROVISIONING`、`INITIALIZING`、`READY`、`PAUSED`、`STOPPING`、`STOPPED`、`FAILED`、`EXPIRED`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.harness\_type</code><span className="rkb-api-type">string</span></div>

          Harness 类型：`deepseek-harness` 或 `openclaw`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.image\_name</code><span className="rkb-api-type">string</span></div>

          解析后的官方目录显示名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.image\_url</code><span className="rkb-api-type">string</span></div>

          实际选择的完整镜像 URL，不是目录内部主键。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.template\_source</code><span className="rkb-api-type">string</span></div>

          `CREATED` 表示本次创建模板，`REUSED` 表示按 `template_id` 复用。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.template\_id</code><span className="rkb-api-type">string</span></div>

          模板已关联后出现；新模板创建完成前可能省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.template\_version</code><span className="rkb-api-type">integer</span></div>

          模板解析完成后出现，标识实际使用的模板版本。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.build\_id</code><span className="rkb-api-type">string</span></div>

          模板构建解析完成后出现。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.sandbox\_id</code><span className="rkb-api-type">string</span></div>

          底层 Sandbox 记录可用时出现，为普通 Harness Sandbox API 使用的公开 Sandbox ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.default\_session\_id</code><span className="rkb-api-type">string</span></div>

          启动成功进入 `READY` 后出现。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.credential\_source</code><span className="rkb-api-type">string</span></div>

          `EXPLICIT` 表示提供了非空模型 Key，否则为 `NONE`；不包含 Key 内容。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.model\_config</code><span className="rkb-api-type">object</span></div>

          仅模型 Base URL 非空时出现，不返回 `api_key`；省略全部模型配置时本对象省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.model\_config.base\_url</code><span className="rkb-api-type">string</span></div>

          规范化后的模型 API 地址。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.model\_config.model\_id</code><span className="rkb-api-type">string</span></div>

          实际模型 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.compute</code><span className="rkb-api-type">object</span></div>

          启动选择的资源规格。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.compute.cpu</code><span className="rkb-api-type">integer</span></div>

          正整数，CPU 核数。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.compute.memory\_mib</code><span className="rkb-api-type">integer</span></div>

          正整数，内存 MiB。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.expires\_at</code><span className="rkb-api-type">string</span></div>

          Sandbox 分配完成后出现，ISO 8601 到期时间。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.max\_upload\_bytes</code><span className="rkb-api-type">long</span></div>

          附件上传上限，单位字节；默认 16777216，服从平台实际配置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities</code><span className="rkb-api-type">object</span></div>

          启动成功后出现，包含以下能力字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.multi\_turn</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.text\_events</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.token\_stream</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.event\_replay</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `received_events`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.cancel</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.session\_resume</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `same_process`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.capabilities.process\_restart\_resume</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `unsupported`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-instance-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$BASE_URL/instances/ai_example" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentHandle;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentInstanceInfo;

        AgentInstanceInfo instance = client.agents().getInstance("ai_example");
        AgentHandle agent = client.agents().connect("ai_example");
        AgentInstanceInfo current = agent.getInfo();
        ```

        ```python Python
        instance = client.agents.get_instance("ai_example")
        agent = client.agents.connect("ai_example")
        current = agent.get_info()
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-instance-get-resp-eg" />

      ```json
      {
        "request_id": "req_example",
        "data": {
          "instance_id": "ai_example",
          "state": "READY",
          "harness_type": "deepseek-harness",
          "image_name": "DeepSeek Harness",
          "image_url": "registry.example/team/deepseek-harness:tag",
          "template_source": "CREATED",
          "template_id": "template_example",
          "template_version": 1,
          "build_id": "build_example",
          "sandbox_id": "sbx_example",
          "default_session_id": "as_example",
          "credential_source": "EXPLICIT",
          "model_config": {
            "base_url": "https://model.example/v1",
            "model_id": "qwen3.7-plus"
          },
          "compute": {
            "cpu": 2,
            "memory_mib": 4096
          },
          "expires_at": "2026-11-19T12:30:00Z",
          "max_upload_bytes": 16777216,
          "capabilities": {
            "multi_turn": "supported",
            "text_events": "supported",
            "token_stream": "supported",
            "event_replay": "received_events",
            "cancel": "supported",
            "session_resume": "same_process",
            "process_restart_resume": "unsupported"
          }
        }
      }
      ```

      单实例详情不额外补 `created_at`，也不回传 `runtime_budget_seconds`、模型 `api_key` 或原生连接凭据。未完成初始化时 `template_id`、`build_id`、`sandbox_id`、`default_session_id`、`capabilities` 等字段按阶段省略，不能用已就绪示例推断它们始终存在。
    </div>
  </div>
</div>

<Note>
  `connect()` 只对 `READY` 实例返回 Handle，不会创建新实例。通过普通 Harness Sandbox API 暂停底层实例后，查询显示 `PAUSED`，恢复后显示 `READY`，到期前释放后显示 `STOPPED`；`EXPIRED` 表示生命周期到期。调用 Agent API 释放时返回 Operation，等待 `SUCCEEDED` 确认完成；重复释放复用进行中或已成功的 Operation，个人模板继续保留。`sandbox_id` 供普通 Harness Sandbox API 使用，本接口仍使用托管 Agent 的 `instance_id`。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
