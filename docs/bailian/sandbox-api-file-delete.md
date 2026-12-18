> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除模板文件

> 删除不再使用的模板文件，返回删除回执；删除后不可恢复。

<meta property="og:title" content="删除模板文件" />

## 前提 <span id="h-sbxapi-file-delete-prereq" />

已完成 Endpoint 与鉴权配置，详见 [API 总览与认证](/zh/model-studio/sandbox-api-overview)。已确认该文件不再被模板或实例引用。

## 接口 <span id="h-sbxapi-file-delete-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/files/{fileId}</code></div>

  删除不再使用的模板文件。HTTP 200 返回裸删除回执，SDK 返回 `void`，不暴露删除回执对象。

  SDK：`client.templateFiles().delete(fileId)`；Python 为 `client.template_files.delete(file_id)`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-file-delete-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用对当前工作空间有权限的百炼 API Key。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>
      </div>

      ## 路径参数 <span id="h-sbxapi-file-delete-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fileId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          文件业务 ID，非空，以 `file_` 开头，最长 64 字符。使用当前工作空间内可访问的文件 ID。
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-file-delete-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Body</code><span className="rkb-api-type">none</span><span className="rkb-api-optional">可选</span></div>

          DELETE 无业务请求体。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-file-delete-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          已删除文件的业务 ID，与路径中的 `fileId` 对应。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `file_deleted`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求追踪 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Java 返回值</code><span className="rkb-api-type">void</span></div>

          正常结束无返回对象；HTTP 错误通过 `SandboxApiException` 表达。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-file-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$BASE_URL/files/file_example" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        client.templateFiles().delete("file_example");
        ```

        ```python Python
        client.template_files.delete("file_example")
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-file-delete-resp-eg" />

      HTTP 200：

      ```json
      {
        "id": "file_example",
        "type": "file_deleted",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>

<Note>
  删除后不可恢复。清理时先释放使用该文件的实例，再删除关联模板，最后删除模板文件。HTTP 错误由 `SandboxApiException` 表达，SDK 不返回删除回执对象。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
