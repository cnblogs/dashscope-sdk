> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 归档 Session

> 归档会话：status 置为 terminated 终态，archived_at 填入归档时间，事件历史仍可查询。

<meta property="og:title" content="归档 Session" />

## 前提 <span id="h-sa-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-sa-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/sessions/{session_id}/archive</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sa-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>session\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Session ID，格式 `sesn_<ULID>`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-sa-dto" />

        响应为 Session 对象。字段如下：

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          会话 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `session`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          归档后置为 `terminated`（终态）
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

          智能体配置快照

          <div className="rkb-api-children">
            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              Agent ID，格式 `agent_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

              要锁定的版本号；不传使用最新版本
            </div>
          </div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>environment\_id</code><span className="rkb-api-type">string</span></div>

          绑定的运行环境 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>title</code><span className="rkb-api-type">string</span></div>

          会话标题
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>metadata</code><span className="rkb-api-type">object</span></div>

          业务自定义键值
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string</span></div>

          归档时间，ISO 8601；归档接口返回的对象中该字段一定非空
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          最近更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sa-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/sessions/sesn_xxx/archive" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        client.sessions.archive("sesn_xxx")
        ```

        ```java Java
        client.sessions().archive("sesn_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-sa-resp" />

      返回完整 session 对象，`status` 置为 `terminated`，`archived_at` 被填入归档时间。

      ```json
      {
        "id": "sesn_xxx",
        "type": "session",
        "status": "terminated",
        "agent": {
          "id": "agent_xxx",
          "type": "agent",
          "version": 1,
          "name": "data-analyst",
          "model": {"id": "qwen3.7-max"},
          "system": "你是数据分析专家，使用 pandas 处理 CSV 文件。",
          "tools": []
        },
        "environment_id": "env_xxx",
        "title": "Q3 销售数据分析",
        "metadata": {"biz_ticket_id": "1234"},
        "archived_at": "2026-05-28T11:00:00Z",
        "created_at": "2026-05-28T08:23:11Z",
        "updated_at": "2026-05-28T11:00:00Z",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
