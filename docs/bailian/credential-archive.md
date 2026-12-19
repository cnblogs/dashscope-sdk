> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 归档 Credential

> 归档指定 Credential，归档后 Credential 不再注入会话，但仍可查询。响应中 archived_at 字段已设置归档时间。

<meta property="og:title" content="归档 Credential" />

## 前提 <span id="h-archive-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-archive-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/credentials/{credential_id}/archive</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-archive-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，格式 vlt\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>credential\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Credential ID，格式 vcrd\_xxx
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-archive-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials/vcrd_xxx/archive" \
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
        ## 响应字段 <span id="h-archive-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Credential ID，格式 vcrd\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 vault\_credential
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          归档后为 `archived`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span></div>

          所属 Vault ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span></div>

          Credential 可读名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span></div>

          认证信息，敏感值已脱敏
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string</span></div>

          归档时间，ISO 8601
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
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string | null</span></div>

          请求唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-archive-resp" />

      ```json
      {
        "id": "vcrd_xxx",
        "type": "vault_credential",
        "vault_id": "vlt_xxx",
        "display_name": "第三方 API 密钥",
        "auth": {
          "type": "environment_variable",
          "secret_name": "API_KEY",
          "networking": {
            "allowed_hosts": [
              "api.example.com",
              "*.example.com"
            ]
          },
          "injection_location": {
            "header": true
          }
        },
        "metadata": {},
        "status": "archived",
        "archived_at": "2026-07-15T06:00:00Z",
        "created_at": "2026-07-10T08:00:00Z",
        "updated_at": "2026-07-15T06:00:00Z",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-archive-err" />

| **状态码** | **错误码**            | **说明**                                 |
| ------- | ------------------ | -------------------------------------- |
| 400     | `InvalidParameter` | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`    | Invalid API-key provided.              |
