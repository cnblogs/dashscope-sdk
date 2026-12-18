> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列举已有会话

> 分页列举指定托管 Agent 的会话，用于选择已有会话继续对话。

<meta property="og:title" content="列举已有会话" />

## 前提 <span id="h-sbxapi-agent-session-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-session-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/instances/\{instanceId}/sessions</code></div>

  分页查回指定托管 Agent 的会话，供选择旧会话继续对话。SDK 方法：`agent.listSessions(...)`、`agents().listSessions(...)`；`agents().session(sessionId)` 仅按 ID 构造 Handle，不发送 HTTP 请求。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-session-list-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instanceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          指定托管 Agent。查询列表不要求实例处于 `READY`，但续聊仍要求实例可用。
        </div>
      </div>

      ## 查询参数 <span id="h-sbxapi-agent-session-list-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          单页条数，范围 1-100，默认 50；一次只返回一页。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cursor</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页返回的 `next_cursor`，最多 256 个字符；省略表示首页。使用同一身份、同一资源集合及同一父资源返回的游标。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-session-list-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items</code><span className="rkb-api-type">array\<object></span></div>

          本页会话，空集合返回 `[]`；按资源登记顺序倒序返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.next\_cursor</code><span className="rkb-api-type">string</span></div>

          仅存在下一页时返回；最后一页省略。SDK `nextCursor()` 在无下一页时返回 `null`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].session\_id</code><span className="rkb-api-type">string</span></div>

          会话 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].instance\_id</code><span className="rkb-api-type">string</span></div>

          会话所属托管 Agent ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.items\[].created\_at</code><span className="rkb-api-type">string</span></div>

          ISO 8601 资源登记时间。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-session-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/instances/ai_example/sessions?limit=50" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentHandle;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentPage;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentSessionInfo;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.SessionHandle;

        AgentHandle agent = client.agents().connect("ai_example");
        AgentPage<AgentSessionInfo> page = agent.listSessions(50, null);
        SessionHandle session = client.agents().session(page.items().get(0).sessionId());
        ```

        ```python Python
        agent = client.agents.connect("ai_example")
        page = agent.list_sessions(limit=50)
        session = client.agents.session(page.items[0].session_id)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-session-list-resp-eg" />

      HTTP 200 返回会话列表：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "items": [
            {
              "session_id": "as_example",
              "instance_id": "ai_example",
              "created_at": "2026-11-19T12:00:00Z"
            }
          ]
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  示例为最后一页，没有 `next_cursor`。列表不包含 Prompt、正文或原生会话 ID。列表项未设置 `state`，SDK `AgentSessionInfo.state()` 可能为 `null`。`agents().session(sessionId)` 只构造 Handle，不发送 HTTP 请求。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
