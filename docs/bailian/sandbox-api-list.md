> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列举实例

> 列举当前工作空间下的沙箱实例，支持按模版 ID、实例 ID 与状态过滤。兼容 E2B 列举实例协议。

<meta property="og:title" content="列举实例" />

## 前提 <span id="h-sbxapi-list-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/v2/sandboxes</code></div>

  列举当前工作空间下的沙箱实例。兼容 E2B 列举实例协议，兼容路由 `GET /sandboxes`。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数 <span id="h-sbxapi-list-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          按模版 ID 过滤。兼容 `templateId`、`template`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          按实例 ID 精确过滤
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>state</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          按状态过滤，例如 `running`、`paused`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          单页条数，默认 20，最大 50
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-list-dto" />

      数组元素字段如下。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>clientID</code><span className="rkb-api-type">string</span></div>

          客户端标识
        </div>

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
          <div className="rkb-api-field-head"><code>alias</code><span className="rkb-api-type">string</span></div>

          模版别名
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
          <div className="rkb-api-field-head"><code>diskSizeMB</code><span className="rkb-api-type">integer</span></div>

          磁盘大小，单位 MB
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envdVersion</code><span className="rkb-api-type">string</span></div>

          envd 版本
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>startedAt</code><span className="rkb-api-type">string</span></div>

          实例启动时间，date-time 格式
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>endAt</code><span className="rkb-api-type">string</span></div>

          实例到期时间，date-time 格式
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          自定义元数据
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sbxapi-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -X GET "$BASE_URL/v2/sandboxes?state=running&limit=20" \
          -H "Authorization: Bearer $BAILIAN_API_KEY"
        ```

        ```java Java
        List<SandboxInfo> sandboxes = client.sandboxes()
                .list(new SandboxesClient.Query(null, null, "running", 20));
        ```

        ```python Python
        sandboxes = client.sandboxes.list(state="running", limit=20)
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-list-resp" />

      响应体直接返回实例数组，不封装为分页对象。

      ```json
      [
        {
          "clientID": "your-client-id",
          "sandboxID": "sbx-xxx",
          "bailianSandboxId": "your-bailian-sandbox-id",
          "templateID": "your-template-id",
          "alias": "your-template-alias",
          "state": "running",
          "cpuCount": 1,
          "memoryMB": 2048,
          "diskSizeMB": 10240,
          "envdVersion": "your-envd-version",
          "startedAt": "2026-01-01T00:00:00Z",
          "endAt": "2026-01-01T01:00:00Z",
          "metadata": {"team": "data"}
        }
      ]
      ```
    </div>
  </div>
</div>
