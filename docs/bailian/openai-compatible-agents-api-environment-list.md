> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Environment

> 分页列出当前工作空间的托管环境，按指定顺序返回。

<meta property="og:title" content="列出 Environment" />

## 接口 <span id="h-oa-env-list-api" />

分页列出当前工作空间的托管环境。成功返回 `200` 和列表信封。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/environments</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-env-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20，范围 1–100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`；结果不包含游标项
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          环境类型；`openai_hosted` 或 `bailian_hosted`，当前只校验取值，不按类型过滤，不要依赖它区分托管环境

          `before` 当前返回 `400`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS --get "$BASE_URL/agents/environments" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          --data-urlencode "limit=20" \
          --data-urlencode "order=desc"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url=os.environ["BASE_URL"],
        )

        page = client.beta.agents.environments.list(limit=20, order="desc")
        while True:
            for environment in page.data:
                print(environment.id, environment.status)
            if not page.has_more:
                break
            page = page.get_next_page()
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当前页的环境列表，可为空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当前页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当前页末项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          当前方向是否还有下一页

          空列表返回：
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-list-resp" />

      ```json
      {
        "object": "list",
        "data": [{
          "id": "ccarenv_xxx",
          "object": "agent.environment",
          "type": "openai_hosted",
          "status": "ready",
          "files": [],
          "skills": [],
          "plugins": []
        }],
        "first_id": "ccarenv_xxx",
        "last_id": "ccarenv_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                                       | 解决方案                                   |
| -------- | ---------------------------------------------------------------- | -------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`                | 按查询参数说明修正 `limit`、`order`，并移除 `before` |
| `401`    | `invalid_request_error` / `workspace_required` 或 `user_required` | 使用当前工作空间的 API Key                      |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。
