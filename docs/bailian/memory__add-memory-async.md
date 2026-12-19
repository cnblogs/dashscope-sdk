> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 异步添加记忆

> 异步将对话存储为记忆，通过事件 ID 查询执行状态与结果

<meta property="og:title" content="异步添加记忆" />

异步提交记忆抽取任务。接口立即返回事件 ID，实际结果通过 [GetEvent](/zh/model-studio/memory/get-event) 查询。该接口支持多项目并行抽取、技能抽取和用户画像抽取。

<Note>
  调用前请确保已获取 API Key，详见[鉴权](/zh/model-studio/memory/authentication)。
</Note>

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/add-async</code></div>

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

          自定义内容。传入后直接保存，不再基于 `messages` 抽取；不能与 `project_ids` 同时传入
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

          自定义项目 ID，与 `project_ids` 互斥
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>project\_ids</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-optional">可选</span></div>

          多个自定义项目 ID，最多 5 个，与 `project_id` 互斥；不能与 `custom_content` 同时传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schema</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          用户画像模板 ID；需要提取用户画像时传入
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>extract\_mode</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          抽取模式。`profile_only` 表示仅抽取画像
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          项目为 skill 且传入 `custom_content` 时，必须同时传入 `skill_name`、`skill_description` 和 `skill_tags`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_description</code><span className="rkb-api-type">string</span><span className="rkb-api-required">条件必填</span></div>

          skill 描述。必填条件同 `skill_name`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_tags</code><span className="rkb-api-type">array\[string]</span><span className="rkb-api-required">条件必填</span></div>

          skill 标签。必填条件同 `skill_name`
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
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span></div>

          执行任务事件 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array</span></div>

          执行任务列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].event\_id</code><span className="rkb-api-type">string</span></div>

          事件 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].event\_type</code><span className="rkb-api-type">string</span></div>

          事件类型，例如 `ADD_ASYNC`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].memory\_library\_id</code><span className="rkb-api-type">string</span></div>

          任务对应的记忆库 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].resource\_id</code><span className="rkb-api-type">string</span></div>

          任务来源 ID，例如项目 ID 或画像模板 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].resource\_type</code><span className="rkb-api-type">string</span></div>

          任务来源类型：`observation`、`skill`、`user_profile`、`custom_observation` 或 `custom_skill`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].status</code><span className="rkb-api-type">string</span></div>

          任务状态：`PENDING`、`RUNNING`、`SUCCEEDED`、`FAILED` 或 `UNRECORDED`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].updated\_at</code><span className="rkb-api-type">integer</span></div>

          状态最后更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].user\_id</code><span className="rkb-api-type">string</span></div>

          任务对应的子用户 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result</code><span className="rkb-api-type">array</span></div>

          执行结果。首次响应为空
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash cURL
      curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/add-async' \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
        --header 'Content-Type: application/json' \
        --data '{
          "memory_library_id": "memory_library_001",
          "project_ids": ["project_001"],
          "user_id": "user_001",
          "messages": [
            {"role": "user", "content": "每天上午11点提醒我点外卖，明天提醒我穿衣服。"},
            {"role": "assistant", "content": "没问题。"}
          ],
          "meta_data": {"location_name": "北京"}
        }'
      ```

      ## 响应示例

      ```json
      {
        "request_id": "048983ff-ed50-96e0-b0a6-482cce26cbe3",
        "event_id": "9d30e77a2f8e42378bf533406fdc09d9",
        "events": [
          {
            "created_at": 1784638015,
            "event_id": "9d30e77a2f8e42378bf533406fdc09d9",
            "event_type": "ADD_ASYNC",
            "memory_library_id": "memory_library_001",
            "resource_id": "project_001",
            "resource_type": "observation",
            "status": "PENDING",
            "updated_at": 1784638015,
            "user_id": "user_001",
            "result": []
          }
        ]
      }
      ```

      <Tip>
        `status` 为 `PENDING` 或 `RUNNING` 表示任务仍在后台执行，请使用 [GetEvent](/zh/model-studio/memory/get-event) 查询结果。
      </Tip>
    </div>
  </div>
</div>
