> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Webhook

> 分页列出当前工作空间的 Webhook 端点。

<meta property="og:title" content="列出 Webhook" />

## 接口 <span id="h-oa-webhook-list-api" />

成功返回 `200`。

API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/webhook\_endpoints</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-webhook-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20，范围 1～100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页最后一个端点 ID；首次不传
        </div>

        ## 响应字段 <span id="h-oa-webhook-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          端点对象列表，按创建时间从新到旧返回；字段见[创建 Webhook](/zh/model-studio/openai-compatible-agents-api-webhook-create#h-oa-webhook-create-response)，不包含 `signing_secret`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string 或 null</span></div>

          当前页第一个端点 ID；空列表为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string 或 null</span></div>

          当前页最后一个端点 ID；空列表为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          是否还有下一页；为 `true` 时，将 `last_id` 作为下一页的 `after`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-list-example" />

      <CodeGroup>
        ```bash curl
        curl -sS "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_endpoints?limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url="https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1",
        )

        page = client.webhooks.list(limit=20)
        for endpoint in page.data:
            print(endpoint.id, endpoint.name)
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-oa-webhook-list-response-example" />

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "whe_example",
            "object": "webhook_endpoint",
            "name": "Agent 事件通知",
            "url": "https://example.com/webhooks/agents",
            "event_types": ["agent.session.created", "agent.session.idle"],
            "created_at": 1796180400,
            "updated_at": 1796180400,
            "signing_secret_hint": "whsec_...Gts="
          }
        ],
        "first_id": "whe_example",
        "last_id": "whe_example",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误 <span id="h-oa-webhook-list-errors" />

| HTTP 状态 | 错误类型 / 错误码                                          | 说明                         |
| ------- | --------------------------------------------------- | -------------------------- |
| `400`   | `invalid_request_error` / `integer_below_min_value` | `limit` 小于 1               |
| `400`   | `invalid_request_error` / `integer_above_max_value` | `limit` 大于 100             |
| `400`   | `invalid_request_error` / `invalid_type`            | `limit` 不是整数               |
| `404`   | `invalid_request_error`                             | `after` 游标无效、已删除或当前工作空间不可见 |
