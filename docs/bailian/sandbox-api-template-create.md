> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建模版

> 创建一个沙箱模版。创建成功后返回 templateID 与 buildID，需等待构建状态变为 ready 后再创建实例。

<meta property="og:title" content="创建模版" />

## 前提 <span id="h-sbxapi-tpl-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-tpl-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/v3/templates</code></div>

  创建一个沙箱模版。兼容路由 `POST /templates`。创建成功后返回 `templateID` 与 `buildID`，需等待构建状态变为 `ready` 后再创建实例。CPU 与内存必须同时传递，且必须匹配平台提供的资源规格组合。非法 JSON 返回明确的格式错误。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体 <span id="h-sbxapi-tpl-create-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模版名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cpuCount</code><span className="rkb-api-type">integer</span><span className="rkb-api-required">必填</span></div>

          vCPU 数量，必须大于 0，且与内存匹配平台支持的规格组合
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryMB</code><span className="rkb-api-type">integer</span><span className="rkb-api-required">必填</span></div>

          内存大小，单位 MB，必须大于 0，且与 CPU 匹配平台支持的规格组合
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageType</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          镜像类别，取值为 `BASE` 或 `MANAGED`。

          - `BASE`（基础模版）：不允许传 `harnessType`、`modelConfig` 或 `agentInfraConfig`。原有 BASE 请求可继续省略 `imageType`。
          - `MANAGED`（全托管模版）：必须传 `harnessType`。`modelConfig` 和 `agentInfraConfig` 可选；只要传入其中任一对象，即使是 `{}`，也必须显式设置 `imageType: "MANAGED"`。两者都不传时，可省略 `imageType`，由 `harnessType` 确定为 MANAGED。

          `imageType` 表示镜像类别，与 `templateType` 的 `CUSTOM`、`OFFICIAL` 不同。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>harnessType</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          托管 Harness 类型，仅适用于 MANAGED 模版，BASE 模版不允许传入。取值为 `dsh`、`openclaw`、`codex`、`hermes`。创建 MANAGED 模版时必填；服务端按类型选择镜像，无需手动填写镜像地址。更新 MANAGED 模版时必须传入原类型，不允许修改。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>resourceMode</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          资源模式，默认 `PRIVATE`。显式值优先于兼容字段 `public`；PRIVATE 模式下资源归属当前鉴权账号。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>public</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否公开模版，兼容字段。默认 `false`；与 `resourceMode` 同时传入时，以 `resourceMode` 为准。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fromImage</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          基础镜像。

          - `BASE` 模版：可填写完整镜像地址，不传时使用平台默认镜像。官方镜像位于 `fc-e2b-registry.cn-beijing.cr.aliyuncs.com/runtime/` 下，可选 `code-interpreter-v1`、`browser`、`all-in-one`。
          - `MANAGED` 模版：推荐不传，由 `harnessType` 选择镜像。同时传入时，镜像必须与服务端为该 Harness 选择的镜像一致，否则返回 400 `imageUrl/fromImage conflicts with the configured harnessType image`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageName</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          镜像展示名称，不用于选择 Harness。指定 `harnessType` 时由服务端选中的镜像记录填充，不要依赖该字段切换运行时。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tags</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

          E2B 标签
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>alias</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          E2B 模版别名
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mntConfig</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

          文件挂载配置。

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

          网络规则。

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

          写入模版运行环境的环境变量键值对，值为字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>modelConfig</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          Harness 的模型、模型调用凭据及可选推理参数，仅 MANAGED 模版可用；BASE 模版传入时返回参数错误。不是沙箱接口本身的鉴权配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.modelName</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              省略或 null 时使用平台默认模型，平台未配置时回退为 `qwen4-max`；默认模型也必须在当前 Harness 的模型清单中；显式空字符串或纯空格报错
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>modelConfig.apiKey</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              配非空 `mcpServers` 时必填；只写不读，不在响应中返回；精确空字符串按未提供处理，纯空格报错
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

          不传 `baseUrl` 时使用平台为该模型配置的默认地址，平台未配置时回退为 `https://dashscope.aliyuncs.com/compatible-mode/v1`。需要使用预发模型地址时，请显式传入 `baseUrl`；沙箱接口的环境不会自动切换模型请求地址。

          平台未开放 `maxTokens` 或 `reasoningEffort` 时，接口不会因此直接报错，但该参数不会下发给 Harness。不传 `maxTokens` 或 `reasoningEffort` 时保留 Harness 或服务的默认行为，不保证写入平台展示的默认值。

          创建时传入 `modelConfig` 或 `agentInfraConfig`（即使是 `{}`）必须显式传 `imageType: MANAGED`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agentInfraConfig</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          Harness 的扩展能力配置，仅 MANAGED 模版可用；BASE 模版传入时报参数错误。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-optional">可选</span></div>

              MCP 服务列表；不传或传 `[]` 表示不配置 MCP

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].serverLabel</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  百炼 MCP 服务标识，可为自定义 `mcp-...` 服务标识或已开通的官方服务 code，例如 `EnhancedSearch`；同一请求不能重复
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>agentInfraConfig.mcpServers\[].allowedTools</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

                  允许使用的工具原始名称，不带 MCP 前缀；省略、null 或 `[]` 表示选择该服务的全部可用工具
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>agentInfraConfig.vault</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              Vault ID 列表
            </div>
          </div>

          平台在创建时查询 MCP 元数据，校验服务在当前账号和工作空间下可用，并验证工具列表；不会执行 `tools/call`。

          MCP 服务不存在、未开通、发现不到工具，或 `allowedTools` 包含未知工具时，创建会报错。`allowedTools` 的全选在实际实例初始化时按服务工具目录解析，不保证冻结未来新增的工具名称。

          Codex 的此接入路径仅支持 Streamable HTTP MCP，不支持 SSE。MCP 调用沿用模版模型凭据，无需另传 MCP URL 或独立 API Key。配置非空 `mcpServers` 时必须提供非空 `modelConfig.apiKey`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>autoPauseTime</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          到期自动暂停时间，单位秒，取值范围 \[300,604800]。仅 BASE 模版可配置；MANAGED 模版不允许传入。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>maxRunningTimeout</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          最大运行时间，单位秒，取值范围 \[300,604800]，到期自动释放。仅 BASE 模版可配置；仅传 `autoPauseTime` 时到期自动暂停，两者都传时 `maxRunningTimeout` 优先生效，两者都不传时默认最大运行时间为 604800 秒。MANAGED 模版不允许传入。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          模版描述
        </div>
      </div>

      <Note>
        MANAGED 模版的 `modelConfig` 和 `agentInfraConfig` 只做配置与元数据校验，不代表模型调用、API Key 鉴权或 MCP `tools/call` 已验证。未配置 MCP 和 Key 时仍可创建成功，但需要补齐模型调用认证后才能推理。
      </Note>

      Codex 使用 Responses 协议；DSH、OpenClaw、Hermes 的此接入路径使用 Chat Completions 协议。`reasoningEffort` 的可选值按平台配置；DSH 的 `qwen3.8-flash` 在平台允许 `xhigh` 而不允许 `high` 时，会把 `high` 规范化为 `xhigh`，该映射仅适用于该组合。

      <Note>
        MANAGED 模版的生命周期由平台管理，不允许通过模版请求设置 `maxRunningTimeout`、`autoPauseTime` 或等价生命周期参数。全托管沙箱最长运行 7 天；7 天内未手动暂停或恢复实例时，到期自动释放。
      </Note>

      ## 响应字段 <span id="h-sbxapi-tpl-create-dto" />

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
          <div className="rkb-api-field-head"><code>templateType</code><span className="rkb-api-type">string</span></div>

          模版类型，例如 `CUSTOM`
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
          <div className="rkb-api-field-head"><code>regionId</code><span className="rkb-api-type">string</span></div>

          地域
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageName</code><span className="rkb-api-type">string</span></div>

          镜像展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageType</code><span className="rkb-api-type">string</span></div>

          镜像类别：`BASE` 或 `MANAGED`。与 `templateType` 的 `CUSTOM`、`OFFICIAL` 不是同一概念。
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

              只读，`true` 表示已配置模型调用 API Key，`false` 表示未配置；不返回 Key 内容，也不代表鉴权通过
            </div>
          </div>

          BASE 模版为 `null`。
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

          BASE 模版为 `null`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>buildID</code><span className="rkb-api-type">string</span></div>

          构建 ID，用于查询构建状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>buildStatus</code><span className="rkb-api-type">string</span></div>

          构建状态，例如 `building`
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
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

          模版版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tags</code><span className="rkb-api-type">array\<string></span></div>

          标签。在能够被后续列举/获取模版稳定返回前，不作为持久化字段
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>aliases</code><span className="rkb-api-type">array\<string></span></div>

          别名列表。在能够被后续列举/获取模版稳定返回前，不作为持久化字段
        </div>
      </div>

      <Note>
        响应不返回 `harnessType`、`apiKey` 或内部凭据引用；MANAGED 模版不返回 `maxRunningTimeout`、`autoPauseTime` 等生命周期字段。`apiKeyConfigured` 只表示是否保存了模型调用 API Key，不验证 Key 有效性。
      </Note>

      <Note>
        构建状态变为 `ready` 后才能基于该模版创建实例，查询方式见[获取构建状态](/zh/model-studio/sandbox-api-template-build-status)。
      </Note>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-tpl-create-eg" />

      BASE 模版：

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/v3/templates" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "my-template",
            "cpuCount": 1,
            "memoryMB": 2048,
            "envConfig": {"STAGE": "dev"},
            "networkConfig": {
              "allowOut": ["example.com"],
              "denyOut": ["10.0.0.0/8"]
            },
            "autoPauseTime": 1800,
            "maxRunningTimeout": 3600,
            "description": "my first sandbox template"
          }'
        ```

        ```java Java
        TemplateInfo template = client.templates().create(
                TemplateCreateRequest.builder()
                        .name("my-template")
                        .cpuCount(1)
                        .memoryMB(2048)
                        .image(OfficialImage.CODE_INTERPRETER)
                        .build());
        ```

        ```python Python
        template = client.templates.create(
            TemplateCreateRequest(
                name="my-template",
                cpuCount=1,
                memoryMB=2048,
                image=OfficialImage.CODE_INTERPRETER,
            )
        )
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      MANAGED 模版：DSH + 模型 + MCP。

      ```bash
      curl --request POST \
        "$BASE_URL/v3/templates" \
        --header "Authorization: Bearer $BAILIAN_API_KEY" \
        --header 'Content-Type: application/json' \
        --data-raw '{
          "name": "dsh-model-mcp",
          "cpuCount": 1,
          "memoryMB": 2048,
          "imageType": "MANAGED",
          "harnessType": "dsh",
          "resourceMode": "PRIVATE",
          "modelConfig": {
            "modelName": "qwen3.7-plus",
            "apiKey": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
            "baseUrl": "https://dashscope.aliyuncs.com/compatible-mode/v1",
            "maxTokens": 4096
          },
          "agentInfraConfig": {
            "mcpServers": [
              {
                "serverLabel": "EnhancedSearch",
                "allowedTools": ["search_pro"]
              }
            ]
          },
          "description": "DSH 模型与 MCP 调用"
        }'
      ```

      MANAGED 模版：使用平台默认模型，不配置 MCP 和 API Key。

      ```bash
      curl --request POST \
        "$BASE_URL/v3/templates" \
        --header "Authorization: Bearer $BAILIAN_API_KEY" \
        --header 'Content-Type: application/json' \
        --data-raw '{
          "name": "dsh-default-model",
          "imageType": "MANAGED",
          "harnessType": "dsh",
          "resourceMode": "PRIVATE",
          "cpuCount": 1,
          "memoryMB": 2048
        }'
      ```

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`。`BAILIAN_API_KEY` 用于沙箱 OpenAPI 鉴权；`sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` 是模型调用 API Key 的占位符，两者用途不同，不要求为同一个 Key。示例 Key 只是占位符，使用时应替换为实际可用的模型调用 API Key，不要将真实密钥写入文档。不传 `modelConfig` 时，平台仍会保存并注入默认模型配置，示例创建成功后 `modelConfig.apiKeyConfigured` 为 `false`；在实例内手工配置 Key 不会反写模版状态。

      ## 响应示例 <span id="h-sbxapi-tpl-create-resp" />

      创建成功返回 202，表示模版已提交构建。以下为 MANAGED 模版的响应示例。BASE 模版的 `modelConfig` 和 `agentInfraConfig` 为 `null`；响应不返回 `harnessType` 和 `apiKey`。

      ```json
      {
        "templateID": "your-template-id",
        "templateName": "dsh-model-mcp",
        "templateType": "CUSTOM",
        "imageType": "MANAGED",
        "cpuCount": 1,
        "memoryMB": 2048,
        "public": false,
        "regionId": "cn-beijing",
        "imageName": "your-image-name",
        "buildID": "your-build-id",
        "buildStatus": "building",
        "createdAt": "2026-01-01T00:00:00Z",
        "updatedAt": "2026-01-01T00:00:00Z",
        "version": 1,
        "tags": [],
        "aliases": [],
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
              "allowedTools": [
                "search_pro"
              ]
            }
          ]
        }
      }
      ```
    </div>
  </div>
</div>

## 常见校验错误 <span id="h-sbxapi-tpl-create-errors" />

普通参数校验错误返回 HTTP 400，业务 `code` 为 `100005`；其他业务错误使用对应错误码。常见场景如下。

| HTTP 状态码 | 场景                                                     | 错误信息                                                                                                             |
| -------- | ------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------- |
| 400      | MANAGED 模版未传 `harnessType`                             | `harnessType is required for MANAGED templates; use dsh, openclaw, codex or hermes`                              |
| 400      | `harnessType` 取值非法                                     | `harnessType must be dsh, openclaw, codex or hermes`                                                             |
| 400      | 传模型或扩展配置但未显式传 `imageType: MANAGED`                     | `modelConfig and agentInfraConfig are only supported for MANAGED templates; explicitly set imageType to MANAGED` |
| 400      | BASE 模版传 `modelConfig` 或 `agentInfraConfig`            | `modelConfig and agentInfraConfig are only supported for MANAGED templates`                                      |
| 400      | 显式 `imageType: BASE` 且传 `harnessType`                  | `harnessType requires imageType MANAGED`                                                                         |
| 400      | MANAGED 模版传生命周期参数                                      | `MANAGED templates do not allow timeout, maxRunningTimeout or auto-pause configuration`                          |
| 400      | `modelConfig.modelName` 为空白                            | `modelConfig.modelName must not be blank; omit it to use the configured default model`                           |
| 400      | `modelConfig.baseUrl` 不是 HTTPS，或包含 `/chat/completions` | `modelConfig.baseUrl must be an HTTPS API base URL without credentials or /chat/completions`                     |
| 400      | 配置非空 `mcpServers` 但未提供 API Key                         | `modelConfig.apiKey is required when MCP servers are configured; provide a nonblank API Key`                     |
| 400      | `modelConfig.apiKey` 为纯空格                              | `provide a nonblank apiKey; modelConfig.apiKey cannot contain only whitespace`                                   |
| 400      | MCP 服务不存在或元数据查询失败                                      | `MCP metadata query failed`                                                                                      |
| 400      | MCP 服务不可用或工具发现失败                                       | `MCP is unavailable or tool discovery failed: <serverLabel>`                                                     |
| 400      | `allowedTools` 包含服务未提供的工具                              | `MCP allowedTools contains unknown tools: <serverLabel>`                                                         |
| 400      | `fromImage` 与 `harnessType` 选择的镜像冲突                    | `imageUrl/fromImage conflicts with the configured harnessType image`                                             |
| 400      | 模型不在当前 Harness 允许范围                                    | `modelConfig.modelName is not allowed for this Harness image ...`                                                |
