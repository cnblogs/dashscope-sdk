> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 开通官方 MCP

> 开通官方 MCP 服务。提交后服务进入开通中状态，可通过详情接口查询结果。

<meta property="og:title" content="开通官方 MCP" />

## 接口 <span id="h-mcp-activate-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/mcp/servers/\{mcpCode}/activate</code></div>

  用于开通官方 MCP 服务。One Key MCP 服务会按商品类型完成开通或下单。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-mcp-activate-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcpCode</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          官方 MCP 编码
        </div>
      </div>

      ## 请求体 <span id="h-mcp-activate-params-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>env</code><span className="rkb-api-type">map\<string,string></span><span className="rkb-api-optional">视服务</span></div>

          环境变量；服务声明的必填变量必须全部传入且不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fc\_deploy\_region</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          函数计算部署地域，需与控制台当前地域一致
        </div>
      </div>

      ## 响应 <span id="h-mcp-activate-response" />

      返回完整的 `DetailResponse`。新发起开通时，部分基础字段可能为 `null`，可通过状态字段判断开通进度。

| 状态               | 说明   |
| ---------------- | ---- |
| ACTIVATING       | 开通中  |
| ACTIVATED        | 已启用  |
| ACTIVATE\_FAILED | 开通失败 |
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-mcp-activate-example" />

      ```bash curl
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/amap-maps/activate" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "Content-Type: application/json" \
        -d '{
          "env": {
            "AMAP_MAPS_API_KEY": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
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
          "mcp_code": "amap-maps",
          "server_name": null,
          "description": null,
          "type": null,
          "server_type": null,
          "server_status": "ACTIVATING",
          "server_status_text": "开通中",
          "dashscope_endpoint": "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcps/amap-maps/mcp",
          "meta_info": {
            "icon": null,
            "provider": null,
            "is_onekey": false,
            "console_detail_url": "https://bailian.console.aliyun.com/store/mcp/detail/amap-maps",
            "classification": "交通物流",
            "activate_user_count": 3000,
            "call_total_count": 120000,
            "average_call_time": 80,
            "call_success_rate": 0.995
          },
          "mcp_config": null
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-activate-errors" />

| HTTP 状态码 | error\_code           | 说明                              |
| -------- | --------------------- | ------------------------------- |
| 400      | InvalidParameter      | 缺少必填环境变量，或部署地域与控制台不一致           |
| 400      | OperationNotSupported | 云市场 MCP，或需要 KMS 凭据或 RAM 角色的 MCP |
| 404      | McpServerNotFound     | MCP 服务不存在                       |
| 409      | McpServerBusy         | MCP 服务有操作执行中                    |

<Note>
  已开通的服务可能直接返回当前详情。
</Note>
