> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取用户画像

> 查询指定用户已提取的画像属性

<meta property="og:title" content="获取用户画像" />

获取指定用户的画像属性。画像提取为异步过程；调用 AddMemory 添加对话后，首次查询可能尚未返回属性值，请按业务重试策略再次查询。

<Note>
  若返回的属性值均为空，请确认调用 [AddMemory](/zh/model-studio/memory/add-memory) 时已传入相同的 `profile_schema`。未传该参数时不会触发画像提取。
</Note>

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile\_schemas/\{profile\_schema\_id}/user\_profile</code></div>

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
          <div className="rkb-api-field-head"><code>user\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆实体 ID

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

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
          <div className="rkb-api-field-head"><code>profile.schema\_name</code><span className="rkb-api-type">string</span></div>

          画像模板名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile.schema\_description</code><span className="rkb-api-type">string</span></div>

          画像模板描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile.attributes</code><span className="rkb-api-type">array</span></div>

          画像属性列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile.attributes\[].id</code><span className="rkb-api-type">string</span></div>

          属性 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile.attributes\[].name</code><span className="rkb-api-type">string</span></div>

          属性名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile.attributes\[].value</code><span className="rkb-api-type">string</span></div>

          属性值
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      <CodeGroup>
        ```bash cURL
        curl -X GET "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile_schemas/{profile_schema_id}/user_profile?user_id=user_001" \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --header "Content-Type: application/json"
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import (
            GetUserProfile, GetUserProfileInput,
        )
        import asyncio

        async def main():
            get_profile = GetUserProfile()
            try:
                profile = await get_profile.arun(GetUserProfileInput(
                    schema_id="YOUR_SCHEMA_ID",
                    user_id="user_001"
                ))
                for attr in profile.profile.attributes:
                    print(f"{attr.name}: {attr.value or '未提取'}")
            finally:
                await get_profile.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "profile": {
          "attributes": [
            {"id": "bb28e6cd522443fc9bf7e75b1377bf9d", "name": "年龄", "value": "28"},
            {"id": "04eb06f5f04a437b82d07ceb088103f9", "name": "爱好", "value": "踢足球"},
            {"id": "2eff4652a6bc47b0803635033b1e08dd", "name": "职业", "value": "软件工程师"}
          ],
          "schema_description": "包含年龄和兴趣的用户信息",
          "schema_name": "用户基础画像"
        },
        "request_id": "78cb6090-a7a5-9897-861c-082a64b43d97"
      }
      ```

      <Tip>
        完整画像流程参见[使用用户画像](/zh/model-studio/memory/user-profile)。
      </Tip>
    </div>
  </div>
</div>
