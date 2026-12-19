> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 使用签名 URL 直传内容

> 把文件内容 PUT 到申请上传票据返回的签名 URL。完成直传后还需调用确认接口。

<meta property="og:title" content="使用签名 URL 直传内容" />

## 前提 <span id="h-sbxapi-file-content-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览与认证](/zh/model-studio/sandbox-api-overview)。已通过[申请预签名上传票据](/zh/model-studio/sandbox-api-file-upload-ticket)取得 `upload_url`，且地址未过期。

## 接口 <span id="h-sbxapi-file-content-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">PUT</span><code>{upload_url}</code></div>

  把文件内容直接写入票据返回的签名地址。`upload_url` 是完整的 HTTP(S) 地址，包含签名 Query，不是平台 API 路径。

  SDK：`client.templateFiles().uploadContent(ticket, path)`；Python 为 `client.template_files.upload_content(ticket, path)`。方法只传输内容，不自动调用确认接口。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求参数 <span id="h-sbxapi-file-content-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>upload\_url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          票据中的完整 HTTP(S) 地址，保留签名 Query。使用未过期的地址；SDK 拒绝包含 user-info、fragment 或缺少 host 的地址。有效期以票据的 `upload_expires_at` 为准。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Body</code><span className="rkb-api-type">binary</span><span className="rkb-api-required">必填</span></div>

          文件原始字节，不使用 multipart 或 JSON。SDK 只发送文件内容，不添加平台 `Authorization` 或工作空间请求头。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>ticket</code><span className="rkb-api-type">UploadTicket</span><span className="rkb-api-required">SDK 必填</span></div>

          申请上传票据返回的对象。此方法读取其中的 `uploadUrl()`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">Path</span><span className="rkb-api-required">SDK 必填</span></div>

          本地可读文件路径，无默认值。SDK 以流式 PUT 发送文件内容。
        </div>
      </div>

      ## 响应 <span id="h-sbxapi-file-content-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>HTTP Status</code><span className="rkb-api-type">integer</span></div>

          本次 PUT 的状态码。成功范围为 200–299，具体成功码由签名目标返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>HTTP Body</code><span className="rkb-api-type">binary</span></div>

          由对象存储定义，可能为空。SDK 不向调用方返回该响应体，也不保证存在 JSON。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Java 返回值</code><span className="rkb-api-type">void</span></div>

          调用正常结束无返回对象；非 2xx 抛出异常，不自动执行 `complete`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-file-content-eg" />

      <CodeGroup>
        ```bash curl
        curl -X PUT "https://storage.example.com/<object>?<signed-query>" \
          -H "Content-Type:" \
          --data-binary @config.json
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.template.TemplateFilesClient;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.template.UploadTicket;
        import java.nio.file.Paths;

        TemplateFilesClient files = client.templateFiles();
        UploadTicket ticket = files.prepareUpload(
                new TemplateFilesClient.UploadRequest("config.json", "application/json", 18L));
        files.uploadContent(ticket, Paths.get("config.json"));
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
        client.template_files.upload_content(ticket, "config.json")
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      示例从申请票据开始；已有票据时只需调用 `uploadContent` 或 `upload_content`，PUT 目标使用票据中的 `upload_url`。

      ## 响应示例 <span id="h-sbxapi-file-content-resp-eg" />

      ```http
      HTTP/1.1 200 OK
      ```

      响应体可为空。本次调用只传输内容，随后仍需调用[确认上传完成](/zh/model-studio/sandbox-api-file-confirm)，传入票据中的 `id`。
    </div>
  </div>
</div>

<Note>
  签名地址已包含访问凭据，保留完整签名 Query。不要添加平台 `Authorization`、工作空间请求头或额外的 `Content-Type`；额外设置 `Content-Type` 可能返回 `403 SignatureDoesNotMatch`。地址过期后重新申请票据。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
