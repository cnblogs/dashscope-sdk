> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 撤回等待消息

> 撤回等待中的消息，撤回后不进入模型输入，事件历史仍保留用于追溯。

<meta property="og:title" content="撤回等待消息" />

## 前提 <span id="h-sid-prereq" />

已创建会话且存在等待消息。通过[查询等待队列](/zh/model-studio/session-inbox-get)获取待撤回消息的 `event_id`。

## 接口 <span id="h-sid-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/sessions/\{session\_id}/inbox/events/\{event\_id}</code></div>

  撤回等待中的消息。撤回后消息不再进入模型输入，事件历史仍保留该消息用于追溯。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sid-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          待撤回消息 ID，从查询等待队列接口获取
        </div>
      </div>

      ## 响应字段 <span id="h-sid-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识；响应仅包含 `request_id`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sid-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/sessions/sesn_xxx/inbox/events/sevt_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sid-resp" />

      ```json
      {
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 说明 <span id="h-sid-notes" />

- session 不存在或无权限、event\_id 不存在、消息已 canceled，均按幂等成功返回 200。
- 只允许撤回 `pending + next_turn` 消息；已引导、已派发或非用户消息返回 409，不能撤回。
- 撤回不需要 `expected_version`；撤回后队列中其他消息的顺序不变。
