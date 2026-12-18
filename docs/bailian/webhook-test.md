> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 测试 Webhook

> 向当前 Webhook 发送一次 webhook.test POST 请求，回调地址返回 2xx 后才返回成功。请求体为空。测试不重试，不保存投递记录，不影响连续失败计数。3xx 或安全校验失败仍会按安全规则禁用当前 Webhook。

<meta property="og:title" content="测试 Webhook" />

## 前提 <span id="h-test-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-test-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints/{id}/test</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-test-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-test-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/webhook_endpoints/wep_01JXX7YQGPRPV1BZXA35QE7WDP/test" \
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
        ## 响应字段 <span id="h-test-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 event
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          事件 ID，格式 whe\_\<ULID>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          事件创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">object</span></div>

          事件载荷
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.id</code><span className="rkb-api-type">string</span></div>

          Webhook ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.type</code><span className="rkb-api-type">string</span></div>

          固定为 webhook.test
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.workspace\_id</code><span className="rkb-api-type">string</span></div>

          工作空间 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识，排查问题时附带
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-test-resp" />

      ```json
      {
        "type": "event",
        "id": "whe_01JXX8JY9BBM4BK4C2P7K3M3ZR",
        "created_at": "2026-08-06T10:30:21.123Z",
        "data": {
          "id": "wep_01JXX7YQGPRPV1BZXA35QE7WDP",
          "type": "webhook.test",
          "workspace_id": "ws_xxx"
        },
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-test-err" />

| **状态码** | **错误码**    | **说明**                                                             |
| ------- | ---------- | ------------------------------------------------------------------ |
| 404     | `11800001` | webhook not found                                                  |
| 409     | —          | Webhook 未启用                                                        |
| 502     | `11800015` | Webhook endpoint returned HTTP 408, response body: request timeout |
