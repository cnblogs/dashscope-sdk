> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Source file

> 根据源文件 ID 返回文件元数据。

<meta property="og:title" content="获取 Source file" />

## 接口 <span id="h-oa-file-get-endpoint" />

成功返回 `200` 和源文件元数据。该接口返回的字段与源文件列表、上传响应不同：使用 `bytes`、Unix 秒时间戳和 `object` 字段。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/file/{file_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-file-get-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          源文件 ID

          不提供源文件内容下载接口。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-file-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/file/file_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        import os
        import requests

        resp = requests.get(
            f"{os.environ['BASE_URL']}/agents/file/file_xxx",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
        )
        print(resp.status_code, resp.json())
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-file-get-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          源文件 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          源文件对象类型，固定为 `file`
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
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-file-get-resp" />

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

## 错误码 <span id="h-oa-file-get-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在的源文件 ID                                   |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
