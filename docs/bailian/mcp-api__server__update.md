> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新自定义 MCP

> 更新自定义 MCP 的名称、描述或配置。修改配置会重新部署服务。

<meta property="og:title" content="更新自定义 MCP" />

## 接口 <span id="h-mcp-update-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/mcp/servers/\{mcpCode}</code></div>

  仅支持自定义 MCP。只修改名称或描述时不会重新部署；同时修改 `mcp_type` 和 `mcp_config` 时会完整替换配置并重新部署。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-update-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          MCP 编码
        </div>
      </div>

      ## 请求体 <span id="h-mcp-update-params-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          新名称，不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          新描述，不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          新服务类型，必须与 `mcp_config` 同时提交
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_config</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          新配置，必须与 `mcp_type` 同时提交；为完整替换，不是局部合并
        </div>
      </div>

      ## 响应字段 <span id="h-mcp-update-response" />

      返回 `CreateResponse`，未赋值的字段不输出。只修改名称或描述时，不返回状态字段。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_code</code><span className="rkb-api-type">string</span></div>

          MCP 编码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_name</code><span className="rkb-api-type">string</span></div>

          更新后的名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_status</code><span className="rkb-api-type">string</span></div>

          重新部署结果，仅修改配置时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_status\_text</code><span className="rkb-api-type">string</span></div>

          状态文案，仅修改配置时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>activate\_fail\_reason</code><span className="rkb-api-type">string</span></div>

          部署失败原因，仅部署失败时返回
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 示例 <span id="h-mcp-update-example" />

      ### 修改名称和描述

      #### 请求示例

      ```bash curl
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "Content-Type: application/json" \
        -d '{
          "server_name": "weather-mcp-v2",
          "description": "天气查询 MCP（新版）"
        }'
      ```

      #### 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "mcp_code": "mcp-a1b2c3d4e5f6g7h8",
          "server_name": "weather-mcp-v2"
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```

      ### 修改配置

      ```bash curl
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "Content-Type: application/json" \
        -d '{
          "mcp_type": "SSE",
          "mcp_config": {
            "url": "https://mcp.example.com/sse"
          }
        }'
      ```

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "mcp_code": "mcp-a1b2c3d4e5f6g7h8",
          "server_name": "weather-mcp-v2",
          "server_status": "ACTIVATED",
          "server_status_text": "已启用"
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-update-errors" />

| HTTP 状态码 | error\_code           | 说明                                      |
| -------- | --------------------- | --------------------------------------- |
| 400      | InvalidParameter      | 请求体为空，或 `mcp_type` 与 `mcp_config` 未同时提交 |
| 400      | OperationNotSupported | 官方 MCP，或服务正在运行、部署中                      |
| 404      | McpServerNotFound     | MCP 服务不存在，或不属于当前工作空间                    |
| 409      | McpServerBusy         | MCP 服务有操作执行中                            |
