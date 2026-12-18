> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询工具列表

> 查询指定 MCP 服务提供的工具名称、描述和入参 schema。

<meta property="og:title" content="查询工具列表" />

## 接口 <span id="h-mcp-tools-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/mcp/servers/\{mcpCode}/tools</code></div>

  返回指定 MCP 服务当前可用的工具列表。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-tools-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          MCP 编码
        </div>
      </div>

      ## 响应字段 <span id="h-mcp-tools-response" />

      `data` 为工具数组，每个工具包含以下字段：

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          工具名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string / null</span></div>

          工具描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inputSchema</code><span className="rkb-api-type">object / null</span></div>

          工具入参 schema
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inputSchema.type</code><span className="rkb-api-type">string / null</span></div>

          通常为 `object`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inputSchema.properties</code><span className="rkb-api-type">map\<string,object> / null</span></div>

          参数定义
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inputSchema.required</code><span className="rkb-api-type">array\<string> / null</span></div>

          必填参数名
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>inputSchema.additionalProperties</code><span className="rkb-api-type">boolean / null</span></div>

          是否允许额外参数
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-mcp-tools-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8/tools" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": [
          {
            "name": "get_weather",
            "description": "查询指定城市的天气",
            "inputSchema": {
              "type": "object",
              "properties": {
                "city": {
                  "type": "string",
                  "description": "城市名称"
                }
              },
              "required": ["city"],
              "additionalProperties": false
            }
          }
        ],
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-tools-errors" />

| HTTP 状态码 | error\_code   | 说明                              |
| -------- | ------------- | ------------------------------- |
| 400      | -             | 服务未开通、实例异常或工具列表为空，错误码由 MCP 服务返回 |
| 500      | InternalError | 服务内部错误                          |

<Note>
  One Key MCP 服务无需提前开通。首次查询工具或调用工具时，服务可能自动完成开通。
</Note>
