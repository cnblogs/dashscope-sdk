> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Artifact

> 分页列出 Session 已发布的不可变产物版本。

<meta property="og:title" content="列出 Artifact" />

## 接口 <span id="h-oa-artifact-list-api" />

分页列出指定 Session 已发布的 Artifact。成功返回 `200` 和列表信封。

<Note>
  Artifact 需要目标工作空间已开通产物能力，并在 Turn 成功完成后才会产生。托管环境完成 Turn 后，如果工作空间未开通产物能力，列表返回空数组。本轮没有新增产物时，列表仍可能包含此前 Turn 的产物；可读取返回项的 `turn_id` 筛选本轮结果。
</Note>

<Note>
  使用 `environment.type=none` 的 Session 没有关联环境，产物列表可能返回 `404`。需要托管环境完成 Turn 后再查询。
</Note>

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}/artifacts</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-oa-artifact-list-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-oa-artifact-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          环境 ID，可选，按环境过滤
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20，范围 1–100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`
        </div>

        当前不提供按 `turn_id` 或 `path` 的服务端过滤。分页后由调用方自行筛选。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-artifact-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS --get "$BASE_URL/agents/sessions/sess_xxx/artifacts" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          --data-urlencode "environment_id=ccarenv_xxx" \
          --data-urlencode "limit=100" \
          --data-urlencode "order=desc"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url=os.environ["BASE_URL"],
        )

        page = client.beta.agents.sessions.artifacts.list(
            "sess_xxx",
            environment_id="ccarenv_xxx",
            limit=100,
            order="desc",
        )
        for artifact in page.data:
            print(artifact.id, artifact.turn_id, artifact.path)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-artifact-list-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当前页的 Artifact 列表，可为空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当前页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当前页末项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          当前方向是否还有下一页

          `data` 项字段：

          列表不返回底层存储标识、签名下载地址或凭据。

          <Accordion title="data 项">
            <div className="rkb-api-children">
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
              </div>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-artifact-list-resp" />

      ```json
      {
        "object": "list",
        "data": [{
          "id": "artifact_xxx",
          "object": "agent.session.artifact",
          "session_id": "sess_xxx",
          "environment_id": "ccarenv_xxx",
          "turn_id": "turn_xxx",
          "path": "/workspace/outputs/report.txt",
          "size_bytes": 19,
          "created_at": 1793941200
        }],
        "first_id": "artifact_xxx",
        "last_id": "artifact_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-artifact-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                 |
| -------- | ------------------------------------------------- | ------------------------------------ |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按查询参数说明修正 `limit`、`order`，并避免同时传冲突参数 |
| `404`    | `not_found_error` / `not_found_error`             | 使用当前工作空间中存在且可见的 Session ID           |
| `404`    | `not_found_error` / `not_found_error`             | 使用当前集合上一页返回的 `last_id` 作为游标          |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。排查时保留 Session ID、Turn ID、环境 ID 和 `x-request-id`。
