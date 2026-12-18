> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Environment

> 根据环境 ID 返回完整配置，包括沙箱类型、预装依赖与网络策略。

<meta property="og:title" content="获取 Environment" />

## 前提 <span id="h-eg-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-eg-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/environments/{environment_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-eg-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          环境 ID，格式 `env_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-eg-dto" />

        响应为 Environment 对象。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          环境 ID，格式 `env_<ULID>`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `environment`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          环境名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          环境用途说明
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>scope</code><span className="rkb-api-type">string</span></div>

          作用域。`organization`：工作空间全部成员可见与复用
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>config</code><span className="rkb-api-type">object</span></div>

          完整运行时配置。包含以下子字段：

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              `cloud` 云端容器
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>packages</code><span className="rkb-api-type">object</span></div>

              预装依赖，按包管理器分组。键为 `apt` / `pip` / `npm`，值为包名数组

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>apt</code><span className="rkb-api-type">array\<string></span></div>

                  Debian/Ubuntu 包名列表
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>pip</code><span className="rkb-api-type">array\<string></span></div>

                  Python 包名列表
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>npm</code><span className="rkb-api-type">array\<string></span></div>

                  Node.js 包名列表
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networking</code><span className="rkb-api-type">object</span></div>

              网络策略对象，结构 `{"type": "unrestricted"}`

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  目前仅支持 `unrestricted`
                </div>
              </div>
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值，不影响运行行为
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string / null</span></div>

          归档时间，未归档时为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-eg-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/environments/env_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        env = client.environments.retrieve("env_xxx")
        ```

        ```java Java
        Environment env = client.environments().retrieve("env_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-eg-resp" />

      ```json
      {
        "id": "env_xxx",
        "type": "environment",
        "name": "data-sandbox",
        "description": "数据分析沙箱",
        "config": {
          "type": "cloud",
          "packages": {"apt": ["ffmpeg"], "pip": ["pandas", "numpy", "matplotlib"]},
          "networking": {"type": "unrestricted"}
        },
        "metadata": {"team": "infra"},
        "scope": "organization",
        "archived_at": null,
        "created_at": "2026-06-16T12:45:34+08:00",
        "updated_at": "2026-06-16T12:45:34+08:00",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
