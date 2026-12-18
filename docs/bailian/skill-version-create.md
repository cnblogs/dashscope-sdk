> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 上传 Skill 新版本

> 为已有技能上传新版本的 zip 包。请求体仅含 file_id，版本号由服务端生成；新版本同样需经过安全扫描，仅 active 可挂载；已挂载旧版本的智能体不受影响。

<meta property="og:title" content="上传 Skill 新版本" />

## 前提 <span id="h-skav-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。上传新版本前需先用[File](/zh/model-studio/files-api)上传 zip 包获得 `file_id`。

## 接口 <span id="h-skav-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/skills/{skill_id}/versions</code></div>

  请求体仅含 `file_id`。版本号由服务端生成；新版本同样需经过安全扫描；已挂载旧版本的智能体不受影响。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skav-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID，格式 `skill_xxx`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段 <span id="h-skav-dto" />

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
      ## 请求示例 <span id="h-skav-eg" />

      <CodeGroup>
        ```bash curl
        curl -X POST "$AGENTSTUDIO_URL/skills/skill_xxx/versions" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
          -H "Content-Type: application/json" \
          -d '{"file_id": "file_xxx"}'
        ```

        ```python Python
        sv = client.skills.versions.create("skill_xxx", file_id="file_xxx")
        print(sv.version)
        ```

        ```java Java
        SkillVersion sv = client.skills().createVersion("skill_xxx",
            SkillCreateParam.builder().fileId("file_xxx").build());
        System.out.println(sv.getVersion());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-skav-resp" />

      ```json
      {
        "id": "skillver_xxx",
        "skill_id": "skill_xxx",
        "type": "skill_version",
        "name": "pdf3.0",
        "description": "从 SKILL.md 解析的描述",
        "version": "1.1",
        "status": "checking",
        "created_at": "2026-06-15T08:23:11.456+00:00",
        "updated_at": "2026-06-15T08:23:11.456+00:00"
      }
      ```
    </div>
  </div>
</div>
