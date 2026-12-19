> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 MCP 详情

> 查询官方 MCP 或当前工作空间下自定义 MCP 的详情、状态和配置。

<meta property="og:title" content="查询 MCP 详情" />

## 接口 <span id="h-mcp-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/mcp/servers/\{mcpCode}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-get-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          MCP 编码
        </div>
      </div>

      ## 响应字段 <span id="h-mcp-get-response" />

      返回完整的 `DetailResponse`。自定义 MCP 的 `mcp_config` 按保存值返回；配置无法恢复时为 `null`。官方 MCP 的 `mcp_config` 始终为 `null`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_code</code><span className="rkb-api-type">string</span></div>

          MCP 编码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_name</code><span className="rkb-api-type">string</span></div>

          MCP 名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          MCP 描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          `OFFICIAL` 或 `CUSTOMER`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_type</code><span className="rkb-api-type">string</span></div>

          `STDIO`、`HTTP`、`SSE` 或 `OPENAPI`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_status</code><span className="rkb-api-type">string</span></div>

          服务状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_status\_text</code><span className="rkb-api-type">string</span></div>

          状态文案
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>dashscope\_endpoint</code><span className="rkb-api-type">string / null</span></div>

          MCP 接入地址，仅已启用或开通中时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>meta\_info</code><span className="rkb-api-type">object / null</span></div>

          服务元信息
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_config</code><span className="rkb-api-type">object / null</span></div>

          自定义 MCP 的已保存配置
        </div>
      </div>

      `meta_info` 字段见 [MCP API 概览](/zh/model-studio/mcp-api/overview#h-mcp-api-structures)。
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-mcp-get-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "mcp_code": "mcp-a1b2c3d4e5f6g7h8",
          "server_name": "weather-mcp",
          "description": "天气查询 MCP",
          "type": "CUSTOMER",
          "server_type": "HTTP",
          "server_status": "ACTIVATED",
          "server_status_text": "已启用",
          "dashscope_endpoint": "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcps/mcp-a1b2c3d4e5f6g7h8/mcp",
          "meta_info": {
            "console_detail_url": "https://bailian.console.aliyun.com/flow-agent/mcp-manage/detail/mcp-a1b2c3d4e5f6g7h8/custom",
            "classification": "生活服务",
            "activate_user_count": 10,
            "call_total_count": 1200,
            "average_call_time": 125,
            "call_success_rate": 0.99
          },
          "mcp_config": {
            "url": "https://mcp.example.com/mcp",
            "headers": {
              "Authorization": "Bearer sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
            }
          }
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-get-errors" />

| HTTP 状态码 | error\_code          | 说明                   |
| -------- | -------------------- | -------------------- |
| 400      | InvalidParameter     | 携带了查询参数或请求体          |
| 404      | McpServerNotFound    | MCP 服务不存在，或不属于当前工作空间 |
| 404      | McpServerUnavailable | MCP 服务已删除或已下架        |

<Warning>
  `mcp_config.headers` 会按保存值返回，可能包含 API Key 等敏感信息。请妥善保护响应内容。
</Warning>
