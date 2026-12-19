> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 卸载会话文件

> 从会话中卸载指定资源，同时清除其内部副本。此操作不可恢复。

<meta property="og:title" content="卸载会话文件" />

## 前提 <span id="h-delete-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

<Note>
  仅文件支持单独卸载；Git 仓库和记忆库不能单独卸载。归档后仍可查询资源信息，删除会话时一并清除。
</Note>

## 接口 <span id="h-delete-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/sessions/{session_id}/resources/{resource_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-delete-path" />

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
      ## 请求示例 <span id="h-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/sessions/sesn_xxx/resources/sesrsc_xxx" \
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

          被卸载的资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 session\_resource\_deleted，标识卸载成功
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-delete-resp" />

      ```json
      {
        "id": "sesrsc_xxx",
        "type": "session_resource_deleted",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-delete-err" />

错误码见 [Managed Agent API 错误码](/zh/model-studio/managed-agents-api-errors)。
