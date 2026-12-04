> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Dynamic Workflow

> 获取指定动态工作流的最新发布版本。已归档资源支持只读查询。

<meta property="og:title" content="获取动态工作流" />

## 前提 <span id="h-dwg-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwg-endpoint" />

<strong>GET</strong> `/dynamic_workflows/{workflow_id}`

<Table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 路径参数 <span id="h-dwg-path" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>workflow\_id</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（必选）</strong>

        工作流 ID，格式 `wf_<ULID>`
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 请求示例 <span id="h-dwg-eg" />

        ```bash
        curl "$AGENTSTUDIO_URL/dynamic_workflows/wf_01M7RMD9PRNVEPY2QKW1MA36TE" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```
      </td>
    </tr>
  </tbody>
</Table>

<Table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ### 响应字段 <span id="h-dwg-dto" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>id</strong> `string`

        工作流 ID，格式 `wf_<ULID>`

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>type</strong> `string`

        固定为 `dynamic_workflow`

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>name / description</strong> `string`

        名称与描述

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>status / archived</strong> `string / bool`

        `status` 固定为 `published`；`archived` 表示是否已归档

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>version</strong> `int`

        最新发布版本号

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>script / input\_schema</strong> `string / object`

        完整脚本与输入 Schema

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>created\_at / updated\_at</strong> `string`

        创建 / 最近修改时间，ISO 8601

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>request\_id</strong> `string`

        本次请求的唯一标识
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 响应示例 <span id="h-dwg-resp" />

        ```json
        {
          "id": "wf_01M7RMD9PRNVEPY2QKW1MA36TE",
          "type": "dynamic_workflow",
          "name": "sum-workflow",
          "description": "两个整数求和",
          "status": "published",
          "archived": false,
          "version": 2,
          "script": "export const meta = { name: 'sum-workflow' }\n\nreturn { sum: Number(args.a) + Number(args.b) }",
          "input_schema": {},
          "created_at": "2026-11-19T01:00:00Z",
          "updated_at": "2026-11-20T08:30:00Z",
          "request_id": "req_example"
        }
        ```
      </td>
    </tr>
  </tbody>
</Table>
