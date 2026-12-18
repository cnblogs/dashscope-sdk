> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 下载模板文件

> 把允许下载的模板文件读取为二进制响应，并保存到本地目标路径。

<meta property="og:title" content="下载模板文件" />

## 前提 <span id="h-sbxapi-file-download-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览与认证](/zh/model-studio/sandbox-api-overview)。文件状态为 `available`，且 `downloadable` 为 `true`。

## 接口 <span id="h-sbxapi-file-download-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/files/{fileId}/content</code></div>

  把允许下载的模板文件读取为二进制响应。响应体是文件原始内容，不是 JSON。

  SDK：`client.templateFiles().download(fileId, target)`；Python 为 `client.template_files.download(file_id, target)`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-file-download-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用对当前工作空间有权限的百炼 API Key。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Accept</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">SDK 自动设置</span></div>

          SDK 发送 `application/octet-stream`。实际响应 `Content-Type` 可为文件 MIME 类型。
        </div>
      </div>

      ## 路径参数 <span id="h-sbxapi-file-download-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fileId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          文件业务 ID，非空，以 `file_` 开头，最长 64 字符。使用当前工作空间内可访问的文件 ID。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-file-download-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>target</code><span className="rkb-api-type">Path</span><span className="rkb-api-required">必填</span></div>

          本地目标文件路径，无默认值。父目录须存在且可写。此参数与响应 Body 无关，SDK 将完整响应写入该路径。
        </div>
      </div>

      ## 响应 <span id="h-sbxapi-file-download-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>HTTP Body</code><span className="rkb-api-type">binary</span></div>

          文件原始内容字节，不是 JSON，也没有 `data` 或 `request_id` 业务包装。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span></div>

          文件的 MIME 类型；无法确定时为 `application/octet-stream`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Disposition</code><span className="rkb-api-type">string</span></div>

          附件下载名，含 ASCII 回退 `filename` 和 UTF-8 `filename*`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Length</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          十进制字节数字符串。服务端保存的大小大于 0 时设置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>X-Content-Type-Options</code><span className="rkb-api-type">string</span></div>

          固定为 `nosniff`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Java 返回值</code><span className="rkb-api-type">Path</span></div>

          与方法入参 `target` 相同。完整下载成功后替换已有目标文件；失败不以部分下载覆盖目标文件。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-file-download-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/files/file_example/content" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Accept: application/octet-stream" \
          --output ./config.json
        ```

        ```java Java
        import java.nio.file.Path;
        import java.nio.file.Paths;

        Path saved = client.templateFiles()
                .download("file_example", Paths.get("config.json"));
        ```

        ```python Python
        saved = client.template_files.download("file_example", "config.json")
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-file-download-resp-eg" />

      ```http
      HTTP/1.1 200 OK
      Content-Type: application/json
      Content-Disposition: attachment; filename="config.json"; filename*=UTF-8''config.json
      X-Content-Type-Options: nosniff

      <config.json 的原始字节>
      ```
    </div>
  </div>
</div>

<Note>
  只有 `downloadable` 为 `true` 的文件可以下载；为 `false` 时返回 HTTP 403 错误 JSON，SDK 抛出异常，不返回 `Path`。下载前可通过[查询模板文件状态](/zh/model-studio/sandbox-api-file-status)确认 `downloadable`。`target` 的父目录须已存在且可写。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
