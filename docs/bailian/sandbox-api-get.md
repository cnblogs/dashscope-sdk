> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取实例

> 获取指定实例的详细信息，包含资源规格、数据面访问信息、网络与生命周期配置。兼容 E2B 获取实例协议，对应 SDK 的 get_info()。

<meta property="og:title" content="获取实例" />

## 前提 <span id="h-sbxapi-get-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sandboxes/\{sandboxID}</code></div>

  获取指定实例的详细信息。兼容 E2B 获取实例协议，对应 SDK 的 `get_info()`。实例不存在时返回 404，错误文案为“沙箱实例不存在”。无网络或生命周期配置时，对应字段省略或返回空对象。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-get-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          实例唯一 ID
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-get-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span></div>

          实例唯一 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>bailianSandboxId</code><span className="rkb-api-type">string</span></div>

          阿里云百炼扩展标识；开发者通常无需使用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span></div>

          模版 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>state</code><span className="rkb-api-type">string</span></div>

          实例状态，例如 `running`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>cpuCount</code><span className="rkb-api-type">integer</span></div>

          vCPU 核数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memoryMB</code><span className="rkb-api-type">integer</span></div>

          内存大小，单位 MB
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
          <div className="rkb-api-field-head"><code>allowInternetAccess</code><span className="rkb-api-type">boolean</span></div>

          是否允许实例访问公网
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">object</span></div>

          实例级网络配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.allowPublicTraffic</code><span className="rkb-api-type">boolean</span></div>

              是否允许公网流量
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.allowOut</code><span className="rkb-api-type">array\<string></span></div>

              出口白名单
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.denyOut</code><span className="rkb-api-type">array\<string></span></div>

              出口黑名单
            </div>
          </div>

          无网络配置时省略或返回空对象
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>lifecycle</code><span className="rkb-api-type">object</span></div>

          生命周期配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>lifecycle.onTimeout</code><span className="rkb-api-type">string</span></div>

              到期行为，例如 `pause`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>lifecycle.autoResume</code><span className="rkb-api-type">boolean</span></div>

              暂停后连接是否自动恢复
            </div>
          </div>

          无生命周期配置时省略或返回空对象
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/sandboxes/sbx-xxx" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        SandboxInfo sandbox = client.sandboxes().get("sbx-xxx");
        ```

        ```python Python
        sandbox = client.sandboxes.get("sbx-xxx")
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-get-resp" />

      ```json
      {
        "sandboxID": "sbx-xxx",
        "bailianSandboxId": "your-bailian-sandbox-id",
        "templateID": "your-template-id",
        "state": "running",
        "cpuCount": 1,
        "memoryMB": 2048,
        "envdVersion": "your-envd-version",
        "domain": "your-sandbox-domain",
        "envdAccessToken": "your-envd-access-token",
        "trafficAccessToken": "your-traffic-access-token",
        "envdUrl": "your-envd-url",
        "allowInternetAccess": true,
        "network": {
          "allowPublicTraffic": true,
          "allowOut": ["example.com"],
          "denyOut": ["10.0.0.0/8"]
        },
        "lifecycle": {
          "onTimeout": "pause",
          "autoResume": true
        }
      }
      ```
    </div>
  </div>
</div>
