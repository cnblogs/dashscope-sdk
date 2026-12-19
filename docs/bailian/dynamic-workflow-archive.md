> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 归档 Dynamic Workflow

> 归档动态工作流定义。归档不改变状态和版本，归档后支持只读查询。

<meta property="og:title" content="归档动态工作流" />

## 前提 <span id="h-dwa-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwa-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/dynamic\_workflows/{workflow_id}/archive</code></div>

  ## 语义 <span id="h-dwa-semantic" />

  归档不新增发布版本，不修改 `status` 或 `version`，由 `archived` 字段表示归档状态。归档后仍可只读查询，但不能编辑或发起新的执行；历史 Run 和执行结果保留。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-dwa-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workflow\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工作流 ID，格式 `wf_<ULID>`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-dwa-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/dynamic_workflows/wf_01M7RMD9PRNVEPY2QKW1MA36TE/archive" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-dwa-dto" />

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

          `status` 保持 `published`；归档后 `archived` 为 `true`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">int</span></div>

          归档前的发布版本号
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
      ## 响应示例 <span id="h-dwa-resp" />

      ```json
      {
        "id": "wf_01M7RMD9PRNVEPY2QKW1MA36TE",
        "type": "dynamic_workflow",
        "name": "sum-workflow",
        "description": "两个整数求和",
        "status": "published",
        "archived": true,
        "version": 3,
        "script": "export const meta = { name: 'sum-workflow' }\n\nreturn { sum: Number(args.a) + Number(args.b) }",
        "input_schema": {},
        "created_at": "2026-11-19T01:00:00Z",
        "updated_at": "2026-11-21T10:30:00Z",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>
