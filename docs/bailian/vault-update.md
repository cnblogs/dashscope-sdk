> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Vault

> 使用补丁语义更新 Vault 的名称或元数据。display_name 和 metadata 至少提供一个。

<meta property="og:title" content="更新 Vault" />

## 前提 <span id="h-update-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-update-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/vaults/{vault_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-update-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Vault ID，格式 vlt\_xxx
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-update-req" />

        display\_name 和 metadata 至少提供一个。

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          新的可读名称，1-255 字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          补丁语义：键设为字符串则追加或覆盖，设为 null 则删除该键
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-update-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/vaults/vlt_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "display_name": "生产环境密钥箱（已更名）",
            "metadata": {
              "environment": "production",
              "deprecated_key": null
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
        ## 响应字段 <span id="h-update-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Vault ID，格式 vlt\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 vault
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span></div>

          Vault 可读名称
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
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-update-resp" />

      ```json
      {
        "id": "vlt_xxx",
        "type": "vault",
        "display_name": "生产环境密钥箱（已更名）",
        "metadata": {
          "environment": "production"
        },
        "archived_at": null,
        "created_at": "2026-06-20T10:00:00Z",
        "updated_at": "2026-07-01T14:30:00Z"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-update-err" />

| **状态码** | **错误码**            | **说明**                                 |
| ------- | ------------------ | -------------------------------------- |
| 400     | `InvalidParameter` | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`    | Invalid API-key provided.              |
