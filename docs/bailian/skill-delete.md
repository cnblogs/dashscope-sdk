> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 删除 Skill

> 删除技能及全部版本，不可再挂载到新智能体。已挂载旧版本的智能体仍可正常使用，会话历史不受影响。

<meta property="og:title" content="删除 Skill" />

## 前提 <span id="h-skd-prereq" />

已完成 Endpoint 与鉴权配置，详见[API 总览与认证](/zh/model-studio/managed-agents-api-overview)。

## 接口 <span id="h-skd-endpoint" />

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">DELETE</span><code>/skills/{skill_id}</code></div>

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数 <span id="h-skd-path" />

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>skill\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          Skill ID，格式 `skill_xxx`
        </div>
      </div>

      <div className="rkb-api-group">
        ## 响应字段

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>id</code><span className="rkb-api-type">string</span></div>

          被删除的技能 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>type</code><span className="rkb-api-type">string</span></div>

          固定为 `skill_deleted`
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          本次请求的唯一标识
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例 <span id="h-skd-eg" />

      <CodeGroup>
        ```bash curl
        curl -X DELETE "$AGENTSTUDIO_URL/skills/skill_xxx" \
          -H "Authorization: Bearer $DASHSCOPE_API_KEY"
        ```

        ```python Python
        client.skills.delete("skill_xxx")
        ```

        ```java Java
        client.skills().delete("skill_xxx");
        ```
      </CodeGroup>

      ## 响应示例 <span id="h-skd-resp" />

      ```json
      {
        "id": "skill_xxx",
        "type": "skill_deleted",
        "request_id": "xxx"
      }
      ```
    </div>
  </div>
</div>
