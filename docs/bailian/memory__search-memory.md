> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 搜索记忆

> 基于语义检索返回与查询最相关的历史记忆

<meta property="og:title" content="搜索记忆" />

根据对话消息进行相似度检索，返回与查询相关的记忆节点。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory\_nodes/search</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array</span><span className="rkb-api-required">必填</span></div>

          查询所使用的对话消息列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].role</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          消息角色
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content</code><span className="rkb-api-type">string / array</span><span className="rkb-api-optional">可选</span></div>

          消息内容，支持文本字符串或多模态内容数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content\[].type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          内容类型：`text` 或 `image_url`。仅支持多模态能力的项目会解析图片
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content\[].text</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          文本内容。`type` 为 `text` 时传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content\[].image\_url</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

          图片信息。`type` 为 `image_url` 时传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content\[].image\_url.url</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          图片 URL
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>user\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          子用户 ID，用于隔离记忆
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>project\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          项目 ID，用于二级隔离，与 `project_ids` 互斥
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>project\_ids</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

          多个项目 ID，与 `project_id` 互斥
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>top\_k</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          最大召回数量，默认值为 `10`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>min\_score</code><span className="rkb-api-type">number</span><span className="rkb-api-optional">可选</span></div>

          最小分数阈值，低于该分数的结果会被过滤。默认值为 `0.3`，仅 `plan_version` 为 `pro` 时生效
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_types</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

          记忆类型筛选。可选值为 `observation`、`skill`，默认值为 `["observation"]`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plan\_version</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          收费计划：`pro` 或 `lite`，默认值为 `pro`。不区分大小写，传入其他值会报错
        </div>
      </div>

      <Note>
        `pro` 计划支持按 `min_score` 过滤结果；`lite` 计划不使用该参数。计费信息请参见[计费说明](/zh/model-studio/memory/billing)。
      </Note>

      ## 响应字段

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>plan\_version</code><span className="rkb-api-type">string</span></div>

          本次搜索生效的收费计划：`pro` 或 `lite`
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

          记忆相关时间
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
          <div className="rkb-api-field-head"><code>memory\_nodes\[].memory\_type</code><span className="rkb-api-type">string</span></div>

          记忆类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].status</code><span className="rkb-api-type">string</span></div>

          记忆状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].score</code><span className="rkb-api-type">number</span></div>

          搜索分数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].project\_id</code><span className="rkb-api-type">string</span></div>

          项目 ID，存在时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].multimodal\_medias</code><span className="rkb-api-type">array</span></div>

          多模态资源，存在时返回
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      <CodeGroup>
        ```bash cURL
        curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/memory_nodes/search' \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --header 'Content-Type: application/json' \
          --data '{
            "user_id": "user_001",
            "memory_library_id": "memory_library_001",
            "project_ids": ["project_001"],
            "messages": [
              {"role": "user", "content": "明天上午十一点我有什么日程安排？"}
            ],
            "top_k": 10,
            "min_score": 0.3,
            "memory_types": ["observation"],
            "plan_version": "pro"
          }'
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import (
            SearchMemory, SearchMemoryInput, Message,
        )
        import asyncio

        async def main():
            search_memory = SearchMemory()
            try:
                result = await search_memory.arun(SearchMemoryInput(
                    user_id="user_001",
                    messages=[Message(role="user", content="我需要做什么？")],
                    top_k=10,
                    min_score=0.6
                ))
                for node in result.memory_nodes:
                    print(f"记忆: {node.content}")
            finally:
                await search_memory.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "request_id": "416f3d78-2bba-9852-ac15-4b3bcee6c7e4",
        "plan_version": "pro",
        "memory_nodes": [
          {
            "memory_node_id": "cafff28fd3a44c04ac5a65d1ea0858b7",
            "content": "用户需要明天上午十一点被提醒点外卖",
            "timestamp": 1783267200,
            "created_at": 1783254720,
            "updated_at": 1783254720,
            "media_desc": "",
            "meta_data": {"location_name": "北京"},
            "memory_type": "observation",
            "status": "valid",
            "score": 0.651,
            "project_id": "project_001",
            "multimodal_medias": []
          }
        ]
      }
      ```

      <Tip>
        查看分页记忆列表使用 [ListMemory](/zh/model-studio/memory/list-memory)。
      </Tip>
    </div>
  </div>
</div>
