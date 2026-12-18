> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 归档 Environment

> 软归档：环境保留但默认不出现在列表中（除非 include_archived=true），仍可被 GET 查询。已绑定的会话继续可用。响应返回完整 Environment 对象，archived_at 字段被填入归档时间。

<meta property="og:title" content="归档 Environment" />

## 前提 <span id="h-ea-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-ea-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/environments/{environment_id}/archive</code></div>

  ## 语义 <span id="h-ea-semantic" />

  软归档：响应返回完整 environment 对象，`archived_at` 字段被填入归档时间。归档后默认不出现在列表中（除非 `include_archived=true`），仍可被 `GET` 查询。已绑定的会话继续可用。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-ea-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          环境 ID，格式 `env_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-ea-dto" />

        响应为 Environment 对象，`archived_at` 已填入归档时间。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          环境 ID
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
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string</span></div>

          归档时间，ISO 8601；归档接口返回的对象中该字段一定非空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>requestId</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-ea-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/environments/env_xxx/archive" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        client.environments.archive("env_xxx")
        ```

        ```java Java
        client.environments().archive("env_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-ea-resp" />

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
        "archived_at": "2026-06-16T13:47:18+08:00",
        "created_at": "2026-06-16T12:45:34+08:00",
        "updated_at": "2026-06-16T13:47:18+08:00",
        "requestId": "xxx"
      }
      ```
    </div>
  </div>
</div>
