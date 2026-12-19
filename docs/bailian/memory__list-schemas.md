> ## Documentation Index
> Fetch the complete documentation index at: https://docs.bailian.console.aliyun.com/llms.txt
> Use this file to discover all available pages before exploring further.

# 列出画像模板

> 分页查询全部画像模板

<meta property="og:title" content="列出画像模板" />

分页查询当前用户的全部画像模板。

## 接口

<div className="rkb-api">
  <div className="rkb-api-endpoint"><span className="rkb-api-method">GET</span><code>https\://\{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile\_schemas</code></div>

  调用时请将 `{WorkspaceId}` 替换为真实的[业务空间 ID](/zh/model-studio/regions#h2_migrate_domain)。

  <div className="rkb-api-layout">
    <div className="rkb-api-fields">
      ## 查询参数

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_num</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          页码，默认 1

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>page\_size</code><span className="rkb-api-type">integer</span><span className="rkb-api-optional">可选</span></div>

          每页数量，默认 10

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>memory\_library\_id</code><span className="rkb-api-type">string</span><span className="rkb-api-optional">可选</span></div>

          记忆库 ID

          <div className="rkb-api-meta">位置：<code>Query</code></div>
        </div>
      </div>

      ## 响应字段

      <div className="rkb-api-group">
        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schemas</code><span className="rkb-api-type">array</span></div>

          画像模板列表
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schemas\[].profile\_schema\_id</code><span className="rkb-api-type">string</span></div>

          画像模板 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schemas\[].name</code><span className="rkb-api-type">string</span></div>

          画像模板名称
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schemas\[].description</code><span className="rkb-api-type">string</span></div>

          画像模板描述
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schemas\[].plan\_version</code><span className="rkb-api-type">string</span></div>

          收费计划
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>profile\_schemas\[].extract\_scene</code><span className="rkb-api-type">string</span></div>

          画像模板的记忆抽取模式：`efficient` 表示高效指令执行，`intelligent` 表示记忆智能抽取。
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>request\_id</code><span className="rkb-api-type">string</span></div>

          请求 ID
        </div>

        <div className="rkb-api-field">
          <div className="rkb-api-field-head"><code>total</code><span className="rkb-api-type">integer</span></div>

          画像模板总数
        </div>
      </div>
    </div>

    <div className="rkb-api-examples">
      ## 请求示例

      ```bash cURL
      curl -X GET "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/api/v2/apps/memory/profile_schemas?page_size=10&page_num=1" \
        --header "Authorization: Bearer $DASHSCOPE_API_KEY" \
        --header "Content-Type: application/json"
      ```

      ## 响应示例

      ```json
      {
        "profile_schemas": [
          {
            "description": "包含年龄和兴趣的用户信息",
            "extract_scene": "efficient",
            "name": "用户基础画像",
            "plan_version": "pro",
            "profile_schema_id": "50edf54eaa5842e891d959ae115205be"
          },
          {
            "description": "系统自动创建的默认画像模板",
            "extract_scene": "efficient",
            "name": "默认画像",
            "plan_version": "pro",
            "profile_schema_id": "976e2e6e59f64ed0b25e6ca0268624bb"
          }
        ],
        "request_id": "3c46983f-85fd-92a5-8440-2e459cc91b2f",
        "total": 2
      }
      ```

      <Tip>
        查看单个模板详情使用 [GetProfileSchema](/zh/model-studio/memory/get-schema)。
      </Tip>
    </div>
  </div>
</div>
