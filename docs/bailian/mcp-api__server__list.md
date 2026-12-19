> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 MCP 列表

> 分页查询官方 MCP 和当前工作空间下的自定义 MCP，支持按类型、关键词和分类筛选。

<meta property="og:title" content="查询 MCP 列表" />

## 接口 <span id="h-mcp-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/mcp/servers/list</code></div>

  不传 `type` 时返回官方 MCP 和当前工作空间下的自定义 MCP。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-mcp-list-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          `OFFICIAL` 或 `CUSTOMER`，区分大小写
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>keywords</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          对 MCP 名称、描述等文本进行全文匹配，空白时不筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>classification</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          分类 code，精确匹配；`ALL` 表示不筛选
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageNo</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">可选</span></div>

          页码，从 1 开始

          <div className="rkb-api-meta">默认值：<code>1</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageSize</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">可选</span></div>

          每页条数，取值 1 到 100

          <div className="rkb-api-meta">默认值：<code>20</code></div>
        </div>
      </div>

      `pageNo × pageSize` 不能超过 10000。

      ## 响应字段 <span id="h-mcp-list-response" />

      `data` 字段：

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items</code><span className="rkb-api-type">array\<DetailResponse></span></div>

          当前页 MCP 列表，每项包含完整的详情字段，`mcp_config` 为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">long</span></div>

          总条数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">int</span></div>

          当前页码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">int</span></div>

          每页条数
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-mcp-list-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers/list?type=CUSTOMER&keywords=weather&pageNo=1&pageSize=20" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "items": [
            {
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
              "mcp_config": null
            }
          ],
          "total": 1,
          "page_no": 1,
          "page_size": 20
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-list-errors" />

| HTTP 状态码 | error\_code      | 说明                    |
| -------- | ---------------- | --------------------- |
| 400      | InvalidParameter | 分页参数超出范围，或携带了不支持的查询参数 |
| 500      | InternalError    | 服务内部错误                |
| 502      | McpUpstreamError | 下游 MCP 操作失败           |
