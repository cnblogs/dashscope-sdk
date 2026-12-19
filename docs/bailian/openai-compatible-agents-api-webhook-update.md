> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Webhook

> 更新 Webhook 端点的名称、回调地址或订阅事件。

<meta property="og:title" content="更新 Webhook" />

## 接口 <span id="h-oa-webhook-update-api" />

成功返回 `200`。

`$WEBHOOK_ENDPOINT_ID` 为端点 ID，请替换为实际值。API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints/{webhook_endpoint_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-webhook-update-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>webhook\_endpoint\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          端点 ID
        </div>

        ## 请求体 <span id="h-oa-webhook-update-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          端点名称，1～256 个字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          接收通知的 HTTPS 地址，最长 2048 个字符，必须以小写 `https://` 开头；URL 变更对后续发送尝试生效
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_types</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

          订阅的事件类型；提供时完整替换原数组，不是增量追加；订阅变更不影响已经建立的事件
        </div>

        <Note>
          省略字段保留原值；显式 `null` 返回 `400`。请求体可以为空对象 `{}`。暂停的端点执行任意合法更新后会清零连续失败次数并恢复通知，空更新同样有效；轮换和测试不会恢复暂停。

          无实际配置变化时保留原对象和 `updated_at`。
        </Note>

        ## 响应字段 <span id="h-oa-webhook-update-response" />

        返回更新后的端点对象，不包含 `signing_secret`。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          端点 ID，格式 `whe_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `webhook_endpoint`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          端点名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span></div>

          接收通知的 HTTPS 地址
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_types</code><span className="rkb-api-type">array\<string></span></div>

          订阅的事件类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近一次配置或密钥变更时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>signing\_secret\_hint</code><span className="rkb-api-type">string 或 null</span></div>

          密钥提示，格式为 `whsec_...` 加完整密钥最后四个字符
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-update-example" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_endpoints/$WEBHOOK_ENDPOINT_ID" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "event_types": [
              "agent.session.created",
              "agent.session.idle"
            ]
          }'
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url="https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1",
        )

        endpoint = client.webhooks.update(
            os.environ["WEBHOOK_ENDPOINT_ID"],
            event_types=["agent.session.created", "agent.session.idle"],
        )
        print(endpoint.updated_at)
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-oa-webhook-update-response-example" />

      ```json
      {
        "id": "whe_example",
        "object": "webhook_endpoint",
        "name": "Agent 事件通知",
        "url": "https://example.com/webhooks/agents",
        "event_types": ["agent.session.created", "agent.session.idle"],
        "created_at": 1796180400,
        "updated_at": 1796180500,
        "signing_secret_hint": "whsec_...Gts="
      }
      ```
    </div>
  </div>
</div>

## 错误 <span id="h-oa-webhook-update-errors" />

| HTTP 状态 | 错误类型 / 错误码                                    | 说明                 |
| ------- | --------------------------------------------- | ------------------ |
| `400`   | `invalid_request_error` / `invalid_value`     | 字段值不合法或事件类型不支持     |
| `400`   | `invalid_request_error` / `invalid_type`      | 显式传 `null` 或字段类型错误 |
| `400`   | `invalid_request_error` / `unknown_parameter` | 请求体包含未知字段          |
| `404`   | `invalid_request_error`                       | 端点不存在或属于其他工作空间     |
