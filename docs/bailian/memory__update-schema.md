> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新画像模板

> 更新画像模板的名称、描述或策略版本

<meta property="og:title" content="更新画像模板" />

更新画像模板。修改 `plan_version` 后，新写入的记忆遵循新策略版本规则，已写入的记忆不受影响。

请求体必须至少包含 `name`、`description`、`plan_version`、`extract_scene` 或 `attributes_operations` 中的一项。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">PATCH</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile\_schemas/\{profile\_schema\_id}</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schema\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          画像模板 ID

          <div className="rkb-api-meta">位置：<code>Path</code></div>
        </div>
      </div>

      ## 请求体

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          更新后的模板名称，最多 32 个字符

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          更新后的模板描述

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plan\_version</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          收费计划：`pro` 或 `lite`

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>extract\_scene</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          画像模板的记忆抽取模式：

          - `efficient`：高效指令执行，适合需要严格遵循抽取指令、降低响应延迟的场景。
          - `intelligent`：记忆智能抽取，适合需要主动从对话中提取用户信息、智能更新画像的场景。

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\_operations</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          属性变更操作列表

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\_operations\[].op</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          操作类型：`add`、`update` 或 `delete`

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\_operations\[].name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          属性名称；`op=add` 时必填，`op=update` 时可选

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\_operations\[].description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          属性描述；适用于 `add` 和 `update`

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\_operations\[].default\_value</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          属性默认值；`op=update` 时可更新

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\_operations\[].attribute\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          属性 ID；`op=update` 或 `op=delete` 时必填

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>
      </div>

      ## 请求示例

      ```bash cURL
      curl -X PATCH "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile_schemas/{profile_schema_id}" \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
        --header "Content-Type: application/json" \
        --data '{
          "name": "更新后的用户基础画像",
          "description": "包含用户的稳定属性和偏好信息",
          "plan_version": "lite",
          "extract_scene": "intelligent",
          "attributes_operations": [
            {"op": "add", "name": "喜欢的音乐", "description": "用户喜欢的音乐类型"},
            {"op": "update", "attribute_id": "attr_002", "name": "常用运动", "default_value": "跑步"},
            {"op": "delete", "attribute_id": "attr_003"}
          ]
        }'
      ```

      ## 响应示例

      ```json
      {
        "request_id": "813e8d62-062c-97d5-877b-e10f356ca7d4"
      }
      ```
    </div>
  </div>
</div>
