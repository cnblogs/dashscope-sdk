> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Source file

> 分页列出当前工作空间的 Agent API 源文件。

<meta property="og:title" content="列出 Source file" />

## 接口 <span id="h-oa-file-list-endpoint" />

成功返回 `200` 和列表信封。只返回当前工作空间内通过 Agent API 上传的源文件，不返回产物或环境内的实时文件。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/file</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-file-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20；建议使用 `1..100`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`；不包含游标项
        </div>

        游标不存在、已删除或不属于当前工作空间时返回 `404`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-file-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/file?limit=20&order=desc" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        import os
        import requests

        resp = requests.get(
            f"{os.environ['BASE_URL']}/agents/file",
            params={"limit": 20, "order": "desc"},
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
        ## 响应字段 <span id="h-oa-file-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当页源文件；空时为 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当页末项 ID。空页为 `null`。后续 `after` 使用该值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          当前检索方向是否还有下一页

          `data[]` 中的每个源文件与获取源文件的响应字段一致。

          本次请求标识从响应头 `x-request-id` 获取。

          <Accordion title="data 项">
            <div className="rkb-api-children">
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
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-file-list-resp" />

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "file_xxx",
            "object": "file",
            "bytes": 18,
            "created_at": 1794321796,
            "filename": "input.txt",
            "status": "processed"
          }
        ],
        "first_id": "file_xxx",
        "last_id": "file_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-file-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按查询参数说明修正 `limit`、`order`、`after`                    |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`             | 使用当前工作空间中有效的源文件游标                                    |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
