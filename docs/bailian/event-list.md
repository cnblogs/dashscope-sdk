> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Event

> 分页查询会话历史事件，返回结构同 SSE 帧的 data。支持时间窗口过滤与排序。

<meta property="og:title" content="列出 Event" />

## 前提 <span id="h-el-prereq" />

已创建会话，详见[创建 Session](/zh/model-studio/session-create)。`{session_id}` 形如 `sesn_xxx...`。

## 接口 <span id="h-el-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/\{session\_id}/events</code></div>

  返回结构同 SSE 帧的 `data`。事件信封字段含义详见[订阅 Event SSE 事件流](/zh/model-studio/event-sse-stream)中的<strong>事件信封</strong>一节。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-event-list-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      ## 查询参数 <span id="h-el-q" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>types</code><span className="rkb-api-type">string</span></div>

          按事件类型过滤，可重复传入。如 `?types=message&types=tool_approval_request`。用 `types=error` 补拉运行期错误。Advisor 调用产生的 `model_request_start` / `model_request_end` 仅持久化，可通过本接口查询，不通过 SSE 或 Webhook 推送
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span></div>

          排序方向：`asc`（升序） / `desc`（降序）

          <div className="rkb-api-meta">默认值：<code>asc</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at\[gt] / \[gte] / \[lt] / \[lte]</code><span className="rkb-api-type">string</span></div>

          按时间窗口过滤，ISO 8601；四个比较运算符可组合
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span></div>

          每页数量，最大 100

          <div className="rkb-api-meta">默认值：<code>20</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span></div>

          首次不传，后续传上一次响应的 `next_page`
        </div>
      </div>

      ## 响应字段 <span id="h-el-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          事件 Message 对象数组，按 `order` 排序
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].object</code><span className="rkb-api-type">string</span></div>

          恒为 `message`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          事件 ID，前缀 `msg_` 或 `out_`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].created\_at</code><span className="rkb-api-type">string</span></div>

          事件时间戳，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].sequence\_number</code><span className="rkb-api-type">integer / null</span></div>

          事件序号；当前实测为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].thread\_id</code><span className="rkb-api-type">string</span></div>

          所属线程 ID，如 `thrd_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].status</code><span className="rkb-api-type">string</span></div>

          恒为 `completed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].role</code><span className="rkb-api-type">string</span></div>

          `user` / `assistant` / `tool`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          事件类型，取值同 SSE 服务端推送事件，详见[订阅 Event SSE 事件流](/zh/model-studio/event-sse-stream)
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].content</code><span className="rkb-api-type">array\<object></span></div>

          ContentBlock 数组，结构同发送侧
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].is\_error</code><span className="rkb-api-type">bool</span></div>

          仅工具输出事件（`tool_call_output` / `mcp_call_output`）出现，写在 Message 顶层：`true` 表示该次工具执行失败或被中断 / 拒绝；此时 `data` 仍为 ToolCallOutput / McpCallOutput，至少含 `call_id` 与 `output`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].metadata</code><span className="rkb-api-type">object</span></div>

          事件附加信息。发送事件时携带的自定义 `metadata` 会原样返回；不参与模型输入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

          下一页游标；无更多数据时不返回或为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-el-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions/sesn_xxx/events?order=asc&limit=100" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for event in client.sessions.events.list(
            "sesn_xxx",
            limit=100,
            order="asc",
        ):
            print(event.type, event.created_at)
        ```

        ```java Java
        CursorPage<SessionEvent> events = client.sessions().events().list("sesn_xxx",
            SessionEventListParam.builder()
                .limit(100)
                .order("asc")
                .build());
        for (SessionEvent ev : events.getData()) {
            System.out.println("[" + ev.getType() + "] " + ev.getCreatedAt());
        }
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-el-resp" />

      返回 `data`（事件 Message 对象数组，结构同 SSE 帧的 `data` 字段，详见[订阅 Event SSE 事件流](/zh/model-studio/event-sse-stream)）、`next_page`（下一页游标，无更多数据时不返回或为 `null`）与 `request_id`。`type=error` 为独立分支：错误详情位于 Message 顶层的 `error` 对象（`error.code` / `error.message`），不在 `content[].data` 中。Message 对象字段如下：

      ```json
      {
        "data": [
          {
            "object": "message",
            "status": "completed",
            "id": "sevt_xxx",
            "created_at": "2026-05-28T16:30:00.000Z",
            "sequence_number": null,
            "type": "session_status",
            "content": [
              {
                "type": "data",
                "data": {
                  "session_status": "running"
                }
              }
            ]
          },
          {
            "object": "message",
            "status": "completed",
            "id": "sevt_yyy",
            "created_at": "2026-05-28T16:30:01.000Z",
            "sequence_number": null,
            "type": "message",
            "role": "user",
            "thread_id": "thrd_xxx",
            "content": [
              {
                "type": "text",
                "text": "hello"
              }
            ]
          }
        ],
        "next_page": "cursor_xxx",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>
