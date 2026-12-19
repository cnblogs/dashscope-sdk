> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出会话资源

> 分页列出会话当前已挂载的资源。

<meta property="og:title" content="列出会话资源" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/{session_id}/resources</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-list-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          会话 ID，格式 sesn\_\<ULID>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，取值 1～1000，默认 `100`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标（opaque token）。首次不传，后续传上一次响应返回的游标
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions/sesn_xxx/resources?limit=20" \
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

          资源对象数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          资源 ID，格式 sesrsc\_\<ULID>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          资源类型：`file` / `memory_store` / `git_repository`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].file\_id</code><span className="rkb-api-type">string</span></div>

          文件资源返回内部副本 ID；记忆库资源为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].memory\_store\_id / name / access / instructions</code><span className="rkb-api-type">string</span></div>

          记忆库资源的元数据与挂载配置
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].url</code><span className="rkb-api-type">string</span></div>

          Git 仓库的 HTTPS 地址，不含凭据
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].mount\_path</code><span className="rkb-api-type">string</span></div>

          挂载路径。文件带 `/mnt/session/uploads` 前缀；Git 仓库为实际检出路径，例如 `/workspace/project`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].checkout</code><span className="rkb-api-type">object / null</span></div>

          Git 仓库创建时指定的检出目标，包含 `type` 与 `name`（分支）或 `sha`（提交）；省略时为 `null`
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
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string</span></div>

          下一页游标，原样传入 page 参数续翻；末页不返回该字段
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-list-resp" />

      响应包含 `data`（会话资源对象数组）与 `next_page`（下一页游标；末页不返回该字段）。

      ```json
      {
        "data": [
          {
            "id": "sesrsc_xxx",
            "type": "file",
            "file_id": "file_xxx",
            "mount_path": "/mnt/session/uploads/data.csv",
            "created_at": "2026-05-28T08:23:11.456000Z",
            "updated_at": "2026-05-28T08:23:11.456000Z"
          },
          {
            "id": "sesrsc_yyy",
            "type": "file",
            "file_id": "file_yyy",
            "mount_path": "/mnt/session/uploads/late.csv",
            "created_at": "2026-05-28T08:25:00.000000Z",
            "updated_at": "2026-05-28T08:25:00.000000Z"
          },
          {
            "id": "sesrsc_zzz",
            "type": "git_repository",
            "url": "https://gitlab.com/group/project",
            "mount_path": "/workspace/project",
            "checkout": {"type": "branch", "name": "main"},
            "created_at": "2026-11-28T02:00:55.110000Z",
            "updated_at": "2026-11-28T02:00:55.110000Z"
          }
        ],
        "next_page": "page_xxxxxxxxxxxxx",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-err" />

错误码见 [Managed Agent API 错误码](/zh/model-studio/managed-agents-api-errors)。
