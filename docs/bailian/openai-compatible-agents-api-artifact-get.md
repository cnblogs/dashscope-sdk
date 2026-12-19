> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Artifact

> 查询单个不可变产物版本的元数据。

<meta property="og:title" content="获取 Artifact" />

## 接口 <span id="h-oa-artifact-get-api" />

返回指定 Artifact 的元数据。成功返回 `200`，不返回文件正文。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}/artifacts/{artifact_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-artifact-get-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Artifact 所属 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>artifact\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          列表返回的 Artifact 版本 ID，不是 `file_id` 或快照 ID

          无请求体。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-artifact-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/sessions/sess_xxx/artifacts/artifact_xxx" \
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

        artifact = client.beta.agents.sessions.artifacts.retrieve(
            "artifact_xxx",
            session_id="sess_xxx",
        )
        print(artifact.id, artifact.path, artifact.size_bytes)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-artifact-get-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Artifact 版本 ID，不是 `file_id`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Artifact 对象类型，固定为 `agent.session.artifact`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span></div>

          所属 Session
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

          发布来源环境
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>turn\_id</code><span className="rkb-api-type">string</span></div>

          发布来源 Turn
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span></div>

          产物生成时的沙箱完整路径
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>size\_bytes</code><span className="rkb-api-type">integer</span></div>

          文件大小，单位字节
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒

          详情不返回底层存储标识、签名下载地址或凭据。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-artifact-get-resp" />

      ```json
      {
        "id": "artifact_xxx",
        "object": "agent.session.artifact",
        "session_id": "sess_xxx",
        "environment_id": "ccarenv_xxx",
        "turn_id": "turn_xxx",
        "path": "/workspace/outputs/report.txt",
        "size_bytes": 19,
        "created_at": 1793941200
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-artifact-get-errors" />

| HTTP 状态码 | 错误类型 / 错误码                            | 解决方案                         |
| -------- | ------------------------------------- | ---------------------------- |
| `404`    | `not_found_error` / `not_found_error` | 使用当前工作空间中存在且未删除的 Artifact ID |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。
