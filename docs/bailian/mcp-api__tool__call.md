> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 调用工具

> 调用 MCP 服务中的指定工具，并传入工具参数。

<meta property="og:title" content="调用工具" />

## 接口 <span id="h-mcp-call-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/mcp/servers/\{mcpCode}/tools/call</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-call-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          MCP 编码
        </div>
      </div>

      ## 请求体 <span id="h-mcp-call-params-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tool\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工具名称，使用[查询工具列表](/zh/model-studio/mcp-api/tool/list)返回的名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>tool\_params</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          工具参数，键和值按工具 schema 传入；省略时按空对象处理
        </div>
      </div>

      ## 响应字段 <span id="h-mcp-call-response" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>isError</code><span className="rkb-api-type">boolean / null</span></div>

          工具是否执行出错
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content</code><span className="rkb-api-type">array\<Content> / null</span></div>

          工具返回内容
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].type</code><span className="rkb-api-type">string / null</span></div>

          内容类型，例如 `text`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\[].text</code><span className="rkb-api-type">string / null</span></div>

          文本内容
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-mcp-call-example" />

      ```bash curl
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8/tools/call" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "Content-Type: application/json" \
        -d '{
          "tool_name": "get_weather",
          "tool_params": {
            "city": "杭州"
          }
        }'
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "isError": false,
          "content": [
            {
              "type": "text",
              "text": "杭州今天晴，气温 18~26℃"
            }
          ]
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-call-errors" />

| HTTP 状态码 | error\_code      | 说明                                        |
| -------- | ---------------- | ----------------------------------------- |
| 400      | InvalidParameter | `tool_name` 缺失，或 `tool_params` 不是 JSON 对象 |
| 400      | -                | MCP 服务调用失败，错误码由服务返回                       |

<Note>
  工具自身执行出错时，接口可能返回 `200`、`success=true`、`data.isError=true`。请同时检查 HTTP 状态码和 `data.isError`。
</Note>
