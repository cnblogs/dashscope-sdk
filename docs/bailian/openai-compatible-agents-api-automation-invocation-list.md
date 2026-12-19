> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Invocations

> 分页列出指定 Automation 的交付记录。

<meta property="og:title" content="列出 Invocations" />

## 接口

<strong>GET</strong> `/agents/automations/{automation_id}/invocations`

列出指定计划已经创建的交付记录，不枚举未来的计划时间。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/automations/{automation_id}/invocations</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>automation\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Automation ID
        </div>

        ## 查询参数

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20，范围 1–100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页最后一条资源 ID；不包含游标项
        </div>

        只支持上述三个查询参数。翻页时沿用相同的 `automation_id` 和 `order`，将上一页的 `last_id`（`ainv_` 开头）作为 `after`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash
      curl -sS "$BASE_URL/agents/automations/auto_xxx/invocations?limit=20&order=desc" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1"
      ```
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          Invocation 对象列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          当页首条资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          当页末条资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否还有下一页
        </div>

        Invocation 对象字段见 [Automations](/zh/model-studio/openai-compatible-agents-api-automation-overview#h-oa-automation-invocation-object)。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "ainv_xxx",
            "object": "agent.automation.invocation",
            "automation_id": "auto_xxx",
            "created_at": 1796000060,
            "source": {"type": "manual"},
            "scheduled_at": null,
            "session_id": "sess_xxx",
            "status": "completed",
            "skip_reason": null,
            "error": null
          }
        ],
        "first_id": "ainv_xxx",
        "last_id": "ainv_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码

| HTTP 状态码 | 错误类型 / 错误码                                        | 说明                    |
| -------- | ------------------------------------------------- | --------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 查询参数不合法               |
| `404`    | `not_found_error` / `not_found_error`             | Automation 或游标不存在、不可见 |
