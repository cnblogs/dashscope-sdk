> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 下载 Skill 包

> 返回 OSS 预签名 URL（file_url），有效期 2 小时，可直接 GET 该 URL 拿到 zip 包内容。

<meta property="og:title" content="下载 Skill 包" />

## 前提 <span id="h-skdl-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-skdl-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>/skills/{skill_id}/versions/{version}/content</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skdl-path" />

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
        ## 响应字段

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span></div>

          所属技能 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>version</code><span className="rkb-api-type">string</span></div>

          版本号
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>file\_url</code><span className="rkb-api-type">string</span></div>

          OSS 预签名下载 URL，有效期 2 小时
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skdl-eg" />

      <CodeGroup>
        ```bash curl
        curl "$AGENTSTUDIO_URL/skills/skill_xxx/versions/1.0/content" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        content = client.skills.versions.download("skill_xxx", "1.0")
        print(content["file_url"])
        ```

        ```java Java
        JsonObject content = client.skills().downloadVersion("skill_xxx", "1.0");
        System.out.println(content.get("file_url").getAsString());
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-skdl-resp" />

      ```json
      {
        "skill_id": "skill_xxx",
        "version": "1.0",
        "file_url": "https://<oss-bucket>.oss-cn-xxx.aliyuncs.com/...?Expires=...&Signature=YOUR_SIGNATURE",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
