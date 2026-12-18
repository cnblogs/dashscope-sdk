> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Memory

> 读取单个记忆，包含正文。

<meta property="og:title" content="获取 Memory" />

## 前提 <span id="h-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/memory\_stores/\{memory\_store\_id}/memories/\{memory\_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-get-path" />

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

      ## 响应字段 <span id="h-get-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          记忆 ID，格式 mem\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 memory
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span></div>

          所属记忆库 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span></div>

          记忆库内路径，以 / 开头
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

          正文，UTF-8 文本；view=full 或单条读取时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\_sha256</code><span className="rkb-api-type">string</span></div>

          正文的 SHA256 哈希，可用作条件更新的乐观锁
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\_size\_bytes</code><span className="rkb-api-type">integer</span></div>

          正文的 UTF-8 字节数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_version\_id</code><span className="rkb-api-type">string</span></div>

          当前版本 ID，格式 memver\_xxx
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601 UTC
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601 UTC
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/memory_stores/memstore_xxx/memories/mem_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-get-resp" />

      ```json
      {
        "id": "mem_xxx",
        "type": "memory",
        "memory_store_id": "memstore_xxx",
        "path": "/notes/project.md",
        "content": "# 项目约定\n默认开发环境为预发环境。\n",
        "content_sha256": "e3b0c44b98fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
        "content_size_bytes": 47,
        "memory_version_id": "memver_xxx",
        "created_at": "2026-09-17T08:00:00Z",
        "updated_at": "2026-09-17T08:00:00Z"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-get-err" />

| **状态码** | **错误码**            | **说明**           |
| ------- | ------------------ | ---------------- |
| 401     | `InvalidApiKey`    | API Key 缺失、错误或失效 |
| 403     | `permission_error` | 身份或资源访问权限不足      |
| 404     | `not_found_error`  | 资源不存在或不属于当前工作空间  |
