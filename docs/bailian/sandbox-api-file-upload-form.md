> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 表单上传模板文件

> 直接提交文件内容并登记为模板文件，返回文件 ID 和处理状态。

<meta property="og:title" content="表单上传模板文件" />

## 前提 <span id="h-sbxapi-file-form-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-file-form-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/files</code></div>

  直接提交文件内容和 `source=sandbox_template`，把文件登记为模板文件。响应为裸文件元数据，不使用 `data` 包装。

  SDK：`templateFiles().upload(path)` 读取本地文件并自动带上 `source=sandbox_template`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-file-form-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用对当前工作空间有权限的百炼 API Key。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `multipart/form-data; boundary=...`。SDK 自动生成 boundary。
        </div>
      </div>

      ## 表单字段 <span id="h-sbxapi-file-form-form" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file</code><span className="rkb-api-type">binary</span><span className="rkb-api-required">必填</span></div>

          非空可读文件。Part 带原文件名，SDK 使用 `application/octet-stream` 传输。文件类型、单文件大小和工作空间配额受当前环境限制。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span><span className="rkb-api-required">模板用途必填</span></div>

          固定为 `sandbox_template`。省略时按普通文件处理，不属于模板文件。SDK 自动设置该字段。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-file-form-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">Path</span><span className="rkb-api-required">必填</span></div>

          `upload(Path)` 的本地文件参数，无默认值。文件名取 `path.getFileName()`，不能含控制字符；内容从该文件流式读取。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-file-form-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          文件业务 ID，`file_` 前缀。后续查询、完成、下载、删除或模板挂载均引用它。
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

          文件大小，单位字节，以平台当前保存的值为准。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>downloadable</code><span className="rkb-api-type">boolean</span></div>

          是否允许公开内容下载。`available` 不等于可下载，必须检查此字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          文件处理状态，取值为 `checking`、`available`、`rejected`、`type_rejected`。仅 `available` 可用于模板挂载。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          RFC 3339 创建时间，服务端有创建时间时返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID。响应不是 `data` 包装，`TemplateFile` 没有对应 getter。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-file-form-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/files" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -F "file=@config.json" \
          -F "source=sandbox_template"
        ```

        ```java Java
        TemplateFile file = client.templateFiles().upload(Paths.get("config.json"));
        String fileId = file.id();
        ```

        ```python Python
        file = client.template_files.upload("config.json")
        file_id = file.id
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-file-form-resp-eg" />

      HTTP 200 返回裸文件元数据：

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
  上传回执通常为 `checking`，不代表已经可挂载。轮询查询接口或调用 SDK 的等待方法，待 `status` 变为 `available` 后再引用文件。文件类型、单文件大小和工作空间配额受当前环境限制。`source` 固定为 `sandbox_template`；省略时按普通文件处理。大文件或需要直传时，改用[申请预签名上传票据](/zh/model-studio/sandbox-api-file-upload-ticket)。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
