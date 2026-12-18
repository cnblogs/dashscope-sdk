> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 启用自定义 MCP

> 使用已保存的配置重新部署并启用自定义 MCP 服务。

<meta property="og:title" content="启用自定义 MCP" />

## 接口 <span id="h-mcp-enable-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/mcp/servers/\{mcpCode}/enable</code></div>

  仅支持自定义 MCP。服务会使用已保存的配置重新部署，不能通过此接口提交新配置或环境变量。无需请求体。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-enable-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          自定义 MCP 编码
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-mcp-enable-response" />

      返回 `DetailResponse`，仅填充 `mcp_code`、`server_status` 和 `server_status_text`，其余字段为 `null`。

      ```bash
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8/enable" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ```json
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "mcp_code": "mcp-a1b2c3d4e5f6g7h8",
          "server_name": null,
          "description": null,
          "type": null,
          "server_type": null,
          "server_status": "ACTIVATED",
          "server_status_text": "已启用",
          "dashscope_endpoint": null,
          "meta_info": null,
          "mcp_config": null
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-enable-errors" />

| HTTP 状态码 | error\_code           | 说明           |
| -------- | --------------------- | ------------ |
| 400      | OperationNotSupported | 官方 MCP       |
| 400      | EnableFailed          | 启用失败         |
| 404      | McpServerNotFound     | MCP 服务不存在    |
| 409      | McpServerBusy         | MCP 服务有操作执行中 |
