> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 发送测试通知

> 向 Webhook 端点发送一条指定类型的测试通知。

<meta property="og:title" content="发送测试通知" />

## 接口 <span id="h-oa-webhook-test-api" />

成功返回 `200`。

`$WEBHOOK_ENDPOINT_ID` 为端点 ID，请替换为实际值。API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints/{webhook_endpoint_id}/test</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-webhook-test-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>webhook\_endpoint\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          端点 ID
        </div>

        ## 请求体 <span id="h-oa-webhook-test-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          要发送的事件类型，必须属于支持的事件类型
        </div>

        <Note>
          测试通知与端点订阅无关，不创建真实 Session 或 Environment，也不参与连续失败计数。
        </Note>

        ## 响应字段 <span id="h-oa-webhook-test-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `webhook_endpoint.test`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>webhook\_endpoint\_id</code><span className="rkb-api-type">string</span></div>

          端点 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_type</code><span className="rkb-api-type">string</span></div>

          本次发送的事件类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status\_code</code><span className="rkb-api-type">integer</span></div>

          接收端返回的 HTTP 状态码。管理接口返回 `200` 表示测试请求完成，实际响应看该字段；例如接收端返回 `401` 时，管理接口仍返回 `200`，`status_code=401`。无法取得 HTTP 响应时返回 `500` 和 `server_error`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>success</code><span className="rkb-api-type">boolean</span></div>

          固定为 `true`；表示测试请求已完成
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-test-example" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_endpoints/$WEBHOOK_ENDPOINT_ID/test" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"event_type": "agent.session.created"}'
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url="https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1",
        )

        result = client.webhooks.test(
            os.environ["WEBHOOK_ENDPOINT_ID"],
            event_type="agent.session.created",
        )
        print(result.status_code, result.success)
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-oa-webhook-test-response-example" />

      ```json
      {
        "object": "webhook_endpoint.test",
        "webhook_endpoint_id": "whe_example",
        "event_type": "agent.session.created",
        "status_code": 200,
        "success": true
      }
      ```
    </div>
  </div>
</div>

## 错误 <span id="h-oa-webhook-test-errors" />

| HTTP 状态 | 错误类型 / 错误码                                             | 说明              |
| ------- | ------------------------------------------------------ | --------------- |
| `400`   | `invalid_request_error` / `missing_required_parameter` | 缺少 `event_type` |
| `400`   | `invalid_request_error` / `invalid_value`              | 事件类型不支持         |
| `500`   | `server_error`                                         | 无法取得目标 HTTP 响应  |
| `404`   | `invalid_request_error`                                | 端点不存在或属于其他工作空间  |
