> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Dynamic Workflow

> 创建动态工作流并发布版本 1。请求体包含名称、描述、JavaScript 脚本和可选输入 Schema。

<meta property="og:title" content="创建动态工作流" />

## 前提 <span id="h-dwc-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwc-endpoint" />

<strong>POST</strong> `/dynamic_workflows`

<Table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 请求体 <span id="h-dwc-req" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>name</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（必选）</strong>

        工作流名称，非空，最多 128 个字符

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>description</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        工作流用途说明

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>script</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（必选）</strong>

        完整 JavaScript。第一条语句为静态的 `export const meta`，正文从 `args` 读取输入并 `return` JSON 对象

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>input\_schema</strong> `object / null` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        输入约束，描述工作流的 `args` 对象。不传、`null` 或 `{}` 均保存为 `{}`；声明根 `type` 时必须为 `object`。服务端不转换参数类型，也不自动填充 `default`
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 请求示例 <span id="h-dwc-eg" />

        ```bash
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

        返回 `200` 与完整资源，`version=1`。创建成功即已发布，服务端生成 `id`，请求体不传资源 ID。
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
        ### 响应字段 <span id="h-dwc-dto" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>id</strong> `string`

        工作流 ID，格式 `wf_<ULID>`

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>type</strong> `string`

        固定为 `dynamic_workflow`

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>name / description</strong> `string`

        名称与描述

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>status / archived</strong> `string / bool`

        `status` 固定为 `published`；`archived` 表示是否已归档

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>version</strong> `int`

        发布版本号，创建后为 1

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>script / input\_schema</strong> `string / object`

        完整脚本与输入 Schema

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>created\_at / updated\_at</strong> `string`

        创建 / 最近修改时间，ISO 8601

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>request\_id</strong> `string`

        本次请求的唯一标识
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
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
      </td>
    </tr>
  </tbody>
</Table>
