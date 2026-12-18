> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Credential

> 在指定 Vault 中创建 Credential，仅支持 environment_variable 类型。

<meta property="og:title" content="创建 Credential" />

## 接口 <span id="h-oa-cc-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/credentials</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-cc-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          父 Vault ID，按不透明 ID 使用

          ## 请求体 <span id="h-oa-cc-req" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          显示名称，不是环境变量名。去除首尾空白后 1–256 字节
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          元数据，字符串键值对，最多 16 项；key 1–64 字符，value 最多 512 字符。传 `null` 返回 `400`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          认证信息。缺失或为 `null` 返回 `400`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              认证类型，固定为 `environment_variable`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              注入到环境的环境变量名。必须以字母开头，只能包含字母、数字和下划线，不能以保留前缀开头
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_value</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              密钥值，1–1048576 字符，不能包含换行或 NUL。只写不回传
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networking</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

              目标域名配置。缺失或为 `null` 返回 `400`

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  网络访问类型，`limited` 或 `unrestricted`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_hosts</code><span className="rkb-api-type">array</span><span className="rkb-api-required">条件必填</span></div>

                  允许使用该凭据的目标域名或 IPv4，1–16 个。除特殊值 `*` 外，每项为精确域名或 IPv4，不支持协议、端口、路径和 IPv6，也不支持 `*.example.com` 等通配符；数组中包含 `*` 时对全部目标主机生效。除特殊值 `*` 外，域名至少包含两个标签，每个标签最多 63 字符，总长度不超过 253 字符；转小写后不能重复
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-credential-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/vaults/vlt_xxx/credentials" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "crm-token",
            "metadata": {"team": "support"},
            "auth": {
              "type": "environment_variable",
              "secret_name": "CRM_TOKEN",
              "secret_value": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
              "networking": {
                "type": "limited",
                "allowed_hosts": ["api.example.com"]
              }
            }
          }'
        ```

        ```python Python
        import os
        import requests

        resp = requests.post(
            f"{os.environ['BASE_URL']}/vaults/vlt_xxx/credentials",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
            json={
                "name": "crm-token",
                "metadata": {"team": "support"},
                "auth": {
                    "type": "environment_variable",
                    "secret_name": "CRM_TOKEN",
                    "secret_value": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                    "networking": {
                        "type": "limited",
                        "allowed_hosts": ["api.example.com"],
                    },
                },
            },
        )
        print(resp.status_code, resp.json())
        ```
      </CodeGroup>

      `auth.injection_location` 不是公开输入，传入会返回 `400`。

      <Note>
        `unrestricted` 凭据不单独指定目标域名列表；挂载到 Agents API 环境时，环境必须配置 `network.access="restricted"`，并提供非空、合法的 `allowed_domains`。`limited` 且 `allowed_hosts` 包含 `*` 时，凭据对发往全部目标主机的出网请求生效；出于安全考虑，建议在[创建 Environment](/zh/model-studio/openai-compatible-agents-api-environment-create)时，将 `network.access` 设为 `restricted`，并配置非空的 `allowed_domains`。
      </Note>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-cc-resp" />

        `201`，返回 Credential： 响应不返回 `secret_value`、密钥标识或 `injection_location`。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Credential ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Credential 对象类型，固定为 `vault.credential`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span></div>

          所属 Vault ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          显示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近更新时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          元数据，字符串键值对；未设置时为 `{}`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span></div>

          认证配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              认证类型，固定为 `environment_variable`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_name</code><span className="rkb-api-type">string</span></div>

              环境变量名
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networking</code><span className="rkb-api-type">object</span></div>

              目标域名配置。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  网络访问类型，`limited` 或 `unrestricted`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_hosts</code><span className="rkb-api-type">array</span></div>

                  允许的目标域名或 IPv4，仅 `limited` 时返回
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-credential-create-resp" />

      ```json
      {
        "id": "vcrd_xxx",
        "object": "vault.credential",
        "vault_id": "vlt_xxx",
        "name": "crm-token",
        "created_at": 1793941200,
        "updated_at": 1793941200,
        "metadata": {"team": "support"},
        "auth": {
          "type": "environment_variable",
          "secret_name": "CRM_TOKEN",
          "networking": {
            "type": "limited",
            "allowed_hosts": ["api.example.com"]
          }
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-cc-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `unknown_parameter`     | 请求包含未知字段，例如 `auth.injection_location`                |
| `400`    | `invalid_request_error` / `invalid_type`          | 按字段说明修正类型                                            |
| `400`    | `invalid_request_error` / `invalid_request_error` | `name`、`metadata`、`auth` 或主机配置不符合要求                  |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`             | 父 Vault 不存在、已删除或不属于当前工作空间                            |
| `409`    | `conflict_error` / `conflict_error`               | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
