> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Environment template

> 分页列出当前工作空间的环境模板。

<meta property="og:title" content="列出 Environment template" />

## 接口 <span id="h-oa-env-template-list-endpoint" />

成功返回 `200` 和列表信封。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/environments/templates</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-env-template-list-query" />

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

        游标无效或模板不存在时返回 `404`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-template-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/environments/templates?limit=20&order=desc" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        page = client.beta.agents.environments.templates.list(limit=20, order="desc")
        for template in page.data:
            print(template.id, template.name)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-template-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当页环境模板；空时为 `[]`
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

          `data[]` 中每个环境模板包含 `id`、`object`、`name`、`created_at`、`updated_at`、`packages`、`network`、`desktop`、`capability_directories`、`skills`、`plugins`、`files`，字段含义与获取环境模板一致。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-template-list-resp" />

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "envtmpl_xxx",
            "name": "example-template",
            "object": "agent.environment.template",
            "created_at": 1794452344,
            "updated_at": 1794452344,
            "packages": {"python": [], "system": [], "npm": []},
            "network": {"access": "disabled", "allowed_domains": []},
            "desktop": {"enabled": false},
            "capability_directories": ["/workspace/skills"],
            "skills": [],
            "plugins": [],
            "files": []
          }
        ],
        "first_id": "envtmpl_xxx",
        "last_id": "envtmpl_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-template-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按查询参数说明修正 `limit`、`order`、`after`                    |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`             | 使用当前集合中有效的游标                                         |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
