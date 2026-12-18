> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 查询 Skill

> 返回技能元数据与最新版本号。响应结构与创建技能一致。仅 active 状态可挂载到智能体，挂载时不能锁定到 latest，必须指定具体版本号。

<meta property="og:title" content="查询 Skill" />

## 前提 <span id="h-skg-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-skg-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/skills/{skill_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skg-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID，格式 `skill_xxx`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-skg-dto" />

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

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skg-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/skills/skill_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        skill = client.skills.retrieve("skill_xxx")
        print(skill.name, skill.latest_version)
        ```

        ```java Java
        Skill s = client.skills().retrieve("skill_xxx");
        System.out.println(s.getName() + " " + s.getLatestVersion());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-skg-resp" />

      ```json
      {
        "id": "skill_xxx",
        "type": "skill",
        "name": "pdf3.0",
        "description": "Use this skill whenever the user wants to do anything with PDF files...",
        "source": "customer",
        "status": "active",
        "latest_version": "1.1",
        "created_at": "2026-06-16T07:56:03Z",
        "updated_at": "2026-06-16T08:12:47Z",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
