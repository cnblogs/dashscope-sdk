> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Environment

> 分页列出当前工作空间下的运行环境，按 created_at 倒序返回。默认不包含已归档项。

<meta property="og:title" content="列出 Environment" />

## 前提 <span id="h-el-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-el-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/environments</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-el-q" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">默认 20</span></div>

          每页数量，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          首次不传，后续传上一次响应的 `next_page`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>include\_archived</code><span className="rkb-api-type">bool</span><span className="rkb-api-optional">默认 false</span></div>

          是否包含已归档环境
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-el-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/environments?limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for env in client.environments.list(include_archived=False, limit=20):
            print(env.id, env.name)
        ```

        ```java Java
        CursorPage<Environment> page = client.environments().list(EnvironmentListParam.builder()
            .includeArchived(false)
            .limit(20)
            .build());
        for (Environment e : page.getData()) System.out.println(e.getId() + " " + e.getName());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-el-resp-2" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Environment></span></div>

          Environment 对象数组

          <Accordion title="data[] Environment 对象字段">
            <div className="rkb-api-children">
              <span id="h-el-dto" />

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
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

          下一页游标；无更多数据时不返回或为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-el-resp" />

      ```json
      {
        "data": [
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
            "updated_at": "2026-06-16T12:45:34+08:00"
          }
        ],
        "next_page": "xxx",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
