> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 释放 Agent

> 异步停止并释放托管 Agent 的底层 Sandbox，返回释放 Operation，并保留个人模板。

<meta property="og:title" content="释放 Agent" />

## 前提 <span id="h-sbxapi-agent-release-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-agent-release-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/instances/{instanceId}</code></div>

  异步停止 Harness 并释放底层 Sandbox，返回释放 Operation。个人模板保留。无业务请求体。

  SDK：`agent.release()` 或 `agents().release(instanceId)`，返回 `OperationHandle`；`awaitInfo(wait)` 返回 `AgentOperationInfo`，等待操作完成。Python 对应 `release.wait(timeout=...)`，单位为秒。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求头 <span id="h-sbxapi-agent-release-headers" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>Authorization</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `Bearer <平台APIKey>`，使用当前工作空间的平台鉴权凭据。SDK 通过客户端 `apiKey(...)` 自动设置。
        </div>
      </div>

      ## 路径参数 <span id="h-sbxapi-agent-release-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>instanceId</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          目标托管 Agent ID。不能填写普通 Sandbox ID。
        </div>
      </div>

      ## SDK 参数 <span id="h-sbxapi-agent-release-sdk" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>wait</code><span className="rkb-api-type">Duration</span><span className="rkb-api-required">调用等待方法时必填</span></div>

          `OperationHandle.await` / `awaitInfo` 的本地总等待预算，须大于 0。不是 DELETE 的 Query 或 Body 字段。
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-agent-release-resp" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的追踪 ID，响应头同时有 `X-Request-Id`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.operation\_id</code><span className="rkb-api-type">string</span></div>

          本次或复用的释放 Operation ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.instance\_id</code><span className="rkb-api-type">string</span></div>

          被释放的托管 Agent ID。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.status</code><span className="rkb-api-type">string</span></div>

          新释放回执初始为 `PENDING`；重复释放可直接返回同一操作的当前 `PENDING`、`SUCCEEDED` 等状态。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result</code><span className="rkb-api-type">object</span></div>

          已成功的重复释放回执可出现；新接收的操作通常尚无。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.result.instance\_id</code><span className="rkb-api-type">string</span></div>

          释放成功时的结果字段。释放结果不包含默认 Session、模板或 Sandbox 详情。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error</code><span className="rkb-api-type">object</span></div>

          操作失败时可出现。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error.code</code><span className="rkb-api-type">string</span></div>

          `error` 出现时的业务错误码，例如 `SANDBOX_RELEASE_FAILED`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data.error.message</code><span className="rkb-api-type">string</span></div>

          `error` 出现时的错误说明。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-agent-release-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$BASE_URL/instances/ai_example" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.AgentOperationInfo;
        import com.alibaba.dashscope.applications.agentstudio.sandbox.agent.OperationHandle;

        OperationHandle release = client.agents().release("ai_example");
        AgentOperationInfo done = release.awaitInfo(Duration.ofMinutes(3));
        ```

        ```python Python
        from dashscope.applications.agentstudio.sandbox import SandboxClient

        with SandboxClient(base_url=BASE_URL, api_key=API_KEY) as client:
            release = client.agents.release("ai_example")
            done = release.wait(timeout=180)
            print(done.status)
        ```
      </CodeGroup>

      客户端初始化见 [SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/agent-runtime`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      已有 `AgentHandle` 时，可直接调用 `agent.release()`；使用实例 ID 时调用 `agents().release(instanceId)`。

      ## 响应示例 <span id="h-sbxapi-agent-release-resp-eg" />

      HTTP 202 返回释放回执：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_release",
          "instance_id": "ai_example",
          "status": "PENDING"
        }
      }
      ```

      响应头 `Location` 指向 `/api/v1/agentstudio/agent-runtime/operations/{operation_id}`。

      调用[查询创建或释放操作](/zh/model-studio/sandbox-api-agent-operation)后返回完成结果：

      ```json
      {
        "request_id": "req_example",
        "data": {
          "operation_id": "op_release",
          "instance_id": "ai_example",
          "status": "SUCCEEDED",
          "result": {
            "instance_id": "ai_example"
          }
        }
      }
      ```
    </div>
  </div>
</div>

<Note>
  释放是异步操作。HTTP 202 只表示操作已接受，需调用[查询创建或释放操作](/zh/model-studio/sandbox-api-agent-operation)读取 `status` 判断是否成功；Operation 查询成功不等于释放成功。重复释放仍返回 202，可能返回同一 Operation 的进行中或已完成状态。成功后实例状态为 `STOPPED`，个人模板保留；失败后的重试须显式发起。
</Note>

错误码见 [Harness Sandbox API 错误码](/zh/model-studio/sandbox-api-errors)。
