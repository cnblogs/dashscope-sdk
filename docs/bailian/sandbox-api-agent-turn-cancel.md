> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 取消 Turn

> 请求取消指定 Turn 并返回当前快照，最终状态以查询结果为准。

<meta property="og:title" content="取消 Turn" />

## 前提 <span id="h-sbxapi-agent-turn-cancel-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-turn-cancel-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/turns/\{turnId}/cancel</code></div>

  请求取消指定轮次并返回当前快照。取消请求是异步操作：`CANCEL_REQUESTED` 表示取消处理中，不等于已取消，最终状态以查询 Turn 的结果为准。SDK 用 `turn.cancel()` 请求取消并返回当前快照。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-turn-cancel-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>turnId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          目标对话轮次 ID；无业务请求 Body。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-turn-cancel-resp" />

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
      ## 请求示例 <span id="h-sbxapi-agent-turn-cancel-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/turns/ar_example/cancel" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.TurnHandle;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.TurnResult;
        import java.time.Duration;

        TurnHandle turn = client.agents().turn("ar_example");
        TurnResult result = turn.cancel();
        System.out.println(result.status());

        TurnResult finalResult = turn.awaitResult(Duration.ofMinutes(3));
        ```

        ```python Python
        turn = client.agents.turn("ar_example")
        result = turn.cancel()
        print(result.status)

        final_result = turn.wait(timeout=180)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-turn-cancel-resp-eg" />

      HTTP 202 表示取消尚未确认：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "schema_version": 1,
          "instance_id": "ai_example",
          "sandbox_id": "sandbox_example",
          "session_id": "as_example",
          "turn_id": "ar_example",
          "status": "CANCEL_REQUESTED",
          "output": [
            {
              "type": "text",
              "text": "已接收的部分文本"
            }
          ],
          "output_status": "partial"
        }
      }
      ```

      已确认取消时返回 `status:"CANCELLED"`、`output_status:"partial"`、`stop_reason:"cancelled"` 和 `events_end_seq`。若轮次先完成，也可能返回 `SUCCEEDED` 等其他终态。
    </div>
  </div>
</div>

<Note>
  HTTP 对 `SUCCEEDED`、`CANCELLED`、`FAILED`、`UNKNOWN` 终态返回 200，其余状态返回 202，两种状态使用同一响应结构。`cancel()` 返回当前快照，不会把 `CANCEL_REQUESTED` 当作已取消，需再次[查询 Turn 详情与结果](/zh/model-studio/sandbox-api-agent-turn-get)确认终态。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
