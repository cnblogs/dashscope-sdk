> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建画像模板

> 创建用户画像模板，定义画像字段

<meta property="og:title" content="创建画像模板" />

创建用户画像模板，定义画像包含的字段及描述。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile\_schemas</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          画像模板名称，最多 32 个字符

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          画像模板描述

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

          - `efficient`（默认）：高效指令执行（Efficient Instruction Execution）。适合需要严格遵循抽取指令、降低响应延迟的场景。
          - `intelligent`：记忆智能抽取（Intelligent Memory Extraction）。适合需要主动从对话中提取用户信息、智能更新画像的场景。

          这两个值用于画像模板的 `extract_scene`，不适用于[同步添加记忆](/zh/model-studio/memory/add-memory)的 `extract_mode`。后者用于指定本次请求的抽取范围，例如 `profile_only` 表示仅抽取画像。

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

          画像属性定义列表，不能为空数组

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\[].name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          属性名称

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>attributes\[].description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          属性描述

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID，不传则使用默认记忆库

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      <CodeGroup>
        ```bash cURL
        curl -X POST https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile_schemas \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --header "Content-Type: application/json" \
          --data '{
            "name": "用户基础画像",
            "description": "包含年龄和兴趣的用户信息",
            "extract_scene": "efficient",
            "attributes": [
              {"name": "年龄", "description": "用户年龄"},
              {"name": "爱好", "description": "用户的兴趣爱好"},
              {"name": "职业", "description": "用户职业"}
            ]
          }'
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import (
            CreateProfileSchema, CreateProfileSchemaInput, ProfileAttribute,
        )
        import asyncio

        async def main():
            create_schema = CreateProfileSchema()
            try:
                result = await create_schema.arun(CreateProfileSchemaInput(
                    name="用户基础画像",
                    description="包含年龄和兴趣的用户信息",
                    attributes=[
                        ProfileAttribute(name="年龄", description="用户年龄"),
                        ProfileAttribute(name="爱好", description="用户的兴趣爱好"),
                        ProfileAttribute(name="职业", description="用户职业"),
                    ]
                ))
                print(f"Schema ID: {result.profile_schema_id}")
            finally:
                await create_schema.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "profile_schema_id": "50edf54eaa5842e891d959ae115205be",
        "request_id": "f190a540-814e-9c1c-873e-0661851c8fca"
      }
      ```

      <Tip>
        创建后，使用 [AddMemory](/zh/model-studio/memory/add-memory) 传入 `profile_schema` 提取画像，再用 [GetUserProfile](/zh/model-studio/memory/get-user-profile) 获取。
      </Tip>
    </div>
  </div>
</div>
