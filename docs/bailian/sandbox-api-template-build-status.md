> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取构建状态

> 查询模版的镜像构建状态。构建状态变为 ready 后才能基于该模版创建实例。

<meta property="og:title" content="获取构建状态" />

## 前提 <span id="h-sbxapi-tpl-build-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-tpl-build-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/templates/\{templateCode}/builds/\{buildID}/status</code></div>

  查询模版的镜像构建状态。兼容路由 `GET /templates/{templateCode}/builds/{buildID}`。`buildID` 来自创建/更新模版接口的响应。构建状态变为 `ready` 后才能基于该模版创建实例。

  <Note>
    模版构建状态变为 `ready` 只表示镜像构建完成，不代表模型调用、API Key 鉴权或 MCP `tools/call` 已验证。模型和 MCP 的实际调用仍在创建实例后的初始化阶段校验。
  </Note>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-tpl-build-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          模版唯一 code（即 `templateID`）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>buildID</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          构建 ID，来自创建/更新模版接口的响应
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-tpl-build-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span></div>

          模版 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>buildID</code><span className="rkb-api-type">string</span></div>

          构建 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          构建状态，取值为 `building`、`ready`、`error`。最终为 `ready`；失败时为 `error`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>logs</code><span className="rkb-api-type">array\<string></span></div>

          构建日志
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>logEntries</code><span className="rkb-api-type">array\<object></span></div>

          结构化构建日志条目
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>reason</code><span className="rkb-api-type">object</span></div>

          构建失败原因；成功时省略。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>reason.code</code><span className="rkb-api-type">string</span></div>

              失败原因码，例如 `InvalidArgument`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>reason.message</code><span className="rkb-api-type">string</span></div>

              失败原因说明
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-tpl-build-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/templates/your-template-id/builds/your-build-id/status" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        BuildStatus status = client.templates().buildStatus("your-template-id", "your-build-id");
        ```

        ```python Python
        status = client.templates.build_status("your-template-id", "your-build-id")
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-tpl-build-resp" />

      构建失败时返回 `reason` 对象说明失败原因。

      ```json
      {
        "templateID": "your-template-id",
        "buildID": "your-build-id",
        "status": "ready",
        "logs": ["build started", "build finished"],
        "logEntries": []
      }
      ```
    </div>
  </div>
</div>
