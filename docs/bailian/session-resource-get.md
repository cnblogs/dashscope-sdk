> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询会话资源详情

> 查询会话中单个已挂载资源的详情。

<meta property="og:title" content="查询会话资源详情" />

## 前提 <span id="h-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/{session_id}/resources/{resource_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-get-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          会话 ID，格式 sesn\_\<ULID>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>resource\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          资源 ID，格式 sesrsc\_\<ULID>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-get-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions/sesn_xxx/resources/sesrsc_xxx" \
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
        ## 响应字段 <span id="h-get-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          资源 ID，格式 sesrsc\_\<ULID>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          资源类型：`file` / `memory_store` / `git_repository`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span></div>

          文件资源返回内部副本 ID；记忆库资源为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_store\_id / name / access / instructions</code><span className="rkb-api-type">string</span></div>

          记忆库资源的元数据与挂载配置
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span></div>

          Git 仓库的 HTTPS 地址，不含凭据
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mount\_path</code><span className="rkb-api-type">string</span></div>

          挂载路径。文件带 `/mnt/session/uploads` 前缀；Git 仓库为实际检出路径，例如 `/workspace/project`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>checkout</code><span className="rkb-api-type">object / null</span></div>

          Git 仓库创建时指定的检出目标，包含 `type` 与 `name`（分支）或 `sha`（提交）；省略时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-get-resp" />

      ```json
      {
        "id": "sesrsc_xxx",
        "type": "file",
        "file_id": "file_xxx",
        "mount_path": "/mnt/session/uploads/data.csv",
        "created_at": "2026-05-28T08:23:11Z",
        "updated_at": "2026-05-28T08:23:11Z",
        "request_id": "xxx"
      }
      ```

      Git 仓库资源：

      ```json
      {
        "id": "sesrsc_zzz",
        "type": "git_repository",
        "url": "https://gitlab.com/group/project",
        "mount_path": "/workspace/project",
        "checkout": {"type": "branch", "name": "main"},
        "created_at": "2026-11-28T02:00:55Z",
        "updated_at": "2026-11-28T02:00:55Z",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-get-err" />

错误码见 [Managed Agent API 错误码](/zh/model-studio/managed-agents-api-errors)。
