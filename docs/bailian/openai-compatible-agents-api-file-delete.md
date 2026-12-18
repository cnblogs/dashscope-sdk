> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Source file

> 删除当前工作空间的 Agent API 源文件。

<meta property="og:title" content="删除 Source file" />

## 接口 <span id="h-oa-file-delete-endpoint" />

成功返回 `200` 和删除信封。删除后再次删除返回 `404`，使用该源文件写入环境会失败。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/agents/file/{file_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-file-delete-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          源文件 ID

          本接口没有请求体和 Query 参数。

          删除源文件不会删除已经写入环境的副本，也不会删除已发布的 Artifact。

          如果环境模板引用了该源文件，删除后从该模板创建环境会失败并返回 `404 File not found`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-file-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X DELETE "$BASE_URL/agents/file/file_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        import os
        import requests

        resp = requests.delete(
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
        ## 响应字段 <span id="h-oa-file-delete-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的源文件 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          源文件删除结果对象类型，固定为 `file.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          是否删除成功，删除成功时为 `true`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-file-delete-resp" />

      ```json
      {
        "id": "file_xxx",
        "object": "file.deleted",
        "deleted": true
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-file-delete-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在的源文件 ID                                   |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
