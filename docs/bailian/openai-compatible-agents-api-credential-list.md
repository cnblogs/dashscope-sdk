> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Credential

> 分页列出指定 Vault 下的 Credential，支持元数据和归档状态筛选。

<meta property="og:title" content="列出 Credential" />

## 接口 <span id="h-oa-cl-endpoint" />

路径相对 Base URL。每个请求携带 `Authorization: Bearer $DASHSCOPE_API_KEY`，认证方式见[认证](/zh/model-studio/openai-compatible-agents-api-authentication)。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/vaults/{vault_id}/credentials</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 路径参数 <span id="h-oa-cl-req" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          父 Vault ID，按不透明 ID 使用

          ## 查询参数 <span id="h-oa-cl-req-query" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 20，范围 1–100。空字符串、0、负数、非数字或超出范围返回 `400`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>order</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          排序方向，`asc` 或 `desc`，默认 `desc`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>after</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          上一页的 `last_id`。从该项之后开始，不包含该项
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata\[key]</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          元数据过滤条件，按 metadata 精确匹配，多个条件之间为 AND
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          Credential 状态：`active` 或 `archived`，默认两者都包含。也支持重复传入 `status[]`，值会合并为筛选集合

          `before` 不是支持参数。Credential 只会列出路径 Vault 下的资源，`after` 游标必须属于同一个 Vault。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-oa-credential-list-eg" />

      <CodeGroup>
        ```bash curl
        curl -sS "$BASE_URL/vaults/vlt_xxx/credentials?limit=20&order=desc&status=active" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        import os
        import requests

        resp = requests.get(
            f"{os.environ['BASE_URL']}/vaults/vlt_xxx/credentials",
            headers={"Authorization": f"Bearer {os.environ['DASHSCOPE_API_KEY']}"},
            params={"limit": 20, "order": "desc", "status": "active"},
        )
        print(resp.json())
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-oa-cl-resp" />

        `200`，返回列表信封：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          列表对象类型，固定为 `list`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array</span></div>

          当前页的 Credential 数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>first\_id</code><span className="rkb-api-type">string / null</span></div>

          当前页首项 ID。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>last\_id</code><span className="rkb-api-type">string / null</span></div>

          当前页末项 ID，下一页的 `after` 使用该值。空页为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>has\_more</code><span className="rkb-api-type">boolean</span></div>

          是否还有更多匹配资源

          ### Credential 字段 <span id="h-oa-credential-list-fields" />
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Credential ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>object</code><span className="rkb-api-type">string</span></div>

          Credential 对象类型，固定为 `vault.credential`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>vault\_id</code><span className="rkb-api-type">string</span></div>

          所属 Vault ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          显示名称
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
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          元数据，字符串键值对；未设置时为 `{}`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>auth</code><span className="rkb-api-type">object</span></div>

          认证配置。

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              认证类型，固定为 `environment_variable`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>secret\_name</code><span className="rkb-api-type">string</span></div>

              环境变量名
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>networking</code><span className="rkb-api-type">object</span></div>

              目标域名配置。

              <div className="rkb-api-children">
                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                  网络访问类型，`limited` 或 `unrestricted`
                </div>

                <div className="rkb-api-field">
                  <div className="rkb-api-field-head"><code>allowed\_hosts</code><span className="rkb-api-type">array</span></div>

                  允许的目标域名或 IPv4，仅 `limited` 时返回
                </div>
              </div>
            </div>
          </div>

          响应不返回 `secret_value`、密钥标识或 `injection_location`。空页返回 `data: []`，`first_id` 和 `last_id` 为 `null`，`has_more` 为 `false`。
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-oa-credential-list-resp" />

      ```json
      {
        "object": "list",
        "data": [
          {
            "id": "vcrd_xxx",
            "object": "vault.credential",
            "vault_id": "vlt_xxx",
            "name": "crm-token",
            "created_at": 1793941200,
            "updated_at": 1793941200,
            "metadata": {"team": "support"},
            "auth": {
              "type": "environment_variable",
              "secret_name": "CRM_TOKEN",
              "networking": {
                "type": "limited",
                "allowed_hosts": ["api.example.com"]
              }
            }
          }
        ],
        "first_id": "vcrd_xxx",
        "last_id": "vcrd_xxx",
        "has_more": false
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-oa-cl-errors" />

错误响应结构见[错误码](/zh/model-studio/openai-compatible-agents-api-errors)。

| HTTP 状态码 | 错误类型 / 错误码                                        | 解决方案                                                 |
| -------- | ------------------------------------------------- | ---------------------------------------------------- |
| `400`    | `invalid_request_error` / `invalid_request_error` | 按查询参数说明修正 `limit`、`order` 或 metadata 过滤条件            |
| `401`    | `authentication_error` / `invalid_api_key`        | 在请求头携带有效的 `Authorization: Bearer $DASHSCOPE_API_KEY` |
| `404`    | `not_found_error` / `not_found_error`             | 父 Vault 不存在，或 `after` 游标不存在、已删除、跨父 Vault             |
| `500`    | `server_error` / `server_error`                   | 稍后重试；持续失败时提交工单并提供 `x-request-id`                     |
