> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Dynamic Workflow 版本

> 分页查询指定动态工作流的已发布版本，按版本号倒序返回。

<meta property="og:title" content="列出动态工作流版本" />

## 前提 <span id="h-dwv-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-dwv-endpoint" />

<strong>GET</strong> `/dynamic_workflows/{workflow_id}/versions`

<Table bordertype="no-border" style={{ display: "table", tableLayout: "fixed", width: "100%", overflowWrap: "anywhere" }}>
  <colgroup>
    <col style={{ width: "50%" }} />

    <col style={{ width: "50%" }} />
  </colgroup>

  <tbody>
    <tr>
      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 路径参数 <span id="h-dwv-path" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>workflow\_id</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（必选）</strong>

        工作流 ID，格式 `wf_<ULID>`

        ## Query 参数 <span id="h-dwv-query" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>limit</strong> `int` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        单页条数，范围 1～100，默认 20

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>page</strong> `string` <strong style={{ color: "#86909c", fontSize: "13px", fontWeight: 400, marginLeft: "8px" }}>（可选）</strong>

        分页游标。首次不传，后续传上一次响应的 `next_page`
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
        ## 请求示例 <span id="h-dwv-eg" />

        ```bash
        curl "$AGENTSTUDIO_URL/dynamic_workflows/wf_01M7RMD9PRNVEPY2QKW1MA36TE/versions?limit=20" \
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
        ### 响应字段 <span id="h-dwv-dto" />

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>data</strong> `array`

        已发布版本摘要列表，按版本号倒序。每项包含 `id`、`type`、`name`、`description`、`status`、`archived`、`version`、`created_at`、`updated_at`；`script` 与 `input_schema` 固定为 `null`

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>next\_page</strong> `string / null`

        下一页游标，为上一页最后一个公开版本号的字符串；`null` 表示已到末页

        <strong style={{ display: "inline-block", marginTop: "22px", fontSize: "16px", lineHeight: "1.5" }}>request\_id</strong> `string`

        本次请求的唯一标识
      </td>

      <td style={{ verticalAlign: "top", fontSize: "14px", lineHeight: "1.8" }}>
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
      </td>
    </tr>
  </tbody>
</Table>
