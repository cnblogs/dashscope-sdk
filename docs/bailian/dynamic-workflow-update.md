> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Dynamic Workflow

> 部分更新动态工作流并发布下一版本。省略的字段保持原值，请求体为 {} 时不升版。

<meta property="og:title" content="更新动态工作流" />

## 前提 <span id="h-dwu-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwu-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/dynamic\_workflows/{workflow_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-dwu-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workflow\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工作流 ID，格式 `wf_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-dwu-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          名称。提供时须非空且不超过 128 个字符；不允许清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          描述，可清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>script</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          完整 JavaScript。提供时须为有效脚本；不允许清空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input\_schema</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          输入 JSON Schema。省略保持原值；`null` 或 `{}` 清空为 `{}`；声明根 `type` 时必须为 `object`。服务端不转换参数类型，也不自动填充 `default`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-dwu-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/dynamic_workflows/wf_01M7RMD9PRNVEPY2QKW1MA36TE" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"description":"更新后的说明"}'
        ```
      </CodeGroup>

      返回 `200` 与本次写入的固定版本资源。有字段更新时生成并发布递增版本；请求体 `{}` 直接返回当前资源，不升版。并发编辑冲突返回 `409`。
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-dwu-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          工作流 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `dynamic_workflow`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name / description</code><span className="rkb-api-type">string</span></div>

          名称与描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status / archived</code><span className="rkb-api-type">string / bool</span></div>

          `status` 固定为 `published`；`archived` 表示是否已归档
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">int</span></div>

          本次写入的发布版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>script / input\_schema</code><span className="rkb-api-type">string / object</span></div>

          完整脚本与输入 Schema
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at / updated\_at</code><span className="rkb-api-type">string</span></div>

          创建 / 最近修改时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-dwu-resp" />

      ```json
      {
        "id": "wf_01M7RMD9PRNVEPY2QKW1MA36TE",
        "type": "dynamic_workflow",
        "name": "sum-workflow",
        "description": "更新后的说明",
        "status": "published",
        "archived": false,
        "version": 3,
        "script": "export const meta = { name: 'sum-workflow' }\n\nreturn { sum: Number(args.a) + Number(args.b) }",
        "input_schema": {},
        "created_at": "2026-11-19T01:00:00Z",
        "updated_at": "2026-11-21T10:15:00Z",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>
