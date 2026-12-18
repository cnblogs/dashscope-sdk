> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Credential

> 分页列出指定 Vault 下的全部 Credential。

<meta property="og:title" content="列出 Credential" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/vaults/{vault_id}/credentials</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-list-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，格式 vlt\_xxx
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>include\_archived</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否包含已归档的 Credential，默认 false
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页返回数量，默认 20，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标，从上一次响应的 next\_page 获取
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials?include_archived=true&limit=20" \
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
        ## 响应字段 <span id="h-list-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          Credential 对象数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          Credential ID，格式 vcrd\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          固定为 vault\_credential
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].vault\_id</code><span className="rkb-api-type">string</span></div>

          所属 Vault ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].display\_name</code><span className="rkb-api-type">string</span></div>

          Credential 可读名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].auth</code><span className="rkb-api-type">object</span></div>

          认证信息，敏感值已脱敏。字段与获取 Credential 的响应一致；OAuth 类型包含 `provider`、`expires_at`、`refresh` 等字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].status</code><span className="rkb-api-type">string</span></div>

          Credential 状态：`active`、`waiting_auth`、`authorizing`、`auth_cancelled`、`auth_failed`、`auth_expired`、`REAUTH_REQUIRED`、`archived`、`deleted`。客户根据 `status` 判断是否需要处理授权；`active` 表示可用，`REAUTH_REQUIRED` 表示需要重新授权。历史 Credential 可能没有 `status`；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].flow\_id</code><span className="rkb-api-type">string</span></div>

          凭据关联的授权流程标识；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].authorization\_expires\_at</code><span className="rkb-api-type">string</span></div>

          授权窗口截止时间，不是 Access Token 或 Refresh Token 到期时间；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].archived\_at</code><span className="rkb-api-type">string | null</span></div>

          归档时间，未归档时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].request\_id</code><span className="rkb-api-type">string | null</span></div>

          请求唯一标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string | null</span></div>

          下一页游标，无更多数据时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string | null</span></div>

          请求唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-list-resp" />

      响应包含 `data`（密钥对象数组）与 `next_page`（下一页游标，无更多数据时为 `null`）。

      ```json
      {
        "data": [
          {
            "id": "vcrd_xxx",
            "type": "vault_credential",
            "vault_id": "vlt_xxx",
            "display_name": "OAuth Token",
            "auth": {
              "type": "env_oauth",
              "secret_name": "SERVICE_ACCESS_TOKEN",
              "provider": "standard",
              "expires_at": "2026-12-31T12:00:00+08:00",
              "networking": {
                "allowed_hosts": [
                  "api.example.com"
                ]
              },
              "injection_location": {
                "header": true
              },
              "refresh": {
                "client_id": "example-client-id",
                "expires_at": "2027-01-31T00:00:00+08:00",
                "token_endpoint": "https://auth.example.com/oauth/token",
                "token_endpoint_auth": {
                  "type": "client_secret_post"
                }
              }
            },
            "metadata": {},
            "status": "active",
            "archived_at": null,
            "created_at": "2026-12-01T02:00:00.000Z",
            "updated_at": "2026-12-01T02:00:00.000Z",
            "request_id": null
          },
          {
            "id": "vcrd_yyy",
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
                "header": true,
                "body": false
              }
            },
            "metadata": {},
            "status": "active",
            "archived_at": null,
            "created_at": "2026-07-10T08:00:00Z",
            "updated_at": "2026-07-10T08:00:00Z",
            "request_id": null
          }
        ],
        "next_page": null,
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-err" />

| **状态码** | **场景**     |
| ------- | ---------- |
| 400     | 分页参数非法     |
| 401     | API Key 无效 |

错误响应中的具体 `code` 和 `message` 以实际网关返回为准，上表只列出 HTTP 状态和场景。
