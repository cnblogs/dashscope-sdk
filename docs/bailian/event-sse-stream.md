> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 订阅 Event SSE 事件流

> 通过 SSE 实时订阅会话事件流：助手输出消息、工具调用、状态变更。连接建立后服务端立即下发 : connected 注释行。

<meta property="og:title" content="订阅 Event SSE 事件流" />

## 前提 <span id="h-es-prereq" />

已创建会话，详见[创建 Session](/zh/model-studio/session-create)。`{session_id}` 形如 `sesn_xxx...`。

## 接口 <span id="h-es-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/\{session\_id}/events/stream</code></div>
  请求需带 `Accept: text/event-stream`。连接建立后服务端立即下发 `: connected` 注释行，随后实时推送会话事件。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-event-sse-stream-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      ## 事件信封 <span id="h-es-envelope" />

      `data` 字段是 Message 对象，公共字段如下：

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          恒为 `message`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          事件 ID（前缀 `msg_` 或 `out_`）。客户端用此 ID 在业务层去重
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          ISO 8601 时间戳
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

          `user` / `assistant` / `tool`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          事件类型，见下表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          固定为 `completed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array</span></div>

          ContentBlock 数组，结构同发送侧
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>is\_error</code><span className="rkb-api-type">bool</span></div>

          仅工具输出事件（`tool_call_output` / `mcp_call_output`）出现，写在 Message 顶层：`true` 表示该次工具执行失败或被中断 / 拒绝
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          事件附加信息。发送事件时携带的自定义 `metadata` 会原样返回；不参与模型输入
        </div>
      </div>

      ## 服务端推送事件类型 <span id="h-es-server-types" />

| type                                              | 含义                                                                                                                                                      |
| ------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `message`                                         | 助手输出消息，可流式分块                                                                                                                                            |
| `reasoning`                                       | 助手思考过程，开启 `event_deltas[]=reasoning` 后可流式分块                                                                                                             |
| `tool_call`                                       | 内置工具调用请求                                                                                                                                                |
| `tool_call_output`                                | 内置工具执行结果                                                                                                                                                |
| `tool_approval_request`                           | 工具审批请求，当工具需要审批时单独发送一次，`data` 携带 `batch_id`、`call_id`、`name`、`arguments`、`tool_type`。是否需要审批以本事件为准                                                        |
| `tool_approval_response`                          | 工具审批裁决。客户端上行提交裁决，服务端也会下行补发                                                                                                                              |
| `function_call`                                   | 自托管函数调用请求，需客户端回填 `function_call_output`                                                                                                                 |
| `function_call_output`                            | 服务端确认收到的函数结果回显                                                                                                                                          |
| `mcp_call`                                        | MCP 工具调用请求                                                                                                                                              |
| `mcp_call_output`                                 | MCP 工具执行结果                                                                                                                                              |
| `session_status`                                  | 会话状态变更（含 `stop_reason` 与本轮用量 `turn_usage`，见下文）                                                                                                          |
| `error`                                           | 运行期错误事件。错误详情位于 Message 顶层的 `error` 对象（`error.code` / `error.message`），不在 `content[].data` 中                                                             |
| `thread_message_sent` / `thread_message_received` | 多智能体或 Advisor 子线程消息事件；Advisor 场景下子线程 `agent.name` 固定为 `bailian.advisor`，线程标识与消息字段见[会话事件流](/zh/model-studio/managed-agents-event-stream#h-server-events) |

      Advisor 调用产生的 `model_request_start` / `model_request_end` 仅持久化，不通过 SSE 或 Webhook 推送；可通过[列出 Event](/zh/model-studio/event-list)查询。通用模型请求事件以现有事件口径为准。

      ## `session_status` 与 `stop_reason` <span id="h-es-status-stop" />

      `data.content[0].data` 携带具体状态：

      ```json
      {
        "object": "message",
        "type": "session_status",
        "content": [{
          "type": "data",
          "data": {
            "session_status": "idle",
            "stop_reason": {"type": "end_turn"}
          }
        }]
      }
      ```

      - `session_status`：`running` / `idle` / `terminated`
      - `stop_reason` 仅在状态切到 `idle` 时出现，三种取值：

        - `{"type": "end_turn"}`：本轮正常结束
        - `{"type": "requires_action", "pending_batch_id": "...", "pending_call_ids": [...]}`：等待客户端响应（如审批工具调用、回填函数结果），`pending_call_ids` 列出待裁决的工具调用
        - `{"type": "retries_exhausted"}`：重试已耗尽，本轮失败

      ### `turn_usage` <span id="h-es-turn-usage" />

      `idle` 与 `terminated` 状态的 `content[0].data` 还可能携带本轮用量 `turn_usage`（可选字段）。一轮是同一 Session 的一段连续运行时间：进入 `running` 时开始，离开时结算，同一轮内跨请求、跨线程汇总。审批暂停、重新调度、终止或归档都会结束本轮；恢复运行后另起一轮。

| 字段                                    | 类型      | 说明                                                                                  |
| ------------------------------------- | ------- | ----------------------------------------------------------------------------------- |
| `runtime_start_ms` / `runtime_end_ms` | integer | 本轮起止时间，Unix 毫秒。`runtime_end_ms` 取结束时刻与最后活动后 5 分钟的较早值；本轮无活动时以 `runtime_start_ms` 为基准 |
| `runtime_ms`                          | integer | 本轮时长，取 `runtime_end_ms - runtime_start_ms`，最小为 0                                    |
| `steps`                               | integer | 步骤数。每次模型请求结束、每次有效的内置或 MCP 工具调用开始各计 1 步，失败也计入。工具输出、审批和流式分片不另计                        |
| `model_usage`                         | array   | 按模型名分组的模型用量                                                                         |
| `tool_usage`                          | array   | 按 `tool_type`（`builtin` / `mcp`）和 `name` 分组的工具用量                                    |

      `model_usage[]` 字段：

| 字段                                                        | 类型      | 说明                                                               |
| --------------------------------------------------------- | ------- | ---------------------------------------------------------------- |
| `model`                                                   | string  | 模型名                                                              |
| `call_count`                                              | integer | 模型请求次数。每条模型请求结束事件（`model_request_end`）计 1 次；内部重试或回退仅在产生独立结束事件时计数 |
| `failed_count`                                            | integer | 失败的模型请求次数，统计 `data.is_error=true` 的结束事件                          |
| `input_tokens` / `output_tokens`                          | integer | 输入 / 输出 Token 数。失败调用保留已上报用量，缺失值按 0 累加，累计溢出时返回 `-1`               |
| `total_tokens`                                            | integer | `input_tokens + output_tokens`                                   |
| `cache_read_input_tokens` / `cache_creation_input_tokens` | integer | 缓存读取 / 缓存创建 Token 数，单列统计                                         |

      `tool_usage[]` 字段：

| 字段             | 类型      | 说明                                                                  |
| -------------- | ------- | ------------------------------------------------------------------- |
| `tool_type`    | string  | `builtin`（内置工具）或 `mcp`（MCP 工具）                                      |
| `name`         | string  | 工具名                                                                 |
| `call_count`   | integer | 工具调用次数。带 `call_id` 和名称的开始事件计 1 次                                    |
| `failed_count` | integer | 工具失败次数。同轮、同 `tool_type`、同 `call_id` 的输出在顶层标记 `is_error=true` 时计 1 次 |

      正常结束示例：

      ```json
      {
        "session_status": "idle",
        "stop_reason": {"type": "end_turn"},
        "turn_usage": {
          "runtime_start_ms": 1796354344228,
          "runtime_end_ms": 1796354348187,
          "runtime_ms": 3959,
          "steps": 3,
          "model_usage": [
            {
              "model": "qwen3.6-flash",
              "call_count": 2,
              "failed_count": 0,
              "input_tokens": 17547,
              "output_tokens": 88,
              "total_tokens": 17635,
              "cache_read_input_tokens": 8730,
              "cache_creation_input_tokens": 8805
            }
          ],
          "tool_usage": [
            {
              "tool_type": "builtin",
              "name": "bash",
              "call_count": 1,
              "failed_count": 0
            }
          ]
        }
      }
      ```

      <Note>`turn_usage` 只汇总本轮结束时已持久化并登记的事件。迟到事件不会追补到已发出的帧，重复上报的模型结束事件可能重复计数。调用明细用于展示本轮观测值，账单以计费数据为准。</Note>
    </div>

    <div className="rkb-api-examples">
      ## 订阅示例 <span id="h-es-eg" />

      <CodeGroup>
        ```bash curl
        curl -N "$AGENTSTUDIO_URL/sessions/sesn_xxx/events/stream" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Accept: text/event-stream"
        ```

        ```python Python
        with client.sessions.events.stream("sesn_xxx", timeout=120.0) as stream:
            for event in stream:
                if event.type == "message":
                    for block in (event.content or []):
                        if getattr(block, "type", None) == "text":
                            print(block.text, end="", flush=True)
                elif event.type == "session_status":
                    if event.session_status in ("idle", "terminated"):
                        break
        ```

        ```java Java
        try (AgentStudioEventStream stream = client.sessions().events().stream("sesn_xxx", 120_000L)) {
            for (Message event : stream) {
                if ("message".equals(event.getType()) && event.getContent() != null) {
                    for (ContentBlock block : event.getContent()) {
                        if (block instanceof ContentBlock.Text)
                            System.out.print(((ContentBlock.Text) block).getText());
                    }
                } else if ("session_status".equals(event.getType())) {
                    break;
                }
            }
        }
        ```
      </CodeGroup>

      响应（节选）：

      ```text
      : connected

      event: message
      data: {"object":"message","id":"msg_001","created_at":"2025-10-24T08:15:30.500Z","role":"assistant","type":"message","status":"completed","content":[{"type":"text","text":"开始分析"}]}

      event: message
      data: {"object":"message","id":"out_8f2a","created_at":"2025-10-24T08:15:32.100Z","role":"assistant","type":"tool_call","status":"completed","content":[{"type":"data","data":{"name":"bash","arguments":{"command":"head -5 /mnt/session/uploads/sales.csv"},"call_id":"call_xxx"}}]}

      :keepalive

      event: message
      data: {"object":"message","id":"msg_002","created_at":"2025-10-24T08:15:35.800Z","role":"assistant","type":"session_status","status":"completed","content":[{"type":"data","data":{"session_status":"idle","stop_reason":{"type":"end_turn"}}}]}
      ```
    </div>
  </div>

  ## Delta 增量流 <span id="h-es-delta" />

  默认情况下，每个事件仅在生成完成后下发一帧完整 Message（`status: "completed"`）。若希望文本类事件（如 `message`、`reasoning`）在生成过程中流式逐块推送，可在请求时用 `event_deltas[]` 查询参数为指定事件类型开启增量流。该参数可重复传入以声明多个类型；未声明的事件类型仍按单帧完整 Message 下发。

  ```bash
  curl -N --no-buffer --get "$AGENTSTUDIO_URL/sessions/sesn_xxx/events/stream" \
    -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
    -H "Accept: text/event-stream" \
    --data-urlencode 'event_deltas[]=message' \
    --data-urlencode 'event_deltas[]=reasoning'
  ```

  开启后，被声明类型的事件按以下顺序推送三类帧，客户端按 `event_id` 归并到同一事件：

| 帧 `type`                | 说明                                                                                                                                                |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| `event_start`           | 事件开始帧，`event.id` 即该事件最终完整 Message 的 `id`，`event.type` 为事件类型（`message` / `reasoning`）；该帧不含 `content`，`object` 为 `message`，`status` 为 `in_progress` |
| `event_delta`           | 增量帧，`event_id` 对应 `event_start` 的 `event.id`；`message` 的新增片段在 `delta.content`，`reasoning` 的新增思考文本在 `delta.reasoning`；`delta.index` 为内容块序号         |
| `message` / `reasoning` | 事件结束时下发的完整 Message（`object: "message"`、`status: "completed"`），`content` 为聚合后的完整内容，与未开启增量时一致                                                       |

  `event_delta` 帧字段：

  <div className="rkb-api-group">
    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>type</code></div>

      恒为 `event_delta`
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>object</code></div>

      恒为 `content`
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>status</code></div>

      恒为 `in_progress`
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>event\_id</code></div>

      所属事件 ID，等于 `event_start` 的 `event.id`，也等于最终完整 Message 的 `id`；用于将增量帧归并到对应事件
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>delta.type</code></div>

      `message` 为 `content_delta`，`reasoning` 为 `reasoning_delta`
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>delta.index</code></div>

      内容块在 `content` 数组中的序号
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>delta.content</code></div>

      `message` 本次新增的 ContentBlock 片段，如 `{"type":"text","text":"…"}`
    </div>

    <div className="rkb-api-field">
      <div className="rkb-api-field-head"><code>delta.reasoning</code></div>

      `reasoning` 本次新增的思考文本片段
    </div>
  </div>

  示例流（`reasoning` 与 `message` 均开启增量）：

  ```text
  : connected

  event: message
  data: {"object":"message","status":"completed","id":"sevt_status_running_xxx","type":"session_status","content":[{"type":"data","data":{"session_status":"running"}}]}

  event: message
  data: {"type":"event_start","event":{"id":"msg_reasoning_xxx","type":"reasoning"},"object":"message","status":"in_progress"}

  event: message
  data: {"type":"event_delta","event_id":"msg_reasoning_xxx","delta":{"type":"reasoning_delta","index":0,"reasoning":"先拆分为两个子数组，"},"object":"content","status":"in_progress"}

  event: message
  data: {"type":"event_delta","event_id":"msg_reasoning_xxx","delta":{"type":"reasoning_delta","index":0,"reasoning":"再合并有序子数组。"},"object":"content","status":"in_progress"}

  event: message
  data: {"object":"message","status":"completed","id":"msg_reasoning_xxx","role":"assistant","type":"reasoning","content":[{"type":"text","text":"先拆分为两个子数组，再合并有序子数组。"}]}

  event: message
  data: {"type":"event_start","event":{"id":"msg_answer_xxx","type":"message"},"object":"message","status":"in_progress"}

  event: message
  data: {"type":"event_delta","event_id":"msg_answer_xxx","delta":{"type":"content_delta","index":0,"content":{"type":"text","text":"快速排序是一种分治算法："}},"object":"content","status":"in_progress"}

  event: message
  data: {"type":"event_delta","event_id":"msg_answer_xxx","delta":{"type":"content_delta","index":0,"content":{"type":"text","text":"先拆分，再合并。"}},"object":"content","status":"in_progress"}

  event: message
  data: {"object":"message","status":"completed","id":"msg_answer_xxx","role":"assistant","type":"message","content":[{"type":"text","text":"快速排序是一种分治算法：先拆分，再合并。"}]}

  event: message
  data: {"object":"message","status":"completed","id":"sevt_status_idle_xxx","type":"session_status","content":[{"type":"data","data":{"session_status":"idle","stop_reason":{"type":"end_turn"}}}]}
  ```

  <Note>拼接文本时按 `event_id` + `delta.index` 顺序累加各 `event_delta` 的 `delta.content`（`message`）或 `delta.reasoning`（`reasoning`）；事件结束时下发的完整 Message 携带聚合后的完整内容，可用于校验。`reasoning` 事件可能不含 `event_delta`，此时以完整 Message 为准。</Note>
</div>
