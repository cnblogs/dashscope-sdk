> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 暂停实例

> 暂停指定实例，保留文件系统与内存状态。再次连接实例时自动恢复。兼容 E2B 暂停实例协议，对应 SDK 的 pause()。

<meta property="og:title" content="暂停实例" />

## 前提 <span id="h-sbxapi-pause-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-pause-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sandboxes/\{sandboxID}/pause</code></div>

  暂停指定实例，保留文件系统与内存状态。再次连接实例时自动恢复。兼容 E2B 暂停实例协议，对应 SDK 的 `pause()`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sbxapi-pause-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          实例唯一 ID
        </div>
      </div>

      ## 响应 <span id="h-sbxapi-pause-resp" />

      暂停成功返回 204，无响应体。
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-pause-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/sandboxes/sbx-xxx/pause" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        client.sandboxes().pause("sbx-xxx");
        ```

        ```python Python
        client.sandboxes.pause("sbx-xxx")
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。
    </div>
  </div>
</div>
