> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Environment template

> 创建可复用的环境模板，保存容器、依赖、网络、初始文件和 Skill 配置。

<meta property="og:title" content="创建 Environment template" />

## 接口 <span id="h-oa-env-template-create-endpoint" />

成功返回 `201` 和完整环境模板。请求体可以为空，此时创建使用默认配置的模板。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/environments/templates</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-env-template-create-body" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span><span className="rkb-api-optional">可选</span></div>

          模板名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>packages</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          预装包，按 `npm`、`python`、`system` 分组，默认三组均为空数组

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>python</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              Python 包
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>system</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              系统包
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>npm</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              npm 包
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>env</code><span className="rkb-api-type">object\<string,string></span><span className="rkb-api-optional">可选</span></div>

          环境变量；变量名需匹配 `[A-Za-z_][A-Za-z0-9_]*`，不能是 `PATH`，也不能以服务端保留前缀开头；值不能包含 NUL
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>setup\_commands</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          初始化命令，按顺序执行。每项包含必填的 `command` 和可选的 `cwd`，`cwd` 默认为 `/workspace`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>command</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              初始化命令
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>cwd</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              工作目录，默认 `/workspace`
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          网络策略，默认 `enabled`；不接受 `blocked_domains`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>access</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              网络访问模式，`enabled`、`disabled` 或 `restricted`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>allowed\_domains</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

              允许的域名，仅 `access=restricted` 时生效
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>desktop</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          桌面配置，只接受 `enabled=false`，`enabled=true` 返回 `400`

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>enabled</code><span className="rkb-api-type">boolean</span><span className="rkb-api-optional">可选</span></div>

              是否启用桌面
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>capability\_directories</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

          能力发现目录，默认 `[]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          Skill 配置，固定为 `skill_reference`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plugins</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          插件配置，当前只支持空数组，非空返回 `400`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>files</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          初始文件配置，固定为 `file_id`

          模板响应不返回 `env` 和 `setup_commands`。`files` 固定为 `file_id`，`skills` 固定为 `skill_reference`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-template-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents/environments/templates" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "name": "example-template",
            "network": {"access": "disabled"},
            "capability_directories": ["/workspace/skills"]
          }'
        ```

        ```python Python
        template = client.beta.agents.environments.templates.create(
            name="example-template",
            network={"access": "disabled"},
            capability_directories=["/workspace/skills"],
        )
        print(template.id, template.name)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-template-create-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          环境模板 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          环境模板对象类型，固定为 `agent.environment.template`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string / null</span></div>

          模板名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">integer</span></div>

          最近更新时间，Unix 秒
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>packages</code><span className="rkb-api-type">object</span></div>

          预装包，包含 `python`、`system`、`npm`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">object</span></div>

          网络策略，包含 `access`、`allowed_domains`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>desktop</code><span className="rkb-api-type">object</span></div>

          桌面配置，包含 `enabled`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>capability\_directories</code><span className="rkb-api-type">array\<string></span></div>

          能力发现目录
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array</span></div>

          Skill 配置，包含 `type`、`skill_id`、`version`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plugins</code><span className="rkb-api-type">array</span></div>

          插件安全元数据。包含 `type`、`name`、`description`，当前为空数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>files</code><span className="rkb-api-type">array</span></div>

          初始文件配置，每项包含 `type`、`path`、`file_id`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-template-create-resp" />

      ```json
      {
        "id": "envtmpl_xxx",
        "name": "example-template",
        "object": "agent.environment.template",
        "created_at": 1794319007,
        "updated_at": 1794319007,
        "packages": {"python": [], "system": [], "npm": []},
        "network": {"access": "disabled", "allowed_domains": []},
        "desktop": {"enabled": false},
        "capability_directories": ["/workspace/skills"],
        "skills": [],
        "plugins": [],
        "files": []
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-template-create-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                                          |
| -------- | ------------------------------------------------- | ----------------------------------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按字段说明修正请求体                                                                    |
| `400`    | `invalid_request_error` / `invalid_request_error` | `desktop.enabled=true`、非空 `plugins` 和 `network.blocked_domains` 都会被拒绝，按字段说明调整 |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY`                          |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                                              |
