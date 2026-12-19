> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出记忆

> 分页查看用户的全部记忆节点

<meta property="og:title" content="列出记忆" />

分页列出指定子用户的记忆节点，可按记忆库和项目筛选。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory\_nodes</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>user\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          子用户 ID，用于隔离记忆

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>project\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          项目 ID

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_num</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          页码，默认值为 `1`

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认值为 `10`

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
          <div className="rkb-api-field-head"><code>memory\_nodes</code><span className="rkb-api-type">array</span></div>

          记忆节点列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].memory\_node\_id</code><span className="rkb-api-type">string</span></div>

          记忆节点 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].content</code><span className="rkb-api-type">string</span></div>

          记忆内容
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].timestamp</code><span className="rkb-api-type">integer</span></div>

          消息时间戳
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].updated\_at</code><span className="rkb-api-type">integer</span></div>

          更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].media\_desc</code><span className="rkb-api-type">string</span></div>

          多模态信息描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].meta\_data</code><span className="rkb-api-type">object</span></div>

          自定义元信息
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].project\_id</code><span className="rkb-api-type">string</span></div>

          添加或更新时指定的项目 ID，可能为空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].memory\_type</code><span className="rkb-api-type">string</span></div>

          记忆节点类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].status</code><span className="rkb-api-type">string</span></div>

          记忆节点状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].multimodal\_medias</code><span className="rkb-api-type">array</span></div>

          多模态资源，存在时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_num</code><span className="rkb-api-type">integer</span></div>

          当前页码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span></div>

          每页数量
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">integer</span></div>

          记忆节点总数
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      <CodeGroup>
        ```bash cURL
        curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory_nodes?user_id=user_001&memory_library_id=memory_library_001&project_id=project_001&page_size=10&page_num=1' \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import (
            ListMemory, ListMemoryInput,
        )
        import asyncio

        async def main():
            list_memory = ListMemory()
            try:
                result = await list_memory.arun(ListMemoryInput(
                    user_id="user_001",
                    page_size=10,
                    page_num=1
                ))
                for node in result.memory_nodes:
                    print(f"记忆: {node.content}")
            finally:
                await list_memory.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "request_id": "c04d36e2-8fe8-9aad-b7ae-be40d5852c35",
        "memory_nodes": [
          {
            "memory_node_id": "4fe7ea3b791a4453b5e1d117da6b7483",
            "content": "用户后天要坐汽车去上海出差，记得带身份证",
            "timestamp": 1781765684,
            "created_at": 1781765715,
            "updated_at": 1781765715,
            "media_desc": "",
            "meta_data": {},
            "project_id": "project_001",
            "memory_type": "observation",
            "status": "valid",
            "multimodal_medias": []
          }
        ],
        "page_num": 1,
        "page_size": 10,
        "total": 1
      }
      ```

      <Tip>
        修改记忆使用 [UpdateMemory](/zh/model-studio/memory/update-memory)。
      </Tip>
    </div>
  </div>
</div>
