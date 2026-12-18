> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Environment template

> 删除指定的环境模板。

<meta property="og:title" content="删除 Environment template" />

## 接口 <span id="h-oa-env-template-delete-endpoint" />

成功返回 `200` 和删除信封。删除后再次获取或删除返回 `404`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/agents/environments/templates/{template_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-env-template-delete-path" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>template\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          环境模板 ID

          本接口没有请求体和 Query 参数。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-environment-template-delete-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS -X DELETE "$BASE_URL/agents/environments/templates/envtmpl_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "OpenAI-Beta: agents=v1"
        ```

        ```python Python
        client.beta.agents.environments.templates.delete("envtmpl_xxx")
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-env-template-delete-response" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的环境模板 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          环境模板删除结果对象类型，固定为 `agent.environment.template.deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>deleted</code><span className="rkb-api-type">boolean</span></div>

          是否删除成功，删除成功时为 `true`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-environment-template-delete-resp" />

      ```json
      {
        "id": "envtmpl_xxx",
        "object": "agent.environment.template.deleted",
        "deleted": true
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-env-template-delete-errors" />

| HTTP 状态码 | 错误类型 / 错误码                                 | 解决方案                                                 |
| -------- | ------------------------------------------ | ---------------------------------------------------- |
| `401`    | `authentication_error` / `invalid_api_key` | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`      | 使用当前工作空间中存在的环境模板 ID                                  |
| `500`    | `server_error` / `server_error`            | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
