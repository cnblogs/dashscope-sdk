> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Subagent

> 分页查询 Session 的子 Agent 列表，查看名称、状态和生命周期时间。

<meta property="og:title" content="列出 Subagent" />

## 接口 <span id="h-oa-subagent-list-endpoint" />

返回 Session 的子 Agent 列表。根 Agent 不作为子 Agent 返回。成功返回 `200`。查询不启动或恢复子 Agent，也不创建资源。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/sessions/{session_id}/subagents</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-subagent-list-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，例如 `sess_xxx`

          ## 查询参数 <span id="h-oa-subagent-list-query" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，范围 1–100，默认 20
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`；结果不包含游标项

          `before` 会被忽略，不用于反向分页。使用 `order` 和 `after` 翻页。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-subagent-list-eg" />

      <CodeGroup>
        ```bash curl
        curl --get "$BASE_URL/agents/sessions/sess_xxx/subagents" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --data-urlencode "limit=20" \
          --data-urlencode "order=asc"
        ```

        ```python Python
        subagents = client.beta.agents.sessions.subagents.list(
            "sess_xxx", limit=20, order="asc"
        )
        for subagent in subagents.data:
            print(subagent.id, subagent.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-subagent-list-response" />

        列表信封：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Subagent></span></div>

          当页子 Agent；空时为 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当页末项 ID。空页为 `null`。后续 `after` 使用该值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          当前检索方向是否还有下一页

          Subagent 字段：

          `active` 可以空闲等待，不表示持续运行。历史查询不自行启动或恢复子 Agent。

          <Accordion title="data 项">
            <div className="rkb-api-children">
              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                稳定的子 Agent ID
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

                Subagent 对象类型，固定为 `agent.session.subagent`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span></div>

                所属 Session
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>parent\_agent\_id</code><span className="rkb-api-type">string</span></div>

                父 Agent
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

                展示名
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>instructions</code><span className="rkb-api-type">array / null</span></div>

                公开指令内容
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

                Subagent 状态：`active` 或 `closed`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>opened\_at</code><span className="rkb-api-type">integer</span></div>

                打开时间，Unix 秒
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>closed\_at</code><span className="rkb-api-type">integer / null</span></div>

                关闭时间，Unix 秒；未关闭时为 `null`
              </div>
            </div>
          </Accordion>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-subagent-list-resp" />

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "subagent_xxx",
            "object": "agent.session.subagent",
            "session_id": "sess_xxx",
            "parent_agent_id": "agent_xxx",
            "name": "researcher",
            "instructions": null,
            "status": "active",
            "opened_at": 1794118835,
            "closed_at": null
          }
        ],
        "first_id": "subagent_xxx",
        "last_id": "subagent_xxx",
        "has_more": false
      }
      ```

      ```json
      {
        "object": "list",
        "data": [],
        "first_id": null,
        "last_id": null,
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-subagent-list-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                         | 解决方案                                                       |
| -------- | -------------------------------------------------- | ---------------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error`  | 按查询参数说明修正 `limit`、`order`；使用本集合上一页返回的 `last_id` 作为 `after` |
| `404`    | `not_found_error` / `not_found_error`              | 使用当前工作空间中存在且未删除的 Session ID                                |
| `502`    | `server_error` / `agents_api_upstream_unavailable` | 稍后重试；持续失败时提交工单并提供响应头中的 `x-request-id`                      |
