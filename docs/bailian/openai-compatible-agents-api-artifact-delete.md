> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Artifact

> 删除单个不可变产物版本，不影响其他版本和环境原文件。

<meta property="og:title" content="删除 Artifact" />

## 接口 <span id="h-oa-artifact-delete-api" />

删除指定的 Artifact 版本。成功返回 `200` 和删除信封。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/agents/sessions/{session_id}/artifacts/{artifact_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-artifact-delete-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Artifact 所属 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>artifact\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          要删除的 Artifact 版本 ID

          无请求体。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-artifact-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X DELETE \
          "$BASE_URL/agents/sessions/sess_xxx/artifacts/artifact_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url=os.environ["BASE_URL"],
        )

        deleted = client.beta.agents.sessions.artifacts.delete(
            "artifact_xxx",
            session_id="sess_xxx",
        )
        print(deleted.deleted)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-artifact-delete-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的 Artifact 版本 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Artifact 删除结果对象类型，固定为 `agent.session.artifact.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          是否删除成功，成功为 `true`

          删除只移除指定的 Artifact 版本。删除后详情、下载和重复删除返回 `404`，列表不再出现该版本。删除 Artifact 不等于删除沙箱中的原文件，也不等于删除上传的源文件。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-artifact-delete-resp" />

      ```json
      {
        "id": "artifact_xxx",
        "object": "agent.session.artifact.deleted",
        "deleted": true
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-artifact-delete-errors" />

| HTTP 状态码 | 错误类型 / 错误码                            | 解决方案                         |
| -------- | ------------------------------------- | ---------------------------- |
| `404`    | `not_found_error` / `not_found_error` | 使用当前工作空间中存在且未删除的 Artifact ID |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。
