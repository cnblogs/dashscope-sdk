> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 禁用 Webhook

> 手动禁用 Webhook。请求体为空。禁用后不再投递新的事件，已产生但尚未投递的事件会被取消。

<meta property="og:title" content="禁用 Webhook" />

## 前提 <span id="h-disable-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-disable-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints/{id}/disable</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-disable-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-disable-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/webhook_endpoints/wep_01JXX7YQGPRPV1BZXA35QE7WDP/disable" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-disable-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string | null</span></div>

          用途描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span></div>

          Webhook 回调地址
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array\<string></span></div>

          订阅的事件类型列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          禁用后为 DISABLED
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>disabled\_reason</code><span className="rkb-api-type">string | null</span></div>

          手动禁用为 MANUAL
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>consecutive\_fail</code><span className="rkb-api-type">integer</span></div>

          返回禁用完成时的当前值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_success\_at</code><span className="rkb-api-type">string | null</span></div>

          返回禁用完成时的当前值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_failure\_at</code><span className="rkb-api-type">string | null</span></div>

          返回禁用完成时的当前值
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

          本次请求的唯一标识，排查问题时附带
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-disable-resp" />

      ```json
      {
        "id": "wep_01JXX7YQGPRPV1BZXA35QE7WDP",
        "description": "生产环境会话事件",
        "url": "https://example.com/managedagent/webhooks",
        "events": [
          "session.status_idled"
        ],
        "status": "DISABLED",
        "disabled_reason": "MANUAL",
        "consecutive_fail": 2,
        "last_success_at": "2026-08-06T10:05:00Z",
        "last_failure_at": "2026-08-06T10:10:00Z",
        "created_at": "2026-08-06T10:00:00Z",
        "updated_at": "2026-08-06T10:25:00Z",
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-disable-err" />

| **状态码** | **错误码**    | **说明**            |
| ------- | ---------- | ----------------- |
| 404     | `11800001` | webhook not found |
