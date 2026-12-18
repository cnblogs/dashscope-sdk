> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Vault

> 分页列出工作空间下的 Vault，默认不包含已归档项。

<meta property="og:title" content="列出 Vault" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/vaults</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>include\_archived</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否包含已归档 Vault，默认 false
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页返回数量，默认 20，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标，取自上一页响应的 next\_page 值
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/vaults?include_archived=true&limit=20" \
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
        ## 响应字段 <span id="h-list-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          Vault 对象数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          Vault ID，格式 `vlt_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          固定为 `vault`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].display\_name</code><span className="rkb-api-type">string</span></div>

          Vault 可读名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].archived\_at</code><span className="rkb-api-type">string | null</span></div>

          归档时间，未归档时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string | null</span></div>

          下一页游标；无更多数据时为 null
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-list-resp" />

      响应包含 `data`（密钥库对象数组）与 `next_page`（下一页游标，无更多数据时为 `null`）。

      ```json
      {
        "data": [
          {
            "id": "vlt_xxx",
            "type": "vault",
            "display_name": "生产环境密钥箱",
            "metadata": {
              "environment": "production"
            },
            "archived_at": null,
            "created_at": "2026-06-20T10:00:00Z",
            "updated_at": "2026-06-20T10:00:00Z"
          }
        ],
        "next_page": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-err" />

| **状态码** | **错误码**            | **说明**                                 |
| ------- | ------------------ | -------------------------------------- |
| 400     | `InvalidParameter` | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`    | Invalid API-key provided.              |
