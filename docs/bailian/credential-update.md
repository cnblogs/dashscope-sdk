> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Credential

> 更新指定 Credential 的属性。auth 中的 type 和 secret_name 不可修改。

<meta property="og:title" content="更新 Credential" />

## 前提 <span id="h-update-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-update-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/credentials/{credential_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-update-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，格式 vlt\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>credential\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Credential ID，格式 vcrd\_xxx
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-update-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          认证信息，支持 `environment_variable` 和 `env_oauth`。更新时 `type` 与 `secret_name` 不可修改；省略敏感字段表示保留原值。填写 `auth.expires_at` 或 `auth.refresh.expires_at` 时必须为 RFC 3339。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          Credential 可读名称，最大 255 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值对元数据

          <Note>
            `auth.secret_name` 需满足 `^[a-zA-Z][a-zA-Z0-9_]*$`：以字母开头，仅支持字母、数字和下划线。更新时 `auth.type` 和 `auth.secret_name` 不可修改。

            OAuth 更新规则见下方 [OAuth 更新规则](#h-update-oauth-rules)。
          </Note>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-update-eg" />

      ### 环境变量

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials/vcrd_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "生产环境 API 密钥",
            "auth": {
              "type": "environment_variable",
              "secret_name": "API_KEY",
              "secret_value": "sk-new-value",
              "networking": {
                "allowed_hosts": [
                  "api.example.com"
                ]
              },
              "injection_location": {
                "header": true
              }
            }
          }'
        ```
      </CodeGroup>

      ### OAuth：替换 Token 和刷新材料

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials/vcrd_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "OAuth Token",
            "auth": {
              "type": "env_oauth",
              "mode": "INIT_BY_ACCESS_TOKEN",
              "provider": "standard",
              "secret_name": "SERVICE_ACCESS_TOKEN",
              "access_token": "ya29.new-access-token",
              "expires_at": "2027-01-15T12:00:00+08:00",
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
                "refresh_token": "new-refresh-token",
                "expires_at": "2027-02-15T00:00:00+08:00",
                "token_endpoint": "https://auth.example.com/oauth/token",
                "token_endpoint_auth": {
                  "type": "client_secret_post",
                  "client_secret": "example-client-secret"
                }
              }
            }
          }'
        ```
      </CodeGroup>

      ### 钉钉 DWS：重新扫码授权

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials/vcrd_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "钉钉 DWS",
            "auth": {
              "type": "env_oauth",
              "mode": "INIT_BY_CLIENT_ID_SECRET_ID",
              "provider": "dingtalk",
              "authorization": {
                "authorization_endpoint": "https://login.dingtalk.com/oauth2/auth",
                "scope": "openid corpid",
                "pkce_enabled": false
              }
            }
          }'
        ```
      </CodeGroup>

      <Note>
        仅钉钉 DWS 支持更新时使用 `INIT_BY_CLIENT_ID_SECRET_ID`，用于生成可选的重新扫码授权入口。该模式忽略请求中的 `access_token`、`refresh.refresh_token` 及两者的过期时间，沿用已托管的 Token 和期限；只有完成扫码且回调成功后，才替换同一 `credential_id` 的 Token。需要直接更新 Access Token、Refresh Token 或期限时，使用 `INIT_BY_ACCESS_TOKEN`。通用 OAuth 更新不接受 `INIT_BY_CLIENT_ID_SECRET_ID` 或 `authorization`。

        更新不会仅因生成授权链接就把原状态改为 `waiting_auth`；原状态为 `REAUTH_REQUIRED` 时，也不会仅因更新恢复为 `active`，需要重新扫码成功。未扫码、取消授权或链接过期不会替换原 Token。`INIT_BY_ACCESS_TOKEN` 模式下显式提交的 Token 按更新请求保存，不需要等待扫码。`authorization_url` 是条件返回字段，需要具备可用的刷新配置、授权配置及适用状态，不保证每次钉钉 DWS 更新都返回。
      </Note>
    </div>
  </div>
</div>

## OAuth 更新规则 <span id="h-update-oauth-rules" />

更新不得改变 `auth.type` 或 `auth.secret_name`。已有刷新配置的 OAuth 凭据继续提交刷新配置时，`refresh.client_id` 和 `refresh.token_endpoint` 必须与原值一致，否则拒绝更新；`client_secret` 可按规则更新。

下表规则适用于 OAuth 的 `INIT_BY_ACCESS_TOKEN` 更新模式；钉钉 DWS 的 `INIT_BY_CLIENT_ID_SECRET_ID` 更新例外见上文。

| **请求方式**                                 | **实际行为**                                                                     |
| ---------------------------------------- | ---------------------------------------------------------------------------- |
| 省略整个 `auth`                              | 保留已有认证数据；钉钉 DWS 是否生成可选扫码链接取决于其配置和状态                                          |
| 省略 `auth.access_token`                   | 保留原 Access Token                                                             |
| 显式传空的 `auth.access_token`                | 拒绝更新，不能用空字符串表示保留                                                             |
| 省略 `auth.expires_at`                     | 保留原 Access Token 到期时间                                                        |
| 省略整个 `auth.refresh`                      | 保留原刷新配置和刷新材料                                                                 |
| 显式传入 `"refresh": null`                   | 移除刷新配置及对应刷新材料，停止自动刷新                                                         |
| 提交 `auth.refresh` 对象                     | 必须带齐 `client_id`、`token_endpoint`、`token_endpoint_auth.type`；不会对全部子字段做递归增量合并 |
| 已有刷新配置，提交对象但省略 `refresh_token`           | 保留原 Refresh Token                                                            |
| 已有刷新配置，提交对象但省略 `client_secret`           | 通常保留已托管的 Client Secret；认证方式变化时仍需满足该方式的材料校验                                   |
| 首次添加刷新配置                                 | 提供 Refresh Token，以及认证方式要求的 Client Secret                                     |
| 提交 `refresh` 对象但省略其中的 `expires_at`       | 不会自动保留原 Refresh Token 到期时间                                                   |
| 提交 `refresh` 对象但省略其中的 `scope`、`resource` | 不会自动保留原对应字段                                                                  |

**提交新的 `refresh` 对象时，需要保留的 `expires_at`、`scope`、`resource` 也应一起传入。不要将 `refresh` 理解为任意子字段都可独立 PATCH 的对象。**

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-update-dto" />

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

          认证信息，敏感值已脱敏
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Credential 状态。更新保留原状态；钉钉 DWS 重新扫码成功并保存后恢复为 `active`。状态取值与获取 Credential 一致。历史 Credential 可能没有 `status`；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.provider</code><span className="rkb-api-type">string</span></div>

          OAuth 服务方：`standard` 或 `dingtalk`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.expires\_at</code><span className="rkb-api-type">string | null</span></div>

          Access Token 到期时间，RFC 3339 格式。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth.refresh</code><span className="rkb-api-type">object</span></div>

          OAuth 刷新配置，不返回 `refresh_token` 和 `client_secret`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>flow\_id</code><span className="rkb-api-type">string</span></div>

          `flow_id` 为凭据关联的授权流程标识，可能来自已有授权记录，不保证代表本次更新新生成的流程。是否提供本次扫码入口，以响应是否包含 `authorization_url` 为准；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>authorization\_url</code><span className="rkb-api-type">string</span></div>

          重新扫码授权链接。仅钉钉 DWS 更新且满足条件时返回；获取接口不返回；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>authorization\_expires\_at</code><span className="rkb-api-type">string</span></div>

          重新扫码授权窗口截止时间；无值时不返回。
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
      ## 响应示例 <span id="h-update-resp" />

      环境变量密钥：

      ```json
      {
        "id": "vcrd_xxx",
        "type": "vault_credential",
        "vault_id": "vlt_xxx",
        "display_name": "生产环境 API 密钥",
        "auth": {
          "type": "environment_variable",
          "secret_name": "API_KEY",
          "networking": {
            "allowed_hosts": [
              "api.example.com"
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
        "updated_at": "2026-07-15T03:00:00Z",
        "request_id": "req_xxx"
      }
      ```

      钉钉 DWS 重新扫码：

      ```json
      {
        "id": "vcrd_xxx",
        "type": "vault_credential",
        "vault_id": "vlt_xxx",
        "display_name": "钉钉 DWS",
        "auth": {
          "type": "env_oauth",
          "secret_name": "DINGTALK_USER_ACCESS_TOKEN",
          "provider": "dingtalk",
          "expires_at": "2026-12-02T04:00:00Z",
          "networking": {
            "allowed_hosts": [
              "api.dingtalk.com"
            ]
          },
          "injection_location": {
            "header": true
          },
          "refresh": {
            "client_id": "ding_example",
            "token_endpoint": "https://api.dingtalk.com/v1.0/oauth2/userAccessToken",
            "token_endpoint_auth": {
              "type": "client_secret_post"
            }
          }
        },
        "metadata": {},
        "status": "active",
        "flow_id": "voaf_xxx",
        "authorization_url": "https://login.dingtalk.com/oauth2/auth?response_type=code&client_id=ding_example&redirect_uri=...&state=...",
        "authorization_expires_at": "2026-12-02T02:10:00.000Z",
        "archived_at": null,
        "created_at": "2026-12-01T02:00:00.000Z",
        "updated_at": "2026-12-02T02:00:00.000Z",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-update-err" />

| **状态码** | **场景**                     |
| ------- | -------------------------- |
| 400     | 参数校验失败，例如 OAuth 参数非法、模式不支持 |
| 401     | API Key 无效                 |
| 404     | Credential 不存在             |
| 409     | `secret_name` 不可修改，或并发操作冲突 |

错误响应中的具体 `code` 和 `message` 以实际网关返回为准，上表只列出 HTTP 状态和场景。
