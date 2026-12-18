> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建实例

> 基于已构建完成的模版创建一个沙箱实例。创建成功后返回实例的 sandboxID，用于后续访问与管理。兼容 E2B 创建实例协议。模版尚未构建完成时返回 409。

<meta property="og:title" content="创建实例" />

## 前提 <span id="h-sbxapi-create-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/sandbox-api-overview)。

## 接口 <span id="h-sbxapi-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sandboxes</code></div>

  基于已构建完成的模版创建一个沙箱实例。兼容 E2B 创建实例协议。模版尚未构建完成时返回 409。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体 <span id="h-sbxapi-create-req" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>templateID</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          已创建且构建完成的模版 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>timeout</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          实例生命周期时间，单位秒，取值范围 \[300,604800]

          仅 `imageType` 为 `BASE` 时生效。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>allow\_internet\_access</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否允许实例访问公网
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          自定义元数据，键和值均为字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>envVars</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          实例级环境变量，键和值均为字符串
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>autoPause</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          `timeout` 到期后是否暂停实例
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>autoResume</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

          是否在连接时自动恢复；兼容对象形式 `{"enabled": true}`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>lifecycle</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          生命周期配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>lifecycle.on\_timeout</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              到期行为，`pause` 表示到期暂停；也可传对象形式携带 `action`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>lifecycle.auto\_resume</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              暂停后连接是否自动恢复
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          实例级网络配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.allowPublicTraffic</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否允许公网流量
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.allowOut</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              出口白名单
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.denyOut</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              出口黑名单
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.maskRequestHost</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              可选的请求 Host 覆盖
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network.rules</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              扩展网络规则
            </div>
          </div>

          同时兼容 E2B 的 snake\_case 写法：`allow_public_traffic`、`allow_out`、`deny_out`、`mask_request_host`；建议使用上面的主字段，不要同时传两套冲突值
        </div>
      </div>

      ## 响应字段 <span id="h-sbxapi-create-dto" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>clientID</code><span className="rkb-api-type">string</span></div>

          客户端标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>sandboxID</code><span className="rkb-api-type">string</span></div>

          实例唯一 ID，用于后续生命周期与数据面调用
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
      ## 请求示例 <span id="h-sbxapi-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$BASE_URL/sandboxes" \
          -H "Authorization: Bearer $BAILIAN_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "templateID": "your-template-id",
            "timeout": 3600,
            "allow_internet_access": true,
            "metadata": {"team": "data"},
            "envVars": {"STAGE": "dev"},
            "autoPause": true,
            "lifecycle": {"on_timeout": "pause", "auto_resume": true}
          }'
        ```

        ```java Java
        SandboxHandle sandbox = client.sandboxes().create(
                SandboxCreateRequest.builder()
                        .templateId("your-template-id")
                        .timeout(Duration.ofMinutes(15))
                        .build());
        ```

        ```python Python
        sandbox = client.sandboxes.create(
            SandboxCreateRequest(templateID="your-template-id", timeout=900)
        )
        ```
      </CodeGroup>

      客户端初始化见[SDK](/zh/model-studio/sandbox-dashscope-sdk)。

      其中 `BASE_URL` 为 `https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/agentstudio/sandbox`，`BAILIAN_API_KEY` 为阿里云百炼 API Key。

      ## 响应示例 <span id="h-sbxapi-create-resp" />

      创建成功返回 201。

      ```json
      {
        "clientID": "your-client-id",
        "sandboxID": "sbx-xxx",
        "bailianSandboxId": "your-bailian-sandbox-id",
        "templateID": "your-template-id",
        "alias": "your-template-alias",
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
