> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Dynamic Workflow 版本

> 分页查询指定动态工作流的已发布版本，按版本号倒序返回。

<meta property="og:title" content="列出动态工作流版本" />

## 前提 <span id="h-dwv-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwv-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/dynamic\_workflows/{workflow_id}/versions</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-dwv-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>workflow\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工作流 ID，格式 `wf_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## Query 参数 <span id="h-dwv-query" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">可选</span></div>

          单页条数，范围 1～100，默认 20
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分页游标。首次不传，后续传上一次响应的 `next_page`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-dwv-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/dynamic_workflows/wf_01M7RMD9PRNVEPY2QKW1MA36TE/versions?limit=20" \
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
        ## 响应字段 <span id="h-dwv-dto" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          已发布版本摘要列表，按版本号倒序。每项包含 `id`、`type`、`name`、`description`、`status`、`archived`、`version`、`created_at`、`updated_at`；`script` 与 `input_schema` 固定为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

          下一页游标，为上一页最后一个公开版本号的字符串；`null` 表示已到末页
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-dwv-resp" />

      ```json
      {
        "data": [
          {
            "id": "wf_01M7RMD9PRNVEPY2QKW1MA36TE",
            "type": "dynamic_workflow",
            "name": "sum-workflow",
            "description": "两个整数求和",
            "status": "published",
            "archived": false,
            "version": 3,
            "script": null,
            "input_schema": null,
            "created_at": "2026-11-19T01:00:00Z",
            "updated_at": "2026-11-21T10:15:00Z"
          }
        ],
        "next_page": "2",
        "request_id": "req_example"
      }
      ```
    </div>
  </div>
</div>
