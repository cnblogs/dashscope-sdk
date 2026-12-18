> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 归档 Credential

> 归档指定 Credential。该接口是百炼扩展，没有恢复接口。

<meta property="og:title" content="归档 Credential" />

## 接口 <span id="h-oa-ca-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/credentials/{credential_id}/archive</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-ca-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          父 Vault ID，按不透明 ID 使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>credential\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Credential ID，按不透明 ID 使用

          本接口没有请求体。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-credential-archive-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/vaults/vlt_xxx/credentials/vcrd_xxx/archive" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        import os
        import requests

        resp = requests.post(
            f"{os.environ['BASE_URL']}/vaults/vlt_xxx/credentials/vcrd_xxx/archive",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
        )
        print(resp.json())
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-ca-resp" />

        `200`，返回归档后的 Credential：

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

          <Accordion title="auth">
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                认证类型，固定为 `environment_variable`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>secret\_name</code><span className="rkb-api-type">string</span></div>

                环境变量名

                <Accordion title="networking">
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
                </Accordion>
              </div>
            </div>
          </Accordion>

          响应不返回 `archived_at`、`status`、`secret_value`、密钥标识或 `injection_location`。归档后 Credential 仍可获取，默认列表同时包含 `active` 和 `archived`。没有恢复接口。归档 Vault 会级联归档其下 Credential。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-credential-archive-resp" />

      ```json
      {
        "id": "vcrd_xxx",
        "object": "vault.credential",
        "vault_id": "vlt_xxx",
        "name": "crm-token",
        "created_at": 1793941200,
        "updated_at": 1793944800,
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

## 错误码 <span id="h-oa-ca-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | Credential 不存在、已删除、父归属不符或不属于当前工作空间                   |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
