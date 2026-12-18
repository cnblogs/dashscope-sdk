> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 更新记忆

> 更新指定记忆节点的内容

<meta property="og:title" content="更新记忆" />

更新指定记忆节点的内容。接口会自动识别节点类型并格式化内容。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">PATCH</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory\_nodes/\{memory\_node\_id}</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          记忆节点 ID

          <div className="rkb-api-meta">位置：<code>Path</code></div>
        </div>
      </div>

      ## 请求体

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>custom\_content</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          更新后的记忆内容

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>meta\_data</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          元信息。增量更新，未指定的键保持不变

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          节点为 skill 类型时，必须同时传入 `skill_name`、`skill_description` 和 `skill_tags`

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_description</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          skill 描述。必填条件同 `skill_name`

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_tags</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-required">条件必填</span></div>

          skill 标签。必填条件同 `skill_name`

          <div className="rkb-api-meta">位置：<code>Body</code></div>
        </div>
      </div>

      ## 响应字段

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      <CodeGroup>
        ```bash cURL
        curl --location --request PATCH 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory_nodes/42dfc089dfa7409889966960a95c3b7e' \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --header 'Content-Type: application/json' \
          --data '{
            "custom_content": "更新后的记忆内容",
            "memory_library_id": "memory_library_001",
            "meta_data": {"location_name": "杭州"}
          }'
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import UpdateMemory
        import asyncio

        async def main():
            update_memory = UpdateMemory()
            try:
                await update_memory.arun(
                    memory_node_id="MEMORY_NODE_ID",
                    user_id="user_001",
                    custom_content="还要提醒我上午10点吃药。"
                )
                print("更新成功")
            finally:
                await update_memory.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "request_id": "cc2690f9f2b3485a93013e5705c91241"
      }
      ```

      <Tip>
        删除记忆使用 [DeleteMemory](/zh/model-studio/memory/delete-memory)。
      </Tip>
    </div>
  </div>
</div>
