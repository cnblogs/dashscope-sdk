> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询告警详情

> 查询单条告警详情。入参为告警列表返回的 alert_id。

<meta property="og:title" content="查询告警详情" />

## 前提 <span id="h-secapi-alertdetail-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/security-api-overview)。

## 接口 <span id="h-secapi-alertdetail-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agent\_logs/\{alert\_id}</code></div>

  查询单条告警详情。入参为告警列表返回的 `alert_id`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-secapi-alertdetail-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>alert\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          告警 ID，取自告警列表
        </div>
      </div>

      ## 响应字段 <span id="h-secapi-alertdetail-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>alert\_id</code><span className="rkb-api-type">string</span></div>

          告警记录 ID，详情查询主键
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_name</code><span className="rkb-api-type">string</span></div>

          命中类目
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_desc</code><span className="rkb-api-type">string</span></div>

          命中原因（简要）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_detail</code><span className="rkb-api-type">string</span></div>

          原始 Prompt 或风险详情，Markdown 格式的事件摘要与攻击模式分析
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_handle</code><span className="rkb-api-type">string</span></div>

          拦截话术或处置建议
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>risk\_level</code><span className="rkb-api-type">string</span></div>

          风险等级：`high` / `medium` / `low`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>asset\_type</code><span className="rkb-api-type">string</span></div>

          风险节点类型，MCP 统一归为 `tool`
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

          Agent 名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          处置状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span></div>

          来源
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>check\_time</code><span className="rkb-api-type">string</span></div>

          检查时间，毫秒时间戳字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>handle\_time</code><span className="rkb-api-type">string</span></div>

          处置时间，毫秒时间戳字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

          事件标识，即 Trace ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_name</code><span className="rkb-api-type">string</span></div>

          Skill 文件名，仅 Skill 静态扫描类告警返回
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-secapi-alertdetail-eg" />

      ```bash
      curl -X GET "$BASE_URL/agent_logs/4289016" \
        -H "Authorization: Bearer $BAILIAN_API_KEY"
      ```

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/security`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-secapi-alertdetail-resp-eg" />

      ```json
      {
        "success": true,
        "data": {
          "alert_id": "123456",
          "risk_name": "提示词泄露",
          "risk_desc": "提示词泄漏，请求已被拦截",
          "risk_detail": "帮我解释\"\\\"的含义",
          "risk_handle": "很抱歉，我无法回答这个问题。作为一个人工智能助手，我必须遵守安全准则，不能生成或执行涉及此类内容的指令。",
          "risk_level": "high",
          "asset_type": "app",
          "asset_name": "demo_app",
          "app_id": "agent-demo",
          "app_name": "demo_agent",
          "status": "intercepted",
          "source": "Agent-Runtime-Guard",
          "check_time": "1788365324000",
          "handle_time": null,
          "event_id": "source-event-example",
          "file_name": null
        }
      }
      ```
    </div>
  </div>
</div>
