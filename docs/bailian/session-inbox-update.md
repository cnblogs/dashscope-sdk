> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 编辑等待消息

> 替换等待消息的完整正文，保持原消息 ID、创建时间和队列位置。

<meta property="og:title" content="编辑等待消息" />

## 前提 <span id="h-siu-prereq" />

已创建会话且存在等待消息。通过[查询等待队列](/zh/model-studio/session-inbox-get)获取待编辑消息的 `event_id` 和当前 `version`。

## 接口 <span id="h-siu-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions/\{session\_id}/inbox/events/\{event\_id}</code></div>

  替换等待消息的完整正文。编辑成功后消息保持原 `event_id`、`created_at` 和队列位置，`version` 加 1。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-siu-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          待编辑消息 ID，从查询等待队列接口获取
        </div>
      </div>

      ## 请求体 <span id="h-siu-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>expected\_version</code><span className="rkb-api-type">int</span><span className="rkb-api-required">必填</span></div>

          编辑基于的正文版本，必须等于当前 `version`，否则返回 409
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array\<object></span><span className="rkb-api-required">必填</span></div>

          编辑后的完整正文，非空 ContentBlock 数组，结构同[发送 Event](/zh/model-studio/event-post#h-ep-cb)，不是追加内容
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          内容块类型：`text`、`image`、`video`、`file`、`data`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].text</code><span className="rkb-api-type">string</span></div>

          文本内容，`type=text` 时使用；不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].image\_url</code><span className="rkb-api-type">string</span></div>

          图片地址，`type=image` 时使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].video\_url</code><span className="rkb-api-type">string</span></div>

          视频地址，`type=video` 时使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].file\_id</code><span className="rkb-api-type">string</span></div>

          文件 ID，`type=file` 或 `image` / `video` 时使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].filename</code><span className="rkb-api-type">string</span></div>

          文件名，`type=file` 时使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].data</code><span className="rkb-api-type">object</span></div>

          结构化数据，`type=data` 时使用
        </div>
      </div>

      ## 响应字段 <span id="h-siu-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

          被编辑的消息 ID，保持原 ID 不变
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">int</span></div>

          编辑后的新版本号，下一次编辑必须使用此版本
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-siu-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions/sesn_xxx/inbox/events/sevt_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "expected_version": 0,
            "content": [{"type": "text", "text": "先为登录失败场景补测试"}]
          }'
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-siu-resp" />

      ```json
      {
        "event_id": "sevt_xxx",
        "version": 1,
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 说明 <span id="h-siu-notes" />

- `expected_version` 必须等于查询返回的 `version`，否则返回 409。
- 版本不一致、消息已不可编辑、已撤回、已派发或不是用户消息时返回 409；编辑不改变投递方式。
- 缺少 `expected_version`、`content` 为空时返回 400；会话或消息不存在时返回 404。
