> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询事件

> 查询异步添加记忆事件的执行状态与结果

<meta property="og:title" content="查询事件" />

查询[异步添加记忆](/zh/model-studio/memory/add-memory-async)生成的事件，获取执行状态和抽取结果。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/events/\{event\_id}</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>event\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          事件 ID

          <div className="rkb-api-meta">位置：<code>Path</code></div>
        </div>
      </div>

      ## 响应字段

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events</code><span className="rkb-api-type">array</span></div>

          事件列表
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

          事件类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].memory\_library\_id</code><span className="rkb-api-type">string</span></div>

          记忆库 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].resource\_id</code><span className="rkb-api-type">string</span></div>

          资源 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].resource\_type</code><span className="rkb-api-type">string</span></div>

          资源类型：`observation`、`skill`、`user_profile`、`custom_observation` 或 `custom_skill`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].status</code><span className="rkb-api-type">string</span></div>

          事件状态：`PENDING`、`RUNNING`、`SUCCEEDED`、`FAILED` 或 `UNRECORDED`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].updated\_at</code><span className="rkb-api-type">integer</span></div>

          更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].user\_id</code><span className="rkb-api-type">string</span></div>

          子用户 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result</code><span className="rkb-api-type">array</span></div>

          执行结果。任务成功后返回抽取结果
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result\[].memory\_type</code><span className="rkb-api-type">string</span></div>

          记忆类型：`observation`、`skill` 或 `user_profile`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result\[].content</code><span className="rkb-api-type">string</span></div>

          `ADD` 或 `UPDATE` 时为新内容，`DELETE` 时为旧内容
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result\[].name</code><span className="rkb-api-type">string</span></div>

          用户画像属性名称，仅画像结果存在时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result\[].event</code><span className="rkb-api-type">string</span></div>

          操作类型：`ADD`、`UPDATE` 或 `DELETE`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result\[].memory\_node\_id</code><span className="rkb-api-type">string</span></div>

          observation 或 skill 的记忆节点 ID；user\_profile 结果不返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>events\[].result\[].old\_content</code><span className="rkb-api-type">string</span></div>

          更新前的内容，仅 `event` 为 `UPDATE` 时返回
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash cURL
      curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/events/07c054c438584f279ff7db7c3243fa51' \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json
      {
        "request_id": "bb499327-79c6-9a65-9f2d-c0c6abda6419",
        "events": [
          {
            "created_at": 1784602119,
            "event_id": "07c054c438584f279ff7db7c3243fa51",
            "event_type": "ADD_ASYNC",
            "memory_library_id": "memory_library_001",
            "resource_id": "project_001",
            "resource_type": "observation",
            "status": "SUCCEEDED",
            "updated_at": 1784602150,
            "user_id": "user_001",
            "result": [
              {
                "memory_type": "observation",
                "content": "用户想去非洲",
                "event": "DELETE",
                "memory_node_id": "3127d7445a57442d9f700d534b1b14e3"
              }
            ]
          }
        ]
      }
      ```

      <Tip>
        `status` 为 `PENDING` 或 `RUNNING` 时任务仍在后台执行，请稍后重新查询。
      </Tip>
    </div>
  </div>
</div>
