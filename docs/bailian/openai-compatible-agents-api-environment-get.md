> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Environment

> 根据环境 ID 查询准备状态和已安装资产的安全元数据。

<meta property="og:title" content="获取 Environment" />

## 接口 <span id="h-oa-env-get-api" />

返回指定环境的当前状态和安全元数据。成功返回 `200`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/agents/environments/{environment_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-env-get-params" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          创建回执中的环境 ID，不是 Session ID、模板 ID 或 sandbox ID

          无请求体。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-get-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/agents/environments/ccarenv_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        import os
        from openai import OpenAI

        client = OpenAI(
            api_key=os.environ["DASHSCOPE_API_KEY"],
            base_url=os.environ["BASE_URL"],
        )

        environment = client.beta.agents.environments.retrieve("ccarenv_xxx")
        print(environment.status)
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-get-response" />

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

          `ready` 表示环境准备完成，可以创建引用该环境的 Session。`connected` 表示实例已经连接，不保证后续每条命令都成功。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-get-resp" />

      ```json
      {
        "id": "ccarenv_xxx",
        "object": "agent.environment",
        "type": "openai_hosted",
        "status": "ready",
        "files": [],
        "skills": [],
        "plugins": []
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-get-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                             |
| -------- | ------------------------------------------ | -------------------------------- |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在且可见的环境 ID             |
| `503`    | `server_error` / `environment_unavailable` | 稍后重试；持续失败时提交工单并提供 `x-request-id` |

错误正文形如 `{"error":{"type","code","message","param"}}`，网关错误可能使用不同结构。排查时保留 HTTP 状态、`x-request-id` 和环境 ID。
