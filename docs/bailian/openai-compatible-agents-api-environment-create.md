> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Environment

> 创建托管运行环境，配置容器、依赖、网络、初始文件和 Skill。

<meta property="og:title" content="创建 Environment" />

## 接口 <span id="h-oa-env-create-api" />

创建一个托管运行环境。成功返回 `201`，表示环境已登记并开始异步准备；准备完成前创建引用该环境的 Session 可能失败。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/agents/environments</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 请求体 <span id="h-oa-env-create-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment</code><span className="rkb-api-type">object</span><span className="rkb-api-required">必填</span></div>

          环境配置，见下表

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

              环境类型，固定为 `openai_hosted`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>environment\_template\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

              环境模板 ID；模板必须属于当前工作空间。模板通过[环境模板](/zh/model-studio/openai-compatible-agents-api-environment-template)管理。
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>env</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              环境变量；变量名需匹配 `[A-Za-z_][A-Za-z0-9_]*`，不能是 `PATH`，也不能以保留前缀开头；值不能包含 NUL
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>packages</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              预装包，按 `npm`、`python`、`system` 分组
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>network</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              网络策略，见下表

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>access</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                  网络访问模式，`enabled`、`disabled` 或 `restricted`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_domains</code><span className="rkb-api-type">array\<string></span><span className="rkb-api-optional">可选</span></div>

                  允许的域名，`access=restricted` 时必须非空，只接受主机名，不能包含协议、端口或通配符
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>files</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

              初始文件，当前使用 `file_id` 引用源文件

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  文件引用类型，固定为 `file_id`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  环境内绝对路径，必须在 `/workspace/` 内
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  通过 `POST /agents/file` 上传后得到的源文件 ID
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>desktop</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

              桌面配置，当前只接受 `enabled=false`，`enabled=true` 返回 `400`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>setup\_commands</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

              初始化命令，按顺序执行。每项包含必填的 `command` 和可选的 `cwd`，`cwd` 默认为 `/workspace`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

              Skill，当前使用 `skill_reference`，最多 32 项

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  Skill 引用类型，固定为 `skill_reference`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

                  技能资源 ID
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

                  Skill 版本；省略时解析 `latest` 并冻结具体版本
                </div>
              </div>
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>capability\_directories</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

              能力发现目录，必须在 `/workspace/` 内
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_ids</code><span className="rkb-api-type">array\<string> / null</span><span className="rkb-api-optional">可选</span></div>

          挂载的 Vault，最多 10 个

          `plugins` 非空时当前拒绝；`desktop.enabled=true` 当前拒绝。 `skill_id` 来自 Skill API。先通过[创建 Skill](/zh/model-studio/skill-create)或[列出 Skill](/zh/model-studio/skill-list)获取可用的 `skill_id` 和版本。

          创建支持可选的 `Idempotency-Key` Header。同一工作空间内使用相同的键和请求正文时返回已有资源；键相同但正文不同返回 `409`。

          挂载 `unrestricted` Credential 时，`network.access` 必须为 `restricted`，`allowed_domains` 必须非空且合法。

          示例：`"skills": [{"type": "skill_reference", "skill_id": "skill_xxx", "version": "1.0"}]`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-create-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X POST "$BASE_URL/agents/environments" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1" \
          -H "Content-Type: application/json" \
          -d '{
            "environment": {
              "type": "openai_hosted",
              "packages": {"python": ["pandas"]}
            }
          }'
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url=os.environ["BASE_URL"],
        )

        environment = client.beta.agents.environments.create(
            environment={
                "type": "openai_hosted",
                  "packages": {"python": ["pandas"]},
            },
        )
        print(environment.id, environment.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-create-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          环境 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Environment 对象类型，固定为 `agent.environment`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          环境类型，固定为 `openai_hosted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          环境状态：`pending`、`ready`、`connected`、`disconnected`、`suspended`、`expired`、`failed`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>files</code><span className="rkb-api-type">array</span></div>

          已安装文件的安全元数据，不返回文件内容。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              环境文件 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              文件引用类型，固定为 `file_id`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>path</code><span className="rkb-api-type">string</span></div>

              环境内文件路径
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>size\_bytes</code><span className="rkb-api-type">integer</span></div>

              文件字节数
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>file\_id</code><span className="rkb-api-type">string</span></div>

              原始源文件 ID
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skills</code><span className="rkb-api-type">array</span></div>

          已安装 Skill 的安全元数据，不返回 Skill 包内容。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              Skill 引用类型，固定为 `skill_reference`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

              技能名称
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

              技能说明
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

              技能资源 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

              已冻结的具体版本
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plugins</code><span className="rkb-api-type">array</span></div>

          插件列表，当前托管环境返回 `[]`；历史记录中的插件字段不代表可以创建

          创建返回 `201` 不表示环境已经 `ready`。使用环境前先获取状态并确认 `ready`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-create-resp" />

      ```json
      {
        "id": "ccarenv_xxx",
        "object": "agent.environment",
        "type": "openai_hosted",
        "status": "pending",
        "files": [],
        "skills": [],
        "plugins": []
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-create-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                                                  | 解决方案                              |
| -------- | --------------------------------------------------------------------------- | --------------------------------- |
| `400`    | `invalid_request_error` / `missing_required_parameter`，`param=environment`  | 在请求体提供 `environment`              |
| `400`    | `invalid_request_error` / `invalid_request_error`                           | 按 `environment` 字段说明修正 `type` 和配置 |
| `404`    | `not_found_error` / `not_found_error`                                       | 使用当前工作空间内存在且可访问的模板或环境             |
| `409`    | `conflict_error` / `conflict_error`                                         | 同一幂等键使用相同请求正文                     |
| `503`    | `server_error` / `environment_unavailable` 或 `template_storage_unavailable` | 稍后重试；持续失败时提交工单并提供 `x-request-id`  |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。排查时保留 HTTP 状态、`x-request-id` 和脱敏后的请求正文。
