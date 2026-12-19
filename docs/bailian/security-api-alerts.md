> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询告警列表

> 查询安全告警列表，游标分页。支持按风险等级、处置状态、资产类型等条件筛选。

<meta property="og:title" content="查询告警列表" />

## 前提 <span id="h-secapi-alerts-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/security-api-overview)。

## 接口 <span id="h-secapi-alerts-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agent\_logs</code></div>

  查询安全告警列表，游标分页。支持按风险等级、处置状态、资产类型等条件筛选。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-secapi-alerts-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>current\_page</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          当前页码，默认 1
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页条数，默认 20
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_level</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          风险等级筛选：`high` / `medium` / `low`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          处置状态筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status\_list</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          处置状态批量筛选（多值）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          风险名称筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>app\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          应用名称筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>asset\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          资产类型筛选：`agent` / `tool` / `skill` / `knowledge_base` / `memory` / `channel`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vendor</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          厂商筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order\_by</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序字段，默认 `check_time`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向：`asc` / `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>lang</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          语言：`zh` / `en`
        </div>
      </div>

      ## 响应字段 <span id="h-secapi-alerts-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>stats</code><span className="rkb-api-type">object</span></div>

          统计数据：`total` 总数，`high` / `medium` / `low` 按等级分组数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          告警列表，列表项字段见下表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">integer</span></div>

          游标页码，末页返回 `null`
        </div>
      </div>

      列表项字段：

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>alert\_id</code><span className="rkb-api-type">string</span></div>

          告警 ID，纯数字，用于查询详情
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_level</code><span className="rkb-api-type">string</span></div>

          风险等级：`high` / `medium` / `low`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_name</code><span className="rkb-api-type">string</span></div>

          风险名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_desc</code><span className="rkb-api-type">string</span></div>

          风险描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>asset\_type</code><span className="rkb-api-type">string</span></div>

          资产类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>asset\_name</code><span className="rkb-api-type">string</span></div>

          资产名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>app\_id</code><span className="rkb-api-type">string</span></div>

          应用 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>app\_name</code><span className="rkb-api-type">string</span></div>

          应用名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_name</code><span className="rkb-api-type">string</span></div>

          Agent 名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          处置状态：`unhandled` / `handling` / `intercepted` 等
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span></div>

          来源：`aiguard` / `Agent-Runtime-Guard` / `cspm` 等
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>check\_time</code><span className="rkb-api-type">string</span></div>

          检查时间，毫秒时间戳字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>handle\_time</code><span className="rkb-api-type">string</span></div>

          处置时间，毫秒时间戳字符串
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-secapi-alerts-eg" />

      ```bash
      curl -X GET "$BASE_URL/agent_logs?current_page=1&page_size=20&risk_level=high&order_by=check_time&order=desc&lang=zh" \
        -H "Authorization: Bearer $BAILIAN_API_KEY"
      ```

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/security`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-secapi-alerts-resp-eg" />

      ```json
      {
        "success": true,
        "data": {
          "stats": {"total": 15, "high": 3, "medium": 7, "low": 5},
          "data": [
            {
              "alert_id": "4289016",
              "risk_level": "high",
              "risk_name": "提示词注入攻击",
              "risk_desc": "提示词泄漏，请求已被拦截",
              "asset_type": "agent",
              "asset_name": "demo_agent",
              "app_id": "app-1001",
              "app_name": "demo_application",
              "agent_name": "demo_agent",
              "status": "intercepted",
              "source": "Agent-Runtime-Guard",
              "check_time": "1788365324000",
              "handle_time": null
            }
          ],
          "next_page": null
        }
      }
      ```
    </div>
  </div>
</div>
