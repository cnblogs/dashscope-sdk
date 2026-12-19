> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 Webhook 详情

> 查询单个 Webhook 的详情。详情不返回 Signing Secret。

<meta property="og:title" content="查询 Webhook 详情" />

## 前提 <span id="h-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/webhook\_endpoints/{id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-get-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/webhook_endpoints/wep_01JXX7YQGPRPV1BZXA35QE7WDP" \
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
        ## 响应字段 <span id="h-get-dto" />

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

          回调 URL
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array\<string></span></div>

          订阅的命名事件类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Webhook 状态：`ACTIVE` 或 `DISABLED`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>disabled\_reason</code><span className="rkb-api-type">string | null</span></div>

          禁用原因；未禁用时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>consecutive\_fail</code><span className="rkb-api-type">integer</span></div>

          当前连续失败次数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_success\_at</code><span className="rkb-api-type">string | null</span></div>

          最近成功投递时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_failure\_at</code><span className="rkb-api-type">string | null</span></div>

          最近失败投递时间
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

          请求唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-get-resp" />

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
        "consecutive_fail": 2,
        "last_success_at": "2026-08-06T10:05:00Z",
        "last_failure_at": "2026-08-06T10:10:00Z",
        "created_at": "2026-08-06T10:00:00Z",
        "updated_at": "2026-08-06T10:00:00Z",
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-get-err" />

| **状态码** | **错误码**    | **说明**            |
| ------- | ---------- | ----------------- |
| 404     | `11800001` | webhook not found |
