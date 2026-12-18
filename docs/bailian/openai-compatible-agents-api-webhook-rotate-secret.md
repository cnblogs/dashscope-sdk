> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 轮换签名密钥

> 为 Webhook 端点生成新的签名密钥，可选择保留旧密钥 24 小时。

<meta property="og:title" content="轮换签名密钥" />

## 接口 <span id="h-oa-webhook-rotate-api" />

成功返回 `200`。

`$WEBHOOK_ENDPOINT_ID` 为端点 ID，请替换为实际值。API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints/{webhook_endpoint_id}/rotate\_secret</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-webhook-rotate-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>webhook\_endpoint\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          端点 ID
        </div>

        ## 请求体 <span id="h-oa-webhook-rotate-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>keep\_old\_secret\_active\_for\_24\_hours</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          默认 `false`；是否将轮换前的密钥保留为 24 小时内有效的旧密钥。省略请求体、空对象或 `false` 会立即作废旧密钥。每个端点最多保留一把当前密钥和一把有效旧密钥；连续轮换会替换旧密钥
        </div>

        ## 响应字段 <span id="h-oa-webhook-rotate-response" />

        返回端点对象和新的 `signing_secret`。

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

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>signing\_secret</code><span className="rkb-api-type">string</span></div>

          新的完整验签密钥；仅在轮换成功时返回。`webhook-signature` 可能包含两个签名，用新密钥验证新通知；不要将多把密钥拼成一个字符串
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-rotate-example" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_endpoints/$WEBHOOK_ENDPOINT_ID/rotate_secret" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"keep_old_secret_active_for_24_hours": true}'
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url="https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1",
        )

        endpoint = client.webhooks.rotate_secret(
            os.environ["WEBHOOK_ENDPOINT_ID"],
            keep_old_secret_active_for_24_hours=True,
        )
        print(endpoint.signing_secret)
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-oa-webhook-rotate-response-example" />

      ```json
      {
        "id": "whe_example",
        "object": "webhook_endpoint",
        "name": "Agent 事件通知",
        "url": "https://example.com/webhooks/agents",
        "event_types": ["agent.session.created", "agent.session.idle"],
        "created_at": 1796180400,
        "updated_at": 1796180600,
        "signing_secret_hint": "whsec_...New=",
        "signing_secret": "whsec_demo_signing_secretNew="
      }
      ```
    </div>
  </div>
</div>

## 错误 <span id="h-oa-webhook-rotate-errors" />

| HTTP 状态 | 错误类型 / 错误码                               | 说明                                          |
| ------- | ---------------------------------------- | ------------------------------------------- |
| `400`   | `invalid_request_error` / `invalid_type` | `keep_old_secret_active_for_24_hours` 不是布尔值 |
| `404`   | `invalid_request_error`                  | 端点不存在或属于其他工作空间                              |
