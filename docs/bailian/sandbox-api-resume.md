> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 恢复实例

> 恢复已暂停的实例，从暂停时的文件系统与内存状态继续运行。兼容 E2B 恢复实例协议。

<meta property="og:title" content="恢复实例" />

## 前提 <span id="h-sbxapi-resume-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-resume-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sandboxes/\{sandboxID}/resume</code></div>

  恢复已暂停的实例，从暂停时的文件系统与内存状态继续运行。兼容 E2B 恢复实例协议。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-resume-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          实例唯一 ID
        </div>
      </div>

      ## 请求体 <span id="h-sbxapi-resume-req" />

      请求体可选。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>timeout</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          恢复后实例的超时时间，单位秒，取值范围 \[300,604800]
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-resume-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span></div>

          实例唯一 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span></div>

          模版 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envdVersion</code><span className="rkb-api-type">string</span></div>

          envd 版本
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>domain</code><span className="rkb-api-type">string</span></div>

          数据面访问域名
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envdAccessToken</code><span className="rkb-api-type">string</span></div>

          envd 访问 token
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>trafficAccessToken</code><span className="rkb-api-type">string</span></div>

          流量访问 token
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envdUrl</code><span className="rkb-api-type">string</span></div>

          envd 访问地址
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>state</code><span className="rkb-api-type">string</span></div>

          实例状态，例如 `running`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-resume-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/sandboxes/sbx-xxx/resume" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"timeout": 3600}'
        ```

        ```java Java
        SandboxHandle sandbox = client.sandboxes().resume("sbx-xxx");
        ```

        ```python Python
        sandbox = client.sandboxes.resume("sbx-xxx")
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-resume-resp" />

      恢复成功返回 200 与完整连接信息。

      ```json
      {
        "sandboxID": "sbx-xxx",
        "templateID": "your-template-id",
        "envdVersion": "your-envd-version",
        "domain": "your-sandbox-domain",
        "envdAccessToken": "your-envd-access-token",
        "trafficAccessToken": "your-traffic-access-token",
        "envdUrl": "your-envd-url",
        "state": "running"
      }
      ```
    </div>
  </div>
</div>
