> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Credential

> 获取指定 Credential 的详情。响应为 Credential 对象，auth 中的敏感值已脱敏。

<meta property="og:title" content="获取 Credential" />

## 前提 <span id="h-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/vaults/{vault_id}/credentials/{credential_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-get-path" />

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
      ## 请求示例 <span id="h-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials/vcrd_xxx" \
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

          Credential ID，格式 vcrd\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 vault\_credential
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

          认证信息，敏感值已脱敏（如 secret\_value 不返回）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.type</code><span className="rkb-api-type">string</span></div>

          认证类型：`environment_variable` 或 `env_oauth`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.secret\_name</code><span className="rkb-api-type">string</span></div>

          环境变量名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.networking</code><span className="rkb-api-type">object</span></div>

          网络策略
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.networking.allowed\_hosts</code><span className="rkb-api-type">array</span></div>

          允许替换真实密钥的域名列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.injection\_location</code><span className="rkb-api-type">object</span></div>

          替换位置。替换位置为请求头；请求体与查询参数中的占位符不会被替换
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.injection\_location.header</code><span className="rkb-api-type">boolean</span></div>

          是否启用请求头替换
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Credential 状态：`active`、`waiting_auth`、`authorizing`、`auth_cancelled`、`auth_failed`、`auth_expired`、`REAUTH_REQUIRED`、`archived`、`deleted`。客户根据 `status` 判断是否需要处理授权；`active` 表示可用，`REAUTH_REQUIRED` 表示需要重新授权。历史 Credential 可能没有 `status`；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.provider</code><span className="rkb-api-type">string</span></div>

          OAuth 服务方：`standard` 或 `dingtalk`。`auth.type=env_oauth` 时返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.expires\_at</code><span className="rkb-api-type">string | null</span></div>

          Access Token 到期时间。`auth.type=env_oauth` 时返回，未知时为空或缺失。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.refresh</code><span className="rkb-api-type">object</span></div>

          OAuth 刷新配置。有刷新配置时返回，不返回 `refresh_token` 和 `client_secret`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.refresh.client\_id</code><span className="rkb-api-type">string</span></div>

          OAuth 客户端 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.refresh.token\_endpoint</code><span className="rkb-api-type">string</span></div>

          Token endpoint。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.refresh.token\_endpoint\_auth.type</code><span className="rkb-api-type">string</span></div>

          客户端认证方式：`none`、`client_secret_basic` 或 `client_secret_post`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.refresh.expires\_at</code><span className="rkb-api-type">string | null</span></div>

          Refresh Token 到期时间，未知时为空或缺失。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>flow\_id</code><span className="rkb-api-type">string</span></div>

          凭据关联的授权流程标识，可能来自已有授权记录，不保证代表本次新生成的流程；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>authorization\_expires\_at</code><span className="rkb-api-type">string</span></div>

          浏览器授权窗口截止时间，不是 Access Token 到期时间。获取接口不返回 `authorization_url`；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string | null</span></div>

          归档时间，未归档时为 null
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
      ## 响应示例 <span id="h-get-resp" />

      环境变量密钥：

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
            "header": true,
            "body": false
          }
        },
        "metadata": {},
        "status": "active",
        "archived_at": null,
        "created_at": "2026-07-10T08:00:00Z",
        "updated_at": "2026-07-10T08:00:00Z",
        "request_id": "req_xxx"
      }
      ```

      OAuth 密钥：

      ```json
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
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-get-err" />

| **状态码** | **场景**         |
| ------- | -------------- |
| 401     | API Key 无效     |
| 404     | Credential 不存在 |

错误响应中的具体 `code` 和 `message` 以实际网关返回为准，上表只列出 HTTP 状态和场景。
