> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Deployment Run

> 获取单个 Deployment Run 的详细信息。

<meta property="og:title" content="获取 Deployment Run" />

## 前提 <span id="h-get-run-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-get-run-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/deployment\_runs/{deployment_run_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-get-run-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_run\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Deployment Run ID
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-get-run-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/deployment_runs/drun_xxx" \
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
        ## 响应字段 <span id="h-get-run-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Deployment Run ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定值 deployment\_run
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deployment\_id</code><span className="rkb-api-type">string</span></div>

          Deployment ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          关联的 Agent
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string | null</span></div>

          异步 Session 创建完成前为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>trigger\_source</code><span className="rkb-api-type">string</span></div>

          触发来源，例如 manual 或 schedule
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          资源状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>error</code><span className="rkb-api-type">object | null</span></div>

          错误信息，仅运行失败时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>started\_at</code><span className="rkb-api-type">string</span></div>

          ISO 8601 时间戳
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>finished\_at</code><span className="rkb-api-type">string | null</span></div>

          运行结束时间；未结束时为 null
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识，排查问题时附带
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-get-run-resp" />

      ```json
      {
        "id": "drun_xxx",
        "type": "deployment_run",
        "deployment_id": "depl_xxx",
        "agent": {
          "id": "agent_xxx",
          "version": 13
        },
        "session_id": "sesn_xxx",
        "trigger_source": "manual",
        "status": "succeeded",
        "error": null,
        "started_at": "2026-07-28T02:00:00Z",
        "finished_at": "2026-07-28T02:03:00Z",
        "request_id": "req_xxx"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-get-run-err" />

| **状态码** | **错误码**                    | **说明**                                 |
| ------- | -------------------------- | -------------------------------------- |
| 400     | `InvalidParameter`         | Required parameter missing or invalid. |
| 401     | `InvalidApiKey`            | Invalid API-key provided.              |
| 404     | `DEPLOYMENT_RUN_NOT_FOUND` | Deployment run not found.              |
