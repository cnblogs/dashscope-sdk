> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Webhook

> 更新 Webhook 的描述、回调地址或订阅事件。字段缺省表示保持不变。

<meta property="og:title" content="更新 Webhook" />

## 前提 <span id="h-update-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-update-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">PUT</span><code>/webhook\_endpoints/{id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-update-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-update-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string | null</span><span className="rkb-api-optional">可选</span></div>

          最长 256 个字符；null 或空字符串表示清空，字段缺省表示保持不变
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          新回调地址；传入时重新校验，私网、回环、链路本地和保留地址会被拒绝
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

          使用具名事件类型替换整个订阅列表；字段缺省表示保持不变
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-update-eg" />

      <CodeGroup>
        ```bash curl
        curl -X PUT "$AGENTSTUDIO_URL/webhook_endpoints/wep_01JXX7YQGPRPV1BZXA35QE7WDP" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "description": "生产环境 Agent 与 Session 事件",
            "url": "https://example.com/managedagent/webhooks-v2",
            "events": [
              "agent.updated",
              "session.status_idled"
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
        ## 响应字段 <span id="h-update-dto" />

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

          资源状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>disabled\_reason</code><span className="rkb-api-type">string | null</span></div>

          禁用原因
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>consecutive\_fail</code><span className="rkb-api-type">integer</span></div>

          返回更新完成时的当前值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_success\_at</code><span className="rkb-api-type">string | null</span></div>

          返回更新完成时的当前值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_failure\_at</code><span className="rkb-api-type">string | null</span></div>

          返回更新完成时的当前值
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
      ## 响应示例 <span id="h-update-resp" />

      ```json
      {
        "id": "wep_01JXX7YQGPRPV1BZXA35QE7WDP",
        "description": "生产环境 Agent 与 Session 事件",
        "url": "https://example.com/managedagent/webhooks-v2",
        "events": [
          "agent.updated",
          "session.status_idled"
        ],
        "status": "ACTIVE",
        "disabled_reason": null,
        "consecutive_fail": 2,
        "last_success_at": "2026-08-06T10:05:00Z",
        "last_failure_at": "2026-08-06T10:10:00Z",
        "created_at": "2026-08-06T10:00:00Z",
        "updated_at": "2026-08-06T10:15:00Z",
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-update-err" />

| **状态码** | **错误码**    | **说明**                  |
| ------- | ---------- | ----------------------- |
| 400     | `11800016` | invalid webhook request |
| 404     | `11800001` | webhook not found       |
