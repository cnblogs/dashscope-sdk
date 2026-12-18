> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 确认上传完成

> 通知平台直传内容已写入，触发文件校验和状态更新，并返回文件元数据。

<meta property="og:title" content="确认上传完成" />

## 前提 <span id="h-sbxapi-file-confirm-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览与认证](/zh/model-studio/sandbox-api-overview)。已将文件内容 PUT 到票据中的 `upload_url`。

## 接口 <span id="h-sbxapi-file-confirm-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/files/{fileId}/complete</code></div>

  通知平台直传内容已写入，触发文件校验和状态更新，返回确认后的裸文件元数据。

  SDK：`client.templateFiles().complete(fileId)`；Python 为 `client.template_files.complete(file_id)`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-file-confirm-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用对当前工作空间有权限的百炼 API Key。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>
      </div>

      ## 路径参数 <span id="h-sbxapi-file-confirm-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fileId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          文件业务 ID，非空，以 `file_` 开头，最长 64 字符。使用当前工作空间内可访问的文件 ID。
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-file-confirm-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Body</code><span className="rkb-api-type">none</span><span className="rkb-api-optional">可选</span></div>

          无业务请求体。文件 ID 位于路径，SDK 不发送 `file_id` Body 字段。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-file-confirm-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          文件业务 ID，以 `file_` 开头。后续查询、完成、下载、删除或模板挂载均引用它。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `file`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>filename</code><span className="rkb-api-type">string</span></div>

          平台保存的文件名，可能已去除路径和控制字符。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mime\_type</code><span className="rkb-api-type">string</span></div>

          平台归一化后的 MIME 类型。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>size\_bytes</code><span className="rkb-api-type">integer</span></div>

          文件大小，单位字节。以平台当前保存的值为准。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>downloadable</code><span className="rkb-api-type">boolean</span></div>

          是否允许公开内容下载。`available` 不等于可下载，必须检查此字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          可见状态为 `checking`、`available`、`rejected`、`type_rejected`。仅 `available` 可用于模板挂载。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          RFC 3339 创建时间；服务端有创建时间时返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求追踪 ID。响应不是 `data` 包装，SDK `TemplateFile` 没有对应 getter。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-file-confirm-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/files/file_example/complete" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        TemplateFile completed = client.templateFiles().complete("file_example");
        ```

        ```python Python
        completed = client.template_files.complete("file_example")
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-file-confirm-resp-eg" />

      HTTP 200 返回确认后的文件元数据：

      ```json
      {
        "id": "file_example",
        "type": "file",
        "filename": "config.json",
        "mime_type": "application/json",
        "size_bytes": 18,
        "downloadable": false,
        "status": "checking",
        "created_at": "2026-11-19T08:00:00Z",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>

<Note>
  首次确认成功后文件通常为 `checking`，校验通过后变为 `available`。重复确认可能返回已经处于 `checking` 或 `available` 的文件。确认后平台读取实际上传对象并触发校验，票据中的 `size_bytes` 仅用于预检；仅 `available` 可用于模板挂载。需要等待可挂载状态时，调用[查询模板文件状态](/zh/model-studio/sandbox-api-file-status)。目标环境需开启 HTTP 预签名上传。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
