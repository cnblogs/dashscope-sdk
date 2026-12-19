> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Skill

> cursor 分页列出技能，按 created_at 倒序。支持按来源过滤（自建或阿里云百炼官方）。仅 active 状态可挂载到智能体。

<meta property="og:title" content="列出 Skill" />

## 前提 <span id="h-skl-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-skl-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/skills</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 查询参数 <span id="h-skl-q" />

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>limit</code><span className="rkb-api-type">int</span><span className="rkb-api-optional">默认 20</span></div>

          每页数量，最大 100
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 —</span></div>

          首次不传，后续传上一次响应的 `next_page`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">默认 `customer`</span></div>

          来源筛选：`customer`（自建）或 `official`（阿里云百炼官方）
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skl-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/skills?source=customer&limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for skill in client.skills.list(source="customer", limit=20):
            print(skill.id, skill.name)
        ```

        ```java Java
        CursorPage<Skill> page = client.skills().list(SkillListParam.builder()
            .source("customer").limit(20).build());
        for (Skill s : page.getData()) System.out.println(s.getId() + " " + s.getName());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

## 响应示例 <span id="h-skl-resp" />

```json
{
  "data": [
    {
      "id": "skill_xxx",
      "type": "skill",
      "name": "pdf3.0",
      "description": "Use this skill whenever the user wants to do anything with PDF files...",
      "source": "customer",
      "status": "active",
      "latest_version": "1.1",
      "created_at": "2026-06-16T07:56:03+00:00",
      "updated_at": "2026-06-16T08:12:47+00:00"
    }
  ],
  "next_page": "skill_xxx",
  "request_id": "xxx"
}
```

响应包含 `data`（Skill 对象数组）与 `next_page`。Skill 对象字段如下：

<div className="rkb-api">
  <div className="rkb-api-fields">
    <div className="rkb-api-group">
      ## 响应字段 <span id="h-skl-resp-2" />

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Skill></span></div>

        Skill 对象数组

        <Accordion title="data[] Skill 对象字段">
          <div className="rkb-api-children">
            <span id="h-skl-dto" />

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              技能 ID，格式 `skill_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              固定为 `skill`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>name</code><span className="rkb-api-type">string</span></div>

              从 zip 包内 `SKILL.md` 解析得到
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>description</code><span className="rkb-api-type">string</span></div>

              从 zip 包内 `SKILL.md` 解析得到
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span></div>

              来源：`customer`（自建） / `official`（阿里云百炼官方）
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              扫描状态：`checking` / `active` / `rejected` / `deleted`，仅 `active` 可挂载
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>latest\_version</code><span className="rkb-api-type">string</span></div>

              最新版本号，挂载到智能体时不能锁定到 `latest`，必须指定具体版本号
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

              创建时间，ISO 8601
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

              最近更新时间，ISO 8601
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
</div>
