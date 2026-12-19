> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Session

> 分页列出会话，按 created_at 倒序返回。支持按智能体、状态、创建时间范围过滤。

<meta property="og:title" content="列出 Session" />

## 前提 <span id="h-sl-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-sl-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/sessions</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-sl-q" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>agent\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          按智能体过滤
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>statuses\[]</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          多状态过滤，可重复传入。如 `?statuses[]=idle&statuses[]=running`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at\[gte] / created\_at\[lte]</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          创建时间范围，ISO 8601
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">默认 20</span></div>

          每页数量，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          首次不传，后续传上一次响应的 `next_page`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-sl-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/sessions?agent_id=agent_xxx&statuses[]=idle&limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for session in client.sessions.list(
            limit=20,
            agent_id="agent_xxx",
            statuses=["idle"],
        ):
            print(session.id, session.status, session.title)
        ```

        ```java Java
        CursorPage<Session> page = client.sessions().list(SessionListParam.builder()
            .limit(20)
            .agentId("agent_xxx")
            .statuses(Arrays.asList("idle"))
            .build());
        for (Session s : page.getData()) {
            System.out.println(s.getId() + " " + s.getStatus() + " " + s.getTitle());
        }
        ```
      </CodeGroup>
    </div>
  </div>
</div>

<div className="rkb-api">
  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-sl-resp-2" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Session></span></div>

          Session 对象数组

          <Accordion title="data[] Session 对象字段">
            <div className="rkb-api-children">
              <span id="h-sl-dto" />

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                会话 ID，格式 `sesn_<ULID>`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                固定为 `session`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

                会话状态：`idle` / `running` / `terminated`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>stop\_reason</code><span className="rkb-api-type">object / null</span></div>

                会话回到 `idle` 的原因，判别联合。`null` / `{"type":"end_turn"}` / `{"type":"retries_exhausted"}` / `{"type":"requires_action","pending_batch_id":"...","pending_call_ids":[...]}`。仅在 `status=idle` 时用于判断交互状态

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

                    `end_turn` / `requires_action` / `retries_exhausted`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>pending\_batch\_id</code><span className="rkb-api-type">string</span></div>

                    待处理的工具审批批次 ID
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>pending\_call\_ids</code><span className="rkb-api-type">array\<string></span></div>

                    待裁决的工具调用 ID 列表
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>agent</code><span className="rkb-api-type">object</span></div>

                智能体配置快照，含 `id` / `version` / `name` / `model` / `system` / `tools` 等

                <div className="rkb-api-children">
                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

                    Agent ID，格式 `agent_xxx`
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">integer</span></div>

                    要锁定的版本号；不传使用最新版本
                  </div>

                  <div className="rkb-api-field">
                    <div className="rkb-api-field-head"><code>multiagent.advisor</code><span className="rkb-api-type">object</span></div>

                    当前 Session 生效的 Advisor 快照，仅返回 `type` 与 `model`；未配置或已降级关闭时不返回或为 `null`
                  </div>
                </div>
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>capabilities.advisor</code><span className="rkb-api-type">object</span></div>

                Advisor 冻结状态，包含 `configured`、`enabled` 与 `reason`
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
                <div className="rkb-api-field-head"><code>resources</code><span className="rkb-api-type">array of object</span></div>

                挂载的资源列表。按 `type` 区分文件、记忆库和 Git 仓库；Git 仓库不返回 `authorization_token`。字段与[获取 Session](/zh/model-studio/session-get)的 `resources` 一致，包括 `id`、`type`、`url`、`mount_path`、`checkout`、`created_at`、`updated_at`。
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>archived\_at</code><span className="rkb-api-type">string / null</span></div>

                归档时间，未归档时为 `null`
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

                创建时间，ISO 8601
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

                最近更新时间，ISO 8601
              </div>

              <div className="rkb-api-field">
                <div className="rkb-api-field-head"><code>environment\_variables</code><span className="rkb-api-type">object</span></div>

                会话运行时注入的环境变量，字符串键值对，沙箱代码中可直接按名读取
              </div>
            </div>
          </Accordion>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>next\_page</code><span className="rkb-api-type">string / null</span></div>

          下一页游标；无更多数据时不返回或为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 响应示例 <span id="h-sl-resp" />

      ```json
      {
        "data": [
          {
            "id": "sesn_xxx",
            "type": "session",
            "status": "idle",
            "stop_reason": null,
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
            "resources": [
              {
                "id": "sesrsc_zzz",
                "type": "git_repository",
                "url": "https://gitlab.com/group/project",
                "mount_path": "/workspace/project",
                "checkout": {"type": "branch", "name": "main"},
                "created_at": "2026-11-28T02:00:55Z",
                "updated_at": "2026-11-28T02:00:55Z"
              }
            ],
            "metadata": {"biz_ticket_id": "1234"},
            "archived_at": null,
            "created_at": "2026-05-28T08:23:11.456000Z",
            "updated_at": "2026-05-28T08:23:25.789000Z",
            "environment_variables": {"API_BASE_URL": "https://api.example.com", "LOG_LEVEL": "info"}
          }
        ],
        "next_page": "xxx",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
