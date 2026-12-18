> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Memory

> 列出记忆库内的记忆文件，按路径排序，支持路径前缀过滤。

<meta property="og:title" content="列出 Memory" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/memory\_stores/\{memory\_store\_id}/memories</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-list-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆库 ID
        </div>
      </div>

      ## 查询参数 <span id="h-list-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path\_prefix</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          目录前缀过滤，以 / 开头和结尾，例如 /notes/；最大 1024 UTF-8 bytes
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>depth</code><span className="rkb-api-type">0 / 1</span><span className="rkb-api-optional">可选</span></div>

          0 递归列举全部文件（默认）；1 只列举当前层文件，并通过 prefixes 返回子目录
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>view</code><span className="rkb-api-type">basic / full</span><span className="rkb-api-optional">可选</span></div>

          basic 不含正文（默认）；full 含正文
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          单页条数。basic 为 1-100 默认 20；full 为 1-20
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标。翻页时保持其余查询参数与 limit 不变
        </div>
      </div>

      ## 响应字段 <span id="h-list-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          记忆数组；view=basic 时不含 content
        </div>

        <div className="rkb-api-children">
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

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>prefixes</code><span className="rkb-api-type">array\<string></span></div>

          depth=1 时返回当前层下的子目录前缀
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string | null</span></div>

          下一页游标；无更多数据时不含该字段
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/memory_stores/memstore_xxx/memories" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-list-resp" />

      ```json
      {
        "data": [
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
        ],
        "prefixes": [],
        "next_page": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-err" />

| **状态码** | **错误码**                 | **说明**              |
| ------- | ----------------------- | ------------------- |
| 400     | `invalid_request_error` | 参数、路径、limit 或分页游标非法 |
| 401     | `InvalidApiKey`         | API Key 缺失、错误或失效    |
| 403     | `permission_error`      | 身份或资源访问权限不足         |
| 404     | `not_found_error`       | 资源不存在或不属于当前工作空间     |
