> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取画像模板

> 查看指定画像模板的字段定义与配置详情

<meta property="og:title" content="获取画像模板" />

获取指定画像模板的详情，包含字段定义和配置信息。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile\_schemas/\{profile\_schema\_id}</code></div>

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

      ## 查询参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>
      </div>

      ## 响应字段

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

          画像模板名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

          画像模板描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plan\_version</code><span className="rkb-api-type">string</span></div>

          收费计划
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>extract\_scene</code><span className="rkb-api-type">string</span></div>

          画像模板的记忆抽取模式：`efficient` 表示高效指令执行，`intelligent` 表示记忆智能抽取。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes</code><span className="rkb-api-type">array</span></div>

          画像属性列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\[].attribute\_id</code><span className="rkb-api-type">string</span></div>

          属性 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\[].name</code><span className="rkb-api-type">string</span></div>

          属性名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\[].description</code><span className="rkb-api-type">string</span></div>

          属性描述
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash cURL
      curl -X GET "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile_schemas/{profile_schema_id}" \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
        --header "Content-Type: application/json"
      ```

      ## 响应示例

      ```json
      {
        "attributes": [
          {"attribute_id": "04eb06f5f04a437b82d07ceb088103f9", "description": "用户的兴趣爱好", "name": "爱好"},
          {"attribute_id": "2eff4652a6bc47b0803635033b1e08dd", "description": "用户职业", "name": "职业"},
          {"attribute_id": "bb28e6cd522443fc9bf7e75b1377bf9d", "description": "用户年龄", "name": "年龄"}
        ],
        "description": "包含年龄和兴趣的用户信息",
        "extract_scene": "efficient",
        "name": "用户基础画像",
        "plan_version": "pro",
        "request_id": "5eb49009-6782-95f4-85da-c5f20d288d9a"
      }
      ```

      <Tip>
        更新模板使用 [UpdateProfileSchema](/zh/model-studio/memory/update-schema)。
      </Tip>
    </div>
  </div>
</div>
