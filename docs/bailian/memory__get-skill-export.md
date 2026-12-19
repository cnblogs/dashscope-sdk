> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 导出技能记忆

> 导出并查询 skill 类型记忆节点的详细信息

<meta property="og:title" content="导出技能记忆" />

导出并查询指定 skill 类型记忆节点的信息，包括技能名称、描述和标签。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/skill/export/\{memory\_node\_id}</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 路径参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-required">必填</span></div>

          skill 类型记忆节点 ID

          <div className="rkb-api-meta">位置：<code>Path</code></div>
        </div>
      </div>

      ## 响应字段

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node</code><span className="rkb-api-type">object</span></div>

          skill 记忆节点详情
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.memory\_node\_id</code><span className="rkb-api-type">string</span></div>

          记忆节点 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.content</code><span className="rkb-api-type">string</span></div>

          技能执行流程
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.timestamp</code><span className="rkb-api-type">integer</span></div>

          消息时间戳
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.created\_at</code><span className="rkb-api-type">integer</span></div>

          创建时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.updated\_at</code><span className="rkb-api-type">integer</span></div>

          更新时间
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.media\_desc</code><span className="rkb-api-type">string</span></div>

          多模态信息描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.meta\_data</code><span className="rkb-api-type">object</span></div>

          自定义元信息
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.memory\_type</code><span className="rkb-api-type">string</span></div>

          记忆类型
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.status</code><span className="rkb-api-type">string</span></div>

          记忆状态
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.project\_id</code><span className="rkb-api-type">string</span></div>

          项目 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.media\_urls</code><span className="rkb-api-type">array</span></div>

          多模态资源 URL 列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.multimodal\_medias</code><span className="rkb-api-type">array</span></div>

          多模态资源，存在时返回
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.skill\_name</code><span className="rkb-api-type">string</span></div>

          技能名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.skill\_description</code><span className="rkb-api-type">string</span></div>

          技能描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_node.skill\_tags</code><span className="rkb-api-type">array\[string]</span></div>

          技能标签
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash cURL
      curl --location 'https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/skill/export/9f3ab2cd12344f12aabbccddeeff0011' \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY"
      ```

      ## 响应示例

      ```json
      {
        "request_id": "8495da4c-1091-9907-a940-0838f891d5b3",
        "memory_node": {
          "memory_node_id": "9f3ab2cd12344f12aabbccddeeff0011",
          "content": "技能：会议纪要整理",
          "skill_name": "会议纪要整理",
          "skill_description": "自动提取会议重点并生成摘要",
          "skill_tags": ["办公", "总结"],
          "timestamp": 1781798400,
          "created_at": 1781765139,
          "updated_at": 1781765200,
          "media_desc": "",
          "meta_data": {},
          "memory_type": "skill",
          "status": "valid",
          "project_id": "project_001",
          "media_urls": [],
          "multimodal_medias": []
        }
      }
      ```
    </div>
  </div>
</div>
