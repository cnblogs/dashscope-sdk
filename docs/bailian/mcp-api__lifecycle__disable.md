> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 停用自定义 MCP

> 停用自定义 MCP 服务，保留服务定义和已保存配置。

<meta property="og:title" content="停用自定义 MCP" />

## 接口 <span id="h-mcp-disable-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/mcp/servers/\{mcpCode}/disable</code></div>

  仅支持自定义 MCP。停用会关闭服务实例，但保留服务定义和已保存配置，之后可以通过[启用自定义 MCP](/zh/model-studio/mcp-api/lifecycle/enable)重新启用。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-disable-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          自定义 MCP 编码
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-mcp-disable-response" />

      返回 `DetailResponse`，仅填充 `mcp_code`、`server_status` 和 `server_status_text`，其余字段为 `null`。

      ```bash
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8/disable" \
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
          "server_status": "INACTIVE",
          "server_status_text": "未启用",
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

## 错误码 <span id="h-mcp-disable-errors" />

| HTTP 状态码 | error\_code           | 说明             |
| -------- | --------------------- | -------------- |
| 400      | InvalidParameter      | 携带了查询参数或请求体    |
| 400      | OperationNotSupported | 官方 MCP         |
| 400      | DisableFailed         | 停用失败，例如服务正在部署中 |
| 404      | McpServerNotFound     | MCP 服务不存在      |
| 409      | McpServerBusy         | MCP 服务有操作执行中   |
