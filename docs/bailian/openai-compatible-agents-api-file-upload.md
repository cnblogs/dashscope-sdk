> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 上传 File

> 通过 multipart/form-data 上传 Agent API 源文件，取得 file_id。

<meta property="og:title" content="上传 File" />

## 接口 <span id="h-oa-file-upload-api" />

使用 `multipart/form-data` 上传当前工作空间的源文件。成功返回 `200` 和文件元数据。上传与写入环境是两步操作，拿到 `file_id` 后还需[写入环境文件](/zh/model-studio/openai-compatible-agents-api-environment-file-create)。

OpenAI SDK 的 `client.files.create()` 默认请求 `/files`，替换 Base URL 后不能直接使用；请按本文示例请求 `/agents/file`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/file</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-file-upload-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file</code><span className="rkb-api-type">二进制文件</span><span className="rkb-api-required">必填</span></div>

          表单中的文件部分；文件名从表单解析

          不需要 `purpose` 字段。服务端固定按 Agent API 来源保存文件。上传大小受网关和内容审核限制。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-file-upload-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents/file" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -F "file=@input.txt;type=text/plain"
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-file-upload-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          源文件 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          资源类型，固定为 `file`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>bytes</code><span className="rkb-api-type">integer / null</span></div>

          文件大小，单位字节
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>filename</code><span className="rkb-api-type">string</span></div>

          文件名
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          文件状态：`uploaded`、`processed` 或 `error`。`processed` 表示文件可用；`uploaded` 表示已上传、正在内容审核；`error` 表示处理失败或未通过内容审核

          上传成功不表示文件已通过检查或可以立即写入环境。文件处于检查中或检查未通过时，写入环境可能失败或等待。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-file-upload-resp" />

      ```json
      {
        "id": "file_xxx",
        "object": "file",
        "bytes": 18,
        "created_at": 1794321796,
        "filename": "input.txt",
        "status": "uploaded"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-file-upload-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                                     | 解决方案                    |
| -------- | -------------------------------------------------------------- | ----------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`，`param=file` | 选择非空文件后重试               |
| `413`    | `invalid_request_error` / `invalid_request_error`，`param=file` | 减小文件大小后重试               |
| —        | 可能返回 `No such File` 或 batch 用途限制                               | 改用 `/agents/file` 上传源文件 |

网关拒绝可能使用不同状态和结构。排查时保留 HTTP 状态、`x-request-id` 和文件元数据。
