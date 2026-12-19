> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Credential

> 在指定 Vault 中创建一个 Credential。auth 支持 environment_variable 和 env_oauth 两种类型。secret_value、access_token 等敏感值仅写入时传入，响应中不返回。

<meta property="og:title" content="创建 Credential" />

## 前提 <span id="h-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/credentials</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-create-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，格式 `vlt_xxx`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-create-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          认证信息，支持 environment\_variable（静态环境变量密钥）和 env\_oauth（OAuth Access Token 托管）两种类型，均以环境变量形式注入会话。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              认证类型，取值 `environment_variable` 或 `env_oauth`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              环境变量名称，需满足 `^[a-zA-Z][a-zA-Z0-9_]*$`：以字母开头，仅支持字母、数字和下划线。创建后不可修改
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_value</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

              环境变量值，`type=environment_variable` 时必填；`env_oauth` 不传。仅写入时传入，响应中不返回
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networking</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

              网络策略，限制只有发往指定域名的请求才会被替换为真实密钥

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_hosts</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

                  允许替换真实密钥的域名列表，支持 `*.example.com` 通配子域，最多 10 个。填 `*` 对全部域名生效
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>injection\_location</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

              替换位置，标识密钥写入请求的位置。替换位置为请求头；请求体与查询参数中的占位符不会被替换

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                  是否启用请求头替换，固定传 true
                </div>
              </div>
            </div>

            ### OAuth 字段 <span id="h-create-oauth-fields" />

            `auth.type=env_oauth` 时使用以下字段。

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>mode</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              OAuth 初始化方式。`INIT_BY_ACCESS_TOKEN`（默认）托管已有 Access Token；`INIT_BY_CLIENT_ID_SECRET_ID` 通过浏览器授权获取 Token。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              `provider` 表示 OAuth 协议适配类型。钉钉 DWS 显式填写 `dingtalk`，通用 OAuth 填写 `standard`。省略时，服务端根据已配置的 Token endpoint 推断；未匹配到时使用 `standard`。显式指定的 `provider` 必须与 endpoint 所属协议匹配；`provider=standard` 搭配钉钉 Token endpoint 可能在授权或刷新时被拒绝。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>access\_token</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

              Access Token。`mode=INIT_BY_ACCESS_TOKEN` 时必填；首次浏览器授权不传。仅写入，不返回。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>expires\_at</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

              Access Token 到期时间，RFC 3339 格式。`mode=INIT_BY_ACCESS_TOKEN` 时必填；首次浏览器授权不传。格式不符会返回校验错误。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>refresh</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

              Token endpoint、客户端认证和刷新材料。首次浏览器授权必填；托管已有 Token 时按需配置自动刷新。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>client\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  OAuth 客户端 ID。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>token\_endpoint</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  HTTPS Token endpoint。服务端 provider 配置可补齐；没有可用配置时需传入。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>token\_endpoint\_auth</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

                  客户端认证配置。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                      客户端认证方式：`none`、`client_secret_basic` 或 `client_secret_post`。`provider=dingtalk` 且 `mode=INIT_BY_CLIENT_ID_SECRET_ID` 时必须为 `client_secret_post`。
                    </div>

                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>client\_secret</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                      客户端密钥。使用 basic 或 post 时必填；仅写入，不返回。
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>refresh\_token</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  Refresh Token。首次浏览器授权不传；需要自动刷新时传入。仅写入，不返回。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>expires\_at</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  Refresh Token 到期时间，RFC 3339 格式。提交 `refresh` 对象时必填；首次浏览器授权不传。格式不符会返回校验错误。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>scope</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                  后续刷新请求使用的权限范围，多个权限用空格分隔。`provider=dingtalk` 且 `mode=INIT_BY_CLIENT_ID_SECRET_ID` 时不支持传入。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>resource</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                  目标资源。使用时与 `authorization.resource` 保持一致。`provider=dingtalk` 且 `mode=INIT_BY_CLIENT_ID_SECRET_ID` 时不支持传入。
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>authorization</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

              首次浏览器授权配置，`mode=INIT_BY_CLIENT_ID_SECRET_ID` 时使用。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>authorization\_endpoint</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  HTTPS 浏览器授权页面地址，不允许附带已有 query 参数。服务端 provider 配置可补齐；没有可用配置时需传入。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>redirect\_uri</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                  平台回调 URL。可省略由服务端配置补齐；显式传入时必须与平台配置一致。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>scope</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

                  初次授权申请的权限，多个权限用空格分隔。`standard` 需要提供有效值；`dingtalk` 省略时默认为 `openid corpid`，空字符串不等同于省略。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>resource</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                  可选授权目标资源。`provider=dingtalk` 且 `mode=INIT_BY_CLIENT_ID_SECRET_ID` 时不支持传入。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>pkce\_enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

                  是否启用 PKCE。`standard` 省略时默认 true；`dingtalk` 固定关闭，传 `true` 会被拒绝。
                </div>
              </div>
            </div>

            `access_token`、`refresh_token`、`client_secret` 仅写入时传入，响应中不返回。省略整个 `refresh` 表示不启用自动刷新；首次浏览器授权必须提供 `refresh` 和 `authorization`。`auth.expires_at` 在 `mode=INIT_BY_ACCESS_TOKEN` 时必填；`auth.refresh.expires_at` 提交 `refresh` 对象时必填。填写时必须为 RFC 3339。

            <Note>
              `provider=dingtalk` 且 `mode=INIT_BY_CLIENT_ID_SECRET_ID` 时，`refresh.token_endpoint_auth.type` 必须为 `client_secret_post`；`authorization.pkce_enabled` 省略或传 `false`，传 `true` 会被拒绝；`authorization.scope` 省略时默认为 `openid corpid`，空字符串不等同于省略；不支持传入 `refresh.scope`、`refresh.resource`、`authorization.resource`。通用 OAuth 首次授权仍需提供 `authorization.scope`。
            </Note>

            <Note>
              同一 Vault 内 `secret_name` 不能重复，否则返回 409 冲突“该Vault下已存在相同变量名称的凭证”。
            </Note>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          Credential 可读名称，最大 255 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值对元数据
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-create-eg" />

      ### 环境变量

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "第三方 API 密钥",
            "auth": {
              "type": "environment_variable",
              "secret_name": "API_KEY",
              "secret_value": "sk-xxxx",
              "networking": {
                "allowed_hosts": [
                  "api.example.com",
                  "*.example.com"
                ]
              },
              "injection_location": {
                "header": true
              }
            }
          }'
        ```
      </CodeGroup>

      ### OAuth：托管已有 Token

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "OAuth Token",
            "auth": {
              "type": "env_oauth",
              "mode": "INIT_BY_ACCESS_TOKEN",
              "provider": "standard",
              "secret_name": "SERVICE_ACCESS_TOKEN",
              "access_token": "ya29.example-access-token",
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
                "refresh_token": "example-refresh-token",
                "expires_at": "2027-01-31T00:00:00+08:00",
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

      ### OAuth：首次浏览器授权

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "OAuth 首次授权",
            "auth": {
              "type": "env_oauth",
              "mode": "INIT_BY_CLIENT_ID_SECRET_ID",
              "provider": "standard",
              "secret_name": "SERVICE_ACCESS_TOKEN",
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
                "token_endpoint": "https://auth.example.com/oauth/token",
                "token_endpoint_auth": {
                  "type": "client_secret_post",
                  "client_secret": "example-client-secret"
                }
              },
              "authorization": {
                "authorization_endpoint": "https://auth.example.com/oauth/authorize",
                "scope": "openid profile",
                "pkce_enabled": true
              }
            }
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

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              认证类型：`environment_variable` 或 `env_oauth`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_name</code><span className="rkb-api-type">string</span></div>

              环境变量名称
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networking</code><span className="rkb-api-type">object</span></div>

              网络策略

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_hosts</code><span className="rkb-api-type">array</span></div>

                  允许替换真实密钥的域名列表
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>injection\_location</code><span className="rkb-api-type">object</span></div>

              替换位置。替换位置为请求头；请求体与查询参数中的占位符不会被替换

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>header</code><span className="rkb-api-type">boolean</span></div>

                  是否启用请求头替换
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>provider</code><span className="rkb-api-type">string</span></div>

              OAuth 服务方：`standard` 或 `dingtalk`。`auth.type=env_oauth` 时返回。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>expires\_at</code><span className="rkb-api-type">string</span></div>

              Access Token 到期时间。`auth.type=env_oauth` 时返回；无值时不返回。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>refresh</code><span className="rkb-api-type">object</span></div>

              OAuth 刷新配置。有刷新配置时返回，不返回 `refresh_token` 和 `client_secret`。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>client\_id</code><span className="rkb-api-type">string</span></div>

                  OAuth 客户端 ID。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>token\_endpoint</code><span className="rkb-api-type">string</span></div>

                  Token endpoint。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>token\_endpoint\_auth</code><span className="rkb-api-type">object</span></div>

                  客户端认证配置。

                  <div className="rkb-api-children">
                    <div className="rkb-api-field">
                      <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                      客户端认证方式：`none`、`client_secret_basic` 或 `client_secret_post`。
                    </div>
                  </div>
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>expires\_at</code><span className="rkb-api-type">string</span></div>

                  Refresh Token 到期时间；无值时不返回。
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Credential 状态：`active`、`waiting_auth`、`authorizing`、`auth_cancelled`、`auth_failed`、`auth_expired`、`REAUTH_REQUIRED`、`archived`、`deleted`。历史 Credential 可能没有 `status`；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>flow\_id</code><span className="rkb-api-type">string</span></div>

          浏览器授权流程 ID；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>authorization\_url</code><span className="rkb-api-type">string</span></div>

          浏览器授权链接。仅在创建响应或钉钉 DWS 更新响应返回，获取接口不返回；无值时不返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>authorization\_expires\_at</code><span className="rkb-api-type">string</span></div>

          浏览器授权窗口截止时间，不是 Access Token 到期时间；无值时不返回。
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
      ## 响应示例 <span id="h-create-resp" />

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

      OAuth 首次浏览器授权：

      ```json
      {
        "id": "vcrd_xxx",
        "type": "vault_credential",
        "vault_id": "vlt_xxx",
        "display_name": "OAuth 首次授权",
        "auth": {
          "type": "env_oauth",
          "secret_name": "SERVICE_ACCESS_TOKEN",
          "provider": "standard",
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
            "token_endpoint": "https://auth.example.com/oauth/token",
            "token_endpoint_auth": {
              "type": "client_secret_post"
            }
          }
        },
        "metadata": {},
        "status": "waiting_auth",
        "flow_id": "voaf_xxx",
        "authorization_url": "https://auth.example.com/oauth/authorize?response_type=code&client_id=example-client-id&redirect_uri=...&state=...",
        "authorization_expires_at": "2026-12-01T02:10:00.000Z",
        "archived_at": null,
        "created_at": "2026-12-01T02:00:00.000Z",
        "updated_at": "2026-12-01T02:00:00.000Z",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-create-err" />

| **状态码** | **场景**                      |
| ------- | --------------------------- |
| 400     | 参数校验失败，例如 OAuth 参数非法、模式不支持  |
| 401     | API Key 无效                  |
| 409     | `secret_name` 在该 Vault 内已存在 |

错误响应中的具体 `code` 和 `message` 以实际网关返回为准，上表只列出 HTTP 状态和场景。
