> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Skill

> 从已上传的 zip 包创建技能。请求体仅含 file_id，name 与 description 由服务端从 zip 包内的 SKILL.md 解析得到。新建技能进入 checking，扫描通过后变为 active，仅 active 可挂载到智能体；命中安全风险变为 rejected。

<meta property="og:title" content="创建 Skill" />

## 前提 <span id="h-skc-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。创建技能前需先用[File](/zh/model-studio/files-api)上传 zip 包获得 `file_id`。zip 包根目录须包含 `SKILL.md`，声明技能名称与描述。

## 接口 <span id="h-skc-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/skills</code></div>

  请求体仅含 `file_id`，对应文件须为 `.zip` 且通过审核。`name` 与 `description` 由服务端从 zip 包内的 `SKILL.md` 解析得到。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      <div className="rkb-api-group">
        ## 响应字段 <span id="h-skc-dto" />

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
      ## 请求示例 <span id="h-skc-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/skills" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"file_id": "file_xxx"}'
        ```

        ```python Python
        skill = client.skills.create(file_id="file_xxx")
        print(skill.id)
        ```

        ```java Java
        Skill skill = client.skills().create(SkillCreateParam.builder()
            .fileId("file_xxx").build());
        System.out.println(skill.getId());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-skc-resp" />

      ```json
      {
        "id": "skill_xxx",
        "type": "skill",
        "name": "pdf3.0",
        "description": "Use this skill whenever the user wants to do anything with PDF files...",
        "source": "customer",
        "status": "checking",
        "latest_version": "1.0",
        "created_at": "2026-06-16T07:56:03Z",
        "updated_at": "2026-06-16T07:56:03Z",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>

## 扫描状态 <span id="h-skc-status" />

新建技能或上传新版本进入 `checking` 状态，扫描通过后变为 `active` 才可挂载到智能体；命中安全风险变为 `rejected`，不能挂载，可根据版本信息获取具体错误原因。删除后状态为 `deleted`。
