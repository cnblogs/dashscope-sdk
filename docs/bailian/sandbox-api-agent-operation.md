> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询创建或释放操作

> 查询异步创建或释放 Operation 的进度、结果和错误，确认资源可用后再继续调用。

<meta property="og:title" content="查询创建或释放操作" />

## 前提 <span id="h-sbxapi-agent-operation-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。SDK 使用客户端 `apiKey(...)` 自动设置 `Authorization`。

## 接口 <span id="h-sbxapi-agent-operation-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/operations/\{operationId}</code></div>

  读取异步创建或释放 Operation 的当前快照，返回进度、结果和错误。

  SDK 使用 `agents().operation(id)` 构造操作句柄。`get()`、`getInfo()` 查询一次；`await()`、`awaitInfo()` 在本地等待到终态。`wait` 是 SDK 的本地总等待预算，不是 HTTP 参数。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-agent-operation-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>operationId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          创建或释放回执中的 Operation ID。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-operation-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时返回 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">object</span></div>

          Operation 业务对象。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.operation\_id</code><span className="rkb-api-type">string</span></div>

          异步创建或释放的 Operation ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          所属托管 Agent 实例 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.status</code><span className="rkb-api-type">string</span></div>

          操作状态：`PENDING`、`RUNNING`、`SUCCEEDED`、`FAILED`、`UNKNOWN`。不是 Turn 状态。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result</code><span className="rkb-api-type">object</span></div>

          操作成功后出现。创建与释放的结果结构不同。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.instance\_id</code><span className="rkb-api-type">string</span></div>

          创建成功和释放成功均返回。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.default\_session\_id</code><span className="rkb-api-type">string</span></div>

          仅创建成功：已建立的默认会话 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.template\_id</code><span className="rkb-api-type">string</span></div>

          仅创建成功：使用的个人模板 ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.template\_source</code><span className="rkb-api-type">string</span></div>

          仅创建成功：`CREATED` 表示本次创建模板，`REUSED` 表示按 `template_id` 复用。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.image\_name</code><span className="rkb-api-type">string</span></div>

          仅创建成功：解析后的官方目录显示名称。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.image\_url</code><span className="rkb-api-type">string</span></div>

          仅创建成功：实际选择的完整镜像 URL。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error</code><span className="rkb-api-type">object</span></div>

          失败或结果未确认时出现。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error.code</code><span className="rkb-api-type">string</span></div>

          业务错误码。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error.message</code><span className="rkb-api-type">string</span></div>

          错误说明。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error.phase</code><span className="rkb-api-type">string</span></div>

          启动失败时可出现：`create_template`、`allocate_sandbox` 或 `start_harness`；释放错误不带此字段。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-operation-eg" />

      <CodeGroup>
        ```bash curl
        curl "$BASE_URL/operations/op_example" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentOperationInfo;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.OperationHandle;
        import java.time.Duration;

        OperationHandle operation = client.agents().operation("op_example");
        AgentOperationInfo current = operation.getInfo();
        AgentOperationInfo done = operation.awaitInfo(Duration.ofSeconds(60));
        ```

        ```python Python
        operation = client.agents.operation("op_example")
        current = operation.get()
        done = operation.wait(timeout=60)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-agent-operation-resp-eg" />

      创建成功返回完整的 `result`：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_example",
          "instance_id": "ai_example",
          "status": "SUCCEEDED",
          "result": {
            "instance_id": "ai_example",
            "default_session_id": "as_example",
            "template_id": "template_example",
            "template_source": "CREATED",
            "image_name": "DeepSeek Harness",
            "image_url": "registry.example/team/deepseek-harness:tag"
          }
        }
      }
      ```

      释放成功的 `result` 只有 `instance_id`：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_example",
          "instance_id": "ai_example",
          "status": "SUCCEEDED",
          "result": {
            "instance_id": "ai_example"
          }
        }
      }
      ```

      失败时 HTTP 仍可返回 `200`，业务错误位于 `data.error`：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_example",
          "instance_id": "ai_example",
          "status": "FAILED",
          "error": {
            "code": "SANDBOX_RELEASE_FAILED",
            "message": "Unable to confirm Sandbox release"
          }
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  查询返回 Operation 的当前快照，HTTP `200` 不代表业务成功，需按 `data.status` 和 `data.error` 判断。`operation(id)` 只构造句柄：Java 的 `get()`、`await()` 返回解包后的 `JsonNode`，`getInfo()`、`awaitInfo()` 返回 `AgentOperationInfo`；Python 的 `get()`、`wait()` 返回 `AgentOperationInfo`。等待遇到 `FAILED` 或 `UNKNOWN` 会抛出异常；超时或写结果未确认时用同一 `operationId` 重新查询，不要自动重发创建或释放请求。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
