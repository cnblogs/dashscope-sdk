> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Webhook

> 创建一个 Webhook endpoint，订阅具名事件并投递到指定回调地址。Signing Secret 只在本次响应返回，后续查询不再返回。每个 Workspace 最多创建 20 个 Webhook。

<meta property="og:title" content="创建 Webhook" />

## 前提 <span id="h-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-create-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          回调地址；允许 HTTP 或 HTTPS，端口不限，可用域名或公网 IP；私网、回环、链路本地和保留地址会被拒绝
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-required">必填</span></div>

          可订阅的具名事件类型数组，不支持通配订阅
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          描述，最长 256 个字符
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/webhook_endpoints" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "description": "生产环境会话事件",
            "url": "https://example.com/managedagent/webhooks",
            "events": [
              "session.updated",
              "session.status_idled",
              "session.thread_terminated"
            ]
          }'
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-create-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string | null</span></div>

          描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span></div>

          回调地址
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array\<string></span></div>

          订阅的具名事件类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Webhook 状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>disabled\_reason</code><span className="rkb-api-type">string | null</span></div>

          禁用原因，未禁用时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>consecutive\_fail</code><span className="rkb-api-type">integer</span></div>

          当前连续失败数，新建时为 0
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_success\_at</code><span className="rkb-api-type">string | null</span></div>

          最近成功投递时间，新建时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_failure\_at</code><span className="rkb-api-type">string | null</span></div>

          最近失败投递时间，新建时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>signing\_secret</code><span className="rkb-api-type">string</span></div>

          验签密钥，格式 whsec\_ 加标准 Base64 文本。仅在创建和重置成功响应返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-create-resp" />

      ```json
      {
        "id": "wep_01JXX7YQGPRPV1BZXA35QE7WDP",
        "description": "生产环境会话事件",
        "url": "https://example.com/managedagent/webhooks",
        "events": [
          "session.updated",
          "session.status_idled",
          "session.thread_terminated"
        ],
        "status": "ACTIVE",
        "disabled_reason": null,
        "consecutive_fail": 0,
        "last_success_at": null,
        "last_failure_at": null,
        "signing_secret": "whsec_xxx",
        "created_at": "2026-08-06T10:00:00Z",
        "updated_at": "2026-08-06T10:00:00Z",
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-create-err" />

| **状态码** | **错误码**         | **说明**                    |
| ------- | --------------- | ------------------------- |
| 400     | `11800016`      | invalid webhook request   |
| 401     | `InvalidApiKey` | Invalid API-key provided. |
