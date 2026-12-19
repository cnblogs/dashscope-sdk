> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询等待队列

> 查询会话的等待消息列表。消息默认按 next_turn 排队，delivery=steer 的消息进入队首并在有 active 轮时立即注入；可编辑、引导或撤回等待消息。

<meta property="og:title" content="查询等待队列" />

## 前提 <span id="h-sig-prereq" />

已创建会话，详见[创建 Session](/zh/model-studio/session-create)。`{session_id}` 形如 `sesn_xxx...`。

## 接口 <span id="h-sig-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/\{session\_id}/inbox</code></div>

  返回会话的等待消息列表。会话运行中发送的消息默认进入等待队列（`delivery=next_turn`），按到达顺序暂存，不打断当前轮；`delivery=steer` 的消息进入队首，有 active 轮时立即注入。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sig-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      ## 响应字段 <span id="h-sig-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items</code><span className="rkb-api-type">array\<object></span></div>

          等待消息列表，按到达顺序（`seq` 升序）排列
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].event\_id</code><span className="rkb-api-type">string</span></div>

          事件 ID，编辑、引导、撤回时使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].type</code><span className="rkb-api-type">string</span></div>

          消息类型，当前为 `message`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].content</code><span className="rkb-api-type">array\<object></span></div>

          消息正文的 ContentBlock 数组，结构同发送侧
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].status</code><span className="rkb-api-type">string</span></div>

          投递状态，等待列表中为 `pending`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].delivery</code><span className="rkb-api-type">string</span></div>

          投递方式，等待列表中为 `next_turn`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].version</code><span className="rkb-api-type">int</span></div>

          正文版本，初始为 0，每次成功编辑加 1
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].thread\_id</code><span className="rkb-api-type">string</span></div>

          消息所属 thread
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].seq</code><span className="rkb-api-type">long</span></div>

          消息到达顺序号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items\[].created\_at</code><span className="rkb-api-type">long</span></div>

          创建时间，epoch 毫秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sig-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions/sesn_xxx/inbox" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sig-resp" />

      ```json
      {
        "items": [
          {
            "event_id": "sevt_xxx",
            "type": "message",
            "content": [{"type": "text", "text": "先补测试"}],
            "status": "pending",
            "delivery": "next_turn",
            "version": 0,
            "thread_id": "thrd_xxx",
            "seq": 1,
            "created_at": 1797220956692
          }
        ],
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 说明 <span id="h-sig-notes" />

- 等待列表只包含可编辑、可引导、可撤回的 `pending + next_turn` 消息。
- 会话不存在或当前账号无权限时返回 HTTP 200 和空 `items`，不能据此区分会话不存在与队列为空。
- `created_at` 为 epoch 毫秒；`version` 用于编辑冲突校验。
