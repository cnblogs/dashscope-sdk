> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列举模版

> 列举当前工作空间下的沙箱模版，支持按页码分页。

<meta property="og:title" content="列举模版" />

## 前提 <span id="h-sbxapi-tpl-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-tpl-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/v2/templates</code></div>

  列举当前工作空间下的模版。兼容路由 `GET /templates`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-sbxapi-tpl-list-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          单页条数，默认 100，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageNo</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          页码，从 1 开始，默认 1。页码超出范围时返回空数组
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-tpl-list-dto" />

      数组元素字段如下。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span></div>

          模版 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateName</code><span className="rkb-api-type">string</span></div>

          模版名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cpuCount</code><span className="rkb-api-type">integer</span></div>

          vCPU 数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryMB</code><span className="rkb-api-type">integer</span></div>

          内存大小，单位 MB
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageType</code><span className="rkb-api-type">string</span></div>

          镜像类别：`BASE` 或 `MANAGED`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>modelConfig</code><span className="rkb-api-type">object</span></div>

          模型配置的公开视图。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.modelName</code><span className="rkb-api-type">string</span></div>

              保存的模型名称
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.baseUrl</code><span className="rkb-api-type">string</span></div>

              模型基础地址
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.maxTokens</code><span className="rkb-api-type">integer</span></div>

              保存的可选参数
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.reasoningEffort</code><span className="rkb-api-type">string</span></div>

              保存或规范化后的推理强度
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.apiKeyConfigured</code><span className="rkb-api-type">boolean</span></div>

              只读，`true` 表示已配置模型调用 API Key，`false` 表示未配置
            </div>
          </div>

          BASE 模版为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agentInfraConfig</code><span className="rkb-api-type">object</span></div>

          扩展能力配置的公开视图。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers</code><span className="rkb-api-type">array\<object></span></div>

              MCP 服务与工具配置，元素包含 `serverLabel` 和 `allowedTools`

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].serverLabel</code><span className="rkb-api-type">string</span></div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].allowedTools</code><span className="rkb-api-type">array\<string></span></div>
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.vault</code><span className="rkb-api-type">array\<string></span></div>

              Vault ID 列表
            </div>
          </div>

          BASE 模版为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>public</code><span className="rkb-api-type">boolean</span></div>

          是否公开
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>aliases</code><span className="rkb-api-type">array\<string></span></div>

          别名列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>names</code><span className="rkb-api-type">array\<string></span></div>

          模版名称列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>createdAt</code><span className="rkb-api-type">string</span></div>

          创建时间，date-time 格式
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updatedAt</code><span className="rkb-api-type">string</span></div>

          更新时间，date-time 格式
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>spawnCount</code><span className="rkb-api-type">integer</span></div>

          当前模版实例数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>buildCount</code><span className="rkb-api-type">integer</span></div>

          模版版本数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envdVersion</code><span className="rkb-api-type">string</span></div>

          envd 版本
        </div>
      </div>

      <Note>
        响应不返回 `harnessType`、API Key 明文或内部凭据引用，只通过 `modelConfig.apiKeyConfigured` 表示是否已配置模型调用 API Key；该字段不验证 Key 有效性。MANAGED 模版不返回 `maxRunningTimeout` 等内部托管生命周期字段。列举不逐项查询构建状态，不承诺每项都包含实时构建信息。
      </Note>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-tpl-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/v2/templates?limit=100&pageNo=1" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        List<TemplateInfo> templates = client.templates().list(100, 1);
        ```

        ```python Python
        templates = client.templates.list(limit=100, page_no=1)
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-tpl-list-resp" />

      响应体直接返回当前页的模版数组，不封装为分页对象。以下示例包含一个 BASE 模版和一个 MANAGED 模版。

      ```json
      [
        {
          "templateID": "base-template-id",
          "templateName": "my-base-template",
          "cpuCount": 1,
          "memoryMB": 2048,
          "imageType": "BASE",
          "modelConfig": null,
          "agentInfraConfig": null,
          "public": false,
          "aliases": [],
          "names": ["my-base-template"],
          "createdAt": "2026-01-01T00:00:00Z",
          "updatedAt": "2026-01-01T00:00:00Z",
          "spawnCount": 2,
          "buildCount": 1,
          "envdVersion": "your-envd-version"
        },
        {
          "templateID": "managed-template-id",
          "templateName": "dsh-model-mcp",
          "cpuCount": 1,
          "memoryMB": 2048,
          "imageType": "MANAGED",
          "modelConfig": {
            "modelName": "qwen3.7-plus",
            "baseUrl": "https://dashscope.aliyuncs.com/compatible-mode/v1",
            "maxTokens": 4096,
            "apiKeyConfigured": true
          },
          "agentInfraConfig": {
            "mcpServers": [
              {
                "serverLabel": "EnhancedSearch",
                "allowedTools": ["search_pro"]
              }
            ]
          },
          "public": false,
          "aliases": [],
          "names": ["dsh-model-mcp"],
          "createdAt": "2026-01-01T00:00:00Z",
          "updatedAt": "2026-01-01T00:00:00Z",
          "spawnCount": 1,
          "buildCount": 1,
          "envdVersion": "your-envd-version"
        }
      ]
      ```
    </div>
  </div>
</div>
