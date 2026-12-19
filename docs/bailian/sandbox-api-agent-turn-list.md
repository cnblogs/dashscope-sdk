> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列举会话的 Turn

> 分页查询会话中的轮次元数据，返回 Turn ID、状态和创建时间。

<meta property="og:title" content="列举会话的 Turn" />

## 前提 <span id="h-sbxapi-agent-turn-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-turn-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions/\{sessionId}/turns</code></div>

  分页查询会话中的轮次元数据。列表只返回轮次 ID、状态和创建时间，正文与停止原因通过单轮详情读取。SDK 用 `session.listTurns([limit, cursor])` 查询，返回 `AgentPage<AgentTurnInfo>`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-turn-list-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sessionId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          目标托管会话 ID，按会话归属查询。
        </div>
      </div>

      ## 查询参数 <span id="h-sbxapi-agent-turn-list-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页返回的轮次数量，取值范围 1–100，默认 50。一次只返回一页。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cursor</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标，最多 256 个字符。使用同一身份、同一资源集合及同一父资源返回的 `next_cursor`；省略时返回首页。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-turn-list-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时返回 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items</code><span className="rkb-api-type">array\<object></span></div>

          本页轮次。空集合返回 `[]`，按创建时间倒序返回。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.items\[].turn\_id</code><span className="rkb-api-type">string</span></div>

              轮次 ID，用于查询 Turn 详情。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.items\[].session\_id</code><span className="rkb-api-type">string</span></div>

              所属托管会话 ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.items\[].instance\_id</code><span className="rkb-api-type">string</span></div>

              所属托管 Agent ID。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.items\[].status</code><span className="rkb-api-type">string</span></div>

              轮次当前状态：`ACCEPTED`、`RUNNING`、`CANCEL_REQUESTED`、`SUCCEEDED`、`CANCELLED`、`FAILED`、`UNKNOWN`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.items\[].created\_at</code><span className="rkb-api-type">string</span></div>

              创建时间，ISO 8601 格式。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.items\[].error</code><span className="rkb-api-type">object</span></div>

              存在错误信息时出现。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>data.items\[].error.code</code><span className="rkb-api-type">string</span></div>

                  业务错误码。
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>data.items\[].error.message</code><span className="rkb-api-type">string</span></div>

                  错误说明。
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.next\_cursor</code><span className="rkb-api-type">string</span></div>

          下一页游标，仅存在下一页时出现；最后一页省略。SDK `nextCursor()` 在无下一页时返回 `null`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-turn-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/sessions/as_example/turns?limit=1" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentPage;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentTurnInfo;

        AgentPage<AgentTurnInfo> page = client.agents()
                .session("as_example")
                .listTurns(1, null);
        for (AgentTurnInfo turn : page.items()) {
            System.out.println(turn.turnId() + " " + turn.status());
        }
        ```

        ```python Python
        page = client.agents.session("as_example").list_turns(limit=1)
        for turn in page.items:
            print(turn.turn_id, turn.status)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-turn-list-resp-eg" />

      HTTP 200 返回一页轮次元数据：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "items": [
            {
              "turn_id": "ar_example",
              "session_id": "as_example",
              "instance_id": "ai_example",
              "status": "SUCCEEDED",
              "created_at": "2026-11-19T12:01:00Z"
            }
          ]
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  列表不返回 `input`、`output`、逐段事件、`schema_version`、`output_status` 或 `stop_reason`。轮次结果通过[查询 Turn 详情与结果](/zh/model-studio/sandbox-api-agent-turn-get)读取，逐段事件通过事件订阅读取。`error` 仅在存在错误信息时出现，不保证包含完整错误。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
