> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 上传 Agent 附件

> 把文件上传到托管 Agent 实例，返回可随 Turn 引用的附件 ID。

<meta property="og:title" content="上传 Agent 附件" />

## 前提 <span id="h-sbxapi-agent-upload-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。目标实例状态为 `READY`。

## 接口 <span id="h-sbxapi-agent-upload-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/instances/{instanceId}/files</code></div>

  把文件写入 Agent 实例所在的 Sandbox，返回可随 Turn 引用的附件 ID。

  SDK：`agent.upload(path)` 读取本地文件并返回 `UploadedFile`；`upload(name, stream, sizeBytes)` 用于流式上传。Python 对应 `agent.upload(name_or_path, stream=None, size_bytes=-1)`。`id()` 对应响应中的 `file_id`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-agent-upload-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用当前工作空间的平台鉴权凭据。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span><span className="rkb-api-type">默认 application/octet-stream</span></div>

          发送原始文件字节。不是 `multipart/form-data`，也不是 JSON base64。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Content-Length</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          已知长度必须与实际字节数一致，允许 0。未知长度时不声明；默认上限为 16777216 字节，超限返回 413。
        </div>
      </div>

      ## 路径参数 <span id="h-sbxapi-agent-upload-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instanceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          目标托管 Agent ID，实例须为 `READY`。
        </div>
      </div>

      ## 查询参数 <span id="h-sbxapi-agent-upload-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          文件名须 URL 编码。解码后非空白，最多 255 UTF-8 字节；禁止 `/`、反斜杠、`.`、`..` 及控制字符。
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-agent-upload-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Body</code><span className="rkb-api-type">binary</span><span className="rkb-api-required">必填</span></div>

          原始文件内容，允许空文件。最大值以实例 `max_upload_bytes` 为准。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-agent-upload-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file</code><span className="rkb-api-type">Path</span><span className="rkb-api-required">必填</span></div>

          `upload(Path)` 的本地普通文件参数。SDK 读取文件名与大小。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name / content / sizeBytes</code><span className="rkb-api-type">String / InputStream / long</span><span className="rkb-api-required">流式重载必填</span></div>

          流式上传参数。`sizeBytes=-1` 表示未知长度，不能小于 -1；SDK 接管并关闭输入流。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-upload-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时有 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.file\_id</code><span className="rkb-api-type">string</span></div>

          Agent 附件 ID，后续写入 `attachment_ids`。不是模板文件 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          附件所属托管 Agent ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.name</code><span className="rkb-api-type">string</span></div>

          原始文件名，保留中文。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.path</code><span className="rkb-api-type">string</span></div>

          Sandbox 内保存路径，形如 `/workspace/uploads/<file_id>/<name>`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.size\_bytes</code><span className="rkb-api-type">integer</span></div>

          实际上传的字节数，可以为 0。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.created\_at</code><span className="rkb-api-type">string</span></div>

          ISO 8601 附件登记时间。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-upload-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/instances/ai_example/files?name=%E8%B5%84%E6%96%99.txt" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/octet-stream" \
          --data-binary @资料.txt
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.UploadedFile;
        import java.nio.file.Paths;

        UploadedFile file = agent.upload(Paths.get("资料.txt"));
        String fileId = file.id();
        ```

        ```python Python
        from dashscope.applications.agentstudio.sandbox import SandboxClient

        with SandboxClient(base_url=BASE_URL, api_key=API_KEY) as client:
            agent = client.agents.connect("ai_example")
            file = agent.upload("资料.txt")
            file_id = file.id
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-upload-resp-eg" />

      HTTP 201 返回附件元数据：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "file_id": "af_example",
          "instance_id": "ai_example",
          "name": "资料.txt",
          "path": "/workspace/uploads/af_example/资料.txt",
          "size_bytes": 5,
          "created_at": "2026-11-19T12:00:00Z"
        }
      }
      ```

      在[提交一次对话 Turn](/zh/model-studio/sandbox-api-agent-turn-create)的 `attachment_ids` 中引用 `file_id`。
    </div>
  </div>
</div>

<Note>
  请求体是原始文件字节，不使用 multipart。附件只能由所属 Agent 实例引用，跨实例引用返回 409 `ATTACHMENT_INSTANCE_MISMATCH`。单文件上限以实例 `max_upload_bytes` 为准，默认 16 MiB，超限返回 413。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
