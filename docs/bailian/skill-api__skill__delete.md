> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Skill

> 删除自定义 Skill 及其全部版本，删除后不可恢复。

<meta property="og:title" content="删除 Skill" />

## 接口 <span id="h-skill-delete-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/api/v1/skills/\{skill\_id}</code></div>

  删除自定义 Skill 及其全部版本。删除后不可恢复，已挂载旧版本的智能体不受影响。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skill-delete-params" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          自定义 Skill ID
        </div>
      </div>

      ## 响应字段 <span id="h-skill-delete-response" />

      返回 `SkillDeletedResponse`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的 Skill ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `skill_deleted`
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skill-delete-example" />

      ```bash curl
      curl -X DELETE "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills/skill_abc123" \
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
          "type": "skill_deleted"
        },
        "request_id": "15a89d4c-f142-4e00-a9f7-b088442417c9"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-skill-delete-errors" />

| HTTP 状态码 | error\_code                           | 说明                           |
| -------- | ------------------------------------- | ---------------------------- |
| 401      | WORKSPACE\_ID\_ILLEGAL                | 身份信息缺失或无效                    |
| 400      | SKILL\_ID\_IS\_NULL                   | `skill_id` 为空白               |
| 500      | SKILL\_NOT\_EXIST                     | Skill 不存在、已删除或无权访问；重复删除返回此错误 |
| 500      | SKILL\_DELETE\_OFFICIAL\_NOT\_ALLOWED | 尝试删除官方 Skill                 |
| 500      | SKILL\_DELETE\_ERROR                  | 删除失败                         |
