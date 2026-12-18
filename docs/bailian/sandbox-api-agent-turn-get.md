> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 Turn 详情与结果

> 读取指定 Turn 的状态、已接收正文、停止原因和错误。

<meta property="og:title" content="查询 Turn 详情与结果" />

## 前提 <span id="h-sbxapi-agent-turn-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-turn-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/turns/\{turnId}</code></div>

  读取单轮的状态、已接收正文、停止原因和错误。SDK 用 `agents().turn(turnId)` 构造句柄，`get()` 查询一次，`awaitResult(wait)` 轮询到终态。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-turn-get-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>turnId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          轮次 ID，来自轮次列表的 `turn_id` 或 `TurnHandle.id()`；所属实例须仍可用。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-agent-turn-get-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>wait</code><span className="rkb-api-type">duration</span><span className="rkb-api-required">调用 awaitResult 时必填</span></div>

          本地总等待预算，需大于 0。只控制 SDK 轮询，不作为远端执行期限发送。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-turn-get-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时返回 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.turn\_id</code><span className="rkb-api-type">string</span></div>

          轮次 ID，始终返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          所属托管 Agent ID，始终返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.session\_id</code><span className="rkb-api-type">string</span></div>

          所属会话 ID，始终返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.status</code><span className="rkb-api-type">string</span></div>

          轮次状态：`ACCEPTED`、`RUNNING`、`CANCEL_REQUESTED`、`SUCCEEDED`、`CANCELLED`、`FAILED`、`UNKNOWN`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.schema\_version</code><span className="rkb-api-type">integer</span></div>

          结果快照版本，正常为 `1`；仅返回元数据或 `UNKNOWN` 结果时可省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.sandbox\_id</code><span className="rkb-api-type">string</span></div>

          结果快照关联的 Sandbox ID，仅作结果元数据，不作为普通 Harness Sandbox API 的 `sandboxID`；仅返回元数据或 `UNKNOWN` 结果时可省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.output</code><span className="rkb-api-type">array\<object></span></div>

          已接收正文，初始为一个空文本块；历史尚未建立且仅返回元数据时可省略。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.output\[].type</code><span className="rkb-api-type">string</span></div>

              内容块类型，当前为 `text`。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.output\[].text</code><span className="rkb-api-type">string</span></div>

              已接收文本或终态完整文本，可以为空。SDK `text()` 拼接 `type=text` 的文本块。
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.output\_status</code><span className="rkb-api-type">string</span></div>

          非终态为 `partial`；仅返回 `ACCEPTED` 元数据时可省略。终态为 `complete`、`truncated`、`refused`、`partial` 或 `unknown`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.stop\_reason</code><span className="rkb-api-type">string</span></div>

          已确认终态时出现，可能为 `end_turn`、`cancelled`、`max_tokens`、`max_turn_requests`、`refusal`、`native_error`、`not_dispatched`；非终态与 `UNKNOWN` 不保证返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.events\_end\_seq</code><span className="rkb-api-type">long</span></div>

          终态且事件边界确定时出现，表示该 Turn 的结束事件序号；非终态省略。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error</code><span className="rkb-api-type">object</span></div>

          发生错误或结果未确认时出现；正常成功结果省略。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.error.code</code><span className="rkb-api-type">string</span></div>

              业务错误码。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>data.error.message</code><span className="rkb-api-type">string</span></div>

              错误说明。
            </div>
          </div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-turn-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/turns/ar_example" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.TurnHandle;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.TurnResult;
        import java.time.Duration;

        TurnHandle turn = client.agents().turn("ar_example");
        TurnResult result = turn.get();
        System.out.println(result.status() + " " + result.text());

        TurnResult finalResult = turn.awaitResult(Duration.ofMinutes(3));
        ```

        ```python Python
        turn = client.agents.turn("ar_example")
        result = turn.get()
        print(result.status, result.text)

        final_result = turn.wait(timeout=180)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-turn-get-resp-eg" />

      HTTP 200 返回单轮结果：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "schema_version": 1,
          "instance_id": "ai_example",
          "sandbox_id": "sandbox_example",
          "session_id": "as_example",
          "turn_id": "ar_example",
          "status": "SUCCEEDED",
          "output": [
            {
              "type": "text",
              "text": "OK"
            }
          ],
          "output_status": "complete",
          "stop_reason": "end_turn",
          "events_end_seq": 6
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  `RUNNING`、`CANCEL_REQUESTED` 等非终态返回已接收文本，`output_status` 为 `partial`，并省略 `stop_reason` 和 `events_end_seq`。`UNKNOWN` 表示结果未确认，返回已确认接收的正文、`output_status:"unknown"` 和 `error`，不表示模型执行失败，也不代表可以安全重发。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
