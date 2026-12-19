> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 发送 Event

> 向会话写入事件：用户消息、中断、工具审批、回填函数结果。请求体顶层字段为 input（事件数组，长度 1-50）和可选 delivery，事件对象可携带自定义 metadata。

<meta property="og:title" content="发送 Event" />

## 前提 <span id="h-ep-prereq" />

已创建会话，详见[创建 Session](/zh/model-studio/session-create)。

## 接口 <span id="h-ep-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions/\{session\_id}/events</code></div>
  请求体顶层字段为 `input`（事件数组，长度 1-50）和可选 `delivery`。每个事件至少含 `role` 与 `type`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-event-post-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      ## 请求体字段 <span id="h-ep-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>delivery</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          消息投递方式：`next_turn`（默认，队尾）或 `steer`（队首，有 active 轮立即注入）。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-required">必填</span></div>

          事件数组，长度 1-50；每个事件按 `type` 取对应结构

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              `user` 或 `tool`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              `message`、`interrupt`、`tool_approval_response`、`function_call_output`、`tool_call_output`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-required">条件必填</span></div>

              结构由 `type` 决定，详见[客户端事件类型](#h-ep-types)；ContentBlock 类型见 [ContentBlock](#h-ep-cb)
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>session\_thread\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              多 agent 时定向中断子线程（`interrupt`），或把工具回填路由到子 agent 线程（`function_call_output` / `tool_call_output`）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>is\_error</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              工具执行失败或被中断时为 `true`（`function_call_output` / `tool_call_output`）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              自由格式对象，键由调用方自定义，值支持字符串、数字、布尔、对象和数组；原样透传到响应回显、SSE 事件流和 `GET /events`，不参与模型输入；详见 [metadata](#h-ep-metadata)
            </div>
          </div>
        </div>
      </div>

      ## 客户端事件类型 <span id="h-ep-types" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>message</code><span className="rkb-api-type">object</span></div>

          发送消息，`role=user`，必填 `content`（ContentBlock 数组）。会话空闲时触发智能体进入 `running`；当前轮运行中发送时默认进入等待队列。投递方式由请求顶层 `delivery` 控制：`next_turn`（默认，队尾）或 `steer`（队首，有 active 轮立即注入）。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>interrupt</code><span className="rkb-api-type">object</span></div>

          中断当前轮，`role=user`，会话回到 `idle`；可选 `session_thread_id` 定向中断子线程。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tool\_approval\_response</code><span className="rkb-api-type">object</span></div>

          回应工具审批，`role=user`。`content` 为单个 `data` 块，`content[].data` 包含：

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>batch\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              审批批次 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              待裁决的工具调用 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>result</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              `allow` 或 `deny`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>deny\_message</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              仅 `deny` 时作为工具输出回传给模型
            </div>
          </div>

          同一请求内的多条响应必须属于同一个 `batch_id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>function\_call\_output</code><span className="rkb-api-type">object</span></div>

          回填自托管函数结果，`role=tool`。`content` 为单个 `data` 块，`content[].data` 包含：

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>call\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              工具调用 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>output</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              工具执行结果
            </div>
          </div>

          事件顶层可选 `is_error`、`session_thread_id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tool\_call\_output</code><span className="rkb-api-type">object</span></div>

          回填平台内置工具结果，结构同 `function_call_output`。
        </div>
      </div>

      `interrupt` 与普通 `message` 可在同一请求混发，语义为：先结束当前审批批次，再开始聊天。

      <Note>`tool_approval_response` 的 `batch_id` 与 `call_id` 共同标识一次审批（复合身份，且均非空），不能只按 `call_id` 匹配，也不得按 `call_id` 做会话级去重。工具审批仅支持主智能体，不支持在子智能体中使用。</Note>

      等待队列中的消息默认按 `next_turn` 在后续轮次依次执行；请求顶层设置 `delivery=steer` 时消息进入队首，有 active 轮时立即注入。当前轮运行中可通过[查询等待队列](/zh/model-studio/session-inbox-get)查询，并[编辑](/zh/model-studio/session-inbox-update)、[引导](/zh/model-studio/session-inbox-steer)或[撤回](/zh/model-studio/session-inbox-delete)等待消息。

      ## metadata：事件元数据 <span id="h-ep-metadata" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          事件对象可选顶层字段 `metadata`（object），用于携带自由格式的自定义键值对；没有固定子字段，键为字符串，键名由调用方自定义，值支持字符串、数字、布尔、对象和数组。`metadata` 会随事件原样透传到 POST 响应回显、SSE 事件流和 GET `/events` 查询结果，供调用方或前端读取；不参与模型输入，模型只读取事件的 `content`。在 `GET /events` 查询中，未携带 `metadata` 的事件该字段为 `null`。
        </div>
      </div>

      <Note>Java SDK 的 `metadata` 参数为 `Map<String, String>`，只能传字符串值。示例使用 Python SDK 1.27.7、Java SDK 2.23.2，Java 的 `Map.of` 需要 JDK 9 及以上。</Note>

      ## ContentBlock：消息内容 <span id="h-ep-cb" />

      `content` 是 ContentBlock 数组。每个块按 `type` 区分，必须严格选其中一种载体。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>text</code><span className="rkb-api-type">object</span></div>

          纯文本，使用 `text` 字段。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>image</code><span className="rkb-api-type">object</span></div>

          图片，使用 `image_url` 或 `file_id`（二选一）。图片进入模型视觉通道：公网 URL 或已上传文件 ID（解引用为临时 URL，仅本轮渲染、不持久化）。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>video</code><span className="rkb-api-type">object</span></div>

          视频，使用 `video_url` 或 `file_id`（二选一）。视频进入模型视觉通道：公网 URL 或已上传文件 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>audio</code><span className="rkb-api-type">object</span></div>

          音频，使用 `data` + `format` 或 `file_id`（二选一）。仅出现在服务端推送/响应中（作为工具输出附件），不能作为客户端输入发送。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file</code><span className="rkb-api-type">object</span></div>

          文件，使用 `file_id` + `filename`。已上传文件 ID，需携带 `filename`（用于沙箱路径与文件清单）。不支持 base64 输入。文件由平台物化到会话沙箱，模型按需读取；`file_id` 为持久化真相源。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">object</span></div>

          结构化数据（JSON），使用 `data` 字段。服务端状态事件也用此承载。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>refusal</code><span className="rkb-api-type">object</span></div>

          模型拒绝信息，仅出现在服务端推送中。
        </div>
      </div>

      ## 响应字段 <span id="h-ep-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          已受理事件的回显数组，与请求 `input` 顺序对齐；回显仅表示入队成功，不代表已被处理或裁决已生效

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

              对象类型，固定为 `message`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              服务端分配的消息 ID，格式 `msg_<ULID>`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

              服务端写入时间，ISO 8601
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>role</code><span className="rkb-api-type">string</span></div>

              事件角色，回显请求中的 `role`（`user` / `tool`）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              事件类型，回显请求中所发事件的 `type`（如发送 `message` 则回显 `message`，发送 `tool_approval_response` 则回显 `tool_approval_response`），并非固定为 `message`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              写入状态，固定为 `completed`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array\<object></span></div>

              ContentBlock 数组，结构同请求
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

              请求事件携带的 `metadata`，结构由请求决定，原样回显；仅当请求包含 `metadata` 时返回，不参与模型输入
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 示例：发送文本消息 <span id="h-ep-eg-msg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions/sesn_01K8ZQX3/events" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "input": [
              {
                "role": "user",
                "type": "message",
                "content": [
                  {"type": "text", "text": "分析 /mnt/session/uploads/sales.csv 中 Q3 的销售趋势"}
                ],
                "metadata": {"source": "sales-report", "trace_id": "1234"}
              }
            ]
          }'
        ```

        ```python Python
        client.sessions.events.send(
            "sesn_01K8ZQX3",
            events=[
                user_message(
                    "分析 /mnt/session/uploads/sales.csv 中 Q3 的销售趋势",
                    metadata={"source": "sales-report", "trace_id": "1234"},
                )
            ],
        )
        ```

        ```java Java
        client.sessions().events().send("sesn_01K8ZQX3",
            Collections.singletonList(
                ClientEvents.userMessage(
                    "分析 /mnt/session/uploads/sales.csv 中 Q3 的销售趋势",
                    null, // session_thread_id
                    Map.of("source", "sales-report", "trace_id", "1234"))));
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-ep-resp" />

      `200 OK` 返回写入成功的事件回显与请求 ID：

      ```json
      {
        "data": [
          {
            "object": "message",
            "id": "msg_8f2a1c...",
            "created_at": "2025-10-24T08:15:30.123Z",
            "role": "user",
            "type": "message",
            "status": "completed",
            "content": [{"type": "text", "text": "..."}],
            "metadata": {"source": "sales-report", "trace_id": "1234"}
          }
        ],
        "request_id": "req_01K8ZQX..."
      }
      ```

      <Note>200 仅表示事件入队成功，**不代表** agent 已开始处理或裁决已生效——尤其对 `tool_approval_response`，事件被受理不等于审批已裁决生效。实际处理结果需通过 SSE 事件流或后续 GET `/events` 观察。</Note>
    </div>
  </div>
</div>
