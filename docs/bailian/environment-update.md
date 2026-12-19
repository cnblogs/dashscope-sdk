> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新 Environment

> 采用部分更新语义：传入的字段会被更新，未传字段保留原值。运行中会话使用绑定时的快照，不受影响；新会话使用更新后的环境。config.type 不可变，传入异于原值将报错；config.packages 与 metadata 传入即整体替换原值。

<meta property="og:title" content="更新 Environment" />

## 前提 <span id="h-eu-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-eu-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/environments/{environment_id}</code></div>

  ## 语义 <span id="h-eu-semantic" />

  采用<strong>部分更新</strong>语义：请求体中传入的字段会被更新，未传字段保留原值。已绑定该环境的运行中会话使用绑定时的快照，不受更新影响；新会话使用更新后的环境。

  - `config.type` 不可变，传入异于原值将报错。
  - `config.packages` 传入即整体替换原值（含子键 `apt`、`pip` 等），未列出的包将被移除。
  - `metadata` 传入即整体替换原值，不做键级合并。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-eu-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          环境 ID，格式 `env_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 请求体 <span id="h-eu-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          环境名称；不传保留原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          环境用途说明；不传保留原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>scope</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          作用域。`organization`：工作空间全部成员可见与复用；不传保留原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>config.type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          `cloud` 云端容器。创建后不可修改
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>config.packages</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          预装依赖，按包管理器分组。传入即整体替换原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>config.networking</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          网络策略对象，结构 `{"type": "unrestricted"}`。传入即整体替换原值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          业务自定义键值。传入即整体替换原值，不做键级合并
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-eu-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/environments/env_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "data-sandbox",
            "description": "数据分析沙箱（更新）",
            "scope": "organization",
            "metadata": {"team": "infra"},
            "config": {
              "type": "cloud",
              "packages": {"apt": ["ffmpeg"], "pip": ["pandas", "numpy", "scikit-learn"]},
              "networking": {"type": "unrestricted"}
            }
          }'
        ```

        ```python Python
        env = client.environments.update(
            "env_xxx",
            name="data-sandbox",
            description="数据分析沙箱（更新）",
            config={
                "type": "cloud",
                "networking": {"type": "unrestricted"},
                "packages": {"apt": ["ffmpeg"], "pip": ["pandas", "numpy", "scikit-learn"]},
            },
            metadata={"team": "infra"},
        )
        ```

        ```java Java
        Environment u = client.environments().update("env_xxx",
            EnvironmentUpdateParam.builder()
                .name("data-sandbox")
                .description("数据分析沙箱（更新）")
                .build());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-eu-dto" />

        响应为更新后的 Environment 对象。字段如下：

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
      ## 响应示例 <span id="h-eu-resp" />

      ```json
      {
        "id": "env_xxx",
        "type": "environment",
        "name": "data-sandbox",
        "description": "数据分析沙箱（更新）",
        "config": {
          "type": "cloud",
          "packages": {"apt": ["ffmpeg"], "pip": ["pandas", "numpy", "scikit-learn"]},
          "networking": {"type": "unrestricted"}
        },
        "metadata": {"team": "infra"},
        "scope": "organization",
        "archived_at": null,
        "created_at": "2026-06-16T12:45:34+08:00",
        "updated_at": "2026-06-16T12:52:31+08:00",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
