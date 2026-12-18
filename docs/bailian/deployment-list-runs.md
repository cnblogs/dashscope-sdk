> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Deployment Runs

> 分页列出指定 Deployment 的执行记录。

<meta property="og:title" content="列出 Deployment Runs" />

## 前提 <span id="h-list-runs-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-list-runs-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/deployments/{deployment_id}/runs</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-list-runs-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Deployment ID
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-list-runs-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          分页大小，最大 100，默认 `20`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-list-runs-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/deployments/depl_xxx/runs?limit=20" \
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
        ## 响应字段 <span id="h-list-runs-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<object></span></div>

          部署执行对象数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].id</code><span className="rkb-api-type">string</span></div>

          Deployment Run ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].type</code><span className="rkb-api-type">string</span></div>

          固定为 `deployment_run`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].deployment\_id</code><span className="rkb-api-type">string</span></div>

          关联 Deployment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].agent</code><span className="rkb-api-type">object</span></div>

          关联 Agent；包含 `id` 和 `version`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].session\_id</code><span className="rkb-api-type">string | null</span></div>

          Session ID；异步会话创建完成前为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].trigger\_source</code><span className="rkb-api-type">string</span></div>

          触发来源：`manual` 或 `schedule`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].status</code><span className="rkb-api-type">string</span></div>

          运行状态：`running`、`succeeded` 或 `failed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].error</code><span className="rkb-api-type">object | null</span></div>

          错误信息；仅运行失败时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].started\_at</code><span className="rkb-api-type">string</span></div>

          运行开始时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data\[].finished\_at</code><span className="rkb-api-type">string | null</span></div>

          运行结束时间，ISO 8601；运行中为 `null`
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
      ## 响应示例 <span id="h-list-runs-resp" />

      响应包含 `data`（部署执行对象数组）与 `next_page`（下一页游标，无更多数据时为 `null`）。

      ```json
      {
        "data": [
          {
            "id": "drun_xxx",
            "type": "deployment_run",
            "deployment_id": "depl_xxx",
            "agent": {
              "id": "agent_xxx",
              "version": 13
            },
            "session_id": "sesn_xxx",
            "trigger_source": "schedule",
            "status": "succeeded",
            "error": null,
            "started_at": "2026-07-28T01:00:00Z",
            "finished_at": "2026-07-28T01:05:00Z",
            "request_id": "req_xxx"
          }
        ],
        "next_page": null
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-list-runs-err" />

| **状态码** | **错误码**            | **说明**                                 |
| ------- | ------------------ | -------------------------------------- |
| 400     | `InvalidParameter` | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`    | Invalid API-key provided.              |
