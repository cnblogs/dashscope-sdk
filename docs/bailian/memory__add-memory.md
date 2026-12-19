> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 添加记忆

> 将对话或自定义内容同步写入记忆，自动提取关键信息

<meta property="og:title" content="添加记忆" />

将对话记录或自定义内容同步保存为记忆，并在响应中直接返回提取结果。推荐使用[异步添加记忆](/zh/model-studio/memory/add-memory-async)。对于实时性要求较高的场景，若记忆规则使用高效指令执行（`efficient`），可使用同步接口；若使用记忆智能抽取（`intelligent`），同步请求可能超时。

<Note>
  调用前请确保已获取 API Key，详见[鉴权](/zh/model-studio/memory/authentication)。
</Note>

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/add</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">二选一</span></div>

          对话消息列表。`messages` 与 `custom_content` 至少传入一个
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].role</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          消息角色，支持 `user`、`assistant` 和 `tool`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content</code><span className="rkb-api-type">string / array</span><span className="rkb-api-optional">可选</span></div>

          消息内容。可传文本字符串，或传入包含文本和图片的多模态内容数组
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].content\[].type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          内容类型：`text` 或 `image_url`。仅支持多模态能力的项目会解析图片，其他项目不进行多模态解析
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
          <div className="rkb-api-field-head"><code>messages\[].tool\_calls</code><span className="rkb-api-type">array</span><span className="rkb-api-optional">可选</span></div>

          `assistant` 发起的工具调用，采用 OpenAI 格式。工具消息仅用于 skill 抽取，其他抽取类型会过滤工具消息
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].tool\_calls\[].id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          工具调用 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].tool\_calls\[].type</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          工具调用类型，固定为 `function`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].tool\_calls\[].function</code><span className="rkb-api-type">object</span><span className="rkb-api-required">条件必填</span></div>

          函数调用信息。存在 `tool_calls` 时必须传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].tool\_calls\[].function.name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          函数名称。存在工具调用时必须传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].tool\_calls\[].function.arguments</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          函数参数，必须是 JSON 字符串，而不是对象
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>messages\[].tool\_call\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          `role` 为 `tool` 时，传入对应的工具调用 ID。工具消息仅用于 skill 抽取
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>custom\_content</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">二选一</span></div>

          自定义内容。传入后直接保存，不再基于 `messages` 抽取
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>user\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          子用户 ID，用于隔离记忆
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID，不传则使用默认记忆库
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>project\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          自定义项目 ID，用于记忆二级隔离
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schema</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          用户画像模板 ID；需要提取用户画像时传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>extract\_mode</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          本次请求的抽取范围。`profile_only` 表示仅抽取画像，此时必须同时传入 `profile_schema` 和 `messages`。要选择高效指令执行或记忆智能抽取，请设置[画像模板](/zh/model-studio/memory/create-schema)的 `extract_scene`，不要将 `efficient` 或 `intelligent` 传给 `extract_mode`。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>meta\_data</code><span className="rkb-api-type">object</span><span className="rkb-api-optional">可选</span></div>

          自定义元信息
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

          发生变更的记忆列表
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
          <div className="rkb-api-field-head"><code>memory\_nodes\[].event</code><span className="rkb-api-type">string</span></div>

          记忆事件：`ADD`、`UPDATE` 或 `DELETE`，存在时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_nodes\[].old\_content</code><span className="rkb-api-type">string</span></div>

          更新前的内容，仅 `event` 为 `UPDATE` 时返回
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      <CodeGroup>
        ```bash cURL
        curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/add' \
          --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
          --header 'Content-Type: application/json' \
          --data '{
            "user_id": "user_001",
            "messages": [
              {"role": "user", "content": "每天上午11点提醒我点外卖。"},
              {"role": "assistant", "content": "没问题。"}
            ],
            "meta_data": {"location_name": "北京"}
          }'
        ```

        ```python Python
        from agentscope_runtime.tools.modelstudio_memory import (
            AddMemory, AddMemoryInput, Message,
        )
        import asyncio

        async def main():
            add_memory = AddMemory()
            try:
                await add_memory.arun(AddMemoryInput(
                    user_id="user_001",
                    messages=[
                        Message(role="user", content="每天上午9点提醒我喝水"),
                        Message(role="assistant", content="好的，已记录"),
                        Message(role="user", content="明天10点提醒我整理会议纪要。"),
                    ]
                ))
                print("记忆写入成功")
            finally:
                await add_memory.close()

        asyncio.run(main())
        ```
      </CodeGroup>

      ## 响应示例

      ```json
      {
        "request_id": "048983ff-ed50-96e0-b0a6-482cce26cbe3",
        "memory_nodes": [
          {
            "memory_node_id": "42dfc089dfa7409889966960a95c3b7e",
            "content": "用户需要每天上午11点被提醒点外卖",
            "event": "ADD"
          }
        ]
      }
      ```

      <Tip>
        写入后，使用 [SearchMemory](/zh/model-studio/memory/search-memory) 检索记忆。
      </Tip>
    </div>
  </div>
</div>
