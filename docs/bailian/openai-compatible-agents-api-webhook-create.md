> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Webhook

> 创建一个 Webhook 端点并订阅事件；创建成功时返回签名密钥。

<meta property="og:title" content="创建 Webhook" />

## 接口 <span id="h-oa-webhook-create-api" />

成功返回 `200`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-webhook-create-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          端点名称，1～256 个字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          接收通知的 HTTPS 地址，最长 2048 个字符，必须以小写 `https://` 开头。同一工作空间内未删除端点的 URL 不能重复；删除端点后可以复用该地址。保存成功只表示配置已建立，实际发送前仍会执行域名解析和安全校验。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_types</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-required">必填</span></div>

          订阅的事件类型，非空数组。支持 `agent.session.created`、`agent.session.action_required`、`agent.session.in_progress`、`agent.session.idle`、`agent.session.failed`、`agent.environment.ready`、`agent.environment.failed`、`agent.environment.suspended`、`agent.environment.expired`
        </div>

        ## 响应字段 <span id="h-oa-webhook-create-response" />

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

          完整验签密钥；仅在创建或轮换密钥成功时返回，请立即保存，后续查询不返回完整密钥
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-create-example" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_endpoints" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "Agent 事件通知",
            "url": "https://example.com/webhooks/agents",
            "event_types": [
              "agent.session.created",
              "agent.session.action_required",
              "agent.session.idle",
              "agent.session.failed"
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

        endpoint = client.webhooks.create(
            name="Agent 事件通知",
            url="https://example.com/webhooks/agents",
            event_types=[
                "agent.session.created",
                "agent.session.action_required",
                "agent.session.idle",
                "agent.session.failed",
            ],
        )
        print(endpoint.id, endpoint.signing_secret)
        ```
      </CodeGroup>

      API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

      ## 响应示例 <span id="h-oa-webhook-create-response-example" />

      ```json
      {
        "id": "whe_example",
        "object": "webhook_endpoint",
        "name": "Agent 事件通知",
        "url": "https://example.com/webhooks/agents",
        "event_types": [
          "agent.session.created",
          "agent.session.action_required",
          "agent.session.idle",
          "agent.session.failed"
        ],
        "created_at": 1796180400,
        "updated_at": 1796180400,
        "signing_secret_hint": "whsec_...Gts=",
        "signing_secret": "whsec_demo_signing_secretGts="
      }
      ```
    </div>
  </div>
</div>

## 错误 <span id="h-oa-webhook-create-errors" />

| HTTP 状态 | 错误类型 / 错误码                                             | 说明                                       |
| ------- | ------------------------------------------------------ | ---------------------------------------- |
| `400`   | `invalid_request_error` / `missing_required_parameter` | 缺少必填字段                                   |
| `400`   | `invalid_request_error` / `invalid_value`              | URL 不是 HTTPS 或事件类型不支持                    |
| `400`   | `invalid_request_error` / `null`                       | URL 在当前工作空间内重复；`code` 和 `param` 为 `null` |
| `400`   | `invalid_request_error` / `unknown_parameter`          | 请求体包含未知字段                                |
| `401`   | `authentication_error`                                 | API Key 无效或缺少认证信息                        |
| `503`   | `server_error`                                         | 依赖不可用，稍后重试                               |
