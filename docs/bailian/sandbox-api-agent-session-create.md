> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 新建独立会话

> 在指定托管 Agent 实例中新建一个独立上下文的会话，返回会话 ID 和实例 ID。

<meta property="og:title" content="新建独立会话" />

## 前提 <span id="h-sbxapi-agent-session-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-session-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/instances/\{instanceId}/sessions</code></div>

  在同一个托管 Agent 实例中创建独立上下文，不增加 Sandbox 实例。SDK 方法：`agent.newSession()`；`agent.defaultSession()` 只读取已有默认会话的 Handle。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-session-create-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instanceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          目标托管 Agent 实例 ID。实例须为 `READY`，且没有进行中或未确认的实例操作。
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-agent-session-create-req" />

      请求体可省略或传空对象 `{}`，没有业务字段；传入额外键返回 422 `UNSUPPORTED_CAPABILITY`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Body</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          JSON 对象，默认为 `{}`。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-session-create-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.session\_id</code><span className="rkb-api-type">string</span></div>

          新建托管会话 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          所属托管 Agent ID，与路径中的实例一致。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-session-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/instances/ai_example/sessions" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{}'
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentHandle;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.SessionHandle;

        AgentHandle agent = client.agents().connect("ai_example");
        SessionHandle session = agent.newSession();
        ```

        ```python Python
        agent = client.agents.connect("ai_example")
        session = agent.new_session()
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-session-create-resp-eg" />

      HTTP 201 返回新建会话：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "session_id": "as_example",
          "instance_id": "ai_example"
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  新建会话与默认会话相互独立，切换会话不会重建 Sandbox。响应只包含 `session_id` 和 `instance_id`，不返回状态、创建时间或原生会话 ID。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
