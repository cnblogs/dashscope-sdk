> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 引导等待消息

> 把等待消息注入当前对话，不打断模型或工具，不新建轮次。

<meta property="og:title" content="引导等待消息" />

## 前提 <span id="h-sis-prereq" />

已创建会话且存在等待消息。通过[查询等待队列](/zh/model-studio/session-inbox-get)获取 `event_id` 即可。

## 接口 <span id="h-sis-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions/\{session\_id}/inbox/events/\{event\_id}/steer</code></div>

  把等待消息注入当前对话：消息从等待列表移除，保留原 `event_id` 和 `created_at`；有 active 轮时立即注入当前轮，无 active 轮时放到队首（等价于最优先的 `next_turn`），不打断模型或工具，不新建轮次。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sis-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          待引导消息 ID，从查询等待队列接口获取
        </div>
      </div>

      ## 响应字段 <span id="h-sis-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

          被引导的消息 ID，保持原 ID 不变
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sis-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions/sesn_xxx/inbox/events/sevt_xxx/steer" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sis-resp" />

      ```json
      {
        "event_id": "sevt_xxx",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 说明 <span id="h-sis-notes" />

- 无请求体；不要传 `content`、`delivery` 或 `expected_version`（旧字段 `expected_turn_id` 也不再需要）。
- 引导成功表示消息已注入当前对话，不表示模型已处理。
- 有 active 轮时立即注入当前轮；无 active 轮时放到队首，等价于最优先的 `next_turn`。
- 无 409 状态冲突失败分支；session 或消息不存在/无权限时返回 404。同一 `event_id` 重复引导幂等成功，返回首次结果。
