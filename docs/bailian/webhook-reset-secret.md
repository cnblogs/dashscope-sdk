> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 重置 Signing Secret

> 重置 Webhook 的 Signing Secret。请求体为空。新的 Signing Secret 只在本次响应返回，后续投递使用重置后的 Secret 重新计算签名。

<meta property="og:title" content="重置 Signing Secret" />

## 前提 <span id="h-reset-secret-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-reset-secret-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/webhook\_endpoints/{id}/reset\_secret</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-reset-secret-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-reset-secret-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/webhook_endpoints/wep_01JXX7YQGPRPV1BZXA35QE7WDP/reset_secret" \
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
        ## 响应字段 <span id="h-reset-secret-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>signing\_secret</code><span className="rkb-api-type">string</span></div>

          新的验签密钥，格式 whsec\_ 加标准 Base64 文本。仅在本次响应返回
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
      ## 响应示例 <span id="h-reset-secret-resp" />

      ```json
      {
        "id": "wep_01JXX7YQGPRPV1BZXA35QE7WDP",
        "signing_secret": "whsec_new_xxx",
        "updated_at": "2026-08-06T10:35:00Z",
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-reset-secret-err" />

| **状态码** | **错误码**    | **说明**                                 |
| ------- | ---------- | -------------------------------------- |
| 404     | `11800005` | failed to reset webhook signing secret |
