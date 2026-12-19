> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 解析官方镜像

> 按官方镜像目录解析唯一镜像 URL，供个人模板创建使用。

<meta property="og:title" content="解析官方镜像" />

## 前提 <span id="h-sbxapi-image-resolve-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-image-resolve-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sandbox/images/{imageName}</code></div>

  按当前环境的官方镜像目录解析唯一镜像 URL。响应为裸 JSON 对象，不使用 `request_id`/`data` 包装。

  SDK：`TemplateCreateRequest.Builder.image(OfficialImage)` 在 `templates().create(request)` 内自动调用本接口，把目录返回的地址写入模板的 `fromImage`。显式精确 URL 使用 `.fromImage(exactImageUrl)`，此时不调用本接口。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-image-resolve-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用对当前工作空间有权限的百炼 API Key。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>
      </div>

      ## 路径参数 <span id="h-sbxapi-image-resolve-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageName</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          官方镜像目录名称，使用下方目录名称列表中的名称。名称非法、镜像缺失或候选版本不唯一时返回 HTTP 400。
        </div>
      </div>

      ## 查询参数 <span id="h-sbxapi-image-resolve-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageUrl</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          同一名称对应多个不同 URL 时，指定目录内的精确 URL。SDK 从 `fromImage(...)` 取得该筛选值。
        </div>
      </div>

      ## 目录名称 <span id="h-sbxapi-image-resolve-catalog" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>OfficialImage</code><span className="rkb-api-type">enum</span></div>

          - `CODE_INTERPRETER`：目录名称 `code-interpreter-v1`，不支持 Agent 启动。
          - `BROWSER`：目录名称 `browser`，不支持 Agent 启动。
          - `ALL_IN_ONE`：目录名称 `all-in-one`，不支持 Agent 启动。
          - `DEEPSEEK_HARNESS`：目录名称 `deepseek-harness`，支持 Agent 启动。
          - `OPENCLAW`：目录名称 `openclaw`，支持 Agent 启动。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-image-resolve-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>image</code><span className="rkb-api-type">OfficialImage</span><span className="rkb-api-optional">选择枚举创建时必填</span></div>

          创建模板时传入的镜像枚举。SDK 先调用本接口解析，再把返回的 `imageUrl` 写入模板的 `fromImage`。`image` 是 SDK 本地参数，不作为 `POST /v3/templates` 的请求体字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fromImage</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          精确镜像 URL。显式设置时跳过本接口，直接提交该地址。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-image-resolve-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageName</code><span className="rkb-api-type">string</span></div>

          本次解析的官方目录名称，同时用作模板展示名。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>imageUrl</code><span className="rkb-api-type">string</span></div>

          当前环境匹配到的唯一镜像完整 URL。SDK 将其作为后续模板创建的 `fromImage`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-image-resolve-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/sandbox/images/browser" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        TemplateInfo template = client.templates().create(
                TemplateCreateRequest.builder()
                        .name("browser-template")
                        .cpuCount(2)
                        .memoryMB(4096)
                        .image(OfficialImage.BROWSER)
                        .build());
        ```

        ```python Python
        template = client.templates.create(
            TemplateCreateRequest(
                name="browser-template",
                cpuCount=2,
                memoryMB=4096,
                image=OfficialImage.BROWSER,
            )
        )
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-image-resolve-resp-eg" />

      HTTP 200 返回裸 JSON 对象：

      ```json
      {
        "imageName": "browser",
        "imageUrl": "registry.example.com/runtime/browser:<catalog-version>"
      }
      ```
    </div>
  </div>
</div>

<Note>
  镜像地址与版本来自当前环境的官方目录。名称非法、镜像缺失、精确 URL 不匹配或候选版本不唯一时返回 HTTP 400。多个版本匹配时，用查询参数 `imageUrl` 指定目录中的精确 URL。使用镜像枚举时，SDK 先查询本接口，再把目录返回的地址作为 `fromImage` 提交到 `POST /v3/templates`；只提供 `fromImage` 且未设置枚举时跳过本查询。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
