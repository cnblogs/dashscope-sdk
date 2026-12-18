> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新模版

> 更新指定模版的配置。templateID 在更新前后保持不变，每次成功更新后 version 递增，并提交新一轮构建。

<meta property="og:title" content="更新模版" />

## 前提 <span id="h-sbxapi-tpl-update-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-tpl-update-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">PUT</span><code>/templates/\{templateCode}</code></div>

  更新指定模版的配置。该接口为阿里云百炼扩展协议，不声明完全兼容 E2B Update Template v2。`templateID` 在更新前后保持不变；每次成功更新后 `version` 递增。`createdAt` 表示模版首次创建时间，`updatedAt` 表示本次更新时间。更新成功表示新一轮构建已提交；是否可创建实例以构建状态为准。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-tpl-update-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模版唯一 code（即创建接口返回的 `templateID`）
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-tpl-update-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模版名称，未传时保留原名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cpuCount</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          vCPU 数量，必须与 `memoryMB` 同时传；未传时保留原规格
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryMB</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          内存大小，单位 MB，必须与 `cpuCount` 同时传；未传时保留原规格
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageType</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          镜像类别。省略或 null 时沿用模版已有类型；显式传值时只允许与已有类型相同。BASE 与 MANAGED 不能相互切换，也不能通过更换镜像改变类型，否则返回 400 `imageType cannot be changed when updating a template`。已有 MANAGED 模版可省略 `imageType`，但提交模型或 MCP 配置时仍需传原 `harnessType`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>harnessType</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          托管 Harness 类型，仅适用于 MANAGED 模版。更新 MANAGED 模版时必须传入原类型，取值为 `dsh`、`openclaw`、`codex`、`hermes`。修改类型或通过 `fromImage` 改成其他 Harness 的镜像都会返回 400。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fromImage</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          基础镜像。BASE 模版未传时保留原镜像；MANAGED 模版不要通过 `fromImage` 切换 Harness 镜像，传入的镜像与 `harnessType` 不匹配时返回 400 `imageUrl/fromImage conflicts with the configured harnessType image`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageName</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          镜像展示名称，未传时保留原展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mntConfig</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          文件挂载配置，传入时重新校验文件 ID。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mntConfig\[].originFileName</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              原始文件名；`mountPath` 为目录时不生效
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mntConfig\[].originFileId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              需通过 `source=sandbox_template` 上传并处于 `available` 状态
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mntConfig\[].mountPath</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              必须以 `/home/user/workspace/uploads/` 开头，推荐写完整文件路径；路径不在该目录下时接口接受配置但实例中不会出现文件。上传方式见[文件上传](/zh/model-studio/sandbox-api-overview#h-sandbox-api-file-upload)
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>networkConfig</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          网络规则，与创建模版一致。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networkConfig.allowOut</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              出口白名单，支持 IPv4、IPv6、CIDR 和域名
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networkConfig.denyOut</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              出口黑名单，仅支持 IPv4、IPv6 和 CIDR，不支持域名
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envConfig</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          替换为本次传入的环境变量键值对，值为字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>modelConfig</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          Harness 的模型配置，仅 MANAGED 模版可用；BASE 模版传入时报参数错误。不传或 null 时沿用旧模型配置；沿用旧模型时仍校验当前 Harness 的模型范围。传入对象时按本次对象整体替换，不保证与旧对象深合并。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.modelName</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              省略或 null 时使用平台默认模型；显式空字符串或纯空格报错
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.apiKey</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              省略、null 或精确空字符串 `""` 时沿用已有凭据；新的非空值会替换并重新保存；纯空格报错
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.baseUrl</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              模型服务的 HTTPS 基础地址，填写 `/compatible-mode/v1` 等基础路径，不要带 `/chat/completions`；必须为 HTTPS 且包含主机名，不允许在 URL 中包含凭据信息、查询参数或 fragment；会去掉首尾空白和末尾 `/`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.maxTokens</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

              单次请求的输出 Token 上限，不是上下文窗口；是否生效按平台对该 Harness 和模型的开放范围
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.reasoningEffort</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              推理强度，可选值按平台对该 Harness 和模型的配置
            </div>
          </div>

          `modelConfig: {}` 使用平台默认模型（平台未配置默认模型时为 `qwen4-max`），未传新 Key 时沿用已有凭据，不是清空凭据的入口。要保留当前模型，请传当前的 `modelName`，或不要传整个 `modelConfig`；替换 Key 时建议传完整 `modelConfig` 和 `modelName`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agentInfraConfig</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          Harness 的扩展能力配置，仅 MANAGED 模版可用；BASE 模版传入时报参数错误。不传或 null 时沿用旧配置，已有 MCP 仍会重新校验；`agentInfraConfig: {}` 清空原扩展配置；`{"mcpServers": []}` 明确清空 MCP；传入对象时按新对象替换，不保证合并旧对象中遗漏的字段。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

              元素包含 `serverLabel` 和 `allowedTools`

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].serverLabel</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  百炼 MCP 服务标识，可为自定义 `mcp-...` 服务标识或已开通的官方服务 code，例如 `EnhancedSearch`；同一请求不能重复
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].allowedTools</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

                  省略、null 或 `[]` 表示选择该服务的全部可用工具，非空数组只允许所列工具
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.vault</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              Vault ID 列表
            </div>
          </div>

          配置 MCP 时平台重新查询元数据并校验服务与工具列表。若模版原本没有模型凭据，新增 MCP 时应同时提供 `modelConfig.apiKey`，否则创建实例时会因缺少凭据初始化失败。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>autoPauseTime</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          到期自动暂停时间，单位秒，取值范围 \[300,604800]。仅 BASE 模版可配置；MANAGED 模版不允许传入。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>maxRunningTimeout</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          最大运行时间，单位秒，取值范围 \[300,604800]。仅 BASE 模版可配置；MANAGED 模版不允许传入。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模版描述
        </div>
      </div>

      <Note>
        更新时想保留当前模型，请传当前的 `modelName`，或者不传整个 `modelConfig`；不要传空对象后期待它保留旧模型。`modelConfig.apiKey` 省略、null 或 `""` 时沿用旧 Key；传新的非空值会替换旧凭据。`agentInfraConfig: {}` 清空扩展配置，`{"mcpServers": []}` 只清空 MCP。
      </Note>

      <Note>
        MANAGED 模版不允许配置 `maxRunningTimeout`、`autoPauseTime` 或等价生命周期参数。全托管沙箱最长运行 7 天；7 天内未手动暂停或恢复实例时，到期自动释放。
      </Note>

      ## 响应字段 <span id="h-sbxapi-tpl-update-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span></div>

          模版 ID，更新前后保持不变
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

          镜像类别：`BASE` 或 `MANAGED`。与 `templateType` 的 `CUSTOM`、`OFFICIAL` 不是同一概念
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
          <div className="rkb-api-field-head"><code>buildID</code><span className="rkb-api-type">string</span></div>

          新版本构建 ID，用于查询构建状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>buildStatus</code><span className="rkb-api-type">string</span></div>

          构建状态，可能为 `building`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

          模版版本号，每次成功更新后递增
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>createdAt</code><span className="rkb-api-type">string</span></div>

          模版首次创建时间，date-time 格式
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updatedAt</code><span className="rkb-api-type">string</span></div>

          本次更新时间，date-time 格式
        </div>
      </div>

      <Note>
        更新成功返回 200 表示新构建已提交，不代表新版本已经 `ready`；需等待新的 `buildID` 对应构建状态变为 `ready` 后再创建实例。已运行实例不会自动热更新为新的模型或 MCP 配置。响应不返回 `harnessType`、API Key 明文或内部凭据引用；MANAGED 模版不返回 `maxRunningTimeout`、`autoPauseTime` 等生命周期字段。
      </Note>

      <Note>
        `mntConfig` 中的文件需先通过文件上传接口上传，并带 `source=sandbox_template`。上传方式见[文件上传](/zh/model-studio/sandbox-api-overview#h-sandbox-api-file-upload)。
      </Note>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-tpl-update-eg" />

      BASE 模版：更新规格与环境变量。

      <CodeGroup>
        ```bash curl
        curl -X PUT "$BASE_URL/templates/your-template-id" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "my-template-v2",
            "cpuCount": 4,
            "memoryMB": 8192,
            "envConfig": {"STAGE": "prod"},
            "description": "updated template"
          }'
        ```

        ```java Java
        TemplateInfo updated = client.templates().update("your-template-id",
                TemplateUpdateRequest.builder().description("updated template").build());
        ```

        ```python Python
        updated = client.templates.update(
            "your-template-id",
            TemplateUpdateRequest(description="updated template"),
        )
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      MANAGED 模版：更新模型参数并沿用 API Key。以下示例省略 `imageType`，沿用已有 MANAGED 类型；不传 `agentInfraConfig` 表示保留旧 MCP 配置。

      ```bash
      curl --request PUT \
        "$BASE_URL/templates/your-template-id" \
        --header "Authorization: Bearer $BAILIAN_API_KEY" \
        --header 'Content-Type: application/json' \
        --data-raw '{
          "harnessType": "dsh",
          "modelConfig": {
            "modelName": "qwen3.7-plus",
            "baseUrl": "https://dashscope.aliyuncs.com/compatible-mode/v1",
            "maxTokens": 8192
          }
        }'
      ```

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。以上示例未传 `apiKey`，表示沿用旧凭据；希望替换 Key 时，在同一 `modelConfig` 中提供新的非空 `apiKey`。

      ## 响应示例 <span id="h-sbxapi-tpl-update-resp" />

      更新成功返回 200 与更新后的模版对象。`buildStatus` 可能为 `building`，表示新一轮构建已提交。

      ```json
      {
        "templateID": "your-template-id",
        "templateName": "my-template-v2",
        "cpuCount": 4,
        "memoryMB": 8192,
        "imageType": "MANAGED",
        "modelConfig": {
          "modelName": "qwen3.7-plus",
          "baseUrl": "https://dashscope.aliyuncs.com/compatible-mode/v1",
          "maxTokens": 8192,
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
        "buildID": "your-new-build-id",
        "buildStatus": "building",
        "version": 2,
        "createdAt": "2026-01-01T00:00:00Z",
        "updatedAt": "2026-01-02T00:00:00Z"
      }
      ```
    </div>
  </div>
</div>
