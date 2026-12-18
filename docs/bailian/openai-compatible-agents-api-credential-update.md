> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Credential

> 轮换 Credential 的密钥或更新元数据，不支持修改名称和网络配置。

<meta property="og:title" content="更新 Credential" />

## 接口 <span id="h-oa-cu-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/credentials/{credential_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-cu-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          父 Vault ID，按不透明 ID 使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>credential\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Credential ID，按不透明 ID 使用

          ## 请求体 <span id="h-oa-cu-req" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          元数据，省略时保持原值；`null` 返回 `400`；`{}` 清空。最多 16 项；key 1–64 字符，value 最多 512 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          认证信息；省略时只更新 metadata；`null` 返回 `400`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

              认证类型，固定为 `environment_variable`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_value</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

              新密钥值，不能为空或纯空白；长度和控制字符限制同创建
            </div>
          </div>

          `metadata` 和 `auth` 至少传一项。同时省略两者或传入 `{}`，返回 `400`。更新只支持修改 `metadata` 和轮换 `secret_value`；不支持修改 `name`、`secret_name` 或 `networking`，传入这些字段会返回 `400 unknown_parameter`。

          `metadata` 整体替换，不合并。轮换保留原环境变量名和网络配置；响应不返回 `secret_value`、密钥标识或 `injection_location`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-credential-update-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/vaults/vlt_xxx/credentials/vcrd_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "metadata": {"rotation": "2026-11"},
            "auth": {
              "type": "environment_variable",
              "secret_value": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
            }
          }'
        ```

        ```python Python
        import os
        import requests

        resp = requests.post(
            f"{os.environ['BASE_URL']}/vaults/vlt_xxx/credentials/vcrd_xxx",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
            json={
                "metadata": {"rotation": "2026-11"},
                "auth": {
                    "type": "environment_variable",
                    "secret_value": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
                },
            },
        )
        print(resp.status_code, resp.json())
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-cu-resp" />

        `200`，返回更新后的 Credential：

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
      ## 响应示例 <span id="h-oa-credential-update-resp" />

      ```json
      {
        "id": "vcrd_xxx",
        "object": "vault.credential",
        "vault_id": "vlt_xxx",
        "name": "crm-token",
        "created_at": 1793941200,
        "updated_at": 1793944800,
        "metadata": {"rotation": "2026-11"},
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

## 错误码 <span id="h-oa-cu-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                           |
| -------- | ------------------------------------------------- | -------------------------------------------------------------- |
| `400`    | `invalid_request_error` / `unknown_parameter`     | 请求包含未知字段，例如 `name`、`secret_name` 或 `networking`                |
| `400`    | `invalid_request_error` / `invalid_type`          | 按字段说明修正类型                                                      |
| `400`    | `invalid_request_error` / `invalid_request_error` | 请求体为空、`auth.type` 不合法、`secret_value` 为空白，或 `metadata` 为 `null` |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY`           |
| `404`    | `not_found_error` / `not_found_error`             | Credential 不存在、已删除、父归属不符或不属于当前工作空间                             |
| `409`    | `conflict_error` / `conflict_error`               | 稍后重试；持续失败时提交工单并提供 `x-request-id`                               |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                               |
