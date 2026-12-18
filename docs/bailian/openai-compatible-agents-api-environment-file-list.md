> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Environment file

> 查询指定环境中已落盘的文件和目录分页。

<meta property="og:title" content="列出 Environment file" />

## 接口 <span id="h-oa-env-file-list-api" />

查询指定环境中的实时文件。成功返回 `200` 和目录分页。该接口用于核对文件是否已经落盘，不返回文件正文。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/environments/{environment_id}/files</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-oa-env-file-list-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          环境 ID，格式 `env_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-env-file-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          目录路径，可选，限定 `/workspace/` 内已存在的绝对目录
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标；首次不传，后续传上一页返回的 `next`

          分页请求参数名是 `page`，响应游标字段是 `next`；不是源文件或 Artifact 的 `after`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-file-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS --get "$BASE_URL/agents/environments/ccarenv_xxx/files" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          --data-urlencode "path=/workspace/input/" \
          --data-urlencode "limit=20"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url=os.environ["BASE_URL"],
        )

        page = client.beta.agents.environments.files.list(
            "ccarenv_xxx",
            path="/workspace/input/",
            limit=20,
        )
        for environment_file in page.data:
            print(environment_file.path, environment_file.size_bytes)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-file-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          分页对象类型，固定为 `page`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当前页的环境文件
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next</code><span className="rkb-api-type">string / null</span></div>

          下一页游标；没有下一页时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          是否还有下一页

          `data[]` 中每一项包含：

          响应包含当前页的 `data` 数组和下一页游标。目录为空时 `data` 为空数组。

          <Accordion title="data 项">
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

                环境 ID
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

                环境文件对象类型，固定为 `agent.environment.file`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span></div>

                环境内文件路径
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>size\_bytes</code><span className="rkb-api-type">integer</span></div>

                文件大小，单位字节
              </div>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-file-list-resp" />

      ```json
      {
        "object": "page",
        "data": [
          {
            "environment_id": "ccarenv_xxx",
            "object": "agent.environment.file",
            "path": "/workspace/input/input.txt",
            "size_bytes": 18
          }
        ],
        "next": null,
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-file-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                       |
| -------- | ------------------------------------------------- | -------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 传入 `/workspace/` 内已存在的绝对目录 |
| `404`    | `not_found_error` / `not_found_error`             | 使用当前工作空间中存在且可见的环境 ID       |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。
