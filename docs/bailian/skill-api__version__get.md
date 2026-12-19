> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取版本详情

> 查询指定版本的元数据和扫描状态。

<meta property="og:title" content="获取版本详情" />

## 接口 <span id="h-skill-version-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/skills/\{skill\_id}/versions/\{version}</code></div>

  查询指定版本。版本号精确匹配，不回退到最新版本。

  官方 Skill 仅可查询 `active` 版本，其他状态按版本不存在处理。已删除版本按不存在处理。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skill-version-get-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          版本号，例如 `1.0`
        </div>
      </div>

      ## 响应字段 <span id="h-skill-version-get-response" />

      返回 `SkillVersionDTO`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          版本记录唯一标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `skill_version`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

          所属 Skill ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span></div>

          该版本的展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_description</code><span className="rkb-api-type">string</span></div>

          该版本的展示描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

          版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          版本状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>additional\_properties</code><span className="rkb-api-type">object / null</span></div>

          扩展属性；安全扫描未通过时包含 `error_info`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skill-version-get-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills/skill_abc123/versions/1.0" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "id": "skillver_xxxxxxxxxxxxxxxxxxxxxx",
          "type": "skill_version",
          "skill_id": "skill_abc123",
          "display_name": "My Custom Skill",
          "display_description": "从 SKILL.md 解析的描述",
          "version": "1.0",
          "status": "checking",
          "created_at": "2026-06-15T08:23:11Z",
          "updated_at": "2026-06-15T08:23:11Z",
          "additional_properties": null
        },
        "request_id": "15a89d4c-f142-4e00-a9f7-b088442417c9"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-skill-version-get-errors" />

| HTTP 状态码 | error\_code                | 说明                                |
| -------- | -------------------------- | --------------------------------- |
| 401      | WORKSPACE\_ID\_ILLEGAL     | 身份信息缺失或无效                         |
| 400      | SKILL\_ID\_IS\_NULL        | `skill_id` 为空白                    |
| 400      | SKILL\_VERSION\_IS\_NULL   | `version` 为空白                     |
| 500      | SKILL\_NOT\_EXIST          | Skill 不存在、已删除或无权访问                |
| 500      | SKILL\_VERSION\_NOT\_EXIST | 版本不存在、已删除或官方 Skill 的非 `active` 版本 |
