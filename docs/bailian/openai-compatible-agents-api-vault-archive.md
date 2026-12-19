> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 归档 Vault

> 归档 Vault 并级联归档其下 Credential。该接口是百炼扩展。

<meta property="og:title" content="归档 Vault" />

## 接口 <span id="h-oa-va-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}/archive</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-va-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，按不透明 ID 使用

          本接口没有请求体。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-vault-archive-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/vaults/vlt_xxx/archive" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        import os
        import requests

        resp = requests.post(
            f"{os.environ['BASE_URL']}/vaults/vlt_xxx/archive",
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
        ## 响应字段 <span id="h-oa-va-resp" />

        `200`，返回归档后的 Vault：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Vault ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Vault 对象类型，固定为 `vault`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          显示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          元数据，字符串键值对；未设置时为 `{}`

          响应仍是 Vault 结构，不返回 `archived_at` 或 `status`。归档 Vault 会级联归档其下 Credential。归档后资源仍可获取，默认列表同时包含 `active` 和 `archived`。没有恢复接口。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-vault-archive-resp" />

      ```json
      {
        "id": "vlt_xxx",
        "object": "vault",
        "created_at": 1793941200,
        "name": "production-secrets",
        "metadata": {"team": "support"}
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-va-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在且未删除的 Vault ID                            |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
