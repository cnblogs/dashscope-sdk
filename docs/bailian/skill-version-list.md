> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出 Skill 版本

> 按版本号倒序返回技能的全部版本。status=rejected 的版本会附带 additional_properties.error_info，按文件路径列出安全审查问题。仅 active 可挂载。

<meta property="og:title" content="列出 Skill 版本" />

## 前提 <span id="h-sklv-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-sklv-endpoint" />

按版本号倒序返回。每项含 `version`、`status`、`created_at`。

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/skills/{skill_id}/versions</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-sklv-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID，格式 `skill_xxx`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 查询参数 <span id="h-sklv-q" />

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
      ## 请求示例 <span id="h-sklv-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/skills/skill_xxx/versions?limit=20" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        for sv in client.skills.versions.list("skill_xxx", limit=20):
            print(sv.version, sv.created_at)
        ```

        ```java Java
        CursorPage<SkillVersion> versions = client.skills().listVersions(
            "skill_xxx", SkillListParam.builder().limit(20).build());
        for (SkillVersion sv : versions.getData()) System.out.println(sv.getVersion() + " " + sv.getCreatedAt());
        ```
      </CodeGroup>
    </div>
  </div>
</div>

## 响应示例 <span id="h-sklv-resp" />

```json
{
  "data": [
    {
      "id": "skillver_xxx",
      "skill_id": "skill_xxx",
      "type": "skill_version",
      "name": "pdf3.0",
      "description": "从 SKILL.md 解析的描述",
      "version": "1.1",
      "status": "active",
      "created_at": "2026-06-16T08:12:47+00:00",
      "updated_at": "2026-06-16T08:14:30+00:00"
    },
    {
      "id": "skillver_xxx",
      "skill_id": "skill_xxx",
      "type": "skill_version",
      "name": "pdf3.0",
      "description": "从 SKILL.md 解析的描述",
      "version": "1.0",
      "status": "rejected",
      "created_at": "2026-06-16T07:56:03+00:00",
      "updated_at": "2026-06-16T07:57:42+00:00",
      "additional_properties": {
        "error_info": {
          "/index.js": "[Dangerous Tools Without Confirmation] Line 179: ...",
          "/SKILL.md": "[Dangerous Tools Without Confirmation] Line 10: ..."
        }
      }
    }
  ],
  "next_page": "xxx",
  "request_id": "xxx"
}
```

响应包含 `data`（Skill Version 对象数组）与 `next_page`。Skill Version 对象字段如下：

<div className="rkb-api">
  <div className="rkb-api-fields">
    <div className="rkb-api-group">
      ## 响应字段 <span id="h-sklv-resp-2" />

      <div className="rkb-api-field">
        <div className="rkb-api-field-head"><code>data</code><span className="rkb-api-type">array\<Skill Version></span></div>

        Skill Version 对象数组

        <Accordion title="data[] Skill Version 对象字段">
          <div className="rkb-api-children">
            <span id="h-sklv-dto" />

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

              版本 ID，格式 `skillver_xxx`
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

              所属技能 ID
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

              固定为 `skill_version`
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
              <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

              版本号，由服务端生成
            </div>

            <div className="rkb-api-field">
              <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

              扫描状态：`checking` / `active` / `rejected`，仅 `active` 可挂载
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
              <div className="rkb-api-field-head"><code>additional\_properties</code><span className="rkb-api-type">object</span></div>

              仅 `status=rejected` 时返回，含 `error_info`：按 zip 包内文件路径列出的安全审查问题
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
