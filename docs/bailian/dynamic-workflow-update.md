> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Dynamic Workflow

> 部分更新动态工作流并发布下一版本。省略的字段保持原值，请求体为 {} 时不升版。

<meta property="og:title" content="更新动态工作流" />

## 前提 <span id="h-dwu-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwu-endpoint" />

<strong>POST</strong> `/dynamic_workflows/{workflow_id}`

<Table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 路径参数 <span id="h-dwu-path" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>workflow\_id</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（必选）</strong>

        工作流 ID，格式 `wf_<ULID>`

        ## 请求体 <span id="h-dwu-req" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>name</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        名称。提供时须非空且不超过 128 个字符；不允许清空

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>description</strong> `string / null` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        描述，可清空

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>script</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        完整 JavaScript。提供时须为有效脚本；不允许清空

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>input\_schema</strong> `object / null` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        输入 JSON Schema。省略保持原值；`null` 或 `{}` 清空为 `{}`；声明根 `type` 时必须为 `object`。服务端不转换参数类型，也不自动填充 `default`
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 请求示例 <span id="h-dwu-eg" />

        ```bash
        curl -X POST "$AGENTSTUDIO_URL/dynamic_workflows/wf_01M7RMD9PRNVEPY2QKW1MA36TE" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"description":"更新后的说明"}'
        ```

        返回 `200` 与本次写入的固定版本资源。有字段更新时生成并发布递增版本；请求体 `{}` 直接返回当前资源，不升版。并发编辑冲突返回 `409`。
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
        ### 响应字段 <span id="h-dwu-dto" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>id</strong> `string`

        工作流 ID

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>type</strong> `string`

        固定为 `dynamic_workflow`

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>name / description</strong> `string`

        名称与描述

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>status / archived</strong> `string / bool`

        `status` 固定为 `published`；`archived` 表示是否已归档

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>version</strong> `int`

        本次写入的发布版本号

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>script / input\_schema</strong> `string / object`

        完整脚本与输入 Schema

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>created\_at / updated\_at</strong> `string`

        创建 / 最近修改时间，ISO 8601

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>request\_id</strong> `string`

        本次请求的唯一标识
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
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
      </td>
    </tr>
  </tbody>
</Table>
