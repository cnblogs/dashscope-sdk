> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 恢复 Deployment

> 将已暂停的 Deployment 恢复为活跃状态。

<meta property="og:title" content="恢复 Deployment" />

## 前提 <span id="h-unpause-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-unpause-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/deployments/{deployment_id}/unpause</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-unpause-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Deployment ID
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-unpause-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/deployments/depl_xxx/unpause" \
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
        ## 响应字段 <span id="h-unpause-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Deployment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定值 deployment
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          Deployment 名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          Deployment 描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          关联的 Agent
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

          关联的 Environment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>schedule</code><span className="rkb-api-type">object</span></div>

          定时触发配置
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>initial\_events</code><span className="rkb-api-type">array\<object></span></div>

          触发时发送给 Agent 的初始事件列表，1-50 项
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array\<object></span></div>

          挂载文件资源列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array\<string></span></div>

          关联的 Vault ID 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值对
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          资源状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>paused\_reason</code><span className="rkb-api-type">string | null</span></div>

          暂停原因，仅暂停状态时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string | null</span></div>

          归档时间；未归档时为 null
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

          本次请求的唯一标识，排查问题时附带
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-unpause-resp" />

      ```json
      {
        "id": "depl_xxx",
        "type": "deployment",
        "name": "Daily Report Generator",
        "description": "Generates daily sales reports",
        "agent": {
          "id": "agent_xxx",
          "version": 13
        },
        "environment_id": "env_xxx",
        "schedule": {
          "cron": "0 9 * * *"
        },
        "initial_events": [],
        "resources": [],
        "vault_ids": [],
        "metadata": {},
        "status": "active",
        "paused_reason": null,
        "archived_at": null,
        "created_at": "2026-07-20T10:00:00Z",
        "updated_at": "2026-07-28T02:00:00Z",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-unpause-err" />

| **状态码** | **错误码**                     | **说明**                                 |
| ------- | --------------------------- | -------------------------------------- |
| 400     | `InvalidParameter`          | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`             | Invalid API-key provided.              |
| 409     | `DEPLOYMENT_STATE_CONFLICT` | Cannot unpause an archived deployment. |
