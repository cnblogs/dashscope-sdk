> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出版本

> 分页查询 Skill 的版本，新版本在前。

<meta property="og:title" content="列出版本" />

## 接口 <span id="h-skill-version-list-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/skills/\{skill\_id}/versions</code></div>

  分页查询 Skill 的版本，新版本在前。自定义 Skill 返回未删除的全部版本，包含 `checking` 和 `rejected` 状态；官方 Skill 仅返回 `active` 版本。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skill-version-list-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID

          <div className="rkb-api-meta">位置：<code>Path</code></div>
        </div>
      </div>

      ## 查询参数 <span id="h-skill-version-list-params-query" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageNo</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          页码，默认 1，最小 1

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>pageSize</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          单页条数，默认 20，取值范围 1 到 100

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>
      </div>

      ## 响应字段 <span id="h-skill-version-list-response" />

      `data` 为分页对象，`items` 每项为 `SkillVersionDTO`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>items</code><span className="rkb-api-type">array\<SkillVersionDTO></span></div>

          当前页版本列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">long</span></div>

          版本总数
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_no</code><span className="rkb-api-type">integer</span></div>

          当前页码
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span></div>

          单页条数
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skill-version-list-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills/skill_abc123/versions?pageNo=1&pageSize=10" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "items": [
            {
              "id": "skillver_NWQ3YmQ1OTRjNGFmxxxxxx",
              "type": "skill_version",
              "skill_id": "skill_abc123",
              "display_name": "workflow-automation",
              "display_description": "将多个技能串联成自动化工作流",
              "version": "1.0",
              "status": "rejected",
              "created_at": "2026-05-11T09:25:43Z",
              "updated_at": "2026-05-11T09:31:01Z",
              "additional_properties": {
                "error_info": {
                  "/index.js": "[Dangerous Tools Without Confirmation] Line 179: ...",
                  "/SKILL.md": "[Dangerous Tools Without Confirmation] Line 10: ..."
                }
              }
            }
          ],
          "total": 1,
          "page_no": 1,
          "page_size": 10
        },
        "request_id": "28e054b1-2cc4-4e0f-bac5-0c1395b1d7ae"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-skill-version-list-errors" />

| HTTP 状态码 | error\_code            | 说明                                  |
| -------- | ---------------------- | ----------------------------------- |
| 401      | WORKSPACE\_ID\_ILLEGAL | 身份信息缺失或无效                           |
| 400      | SKILL\_ID\_IS\_NULL    | `skill_id` 为空白                      |
| 400      | INVALID\_PARAMETER     | `pageNo` 或 `pageSize` 非整数、越界或超出分页范围 |
| 500      | SKILL\_NOT\_EXIST      | Skill 不存在、已删除或无权访问                  |
