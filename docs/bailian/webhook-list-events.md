> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询指定 Webhook 的事件

> 按 event_id 倒序返回指定 Webhook 最近 7 天的投递事件，每个事件包含当前 Webhook 的 delivery 信息。没有匹配记录时返回空数组；Webhook 删除后，已有投递事件在 7 天保留期内仍可查询。

<meta property="og:title" content="查询指定 Webhook 的事件" />

## 前提 <span id="h-list-events-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-events-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/webhook\_endpoints/{id}/events</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-list-events-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Webhook ID，格式 wep\_\<ULID>
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-events-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20，范围 1～100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          不透明分页游标；首页不传，后续传上一页返回的 next\_page
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-events-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/webhook_endpoints/wep_01JXX7YQGPRPV1BZXA35QE7WDP/events?limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-list-events-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          事件对象数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          固定为 `event`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          事件 ID，格式 whe\_\<ULID>；同一事件的所有投递尝试使用相同外层 id
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].created\_at</code><span className="rkb-api-type">string</span></div>

          事件创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].data</code><span className="rkb-api-type">object</span></div>

          事件载荷
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].data.id</code><span className="rkb-api-type">string</span></div>

          资源标识；Thread 事件中为 Session 标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].data.type</code><span className="rkb-api-type">string</span></div>

          事件类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].data.workspace\_id</code><span className="rkb-api-type">string</span></div>

          工作空间 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].data.session\_thread\_id</code><span className="rkb-api-type">string</span></div>

          Thread 事件中为具体 Thread 标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery</code><span className="rkb-api-type">object</span></div>

          当前 Webhook 的投递信息
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery.webhook\_id</code><span className="rkb-api-type">string</span></div>

          Webhook ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery.status</code><span className="rkb-api-type">string</span></div>

          投递状态，如 `SUCCEEDED`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery.attempt\_count</code><span className="rkb-api-type">integer</span></div>

          投递尝试次数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery.delivery\_at</code><span className="rkb-api-type">string</span></div>

          投递开始时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery.finish\_at</code><span className="rkb-api-type">string</span></div>

          投递完成时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].delivery.failure\_reason</code><span className="rkb-api-type">string | null</span></div>

          失败原因；成功时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string | null</span></div>

          下一页游标，末页为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识，排查问题时附带
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-list-events-resp" />

      响应包含 `data`（Webhook对象数组）与 `next_page`（下一页游标，无更多数据时为 `null`）。

      ```json
      {
        "data": [
          {
            "type": "event",
            "id": "whe_01JXX8JY9BBM4BK4C2P7K3M3ZR",
            "created_at": "2026-08-06T10:30:21.123Z",
            "data": {
              "id": "sesn_xxx",
              "type": "session.thread_idled",
              "workspace_id": "ws_xxx",
              "session_thread_id": "sthread_xxx"
            },
            "delivery": {
              "webhook_id": "wep_01JXX7YQGPRPV1BZXA35QE7WDP",
              "status": "SUCCEEDED",
              "attempt_count": 1,
              "delivery_at": "2026-08-06T10:30:21.450Z",
              "finish_at": "2026-08-06T10:30:21.780Z",
              "failure_reason": null
            }
          }
        ],
        "next_page": null,
        "request_id": "8e1d16e4"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-events-err" />

| **状态码** | **错误码**    | **说明**                      |
| ------- | ---------- | --------------------------- |
| 400     | `11800016` | invalid webhook event query |
