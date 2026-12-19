> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 下载版本 ZIP

> 获取 Skill 版本 ZIP 包的临时下载地址，有效期 2 小时。

<meta property="og:title" content="下载版本 ZIP" />

## 接口 <span id="h-skill-version-download-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/api/v1/skills/\{skill\_id}/versions/\{version}/content</code></div>

  返回版本 ZIP 包的临时下载地址，不直接返回 ZIP 二进制流。版本号精确匹配，不回退到最新版本。

  自定义 Skill 可以下载未删除的全部版本，包含 `checking` 和 `rejected` 状态；官方 Skill 仅可下载 `active` 版本。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skill-version-download-params" />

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

      ## 响应字段 <span id="h-skill-version-download-response" />

      返回 `VersionDownloadResponse`。

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

          Skill ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

          版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span></div>

          ZIP 包的预签名下载地址，有效期 2 小时
        </div>
      </div>

      <Note>
        下载地址每次请求实时生成，过期后重新调用本接口获取。
      </Note>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skill-version-download-example" />

      ```bash curl
      curl "https://{workspace_id}.cn-beijing.maas.aliyuncs.com/api/v1/skills/skill_abc123/versions/1.0/content" \
        -H "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json JSON
      {
        "success": true,
        "error_code": null,
        "error_msg": null,
        "data": {
          "skill_id": "skill_abc123",
          "version": "1.0",
          "file_url": "https://example-bucket.oss-cn-beijing.aliyuncs.com/skills/pdf-skill-1.0.zip?Expires=...&Signature=..."
        },
        "request_id": "15a89d4c-f142-4e00-a9f7-b088442417c9"
      }
      ```
    </div>
  </div>
</div>

## 错误码 <span id="h-skill-version-download-errors" />

| HTTP 状态码 | error\_code                | 说明                                |
| -------- | -------------------------- | --------------------------------- |
| 401      | WORKSPACE\_ID\_ILLEGAL     | 身份信息缺失或无效                         |
| 400      | SKILL\_ID\_IS\_NULL        | `skill_id` 为空白                    |
| 400      | SKILL\_VERSION\_IS\_NULL   | `version` 为空白                     |
| 500      | SKILL\_NOT\_EXIST          | Skill 不存在、已删除或无权访问                |
| 500      | SKILL\_VERSION\_NOT\_EXIST | 版本不存在、已删除或官方 Skill 的非 `active` 版本 |
| 500      | SYSTEM\_ERROR              | 下载地址生成失败                          |
