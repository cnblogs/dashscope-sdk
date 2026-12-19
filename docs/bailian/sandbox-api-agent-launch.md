> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 一键启动 Agent

> 在 Sandbox 中一键启动 DeepSeek Harness 或 OpenClaw，返回 Agent 实例和启动 Operation。

<meta property="og:title" content="一键启动 Agent" />

## 前提 <span id="h-sbxapi-agent-launch-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-launch-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/instances</code></div>

  创建或复用个人模板，启动独立 Sandbox 和默认会话，返回 Agent 实例 ID 与启动 Operation ID。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体 <span id="h-sbxapi-agent-launch-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>harness\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Harness 类型，取值 `deepseek-harness` 或 `openclaw`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>template\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          复用已就绪的兼容模板。与 `image_name`、`image_url`、`template_name`、`compute` 互斥。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>template\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          新建个人模板的显示名，1-128 个字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>image\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          官方目录中的镜像名称。省略时按 `harness_type` 选择默认镜像。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>image\_url</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          官方目录中的精确镜像 URL。同一名称存在多个 URL 时需显式指定。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>compute</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          实例规格，包含 `cpu` 和 `memory_mib`。省略时使用当前目录的默认规格。复用模板时不可填写。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>runtime\_budget\_seconds</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          远端 Sandbox 的总运行预算，单位秒，取值范围 \[300,604800]，默认 1800。不是 SDK 的本地等待时长。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model\_config</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          模型配置，包含 `base_url`、`model_id` 和 `api_key`。省略时沿用镜像设置；模型 Key 独立于平台 API Key。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model\_config.base\_url</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          完整 HTTP(S) 模型 API 根地址。提供模型 ID 或 Key 时必填。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model\_config.model\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模型 ID，最多 128 个字符。提供 `base_url` 时默认 `qwen3.7-plus`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>model\_config.api\_key</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模型调用 Key，仅用于本次模板或实例配置，不在普通响应中返回。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-launch-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.operation\_id</code><span className="rkb-api-type">string</span></div>

          启动 Operation ID，用于查询创建进度。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          托管 Agent 实例 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.status</code><span className="rkb-api-type">string</span></div>

          创建回执状态，初始为 `PENDING`；就绪状态通过[查询操作](/zh/model-studio/sandbox-api-agent-operation)和实例详情读取。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-launch-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/instances" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "harness_type": "deepseek-harness",
            "template_id": "your-template-id",
            "runtime_budget_seconds": 1800
          }'
        ```

        ```java Java
        AgentsClient.LaunchOperation operation = client.agents().launchAsync(
                LaunchRequest.deepSeek()
                        .templateId("your-template-id")
                        .runtimeBudget(Duration.ofMinutes(30))
                        .build());
        AgentHandle agent = operation.await(Duration.ofMinutes(10));
        ```

        ```python Python
        from dashscope.applications.agentstudio.sandbox import LaunchRequest

        operation = client.agents.launch_async(
            LaunchRequest(
                harness_type="deepseek-harness",
                template_id="your-template-id",
                runtime_budget_seconds=1800,
            )
        )
        agent = operation.wait(timeout=600)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-launch-resp-eg" />

      HTTP 202 返回启动回执：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_example",
          "instance_id": "ai_example",
          "status": "PENDING"
        }
      }
      ```

      查询 Operation 后返回创建结果：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_example",
          "instance_id": "ai_example",
          "status": "SUCCEEDED",
          "result": {
            "instance_id": "ai_example",
            "default_session_id": "as_example",
            "template_id": "your-template-id",
            "template_source": "REUSED",
            "image_name": "DeepSeek Harness",
            "image_url": "fc-e2b-registry.cn-beijing.cr.aliyuncs.com/runtime/deepseek-harness:v0.0.55"
          }
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  启动是异步操作。`launchAsync()` / `launch_async()` 返回回执后，用[查询创建或释放操作](/zh/model-studio/sandbox-api-agent-operation)等待完成；`launch()` / `wait()` 会按本地等待时长阻塞到 READY。`runtime_budget_seconds` 只控制远端实例运行预算。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
