> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除记忆

> 删除指定记忆节点，删除后不可恢复

<meta property="og:title" content="删除记忆" />

删除指定的记忆节点。

<Warning>
  删除操作不可逆，请谨慎操作。
</Warning>

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory\_nodes/\{memory\_node\_id}</code></div>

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

      ## 查询参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID。不传时按默认记忆库解析

          <div className="rkb-api-meta">位置：<code>Query</code></div>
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
        curl --location --request DELETE 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory_nodes/42dfc089dfa7409889966960a95c3b7e?memory_library_id=memory_library_001' \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import (
            DeleteMemory, DeleteMemoryInput,
        )
        import asyncio

        async def main():
            delete_memory = DeleteMemory()
            try:
                await delete_memory.arun(DeleteMemoryInput(
                    user_id="user_001",
                    memory_node_id="MEMORY_NODE_ID"
                ))
                print("删除成功")
            finally:
                await delete_memory.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "request_id": "a1b2c3d4-5678-90ab-cdef-1234567890ab"
      }
      ```

      <Tip>
        用户画像 API 参见 [CreateProfileSchema](/zh/model-studio/memory/create-schema)。
      </Tip>
    </div>
  </div>
</div>
