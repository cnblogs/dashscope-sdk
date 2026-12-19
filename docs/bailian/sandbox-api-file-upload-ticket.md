> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 申请预签名上传票据

> 登记待上传的模板文件，返回文件 ID、签名上传 URL 和有效期。

<meta property="og:title" content="申请预签名上传票据" />

## 前提 <span id="h-sbxapi-file-ticket-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。目标环境已开启 HTTP 预签名上传。

## 接口 <span id="h-sbxapi-file-ticket-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/files</code></div>

  登记待上传的模板文件，返回文件 ID、签名上传 URL 和有效期。此时尚未上传文件内容。响应为裸上传票据，不使用 `data` 包装。

  SDK：`templateFiles().prepareUpload(request)`；Java 传入 `TemplateFilesClient.UploadRequest`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-file-ticket-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用对当前工作空间有权限的百炼 API Key。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          固定为 `application/json`。本次请求不发送文件字节。
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-file-ticket-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>filename</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          非空文件名。文件类型和配额按当前环境校验。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mime\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          文件 MIME 类型。省略时由平台结合文件名归一化。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>size\_bytes</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          文件大小，单位字节，须为非负数。用于上传前预检；最终大小以完成确认时读取的实际对象为准。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span><span className="rkb-api-required">模板用途必填</span></div>

          固定为 `sandbox_template`。SDK 自动设置，调用方无需单独指定。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-file-ticket-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request</code><span className="rkb-api-type">UploadRequest</span><span className="rkb-api-required">必填</span></div>

          `TemplateFilesClient.UploadRequest`，使用 `new UploadRequest(filename)` 或 `new UploadRequest(filename, mimeType, sizeBytes)` 构造。单参数构造器不发送 `mime_type` 和 `size_bytes`。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-file-ticket-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          预创建文件 ID。后续完成、查询与删除使用同一个 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          固定为 `uploading`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>upload\_url</code><span className="rkb-api-type">string</span></div>

          临时签名 PUT URL，保留完整查询参数。只用于本次文件直传。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>upload\_expires\_at</code><span className="rkb-api-type">string</span></div>

          RFC 3339 过期时间。有效期由服务配置，以该字段为准。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID。SDK `UploadTicket` 没有对应 getter。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-file-ticket-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/files" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "filename": "config.json",
            "mime_type": "application/json",
            "size_bytes": 18,
            "source": "sandbox_template"
          }'
        ```

        ```java Java
        UploadTicket ticket = client.templateFiles().prepareUpload(
                new TemplateFilesClient.UploadRequest(
                        "config.json", "application/json", 18L));
        ```

        ```python Python
        from dashscope.applications.agentstudio.sandbox import UploadRequest

        ticket = client.template_files.prepare_upload(
            UploadRequest(
                filename="config.json",
                mime_type="application/json",
                size_bytes=18,
            )
        )
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-file-ticket-resp-eg" />

      HTTP 200 返回裸上传票据：

      ```json
      {
        "id": "file_example",
        "status": "uploading",
        "upload_url": "https://storage.example.com/<object>?<signed-query>",
        "upload_expires_at": "2026-11-19T08:10:00Z",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>

<Note>
  目标环境须开启 HTTP 预签名上传，默认关闭；未开启时改用[表单上传模板文件](/zh/model-studio/sandbox-api-file-upload-form)。票据只登记文件，尚未传输内容。取得票据后，把文件字节 PUT 到 `upload_url`，再调用 `POST /files/{id}/complete` 完成接口；完成、查询和删除使用同一个 `id`。过期时间以 `upload_expires_at` 为准，过期后重新申请。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
