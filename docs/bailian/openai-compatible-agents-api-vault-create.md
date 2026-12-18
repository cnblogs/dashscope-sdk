> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Vault

> 创建一个 Vault，作为 Credential 的容器。创建空对象可生成匿名 Vault。

<meta property="og:title" content="创建 Vault" />

## 接口 <span id="h-oa-vc-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-vc-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          显示名称。去除首尾空白后 1–256 字节。省略时响应返回 `null`，显式传入 `null` 返回 `400`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          元数据，字符串键值对，最多 16 项；key 1–64 字符，value 最多 512 字符。省略或传 `null` 时响应为 `{}`

          创建空对象 `{}` 会生成匿名 Vault，响应中的 `name` 为 `null`，不会自动生成名称。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-vault-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/vaults" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "production-secrets",
            "metadata": {"team": "support"}
          }'
        ```

        ```python Python
        import os
        import requests

        resp = requests.post(
            f"{os.environ['BASE_URL']}/vaults",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
            json={"name": "production-secrets", "metadata": {"team": "support"}},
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
        ## 响应字段 <span id="h-oa-vc-resp" />

        `201`，返回 Vault：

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
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-vault-create-resp" />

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

## 错误码 <span id="h-oa-vc-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `unknown_parameter`     | 移除未知字段                                               |
| `400`    | `invalid_request_error` / `invalid_type`          | 按字段说明修正类型                                            |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按字段说明修正 `name` 或 `metadata`                          |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `409`    | `conflict_error` / `conflict_error`               | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
