> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Dynamic Workflow

> 创建动态工作流并发布版本 1。请求体包含名称、描述、JavaScript 脚本和可选输入 Schema。

<meta property="og:title" content="创建动态工作流" />

## 前提 <span id="h-dwc-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwc-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/dynamic\_workflows</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-dwc-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工作流名称，非空，最多 128 个字符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          工作流用途说明
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>script</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          完整 JavaScript。第一条语句为静态的 `export const meta`，正文从 `args` 读取输入并 `return` JSON 对象
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input\_schema</code><span className="rkb-api-type">object / null</span><span className="rkb-api-optional">可选</span></div>

          输入约束，描述工作流的 `args` 对象。不传、`null` 或 `{}` 均保存为 `{}`；声明根 `type` 时必须为 `object`。服务端不转换参数类型，也不自动填充 `default`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-dwc-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/dynamic_workflows" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          --data-binary @- <<'EOF'
        {
          "name": "sum-workflow",
          "description": "两个整数求和",
          "script": "export const meta = { name: 'sum-workflow' }\n\nreturn { sum: Number(args.a) + Number(args.b) }"
        }
        EOF
        ```
      </CodeGroup>

      返回 `200` 与完整资源，`version=1`。创建成功即已发布，服务端生成 `id`，请求体不传资源 ID。
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-dwc-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          工作流 ID，格式 `wf_<ULID>`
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

          发布版本号，创建后为 1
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
      ## 响应示例 <span id="h-dwc-resp" />

      ```json
      {
        "id": "wf_01M7RMD9PRNVEPY2QKW1MA36TE",
        "type": "dynamic_workflow",
        "name": "sum-workflow",
        "description": "两个整数求和",
        "status": "published",
        "archived": false,
        "version": 1,
        "script": "export const meta = { name: 'sum-workflow' }\n\nreturn { sum: Number(args.a) + Number(args.b) }",
        "input_schema": {},
        "created_at": "2026-11-19T01:00:00Z",
        "updated_at": "2026-11-19T01:00:00Z",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>
