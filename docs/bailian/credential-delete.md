> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Credential

> 逻辑删除指定 Credential，删除后不可恢复。

<meta property="og:title" content="删除 Credential" />

## 前提 <span id="h-delete-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-delete-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/vaults/{vault_id}/credentials/{credential_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-delete-path" />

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
      ## 请求示例 <span id="h-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/vaults/vlt_xxx/credentials/vcrd_xxx" \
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
        ## 响应字段 <span id="h-delete-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          已删除的 Credential ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 vault\_credential\_deleted
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string | null</span></div>

          请求唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-delete-resp" />

      ```json
      {
        "id": "vcrd_xxx",
        "type": "vault_credential_deleted",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-delete-err" />

| **状态码** | **错误码**            | **说明**                                 |
| ------- | ------------------ | -------------------------------------- |
| 400     | `InvalidParameter` | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`    | Invalid API-key provided.              |
