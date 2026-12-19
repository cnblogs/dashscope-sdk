> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Webhook

> 删除指定的 Webhook 端点；删除后该地址可以复用。

<meta property="og:title" content="删除 Webhook" />

## 接口 <span id="h-oa-webhook-delete-api" />

成功返回 `200`。

`$WEBHOOK_ENDPOINT_ID` 为端点 ID，请替换为实际值。API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/webhook\_endpoints/{webhook_endpoint_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-webhook-delete-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>webhook\_endpoint\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          端点 ID
        </div>

        ## 响应字段 <span id="h-oa-webhook-delete-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的端点 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `webhook_endpoint.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          固定为 `true`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-delete-example" />

      <CodeGroup>
        ```bash curl
        curl -sS -X DELETE "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_endpoints/$WEBHOOK_ENDPOINT_ID" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url="https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1",
        )

        result = client.webhooks.delete(os.environ["WEBHOOK_ENDPOINT_ID"])
        print(result.deleted)
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-oa-webhook-delete-response-example" />

      ```json
      {
        "id": "whe_example",
        "object": "webhook_endpoint.deleted",
        "deleted": true
      }
      ```
    </div>
  </div>
</div>

<Note>
  删除后，查询、更新、轮换、测试及重复删除返回 `404`。未发出的投递停止；已经发出的 HTTP 请求无法撤回。
</Note>

## 错误 <span id="h-oa-webhook-delete-errors" />

| HTTP 状态 | 错误类型 / 错误码              | 说明                 |
| ------- | ----------------------- | ------------------ |
| `404`   | `invalid_request_error` | 端点不存在、已删除或属于其他工作空间 |
