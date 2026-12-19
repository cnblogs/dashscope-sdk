> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Memory

> 在记忆库内新建一个记忆文件。

<meta property="og:title" content="创建 Memory" />

## 前提 <span id="h-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/memory\_stores/\{memory\_store\_id}/memories</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-create-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆库 ID
        </div>
      </div>

      ## 请求体 <span id="h-create-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆库内路径，以 / 开头，例如 /notes/project.md
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          正文，UTF-8 文本，允许空字符串，最大 102400 bytes
        </div>
      </div>

      ## 响应字段 <span id="h-create-dto" />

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
      ## 请求示例 <span id="h-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/memory_stores/memstore_xxx/memories" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H 'Content-Type: application/json' \
          -d '{"path": "/notes/project.md","content": "# 项目约定\n默认开发环境为预发环境。\n"}'
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-create-resp" />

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

## 错误码 <span id="h-create-err" />

| **状态码** | **错误码**                        | **说明**                |
| ------- | ------------------------------ | --------------------- |
| 400     | `invalid_request_error`        | 参数、路径、limit 或分页游标非法   |
| 401     | `InvalidApiKey`                | API Key 缺失、错误或失效      |
| 403     | `permission_error`             | 身份或资源访问权限不足           |
| 404     | `not_found_error`              | 资源不存在或不属于当前工作空间       |
| 409     | `memory_path_conflict_error` 等 | 路径冲突、条件更新冲突或对已归档记忆库写入 |
