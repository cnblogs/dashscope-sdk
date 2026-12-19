> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Session

> 硬删除：会话元数据、事件历史、内部拷贝的资源、Git 仓库配置与凭据引用一并清除，不可恢复。若需保留事件历史请改用归档接口。

<meta property="og:title" content="删除 Session" />

## 前提 <span id="h-sd-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-sd-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/sessions/{session_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sd-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-sd-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的会话 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `session_deleted`，标识删除成功
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sd-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/sessions/sesn_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        client.sessions.delete("sesn_xxx")
        ```

        ```java Java
        client.sessions().delete("sesn_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sd-resp" />

      ```json
      {
        "id": "sesn_xxx",
        "type": "session_deleted",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
