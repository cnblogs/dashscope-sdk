> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建自定义 MCP

> 创建自定义 MCP 服务并立即部署，支持 STDIO、HTTP、SSE 和 OPENAPI 四种类型。

<meta property="og:title" content="创建自定义 MCP" />

## 接口 <span id="h-mcp-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/mcp/servers</code></div>

  创建成功后立即触发部署，返回 `201` 和 `Location` 响应头。部署失败仍返回 `201`，服务状态为 `ACTIVATE_FAILED`，失败原因放在 `activate_fail_reason`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体 <span id="h-mcp-create-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          MCP 名称，不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          MCP 描述，不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `STDIO`、`HTTP`、`SSE` 或 `OPENAPI`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>mcp\_config</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          按 `mcp_type` 传入对应配置
        </div>
      </div>

      ### STDIO

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>command</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `npx` 或 `uvx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>args</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-required">必填</span></div>

          启动参数，不能为空；每项匹配 `[A-Za-z0-9_@./:=,+-]+`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>env</code><span className="rkb-api-type">map\<string,string></span><span className="rkb-api-optional">可选</span></div>

          环境变量，名称匹配 `[A-Za-z_][A-Za-z0-9_]*`，值必须为字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>fc\_deploy\_region</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          函数计算部署地域，需使用控制台支持的地域
        </div>
      </div>

      使用 STDIO 前，需要为账号授权函数计算 FC。

      ### HTTP / SSE

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          公网 HTTP(S) 地址，不能包含凭据、`#` 片段或反斜杠
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>headers</code><span className="rkb-api-type">map\<string,string></span><span className="rkb-api-optional">可选</span></div>

          下游请求头，名称需为合法 HTTP Header，值不能包含 CR/LF
        </div>
      </div>

      不包含路径时，HTTP 默认使用 `/mcp`，SSE 默认使用 `/sse`。

      ### OPENAPI

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>api\_host</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          公网 HTTP(S) 地址，不能包含查询串、片段、凭据或反斜杠
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>headers</code><span className="rkb-api-type">map\<string,string></span><span className="rkb-api-optional">可选</span></div>

          下游请求头，名称需为合法 HTTP Header，值不能为空白或包含 CR/LF
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>api\_list</code><span className="rkb-api-type">array\<Api></span><span className="rkb-api-required">必填</span></div>

          API 列表，不能为空
        </div>
      </div>

      **Api**

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工具名，不能为空白，同一 `api_list` 内不能重复
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          工具描述，不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          以 `/` 开头的相对路径，支持 `{param}` 占位符
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>method</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `GET` 或 `POST`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>content\_type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          `application/json`（默认）或 `application/x-www-form-urlencoded`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>input\_params</code><span className="rkb-api-type">array\<InputParam></span><span className="rkb-api-optional">可选</span></div>

          入参定义，省略时按空数组处理
        </div>
      </div>

      **InputParam**

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          参数名，不能为空白，同级不能重复
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          参数描述，不能为空白
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>location</code><span className="rkb-api-type">string</span><span className="rkb-api-required">顶层必填</span></div>

          `Query`、`Path`、`Header` 或 `Body`；子属性可省略
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          `String`、`Number`、`Integer`、`Boolean`、`Object`、`Array<String>`、`Array<Number>`、`Array<Integer>`、`Array<Boolean>` 或 `Array<Object>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>required</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否必填，默认 `false`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>properties</code><span className="rkb-api-type">array\<InputParam></span><span className="rkb-api-optional">视类型</span></div>

          `Object` 或 `Array<Object>` 必须提供非空子属性
        </div>
      </div>

      `GET` 不能定义顶层 `Body` 参数；顶层对象和数组参数只能放在 `Body`。全部枚举值区分大小写。

      ## 响应字段 <span id="h-mcp-create-response" />

      返回 `CreateResponse`，未赋值的字段不输出。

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
          <div className="rkb-api-field-head"><code>server\_status</code><span className="rkb-api-type">string</span></div>

          部署结果状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>server\_status\_text</code><span className="rkb-api-type">string</span></div>

          状态文案
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>activate\_fail\_reason</code><span className="rkb-api-type">string</span></div>

          部署失败原因，仅部署失败时返回
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 示例 <span id="h-mcp-create-example" />

      ### 创建 HTTP 类型

      #### 请求示例

      ```bash curl
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/mcp/servers" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -H "Content-Type: application/json" \
        -d '{
          "server_name": "weather-mcp",
          "description": "天气查询 MCP",
          "mcp_type": "HTTP",
          "mcp_config": {
            "url": "https://mcp.example.com/mcp",
            "headers": {
              "Authorization": "Bearer sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
            }
          }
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
          "server_name": "weather-mcp",
          "server_status": "ACTIVATED",
          "server_status_text": "已启用"
        },
        "request_id": "6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11"
      }
      ```

      响应头：

      ```text
      Location: /api/v1/mcp/servers/mcp-a1b2c3d4e5f6g7h8
      X-Request-Id: 6f1c2a8e-3b0d-4c55-9a0e-2f7d1c9b8a11
      ```

      ### 创建 STDIO 类型

      ```json JSON
      {
        "server_name": "amap-maps",
        "description": "高德地图 MCP",
        "mcp_type": "STDIO",
        "mcp_config": {
          "command": "npx",
          "args": ["-y", "@amap/amap-maps-mcp-server"],
          "env": {
            "AMAP_MAPS_API_KEY": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
          },
          "fc_deploy_region": "cn-hangzhou"
        }
      }
      ```

      ### 创建 OPENAPI 类型

      ```json JSON
      {
        "server_name": "order-api",
        "description": "订单查询 API",
        "mcp_type": "OPENAPI",
        "mcp_config": {
          "api_host": "https://api.example.com",
          "headers": {
            "X-Api-Key": "sk-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
          },
          "api_list": [
            {
              "name": "getOrder",
              "description": "根据订单号查询订单",
              "path": "/orders/{orderId}",
              "method": "GET",
              "input_params": [
                {
                  "name": "orderId",
                  "description": "订单号",
                  "location": "Path",
                  "type": "String",
                  "required": true
                }
              ]
            }
          ]
        }
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-mcp-create-errors" />

| HTTP 状态码 | error\_code      | 说明                   |
| -------- | ---------------- | -------------------- |
| 400      | InvalidParameter | 请求体缺失、字段类型错误或字段取值不合法 |
| 403      | AccessDenied     | 函数计算未授权，或目标地址不允许访问   |
| 500      | InternalError    | 服务内部错误               |

目标地址为内网地址时返回 `403`，地址格式错误或无法解析时返回 `400`。
