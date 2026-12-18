> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询事件类型

> 返回当前支持订阅的 Webhook 事件类型。

<meta property="og:title" content="查询事件类型" />

## 接口 <span id="h-oa-webhook-event-types-api" />

成功返回 `200`。

API Key 的获取方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/webhook\_event\_types</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-webhook-event-types-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<string></span></div>

          支持的事件类型列表
        </div>

        <Note>
          不需要请求体，也不使用分页参数。
        </Note>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-webhook-event-types-example" />

      <CodeGroup>
        ```bash curl
        curl -sS "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1/webhook_event_types" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url="https://{workspace_id}.cn-beijing.maas.aliyuncs.com/compatible-api/v1",
        )

        types = client.webhooks.event_types.list()
        print(types.data)
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-oa-webhook-event-types-response-example" />

      ```json
      {
        "object": "list",
        "data": [
          "agent.session.created",
          "agent.session.action_required",
          "agent.session.in_progress",
          "agent.session.idle",
          "agent.session.failed",
          "agent.environment.ready",
          "agent.environment.failed",
          "agent.environment.suspended",
          "agent.environment.expired"
        ]
      }
      ```
    </div>
  </div>
</div>
