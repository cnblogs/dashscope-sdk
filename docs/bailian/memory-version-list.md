> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Memory Version

> 按创建时间倒序列出记忆库的历史版本。

<meta property="og:title" content="列出 Memory Version" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/memory\_stores/\{memory\_store\_id}/memory\_versions</code></div>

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
          <div className="rkb-api-field-head"><code>memory\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          仅返回该记忆的版本；不传则返回整个记忆库的版本
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>operation</code><span className="rkb-api-type">created / modified / deleted</span><span className="rkb-api-optional">可选</span></div>

          按产生版本的操作类型过滤
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at.gte</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          版本产生时间下界（含），ISO 8601 UTC
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at.lte</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          版本产生时间上界（含），ISO 8601 UTC
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>view</code><span className="rkb-api-type">basic / full</span><span className="rkb-api-optional">可选</span></div>

          basic 不含正文（默认）；full 返回未擦除的正文
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          单页条数。basic 为 1-100 默认 20；full 为 1-20
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标。翻页时保持全部查询条件与 limit 不变
        </div>
      </div>

      ## 响应字段 <span id="h-list-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          版本数组；view=full 且未擦除时包含正文
        </div>

        <div className="rkb-api-children">
          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

            版本 ID，格式 memver\_xxx
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

            固定为 memory\_version
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>memory\_store\_id</code><span className="rkb-api-type">string</span></div>

            所属记忆库 ID
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>memory\_id</code><span className="rkb-api-type">string</span></div>

            对应的记忆 ID
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>operation</code><span className="rkb-api-type">created / modified / deleted</span></div>

            产生该版本的操作类型
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span></div>

            该版本快照中的路径
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">string</span></div>

            该版本正文；已擦除时不含此字段
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>content\_sha256</code><span className="rkb-api-type">string</span></div>

            该版本正文的 SHA256 哈希
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>content\_size\_bytes</code><span className="rkb-api-type">integer</span></div>

            该版本正文的 UTF-8 字节数
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>redacted\_at</code><span className="rkb-api-type">string | null</span></div>

            正文被擦除的时间；未擦除时省略或为 null
          </div>

          <div className="rkb-api-field">
            <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

            版本产生时间，ISO 8601 UTC
          </div>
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
        curl "$AGENTSTUDIO_URL/memory_stores/memstore_xxx/memory_versions" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-list-resp" />

      ```json
      {
        "data": [
          {
            "id": "memver_xxx",
            "type": "memory_version",
            "memory_store_id": "memstore_xxx",
            "memory_id": "mem_xxx",
            "operation": "modified",
            "path": "/notes/project.md",
            "content": "# 项目约定\n默认开发环境为预发环境。\n变更需要补充回归测试。\n",
            "content_sha256": "a1b2c3d4e5f60718293a4b5c6d7e8f90a1b2c3d4e5f60718293a4b5c6d7e8f90",
            "content_size_bytes": 68,
            "created_at": "2026-09-17T08:30:00Z"
          }
        ],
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
