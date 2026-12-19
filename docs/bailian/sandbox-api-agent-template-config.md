> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询可用镜像与规格

> 查询当前环境可用的 Harness 镜像、CPU 与内存组合以及默认规格。

<meta property="og:title" content="查询可用镜像与规格" />

## 前提 <span id="h-sbxapi-agent-config-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-config-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/template-config</code></div>

  读取当前环境允许的 Harness 镜像、可选的 CPU / 内存组合和默认规格。启动 Agent 时 SDK 会自动读取该目录；需要自行展示可选规格或校验组合时可直接调用。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 响应字段 <span id="h-sbxapi-agent-config-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.images</code><span className="rkb-api-type">array</span></div>

          当前环境允许的 Harness 镜像列表。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.images\[].name</code><span className="rkb-api-type">string</span></div>

          目录中的镜像名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.images\[].image\_url</code><span className="rkb-api-type">string</span></div>

          镜像的完整 URL。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.images\[].harness\_type</code><span className="rkb-api-type">string</span></div>

          `deepseek-harness` 或 `openclaw`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.resource\_configs</code><span className="rkb-api-type">array</span></div>

          可选的 CPU / 内存组合。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.resource\_configs\[].cpu</code><span className="rkb-api-type">integer</span></div>

          CPU 核数。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.resource\_configs\[].memory\_mib</code><span className="rkb-api-type">integer</span></div>

          内存，单位 MiB。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.default\_compute</code><span className="rkb-api-type">object</span></div>

          默认规格，包含 `cpu` 和 `memory_mib`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-config-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/template-config" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        AgentTemplateConfig config = client.agents().templateConfigInfo();
        ```

        ```python Python
        config = client.agents.template_config()
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-config-resp-eg" />

      ```json
      {
        "request_id": "req_example",
        "data": {
          "images": [
            {
              "name": "DeepSeek Harness",
              "image_url": "registry.example.com/runtime/deepseek-harness:<catalog-version>",
              "harness_type": "deepseek-harness"
            },
            {
              "name": "OpenClaw",
              "image_url": "registry.example.com/runtime/openclaw:<catalog-version>",
              "harness_type": "openclaw"
            }
          ],
          "resource_configs": [
            {"cpu": 1, "memory_mib": 2048},
            {"cpu": 2, "memory_mib": 4096},
            {"cpu": 4, "memory_mib": 8192}
          ],
          "default_compute": {"cpu": 1, "memory_mib": 2048}
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  镜像 URL、版本和可选规格由目标环境决定。启动 Agent 时不需要先调用本接口；SDK 会在创建或复用模板时自动读取目录。需要指定精确镜像时，把 `images[].image_url` 传给启动接口的 `image_url`。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
