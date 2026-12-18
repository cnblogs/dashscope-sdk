> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列举 Agent 实例

> 分页查询当前调用身份可访问的 Agent 实例，返回实例列表和下一页游标。

<meta property="og:title" content="列举 Agent 实例" />

## 前提 <span id="h-sbxapi-agent-instance-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。SDK 使用客户端 `apiKey(...)` 自动设置 `Authorization`。

## 接口 <span id="h-sbxapi-agent-instance-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/instances</code></div>

  分页查回当前调用身份可访问的 Agent 实例，按资源登记顺序倒序返回；一次只返回一页。

  SDK 使用 `agents().listInstances()` 或 `listInstances(limit, cursor)`，返回 `AgentPage<AgentInstanceInfo>`：`items()` 为本页实例，`nextCursor()` 为下一页游标，没有下一页时为 `null`。Python 使用 `client.agents.list_instances(limit=..., cursor=...)`，读取 `items` 和 `next_cursor`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-sbxapi-agent-instance-list-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 50，范围 1–100。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cursor</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          省略表示首页。传入同一身份、同一资源集合及同一父资源返回的 `next_cursor`，最多 256 字符。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-instance-list-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时返回 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">object</span></div>

          列表业务对象。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items</code><span className="rkb-api-type">array</span></div>

          本页实例，空集合返回 `[]`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.next\_cursor</code><span className="rkb-api-type">string</span></div>

          仅存在下一页时出现；最后一页省略，SDK 的 `nextCursor()` 返回 `null`。
        </div>
      </div>

      ## 实例字段 <span id="h-sbxapi-agent-instance-list-item" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].instance\_id</code><span className="rkb-api-type">string</span></div>

          托管 Agent 实例 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].state</code><span className="rkb-api-type">string</span></div>

          生命周期状态：`PROVISIONING`、`INITIALIZING`、`READY`、`PAUSED`、`STOPPING`、`STOPPED`、`FAILED`、`EXPIRED`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].harness\_type</code><span className="rkb-api-type">string</span></div>

          Harness 类型：`deepseek-harness` 或 `openclaw`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].image\_name</code><span className="rkb-api-type">string</span></div>

          解析后的官方目录显示名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].image\_url</code><span className="rkb-api-type">string</span></div>

          实际选择的完整镜像 URL，不是目录内部主键。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].template\_source</code><span className="rkb-api-type">string</span></div>

          `CREATED` 表示本次创建模板，`REUSED` 表示按 `template_id` 复用。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].template\_id</code><span className="rkb-api-type">string</span></div>

          模板已关联后出现；新模板创建完成前可能省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].template\_version</code><span className="rkb-api-type">integer</span></div>

          模板解析完成后出现，标识实际使用的模板版本。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].build\_id</code><span className="rkb-api-type">string</span></div>

          模板构建解析完成后出现。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].sandbox\_id</code><span className="rkb-api-type">string</span></div>

          底层 Sandbox 记录可用时出现，为普通 Harness Sandbox API 使用的公开 Sandbox ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].default\_session\_id</code><span className="rkb-api-type">string</span></div>

          启动成功进入 `READY` 后出现。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].credential\_source</code><span className="rkb-api-type">string</span></div>

          `EXPLICIT` 表示提供了非空模型 Key，否则为 `NONE`；不包含 Key 内容。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].model\_config</code><span className="rkb-api-type">object</span></div>

          仅模型 Base URL 非空时出现，不返回 `api_key`；省略全部模型配置时本对象省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].model\_config.base\_url</code><span className="rkb-api-type">string</span></div>

          规范化后的模型 API 地址。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].model\_config.model\_id</code><span className="rkb-api-type">string</span></div>

          实际模型 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].compute</code><span className="rkb-api-type">object</span></div>

          启动选择的资源规格。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].compute.cpu</code><span className="rkb-api-type">integer</span></div>

          正整数，CPU 核数。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].compute.memory\_mib</code><span className="rkb-api-type">integer</span></div>

          正整数，内存 MiB。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].expires\_at</code><span className="rkb-api-type">string</span></div>

          Sandbox 分配完成后出现，ISO 8601 到期时间。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].max\_upload\_bytes</code><span className="rkb-api-type">long</span></div>

          附件上传上限，单位字节；默认 16777216，服从平台实际配置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities</code><span className="rkb-api-type">object</span></div>

          启动成功后出现，包含以下能力字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.multi\_turn</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.text\_events</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.token\_stream</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.event\_replay</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `received_events`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.cancel</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `supported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.session\_resume</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `same_process`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].capabilities.process\_restart\_resume</code><span className="rkb-api-type">string</span></div>

          当前两种 Harness 均返回 `unsupported`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].created\_at</code><span className="rkb-api-type">string</span></div>

          列表项始终有，ISO 8601 资源登记时间；单实例详情不额外补此字段。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-instance-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$BASE_URL/instances?limit=20" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentInstanceInfo;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentPage;

        AgentPage<AgentInstanceInfo> page = client.agents().listInstances();
        for (AgentInstanceInfo instance : page.items()) {
            System.out.println(instance.instanceId() + " " + instance.state());
        }
        String nextCursor = page.nextCursor();
        ```

        ```python Python
        page = client.agents.list_instances(limit=20)
        for instance in page.items:
            print(instance.instance_id, instance.state)
        next_cursor = page.next_cursor
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-instance-list-resp-eg" />

      ```json
      {
        "request_id": "req_example",
        "data": {
          "items": [
            {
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
              },
              "created_at": "2026-11-19T12:00:00Z"
            }
          ],
          "next_cursor": "cursor_example"
        }
      }
      ```

      示例展示一个已就绪实例的常用字段；`compute` 数值和镜像 URL 是示意，实际值由当前环境目录和所选模板决定。继续翻页时原样传入 `next_cursor`，直到响应省略该字段。
    </div>
  </div>
</div>

<Note>
  列表一次只返回一页，`limit` 必须在 1–100 之间。实例字段按实际初始化阶段出现，可选字段不会统一填成 `null`；`next_cursor` 只在存在下一页时出现。SDK 返回的页对象不是 `AgentHandle`，需要 Handle 时使用查询实例或 `connect()`。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
