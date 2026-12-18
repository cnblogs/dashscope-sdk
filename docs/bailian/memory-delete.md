> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Memory

> 删除当前记忆文件，并产生 deleted 版本；历史版本仍可通过版本接口查询。

<meta property="og:title" content="删除 Memory" />

## 前提 <span id="h-delete-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-delete-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/memory\_stores/\{memory\_store\_id}/memories/\{memory\_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-delete-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆库 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆 ID
        </div>
      </div>

      ## 响应字段 <span id="h-delete-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          资源类型
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/memory_stores/memstore_xxx/memories/mem_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-delete-resp" />

      ```json
      {
        "id": "mem_xxx",
        "type": "memory_deleted"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-delete-err" />

| **状态码** | **错误码**            | **说明**           |
| ------- | ------------------ | ---------------- |
| 401     | `InvalidApiKey`    | API Key 缺失、错误或失效 |
| 403     | `permission_error` | 身份或资源访问权限不足      |
| 404     | `not_found_error`  | 资源不存在或不属于当前工作空间  |
