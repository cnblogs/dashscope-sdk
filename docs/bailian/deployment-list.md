> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Deployment

> 分页查询 Deployment 列表，支持按 Agent、状态、关键词等条件筛选。

<meta property="og:title" content="列出 Deployment" />

## 前提 <span id="h-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/deployments</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          按 Agent ID 筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>keyword</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          按 ID 或名称模糊搜索
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          按状态筛选：`active` 或 `paused`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>include\_archived</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否包含已归档的 Deployment，默认 `false`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页返回数量，最大 100，默认 `20`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at\[gte]</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          创建时间下界，RFC 3339
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at\[lte]</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          创建时间上界，RFC 3339
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/deployments?agent_id=agent_xxx&keyword=data&status=active&include_archived=true&limit=20" \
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
        ## 响应字段 <span id="h-list-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          部署对象数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          Deployment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          固定为 `deployment`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].name</code><span className="rkb-api-type">string</span></div>

          Deployment 名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].description</code><span className="rkb-api-type">string</span></div>

          Deployment 用途说明
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].agent</code><span className="rkb-api-type">object</span></div>

          关联 Agent 在锁定版本的快照
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].environment\_id</code><span className="rkb-api-type">string</span></div>

          关联 Environment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].schedule</code><span className="rkb-api-type">object</span></div>

          定时触发配置
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].initial\_events</code><span className="rkb-api-type">array\<object></span></div>

          触发时发送给 Agent 的初始事件
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].resources</code><span className="rkb-api-type">array\<object></span></div>

          挂载的文件资源
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].vault\_ids</code><span className="rkb-api-type">array\<string></span></div>

          关联 Vault ID 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].status</code><span className="rkb-api-type">string</span></div>

          Deployment 状态：`active` 或 `paused`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].paused\_reason</code><span className="rkb-api-type">object | null</span></div>

          暂停原因；仅状态为 `paused` 时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].archived\_at</code><span className="rkb-api-type">string | null</span></div>

          归档时间，未归档时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].request\_id</code><span className="rkb-api-type">string</span></div>

          请求唯一标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string | null</span></div>

          下一页游标；无更多数据时为 `null`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-list-resp" />

      响应包含 `data`（部署对象数组）与 `next_page`（下一页游标，无更多数据时为 `null`）。

      ```json
      {
        "data": [
          {
            "id": "depl_xxx",
            "type": "deployment",
            "name": "每日订单汇总",
            "status": "active",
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
              "next_run_at": "2026-07-28T01:00:00Z"
            },
            "initial_events": [],
            "resources": [],
            "vault_ids": [],
            "metadata": {},
            "paused_reason": null,
            "archived_at": null,
            "created_at": "2026-07-28T01:00:00Z",
            "updated_at": "2026-07-28T01:00:00Z",
            "request_id": "req_xxx"
          }
        ],
        "next_page": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-err" />

| **状态码** | **错误码**            | **说明**                                 |
| ------- | ------------------ | -------------------------------------- |
| 400     | `InvalidParameter` | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`    | Invalid API-key provided.              |
