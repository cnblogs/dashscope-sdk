> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Environment

> 硬删除：环境配置一并清除，不可恢复。若需保留配置请改用归档接口。

<meta property="og:title" content="删除 Environment" />

## 前提 <span id="h-ed-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-ed-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/environments/{environment_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-ed-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          环境 ID，格式 `env_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的环境 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `environment_deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-ed-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/environments/env_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        client.environments.delete("env_xxx")
        ```

        ```java Java
        client.environments().delete("env_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-ed-resp" />

      ```json
      {
        "id": "env_xxx",
        "type": "environment_deleted",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
