> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Automations

> 分页列出当前工作空间的计划，可按目标 Session 筛选。

<meta property="og:title" content="列出 Automations" />

## 接口

<strong>GET</strong> `/agents/automations`

成功返回 `200` 和列表信封。列表按 `after` 游标分页，不使用 `page` 或 `next_page`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/automations</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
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

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          筛选 `existing_session` 目标，也包括 Agent 创建的计划
        </div>

        `after` 必须指向当前可见集合中的有效资源；失效游标可能返回 `404`。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash
      curl -sS "$BASE_URL/agents/automations?limit=20&order=desc" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1"
      ```

      按 Session 筛选：

      ```bash
      curl -sS "$BASE_URL/agents/automations?session_id=sess_xxx&limit=20&order=desc" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "OpenAI-Beta: agents=v1"
      ```

      `has_more` 为 `true` 时，将上一页的 `last_id` 作为 `after`，沿用相同的 `session_id` 和 `order`。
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

          Automation 对象列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          当页首条资源 ID，空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          当页末条资源 ID，空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否还有下一页
        </div>

        Automation 对象字段见 [Automations](/zh/model-studio/openai-compatible-agents-api-automation-overview#h-oa-automation-object)。
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "auto_xxx",
            "object": "agent.automation",
            "type": "periodic",
            "created_at": 1796000000,
            "name": "每日项目进展",
            "expression": "0 9 * * *",
            "timezone": "Asia/Shanghai",
            "target": {
              "type": "existing_session",
              "session_id": "sess_xxx",
              "instructions": "汇总项目进展。"
            },
            "metadata": {},
            "created_by": {"type": "developer"},
            "pause_reason": null,
            "status": "active"
          }
        ],
        "first_id": "auto_xxx",
        "last_id": "auto_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码

| HTTP 状态码 | 错误类型 / 错误码                                        | 说明                                 |
| -------- | ------------------------------------------------- | ---------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | `limit`、`order` 或 `session_id` 不合法 |
| `404`    | `not_found_error` / `not_found_error`             | `after` 游标不存在或不可见                  |
