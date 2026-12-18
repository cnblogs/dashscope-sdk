> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 创建 Skill

> 上传 ZIP 包创建自定义 Skill，初始版本为 1.0。

<meta property="og:title" content="创建 Skill" />

## 接口 <span id="h-skill-create-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">POST</span><code>/api/v1/skills</code></div>

  使用 `multipart/form-data` 上传 ZIP 包，创建自定义 Skill。创建成功后初始版本为 `1.0`。

  此接口只新增 Skill，不更新已有 Skill。为已有 Skill 上传新版本，使用[创建版本](/zh/model-studio/skill-api/version/create)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 请求体 <span id="h-skill-create-body" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file</code><span className="rkb-api-type">file</span><span className="rkb-api-required">必填</span></div>

          Skill 包，必须为 `.zip`，大小不超过 50MB
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_name</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          展示名称；不传或为空白时取 SKILL.md 的 `name`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>display\_description</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          展示描述；不传或为空白时取 SKILL.md 的 `description`
        </div>
      </div>

      ZIP 包根目录须包含 `SKILL.md`，Front Matter 中须包含 `name` 和 `description`。

      ## 响应字段 <span id="h-skill-create-response" />

      返回 `SkillDTO`。新建后 `latest_version` 为 `1.0`。提交安全扫描后 `status` 为 `checking`；未产生扫描任务时为 `active`。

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

          固定为 `customer`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>status</code><span className="rkb-api-type">string</span></div>

          `checking` 或 `active`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>latest\_version</code><span className="rkb-api-type">string</span></div>

          最新版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>classification</code><span className="rkb-api-type">string / null</span></div>

          固定为 `null`，自定义 Skill 无分类
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>meta\_info</code><span className="rkb-api-type">object / null</span></div>

          固定为 `null`，自定义 Skill 无元信息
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
      ## 请求示例 <span id="h-skill-create-example" />

      ```bash curl
      curl -X POST "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY" \
        -F "file=@./pdf-skill.zip" \
        -F "display_name=pdf3.0" \
        -F "display_description=PDF 处理技能"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "id": "skill_NWVhN2MyM2MyZjA3xxxxxxxxxxxx",
          "display_name": "pdf3.0",
          "display_description": "PDF 处理技能",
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

## 错误码 <span id="h-skill-create-errors" />

| HTTP 状态码 | error\_code                      | 说明                                                     |
| -------- | -------------------------------- | ------------------------------------------------------ |
| 401      | WORKSPACE\_ID\_ILLEGAL           | 身份信息缺失或无效                                              |
| 400      | SKILL\_FILE\_IS\_NULL            | 未上传 `file` 或文件为空                                       |
| 400      | SKILL\_FILE\_FORMATER\_ERROR     | 文件扩展名不是 `.zip`，或文件头不是 ZIP 格式                           |
| 400      | SKILL\_PACKAGE\_TOO\_LARGE       | ZIP 包超过 50MB                                           |
| 400      | INVALID\_PARAMETER               | multipart 请求格式错误                                       |
| 500      | SKILL\_FILE\_FORMATER\_ERROR     | 缺少 `SKILL.md`，或 Front Matter 缺少 `name` 或 `description` |
| 500      | SKILL\_NAME\_OFFICIAL\_DUPLICATE | SKILL.md 的 `name` 与官方 Skill 重名                         |
| 500      | SKILL\_NAME\_CUSTOMER\_DUPLICATE | SKILL.md 的 `name` 与当前空间的自定义 Skill 重名                   |
| 500      | SKILL\_PACKAGE\_TOO\_LARGE       | ZIP 解压后累计大小超过 100MB                                    |

完整错误码见[Skill API 错误码](/zh/model-studio/skill-api/errors)。
