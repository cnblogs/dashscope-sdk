> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Vault

> 更新 Vault 的名称或元数据。更新使用 POST，元数据整体替换。

<meta property="og:title" content="更新 Vault" />

## 接口 <span id="h-oa-vu-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-vu-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，按不透明 ID 使用

          ## 请求体 <span id="h-oa-vu-req" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          Vault 名称，省略时保持原值；`null` 清除名称；提供时去除首尾空白后 1–256 字节
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          元数据，省略时保持原值；`null` 返回 `400`；`{}` 清空。最多 16 项；key 1–64 字符，value 最多 512 字符

          `metadata` 整体替换，不合并；未出现在新对象中的旧 key 会被删除。更新空对象 `{}` 不会修改可空字段。未知字段返回 `400 unknown_parameter`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-vault-update-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/vaults/vlt_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "production-secrets-v2",
            "metadata": {"team": "support", "stage": "prod"}
          }'
        ```

        ```python Python
        import os
        import requests

        resp = requests.post(
            f"{os.environ['BASE_URL']}/vaults/vlt_xxx",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
            json={
                "name": "production-secrets-v2",
                "metadata": {"team": "support", "stage": "prod"},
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
        ## 响应字段 <span id="h-oa-vu-resp" />

        `200`，返回更新后的 Vault：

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
      ## 响应示例 <span id="h-oa-vault-update-resp" />

      ```json
      {
        "id": "vlt_xxx",
        "object": "vault",
        "created_at": 1793941200,
        "name": "production-secrets-v2",
        "metadata": {"team": "support", "stage": "prod"}
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-vu-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `unknown_parameter`     | 移除 `status` 等未知字段                                    |
| `400`    | `invalid_request_error` / `invalid_type`          | 按字段说明修正类型                                            |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按字段说明修正 `name`，并避免传 `null` 的 `metadata`              |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`             | 使用当前工作空间中存在且未删除的 Vault ID                            |
| `409`    | `conflict_error` / `conflict_error`               | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
