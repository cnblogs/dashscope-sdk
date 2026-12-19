> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 Skill 版本

> 返回指定版本的元数据与扫描状态。仅 active 可挂载。

<meta property="og:title" content="查询 Skill 版本" />

## 前提 <span id="h-skgv-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-skgv-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/skills/{skill_id}/versions/{version}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skgv-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID，格式 `skill_xxx`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          版本号
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-skgv-dto" />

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
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skgv-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/skills/skill_xxx/versions/1.0" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        sv = client.skills.versions.retrieve("skill_xxx", "1.0")
        print(sv.version, sv.status)
        ```

        ```java Java
        SkillVersion v = client.skills().retrieveVersion("skill_xxx", "1.0");
        System.out.println(v.getVersion() + " " + v.getStatus());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-skgv-resp" />

      ```json
      {
        "id": "skillver_xxx",
        "skill_id": "skill_xxx",
        "type": "skill_version",
        "name": "pdf3.0",
        "description": "从 SKILL.md 解析的描述",
        "version": "1.0",
        "status": "active",
        "created_at": "2026-06-16T07:56:03+00:00",
        "updated_at": "2026-06-16T07:57:42+00:00"
      }
      ```
    </div>
  </div>
</div>
