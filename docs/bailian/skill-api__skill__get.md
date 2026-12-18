> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 获取 Skill

> 查询单个 Skill 的元数据和最新版本号。

<meta property="og:title" content="获取 Skill" />

## 接口 <span id="h-skill-get-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/skills/\{skill\_id}</code></div>

  查询单个 Skill。自定义 Skill 返回主账号和工作空间下未删除的记录，包含 `checking` 和 `rejected` 状态；官方 Skill 仅返回 `active` 状态。

  此接口不返回版本列表和下载地址。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skill-get-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID
        </div>
      </div>

      ## 响应字段 <span id="h-skill-get-response" />

      返回 `SkillDTO`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          Skill 唯一标识
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span></div>

          展示名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_description</code><span className="rkb-api-type">string</span></div>

          展示描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>source</code><span className="rkb-api-type">string</span></div>

          `customer` 或 `official`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          Skill 状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>latest\_version</code><span className="rkb-api-type">string</span></div>

          最新版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>classification</code><span className="rkb-api-type">string / null</span></div>

          分类；官方 Skill 有值，自定义 Skill 为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>meta\_info</code><span className="rkb-api-type">object / null</span></div>

          官方 Skill 的元信息；自定义 Skill 为 `null`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>created\_at</code><span className="rkb-api-type">string</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>updated\_at</code><span className="rkb-api-type">string</span></div>

          更新时间
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skill-get-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills/skill_abc123" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "id": "skill_abc123",
          "display_name": "pdf3.0",
          "display_description": "Use this skill whenever the user wants to do anything with PDF files.",
          "source": "customer",
          "status": "checking",
          "latest_version": "1.0",
          "classification": null,
          "meta_info": null,
          "created_at": "2026-06-16T07:56:03Z",
          "updated_at": "2026-06-16T07:56:03Z"
        },
        "request_id": "15a89d4c-f142-4e00-a9f7-b088442417c9"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-skill-get-errors" />

| HTTP 状态码 | error\_code            | 说明                              |
| -------- | ---------------------- | ------------------------------- |
| 401      | WORKSPACE\_ID\_ILLEGAL | 身份信息缺失或无效                       |
| 400      | SKILL\_ID\_IS\_NULL    | `skill_id` 为空白                  |
| 500      | SKILL\_NOT\_EXIST      | Skill 不存在、已删除、无权访问或官方 Skill 未上架 |
