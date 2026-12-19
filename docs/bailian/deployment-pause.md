> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 暂停 Deployment

> 暂停指定 Deployment，停止定时触发。

<meta property="og:title" content="暂停 Deployment" />

## 前提 <span id="h-pause-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-pause-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/deployments/{deployment_id}/pause</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-pause-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Deployment ID
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-pause-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/deployments/depl_xxx/pause" \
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
        ## 响应字段 <span id="h-pause-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Deployment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `deployment`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          Deployment 名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          Deployment 用途说明
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          关联 Agent 在锁定版本的快照
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

          关联 Environment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>schedule</code><span className="rkb-api-type">object</span></div>

          定时触发配置。暂停后 `next_run_at` 为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>initial\_events</code><span className="rkb-api-type">array\<object></span></div>

          触发时发送给 Agent 的初始事件
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array\<object></span></div>

          挂载的文件资源
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array\<string></span></div>

          关联 Vault ID 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          此操作后固定为 `paused`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>paused\_reason</code><span className="rkb-api-type">object</span></div>

          暂停原因
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string | null</span></div>

          归档时间，未归档时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-pause-resp" />

      ```json
      {
        "id": "depl_xxx",
        "type": "deployment",
        "name": "每日订单汇总",
        "status": "paused",
        "agent": {
          "id": "agent_xxx",
          "version": 12
        },
        "environment_id": "env_xxx",
        "schedule": {
          "type": "cron",
          "expression": "0 9 * * 1-5",
          "timezone": "Asia/Shanghai",
          "last_run_at": null,
          "next_run_at": null
        },
        "initial_events": [
          {
            "type": "message",
            "role": "user",
            "content": [
              {
                "type": "text",
                "text": "汇总昨日订单数据"
              }
            ]
          }
        ],
        "resources": [],
        "vault_ids": [],
        "metadata": {},
        "paused_reason": {
          "type": "manual"
        },
        "archived_at": null,
        "created_at": "2026-07-28T01:00:00Z",
        "updated_at": "2026-07-28T01:00:00Z",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-pause-err" />

| **状态码** | **错误码**                     | **说明**                                 |
| ------- | --------------------------- | -------------------------------------- |
| 400     | `InvalidParameter`          | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`             | Invalid API-key provided.              |
| 409     | `DEPLOYMENT_STATE_CONFLICT` | Cannot pause an archived deployment.   |
