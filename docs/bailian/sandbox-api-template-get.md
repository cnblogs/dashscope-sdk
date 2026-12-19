> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取模版

> 获取指定模版的详细配置，包含资源规格、实例数量、版本数量与当前版本构建信息。

<meta property="og:title" content="获取模版" />

## 前提 <span id="h-sbxapi-tpl-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-tpl-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/templates/\{templateCode}</code></div>

  获取指定模版的详细配置。模版不存在时返回 404，错误文案为“沙箱模版不存在”。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-tpl-get-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模版唯一 code
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-tpl-get-dto" />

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
          <div className="rkb-api-field-head"><code>public</code><span className="rkb-api-type">boolean</span></div>

          是否公开
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageName</code><span className="rkb-api-type">string</span></div>

          镜像展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageType</code><span className="rkb-api-type">string</span></div>

          镜像类别：`BASE` 或 `MANAGED`。与 `templateType` 的 `CUSTOM`、`OFFICIAL` 不是同一概念
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>modelConfig</code><span className="rkb-api-type">object</span></div>

          模型配置的公开视图，不是请求对象原样回显。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.modelName</code><span className="rkb-api-type">string</span></div>

              保存的模型名称
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.baseUrl</code><span className="rkb-api-type">string</span></div>

              模型基础地址；未显式保存时按平台配置补全，历史模型映射已删除等场景可能无法补全
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.maxTokens</code><span className="rkb-api-type">integer</span></div>

              保存的可选参数；是否生效按平台对该 Harness 和模型的开放范围
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.reasoningEffort</code><span className="rkb-api-type">string</span></div>

              保存或规范化后的推理强度，可选值按平台配置
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.apiKeyConfigured</code><span className="rkb-api-type">boolean</span></div>

              只读，`true` 表示已配置模型调用 API Key，`false` 表示未配置；不返回 Key 内容，也不代表鉴权通过
            </div>
          </div>

          `maxTokens` 和 `reasoningEffort` 存储或回显某值，不等于该值参与实际推理。BASE 模版为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agentInfraConfig</code><span className="rkb-api-type">object</span></div>

          扩展能力配置的公开视图。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers</code><span className="rkb-api-type">array\<object></span></div>

              MCP 服务选择与工具配置，元素包含 `serverLabel` 和 `allowedTools`。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].serverLabel</code><span className="rkb-api-type">string</span></div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].allowedTools</code><span className="rkb-api-type">array\<string></span></div>

                  省略或空数组的 `allowedTools` 表示该服务的全部可用工具，读取时会尝试补全具体工具名
                </div>
              </div>

              MCP 元数据查询失败时保留原配置返回，不影响整个模版查询
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.vault</code><span className="rkb-api-type">array\<string></span></div>

              Vault ID 列表
            </div>
          </div>

          BASE 模版为 `null`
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

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>builds</code><span className="rkb-api-type">array\<object></span></div>

          当前版本构建信息。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].buildID</code><span className="rkb-api-type">string</span></div>

              构建 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].status</code><span className="rkb-api-type">string</span></div>

              构建状态，例如 `building`、`ready`、`error`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].createdAt</code><span className="rkb-api-type">string</span></div>

              构建创建时间
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].updatedAt</code><span className="rkb-api-type">string</span></div>

              构建更新时间
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].finishedAt</code><span className="rkb-api-type">string</span></div>

              构建完成时间；无法提供准确值时省略
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].cpuCount</code><span className="rkb-api-type">integer</span></div>

              vCPU 数量
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].memoryMB</code><span className="rkb-api-type">integer</span></div>

              内存大小，单位 MB
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].diskSizeMB</code><span className="rkb-api-type">integer</span></div>

              磁盘大小，单位 MB
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>builds\[].envdVersion</code><span className="rkb-api-type">string</span></div>

              envd 版本
            </div>
          </div>

          该字段表示构建信息，不是实例初始化结果；构建成功不代表模型调用或 MCP `tools/call` 已验证
        </div>
      </div>

      <Note>
        响应不返回 `harnessType`、API Key 明文或内部凭据引用；MANAGED 模版不返回内部托管最大运行时间。`modelConfig.apiKeyConfigured` 仅表示是否保存了模型调用 API Key，不验证 Key 有效性。
      </Note>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-tpl-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/templates/your-template-id" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        TemplateInfo template = client.templates().get("your-template-id");
        ```

        ```python Python
        template = client.templates.get("your-template-id")
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-tpl-get-resp" />

      以下为 MANAGED 模版的响应示例。BASE 模版的 `modelConfig` 和 `agentInfraConfig` 为 `null`。

      ```json
      {
        "templateID": "your-template-id",
        "templateName": "dsh-model-mcp",
        "cpuCount": 1,
        "memoryMB": 2048,
        "public": false,
        "imageName": "your-image-name",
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
        "createdAt": "2026-01-01T00:00:00Z",
        "updatedAt": "2026-01-01T00:00:00Z",
        "spawnCount": 2,
        "buildCount": 1,
        "envdVersion": "your-envd-version",
        "builds": [
          {
            "buildID": "your-build-id",
            "status": "ready",
            "createdAt": "2026-01-01T00:00:00Z",
            "updatedAt": "2026-01-01T00:00:00Z",
            "finishedAt": "2026-01-01T00:00:00Z",
            "cpuCount": 1,
            "memoryMB": 2048,
            "diskSizeMB": 10240,
            "envdVersion": "your-envd-version"
          }
        ]
      }
      ```
    </div>
  </div>
</div>
